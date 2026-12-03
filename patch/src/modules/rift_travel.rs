use std::{ffi::c_void, sync::atomic::{AtomicBool, Ordering}};

use anyhow::Result;
use ilhook::x64::Registers;
use crate::il2cpp::{self, Il2CppString, MethodInfo};
use super::{HgContext, HgModule};

mod authority;

pub struct RiftTravel;

static RIFT_AUTHORITY_READY: AtomicBool = AtomicBool::new(false);

fn add_warehouse_entry_hint(source: &str, russian: bool) -> Option<String> {
    const DESCRIPTION: &str = "    local descriptionOverride = Language[trackQuestInfo.descriptionOverride]";
    const CONTROLLER: &str = "MissionHudCtrl._RefreshObjectives = HL.Method(HL.String) << function(self, missionId)";
    const RENDERER: &str = "cell.target.text = UIUtils.resolveTextStyle(descriptionOverride)";
    const ENTRY: &str = "mission_mai_e1m3_q#default";
    if !source.contains(CONTROLLER)
        || !source.contains(RENDERER)
        || source.contains(ENTRY)
        || source.matches(DESCRIPTION).count() != 1
    {
        return None;
    }
    let hint = if russian { "Пройдите в складскую зону" } else { "Enter the warehouse" };
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let replacement = [
        DESCRIPTION,
        r#"    if missionId == "mission_mai_e1m3" and questId == "mission_mai_e1m3_q#default""#,
        "        and trackQuestInfo.objectiveList.Count == 0 and string.isEmpty(descriptionOverride) then",
        &format!("        descriptionOverride = \"{hint}\""),
        "    end",
    ].join(newline);
    Some(source.replacen(DESCRIPTION, &replacement, 1))
}

fn hide_test_banner(source: &str) -> Option<String> {
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let handler = "UIDPanelCtrl.OnEnterMainGame = HL.StaticMethod() << function()";
    let anchor = [handler, "    UIManager:Open(PANEL_ID)", "end"].join(newline);
    if !source.contains("local PANEL_ID = PanelId.UIDPanel") || source.matches(&anchor).count() != 1 {
        return None;
    }
    Some(source.replacen(&anchor, &[handler, "end"].join(newline), 1))
}

fn add_exchange_offers(source: &str) -> Option<String> {
    const SORT: &str = r#"    table.sort(self.m_items, Utils.genSortFunction({"sortId"}, true))"#;
    const OFFERS: &str = r#"    if self.m_shopId == "temp_shop" then
        local offers = {
            { id = 63, itemId = "chr_0006_wolfgd", sortId = 12 },
            { id = 64, itemId = "chr_0008_kholec", sortId = 13 },
        }
        for _, offer in ipairs(offers) do
            local _, soldCount = shopInfo.AlreadySellCount:TryGetValue(offer.id)
            offer.count = math.max(1 - (soldCount or 0), 0)
            offer.isSoldOut = offer.count == 0
            offer.isLocked = false
            offer.itemCount = 1
            offer.shopId = self.m_shopId
            offer.moneyId = "item_diamond"
            offer.price = 150
            table.insert(self.m_items, offer)
        end
    end"#;
    if !source.contains("ShopCtrl._RefreshData = HL.Method()")
        || !source.contains("Tables.bloc.blocShopItemTable[self.m_shopId]")
        || source.contains("chr_0006_wolfgd")
        || source.matches(SORT).count() != 1
    {
        return None;
    }
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let replacement = [OFFERS, SORT].join("\n").replace('\n', newline);
    Some(source.replacen(SORT, &replacement, 1))
}

const CAMPFIRE_BUTTON: &str = r"    if markData.state == GEnums.MarkState.Active then
        if markData.markType == GEnums.MarkInfoType.Campfire then
            markInfo.btnTeleport.gameObject:SetActiveIfNecessary(true)
            markInfo.btnTrack.gameObject:SetActiveIfNecessary(false)
            markInfo.btnTeleport.onClick:AddListener(function()";

const RIFT_BUTTON: &str = r"    local isRift = markData.markType == GEnums.MarkInfoType.Dungeon
    local canTeleportToRift = _G.AliciaRiftTravelCanTeleport
    local function riftIsOpen()
        return canTeleportToRift and canTeleportToRift(markData.insId)
    end
    if (isRift and riftIsOpen()) or (not isRift and markData.state == GEnums.MarkState.Active) then
        if markData.markType == GEnums.MarkInfoType.Campfire or isRift then
            markInfo.btnTeleport.gameObject:SetActiveIfNecessary(true)
            markInfo.btnTrack.gameObject:SetActiveIfNecessary(false)
            markInfo.btnTeleport.onClick:AddListener(function()
                if isRift and not riftIsOpen() then
                    self:ShowMarkInfo(args)
                    return
                end";

fn enable_rift_travel(source: &str) -> Option<String> {
    let anchor = if source.contains("\r\n") {
        std::borrow::Cow::Owned(CAMPFIRE_BUTTON.replace('\n', "\r\n"))
    } else {
        std::borrow::Cow::Borrowed(CAMPFIRE_BUTTON)
    };
    if !source.contains("MapCtrl.ShowMarkInfo = HL.Method(HL.Any)") ||
        !source.contains("TeleportToEntity(GEnums.TeleportReason.Map, markData.levelId, markData.logicId)") ||
        source.matches(anchor.as_ref()).count() != 1
    {
        return None;
    }
    Some(source.replacen(anchor.as_ref(), RIFT_BUTTON, 1))
}

impl HgModule for HgContext<RiftTravel> {
    unsafe fn init(&mut self) -> Result<()> {
        let domain = il2cpp::domain_get();
        if domain.is_null() {
            return Ok(());
        }
        let assembly = (*domain).assembly_open("Assembly-CSharp.dll");
        if assembly.is_null() {
            return Ok(());
        }
        let image = (*assembly).get_image();
        if image.is_null() {
            return Ok(());
        }
        let class = (*image).class_from_name("Beyond.Lua", "LuaManager");
        if class.is_null() {
            return Ok(());
        }
        let method = (*class).get_method("LoadLua", 1);
        let mut flags = 0;
        if method.is_null()
            || (*method).address == 0
            || il2cpp::method_get_param_count(method) != 1
            || il2cpp::method_get_flags(method, &mut flags) & 0x10 != 0
            || il2cpp::type_name_string(il2cpp::method_get_param(method, 0)) != "System.String"
            || il2cpp::type_name_string(il2cpp::method_get_return_type(method)) != "System.String"
        {
            println!("[RiftTravel] Unsupported managed Lua loader.");
            return Ok(());
        }
        let rift_ready = authority::install(&mut self.interceptor, class).is_some();
        RIFT_AUTHORITY_READY.store(rift_ready, Ordering::Release);
        if !rift_ready {
            println!("[RiftTravel] Map discovery synchronization unavailable.");
        }
        match self.interceptor.replace((*method).address, rewrite_ui_source) {
            Ok(()) => println!("[UI] Lua panel patches ready."),
            Err(error) => println!("[UI] Lua panel patches unavailable: {error}"),
        }
        Ok(())
    }
}

unsafe extern "win64" fn rewrite_ui_source(
    regs: *mut Registers,
    original_address: usize,
    _: usize,
) -> usize {
    type LoadLua = unsafe extern "win64" fn(
        *mut c_void,
        *mut Il2CppString,
        *const MethodInfo,
    ) -> *mut Il2CppString;
    let original: LoadLua = std::mem::transmute(original_address);
    let name = (*regs).rdx as *mut Il2CppString;
    let manager = (*regs).rcx as *mut c_void;
    let source = original(manager, name, (*regs).r8 as *const MethodInfo);
    if name.is_null()
        || source.is_null()
        || (*name).length > 512
        || !(512..=64 * 1024).contains(&(*source).length)
    {
        return source as usize;
    }
    let path = (*name).to_string();
    let file = path.rsplit(['/', '\\']).next().unwrap_or("");
    if file.eq_ignore_ascii_case("MissionHudCtrl") || file.eq_ignore_ascii_case("MissionHudCtrl.lua") {
        let russian = super::i18n::configured_translation_mode().unwrap_or(false);
        if let Some(edited) = add_warehouse_entry_hint(&(*source).to_string(), russian) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                println!("[MissionHUD] Warehouse entry hint installed.");
                return replacement as usize;
            }
        }
        return source as usize;
    }
    if file.eq_ignore_ascii_case("ShopCtrl") || file.eq_ignore_ascii_case("ShopCtrl.lua") {
        if let Some(edited) = add_exchange_offers(&(*source).to_string()) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                println!("[Exchange] Additional operator offers installed.");
                return replacement as usize;
            }
        }
        return source as usize;
    }
    if file.eq_ignore_ascii_case("UIDPanelCtrl") || file.eq_ignore_ascii_case("UIDPanelCtrl.lua") {
        if let Some(edited) = hide_test_banner(&(*source).to_string()) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                return replacement as usize;
            }
        }
        return source as usize;
    }
    if !file.eq_ignore_ascii_case("MapCtrl") && !file.eq_ignore_ascii_case("MapCtrl.lua") {
        return source as usize;
    }
    if !RIFT_AUTHORITY_READY.load(Ordering::Acquire) {
        return source as usize;
    }
    let Some(edited) = enable_rift_travel(&(*source).to_string()) else {
        println!("[RiftTravel] Map controller source did not match.");
        return source as usize;
    };
    let replacement = il2cpp::string_from_str(&edited);
    if replacement.is_null() {
        return source as usize;
    }
    if authority::expose_to_map(manager).is_none() {
        return source as usize;
    }
    println!("[RiftTravel] Map button installed.");
    replacement as usize
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn warehouse_hint_fills_only_the_empty_entry_description_in_each_language() {
        let source = r#"MissionHudCtrl._RefreshObjectives = HL.Method(HL.String) << function(self, missionId)
    local descriptionOverride = Language[trackQuestInfo.descriptionOverride]
    if not string.isEmpty(descriptionOverride) then
        cell.target.text = UIUtils.resolveTextStyle(descriptionOverride)
    end
end"#;
        assert!(add_warehouse_entry_hint(source.replace("MissionHudCtrl", "OtherCtrl").as_str(), true).is_none());
        for (source, russian, label) in [
            (source.to_owned(), false, "Enter the warehouse"),
            (source.replace('\n', "\r\n"), true, "Пройдите в складскую зону"),
        ] {
            let edited = add_warehouse_entry_hint(&source, russian).unwrap();
            assert!(edited.contains(r#"missionId == "mission_mai_e1m3" and questId == "mission_mai_e1m3_q#default""#));
            assert!(edited.contains("trackQuestInfo.objectiveList.Count == 0 and string.isEmpty(descriptionOverride)"));
            assert!(edited.contains(&format!("descriptionOverride = \"{label}\"")));
            assert!(edited.find(label).unwrap() < edited.find("UIUtils.resolveTextStyle").unwrap());
            assert!(add_warehouse_entry_hint(&edited, russian).is_none());
        }
    }

    #[test]
    fn adds_operator_offers_once_before_the_exchange_sort() {
        let source = r#"ShopCtrl._RefreshData = HL.Method() << function(self)
    local shopItemMap = Tables.bloc.blocShopItemTable[self.m_shopId]
    table.sort(self.m_items, Utils.genSortFunction({"sortId"}, true))
end"#;
        for source in [source.to_owned(), source.replace('\n', "\r\n")] {
            let edited = add_exchange_offers(&source).unwrap();
            assert!(edited.contains(r#"if self.m_shopId == "temp_shop" then"#));
            let sort = edited.find("table.sort").unwrap();
            for id in ["chr_0006_wolfgd", "chr_0008_kholec"] {
                assert_eq!(edited.matches(id).count(), 1);
                assert!(edited.find(id).unwrap() < sort);
            }
            assert!(add_exchange_offers(&edited).is_none());
        }
    }

    #[test]
    fn test_banner_open_is_removed_only_for_uid_panel() {
        let handler = "UIDPanelCtrl.OnEnterMainGame = HL.StaticMethod() << function()\n    UIManager:Open(PANEL_ID)\nend";
        let source = format!("local PANEL_ID = PanelId.UIDPanel\n{handler}\nHL.Commit(UIDPanelCtrl)");
        assert!(hide_test_banner(handler).is_none());
        for source in [source.clone(), source.replace('\n', "\r\n")] {
            let edited = hide_test_banner(&source).unwrap();
            assert!(!edited.contains("UIManager:Open"));
            assert!(edited.contains("HL.Commit(UIDPanelCtrl)"));
        }
    }

    #[test]
    fn rewrites_only_the_original_map_button_branch() {
        let source = format!("MapCtrl.ShowMarkInfo = HL.Method(HL.Any)\n{CAMPFIRE_BUTTON}\nTeleportToEntity(GEnums.TeleportReason.Map, markData.levelId, markData.logicId)");
        for source in [source.clone(), source.replace('\n', "\r\n")] {
            let edited = enable_rift_travel(&source).unwrap();
            assert!(edited.contains(RIFT_BUTTON));
            assert!(enable_rift_travel(&edited).is_none());
        }
        assert!(enable_rift_travel(CAMPFIRE_BUTTON).is_none());
    }
}

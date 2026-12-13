use std::{ffi::c_void, sync::atomic::{AtomicBool, Ordering}};

use anyhow::Result;
use ilhook::x64::Registers;
use crate::il2cpp::{self, Il2CppString, MethodInfo};
use super::{HgContext, HgModule};

mod authority;
mod electric_door;
mod formula_pin;
mod hub_panel;
mod quick_rift;
mod side_mission_icons;
mod survey_map;

pub struct RiftTravel;

static RIFT_AUTHORITY_READY: AtomicBool = AtomicBool::new(false);

fn add_mission_entry_hints(source: &str, russian: bool) -> Option<String> {
    const DESCRIPTION: &str = "    local descriptionOverride = Language[trackQuestInfo.descriptionOverride]";
    const CONTROLLER: &str = "MissionHudCtrl._RefreshObjectives = HL.Method(HL.String) << function(self, missionId)";
    const RENDERER: &str = "cell.target.text = UIUtils.resolveTextStyle(descriptionOverride)";
    if !source.contains(CONTROLLER)
        || !source.contains(RENDERER)
        || source.contains("mission_mai_e1m3_q#default")
        || source.contains("mission_mai_e1m5_q#default")
        || source.matches(DESCRIPTION).count() != 1
    {
        return None;
    }
    let (warehouse, valley) = if russian {
        ("Пройдите в складскую зону", "Идите дальше по тропе")
    } else {
        ("Enter the warehouse", "Continue along the path")
    };
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let replacement = [
        DESCRIPTION,
        "    if trackQuestInfo.objectiveList.Count == 0 and string.isEmpty(descriptionOverride) then",
        r#"        if missionId == "mission_mai_e1m3" and questId == "mission_mai_e1m3_q#default" then"#,
        &format!("            descriptionOverride = \"{warehouse}\""),
        r#"        elseif missionId == "mission_mai_e1m5" and questId == "mission_mai_e1m5_q#default" then"#,
        &format!("            descriptionOverride = \"{valley}\""),
        "        end",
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

fn update_exchange_offers(source: &str) -> Option<String> {
    const SORT: &str = r#"    table.sort(self.m_items, Utils.genSortFunction({"sortId"}, true))"#;
    const FILTER: &str = r#"if item.itemId == "chr_0006_wolfgd" or item.itemId == "chr_0008_kholec" then"#;
    const OFFERS: &str = r#"    if self.m_shopId == "temp_shop" then
        for index = #self.m_items, 1, -1 do
            local item = self.m_items[index]
            if item.itemId == "chr_0006_wolfgd" or item.itemId == "chr_0008_kholec" then
                table.remove(self.m_items, index)
            end
        end
    end"#;
    if !source.contains("ShopCtrl._RefreshData = HL.Method()")
        || !source.contains("Tables.bloc.blocShopItemTable[self.m_shopId]")
        || source.contains(FILTER)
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

fn mark_completed_one_time_rift_rewards(source: &str) -> Option<String> {
    const HANDLER: &str = "MapCtrl._DungeonShow = HL.Method(CS.Beyond.Gameplay.MapMarkInsData)";
    const REWARDS: &str = "        local dungeonSRewardCount = dungeonSData.rewardIds.Count";
    const SERIES_CELL: &str = "                rewardCell.getNode.gameObject:SetActive(false)";
    const FIXED_BUNDLE: &str = "table.insert(rewardItemBundles,{id = v.id, count = v.count, isCompleted = false})";
    let (_, handler) = source.split_once(HANDLER)?;
    let (dungeon, _) = handler.split_once("MapCtrl._CheckForbidMapReason").unwrap_or((handler, ""));
    if [REWARDS, SERIES_CELL, FIXED_BUNDLE].iter().any(|anchor| dungeon.matches(anchor).count() != 1) {
        return None;
    }
    const STATUS: &str = r#"        local function oneTimeRewardsCompleted(id, dungeon)
            local found, dungeonType = Tables.dungeonTypeTable:TryGetValue(dungeon.dungeonType)
            return found and dungeonType.onceReward and GameInstance.dungeonManager:IsDungeonCompleted(id)
        end
        local function seriesRewardsCompleted()
            local ids = dungeonSData.includeDungeonIds
            if ids.Count == 0 then
                return false
            end
            for i = 0, ids.Count - 1 do
                local id = ids[i]
                local found, dungeon = Tables.dungeonTable:TryGetValue(id)
                if not found or not oneTimeRewardsCompleted(id, dungeon) then
                    return false
                end
            end
            return true
        end"#;
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let edited = dungeon
        .replacen(REWARDS, &[STATUS, REWARDS].join("\n").replace('\n', newline), 1)
        .replacen(SERIES_CELL, "                rewardCell.getNode.gameObject:SetActive(seriesRewardsCompleted())", 1)
        .replacen(FIXED_BUNDLE,
            "table.insert(rewardItemBundles,{id = v.id, count = v.count, isCompleted = oneTimeRewardsCompleted(dungeonId, dungeonData)})", 1);
    Some(source.replacen(dungeon, &edited, 1))
}

impl HgModule for HgContext<RiftTravel> {
    unsafe fn init(&mut self) -> Result<()> {
        if electric_door::install(&mut self.interceptor).is_none() {
            println!("[ElectricDoor] State-to-animation handler unavailable.");
        }
        if side_mission_icons::install(&mut self.interceptor).is_none() {
            println!("[SideMissionIcons] Map icon scaling unavailable.");
        }
        if side_mission_icons::install_minimap_filter(&mut self.interceptor).is_none() {
            println!("[SurveyMap] Minimap filter unavailable.");
        }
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
        if quick_rift::install(&mut self.interceptor, class).is_none() {
            println!("[QuickRift] Reward response handler unavailable.");
        }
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
    if file.eq_ignore_ascii_case("DungeonDetailsCtrl") || file.eq_ignore_ascii_case("DungeonDetailsCtrl.lua") {
        if quick_rift::expose_to_panel(manager).is_some() {
            let russian = super::i18n::configured_translation_mode().unwrap_or(false);
            if let Some(edited) = quick_rift::add_button(&(*source).to_string(), russian) {
                let replacement = il2cpp::string_from_str(&edited);
                if !replacement.is_null() {
                    println!("[QuickRift] Dungeon details button installed.");
                    return replacement as usize;
                }
            }
        }
        return source as usize;
    }
    let edit: Option<fn(&str) -> Option<String>> = if file.eq_ignore_ascii_case("FacMainCtrl")
        || file.eq_ignore_ascii_case("FacMainCtrl.lua")
    {
        Some(formula_pin::open_pinned_recipe)
    } else if file.eq_ignore_ascii_case("FormulaCtrl") || file.eq_ignore_ascii_case("FormulaCtrl.lua") {
        Some(formula_pin::show_pinned_recipe)
    } else {
        None
    };
    if let Some(edit) = edit {
        if let Some(edited) = edit(&(*source).to_string()) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                println!("[RecipePin] Recipe card fallback installed for {file}.");
                return replacement as usize;
            }
        }
        return source as usize;
    }
    if file.eq_ignore_ascii_case("FacBackground") || file.eq_ignore_ascii_case("FacBackground.lua") {
        if let Some(edited) = hub_panel::keep_hub_panel_open(&(*source).to_string()) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                println!("[FactoryHub] Optional staff panel guard installed.");
                return replacement as usize;
            }
        }
        return source as usize;
    }
    if file.eq_ignore_ascii_case("MissionHudCtrl") || file.eq_ignore_ascii_case("MissionHudCtrl.lua") {
        let russian = super::i18n::configured_translation_mode().unwrap_or(false);
        if let Some(edited) = add_mission_entry_hints(&(*source).to_string(), russian) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                println!("[MissionHUD] Warehouse and valley entry hints installed.");
                return replacement as usize;
            }
        }
        return source as usize;
    }
    if file.eq_ignore_ascii_case("ShopCtrl") || file.eq_ignore_ascii_case("ShopCtrl.lua") {
        let original = (*source).to_string();
        let offers = update_exchange_offers(&original);
        let russian = super::i18n::configured_translation_mode().unwrap_or(false);
        let survey = survey_map::shop(offers.as_deref().unwrap_or(&original), russian);
        if let Some(edited) = survey.or(offers) {
            let replacement = il2cpp::string_from_str(&edited);
            if !replacement.is_null() {
                println!("[Exchange] Operator offers updated.");
                return replacement as usize;
            }
        }
        return source as usize;
    }
    let edit: Option<fn(&str) -> Option<String>> = if file.eq_ignore_ascii_case("ShopItem") || file.eq_ignore_ascii_case("ShopItem.lua") {
        Some(survey_map::item)
    } else if file.eq_ignore_ascii_case("ShopItemPopUpCtrl") || file.eq_ignore_ascii_case("ShopItemPopUpCtrl.lua") {
        Some(survey_map::popup)
    } else {
        None
    };
    if let Some(edit) = edit {
        return edit(&(*source).to_string())
            .map(|value| il2cpp::string_from_str(&value))
            .filter(|value| !value.is_null())
            .unwrap_or(source) as usize;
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
    let original_source = (*source).to_string();
    let status = mark_completed_one_time_rift_rewards(&original_source);
    let travel = if RIFT_AUTHORITY_READY.load(Ordering::Acquire) {
        enable_rift_travel(status.as_deref().unwrap_or(&original_source))
            .filter(|_| authority::expose_to_map(manager).is_some())
    } else {
        None
    };
    let rifts = travel.or(status);
    let russian = super::i18n::configured_translation_mode().unwrap_or(false);
    let survey = survey_map::map(rifts.as_deref().unwrap_or(&original_source), russian);
    let Some(edited) = survey.or(rifts) else {
        return source as usize;
    };
    let replacement = il2cpp::string_from_str(&edited);
    if replacement.is_null() {
        return source as usize;
    }
    println!("[RiftTravel] Map panel updated.");
    replacement as usize
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn map_uses_native_reward_checkmarks_for_completed_one_time_rifts() {
        let source = "MapCtrl._DungeonShow = HL.Method(CS.Beyond.Gameplay.MapMarkInsData)\n        markInfo.dungeonDesc.text = dungeonSData.desc\n        local dungeonSRewardCount = dungeonSData.rewardIds.Count\n                rewardCell.getNode.gameObject:SetActive(false)\n                            table.insert(rewardItemBundles,{id = v.id, count = v.count, isCompleted = false})";
        for source in [source.to_owned(), source.replace('\n', "\r\n")] {
            let edited = mark_completed_one_time_rift_rewards(&source).unwrap();
            assert!(edited.contains("dungeonType.onceReward and GameInstance.dungeonManager:IsDungeonCompleted(id)"));
            assert!(edited.contains("rewardCell.getNode.gameObject:SetActive(seriesRewardsCompleted())"));
            assert!(edited.contains("isCompleted = oneTimeRewardsCompleted(dungeonId, dungeonData)"));
            assert_eq!(edited.matches("markInfo.dungeonDesc.text").count(), 1);
            assert!(mark_completed_one_time_rift_rewards(&edited).is_none());
        }
    }

    #[test]
    fn mission_hints_fill_only_empty_entry_descriptions_in_each_language() {
        let source = r#"MissionHudCtrl._RefreshObjectives = HL.Method(HL.String) << function(self, missionId)
    local descriptionOverride = Language[trackQuestInfo.descriptionOverride]
    if not string.isEmpty(descriptionOverride) then
        cell.target.text = UIUtils.resolveTextStyle(descriptionOverride)
    end
end"#;
        assert!(add_mission_entry_hints(source.replace("MissionHudCtrl", "OtherCtrl").as_str(), true).is_none());
        for (source, russian, warehouse, valley) in [
            (source.to_owned(), false, "Enter the warehouse", "Continue along the path"),
            (source.replace('\n', "\r\n"), true, "Пройдите в складскую зону", "Идите дальше по тропе"),
        ] {
            let edited = add_mission_entry_hints(&source, russian).unwrap();
            let guard = edited.find("trackQuestInfo.objectiveList.Count == 0 and string.isEmpty(descriptionOverride)").unwrap();
            let renderer = edited.find("UIUtils.resolveTextStyle").unwrap();
            for (mission, label) in [("mission_mai_e1m3", warehouse), ("mission_mai_e1m5", valley)] {
                let condition = format!(r#"missionId == "{mission}" and questId == "{mission}_q#default" then"#);
                let assignment = format!("descriptionOverride = \"{label}\"");
                let branch = edited.find(&condition).unwrap();
                let text = edited.find(&assignment).unwrap();
                assert!(guard < branch && branch < text && text < renderer);
            }
            assert!(add_mission_entry_hints(&edited, russian).is_none());
        }
    }

    #[test]
    fn removes_story_recruits_before_the_exchange_sort() {
        let source = r#"ShopCtrl._RefreshData = HL.Method() << function(self)
    local shopItemMap = Tables.bloc.blocShopItemTable[self.m_shopId]
    table.sort(self.m_items, Utils.genSortFunction({"sortId"}, true))
end"#;
        for source in [source.to_owned(), source.replace('\n', "\r\n")] {
            let edited = update_exchange_offers(&source).unwrap();
            assert!(edited.contains(r#"if self.m_shopId == "temp_shop" then"#));
            let sort = edited.find("table.sort").unwrap();
            assert!(edited.find(r#"if item.itemId == "chr_0006_wolfgd" or item.itemId == "chr_0008_kholec" then"#).unwrap() < sort);
            assert!(edited.contains("table.remove(self.m_items, index)"));
            assert!(!edited.contains("id = 63"));
            assert!(!edited.contains("id = 64"));
            assert!(update_exchange_offers(&edited).is_none());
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

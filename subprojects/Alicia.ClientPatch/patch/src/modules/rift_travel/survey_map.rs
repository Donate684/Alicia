const OFFER: &str = "91001";

pub(super) fn shop(source: &str, russian: bool) -> Option<String> {
    let (name, desc, success) = if russian {
        ("Карта разведки", "Показывает на карте оставшиеся эфириты, гипермерные сферы, сундуки и свободные месторождения.", "Карта разведки активирована")
    } else {
        ("Survey Map", "Shows remaining Etherites, dimensional orbs, chests, and unoccupied deposits on the map.", "Survey Map activated")
    };
    let data = format!(r#"    if self.m_shopId == "temp_shop" then
        local available, sold = shopInfo.AlreadySellCount:TryGetValue({OFFER})
        if available then
            table.insert(self.m_items, {{
                id = {OFFER}, shopId = "temp_shop", sortId = 999999,
                itemId = "item_book_002_01", itemCount = 1, moneyId = "item_diamond", price = 1,
                isLocked = false, count = math.max(0, 1 - sold), isSoldOut = sold >= 1,
                soldCount = sold, discount = false, surveyName = "{name}",
                surveyDesc = "{desc}", surveySuccess = "{success}",
            }})
        end
    end"#);
    const SORT: &str = r#"    table.sort(self.m_items, Utils.genSortFunction({"sortId"}, true))"#;
    replace(source, SORT, &format!("{data}\n{SORT}"))
}

pub(super) fn item(source: &str) -> Option<String> {
    replace(source, "        self.view.nameTxt.text = itemData.name",
        r#"        self.view.nameTxt.text = rawget(info, "surveyName") or itemData.name"#)
}

pub(super) fn popup(source: &str) -> Option<String> {
    let edited = replace(source, "        self.view.nameTxt.text = itemData.name",
        r#"        self.view.nameTxt.text = rawget(info, "surveyName") or itemData.name"#)?;
    let edited = replace(&edited, "    self.view.descTxt.text = itemData.desc",
        r#"    self.view.descTxt.text = rawget(info, "surveyDesc") or itemData.desc"#)?;
    let edited = replace(&edited, "    self.view.stockTxt.gameObject:SetActive(not isCharItem)",
        r#"    self.view.stockTxt.gameObject:SetActive(not isCharItem and not rawget(info, "surveyName"))"#)?;
    const SUCCESS: &str = "ShopItemPopUpCtrl.OnBuyItemSucc = HL.Method(HL.Table) << function(self, arg)\n    local info = self.m_info";
    replace(&edited, SUCCESS, &format!(r#"{SUCCESS}
    local text = rawget(info, "surveySuccess")
    if text then
        self:Close()
        Notify(MessageConst.SHOW_TOAST, text)
        return
    end"#))
}

pub(super) fn map(source: &str, russian: bool) -> Option<String> {
    let (ether, sphere, chest, mine) = if russian {
        ("Эфирит", "Гипермерная сфера", "Неоткрытый сундук", "Свободное месторождение")
    } else {
        ("Etherite", "Dimensional orb", "Unopened chest", "Unoccupied deposit")
    };
    let labels = format!(r#"    local surveyLabels = {{
        ether = "{ether}", sphere = "{sphere}", chest = "{chest}", mine = "{mine}",
    }}
    local surveyKind = string.match(markData.insId or "", "^alicia_survey_(%a+)_")
    markInfo.markName.text = surveyLabels[surveyKind] or markData.name
    markInfo.desc.text = surveyKind and "" or markData.desc"#);
    let edited = replace(source, "    markInfo.markName.text = markData.name\n    markInfo.desc.text = markData.desc", &labels)?;
    replace(&edited, "    markInfo.rectTransform.gameObject:SetActiveIfNecessary(true)",
        r#"    if string.find(markData.insId or "", "alicia_survey_", 1, true) == 1 then
        markInfo.btnTrack.gameObject:SetActiveIfNecessary(false)
    end
    markInfo.rectTransform.gameObject:SetActiveIfNecessary(true)"#)
}

fn replace(source: &str, anchor: &str, replacement: &str) -> Option<String> {
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    let anchor = anchor.replace('\n', newline);
    if source.matches(&anchor).count() != 1 { return None; }
    Some(source.replacen(&anchor, &replacement.replace('\n', newline), 1))
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn shop_card_uses_server_stock_and_costs_one() {
        let source = r#"    table.sort(self.m_items, Utils.genSortFunction({"sortId"}, true))"#;
        let edited = shop(source, true).unwrap();
        assert!(edited.contains("TryGetValue(91001)"));
        assert!(edited.contains("if available then"));
        assert!(edited.contains("price = 1"));
        assert!(edited.contains("Карта разведки"));
    }

    #[test]
    fn survey_metadata_never_reads_native_goods_metatable() {
        let source = "        self.view.nameTxt.text = itemData.name";
        let item = item(source).unwrap();
        assert!(item.contains(r#"rawget(info, "surveyName") or itemData.name"#));
        let dialog = [source, "    self.view.descTxt.text = itemData.desc",
            "    self.view.stockTxt.gameObject:SetActive(not isCharItem)",
            "ShopItemPopUpCtrl.OnBuyItemSucc = HL.Method(HL.Table) << function(self, arg)",
            "    local info = self.m_info"].join("\n");
        let dialog = popup(&dialog).unwrap();
        for field in ["surveyName", "surveyDesc", "surveySuccess"] {
            assert!(dialog.contains(&format!(r#"rawget(info, "{field}")"#)));
            assert!(!dialog.contains(&format!("info.{field}")));
        }
    }
}

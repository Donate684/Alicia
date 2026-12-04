const WIKI_CLICK: &str = r#"    Notify(MessageConst.SHOW_WIKI_ENTRY, { itemId = pinItemId })"#;
const RECIPE_CLICK: &str = r#"    local _, entryId = UIUtils.wikiParsePanelIdAndEntryIdFromInputId({ itemId = pinItemId })
    if entryId and GameInstance.player.wikiSystem:QueryWikiEntryStatus(entryId) ~= 0 then
        Notify(MessageConst.SHOW_WIKI_ENTRY, { itemId = pinItemId })
        return
    end

    local panel = UIManager:AutoOpen(PanelId.Formula, nil, true)
    if panel and panel.AliciaShowPinnedRecipe then
        UIManager:SetTopOrder(PanelId.Formula)
        panel:AliciaShowPinnedRecipe(self.m_pinFormulaData)
    end"#;

const FORMULA_METHOD: &str = r#"FormulaCtrl._ShowFormula = HL.Method(HL.String) << function(self, buildingId)"#;
const PINNED_RECIPE: &str = r#"FormulaCtrl.AliciaShowPinnedRecipe = HL.Method(HL.Table) << function(self, recipe)
    local displayed = {}
    for key, value in pairs(recipe) do
        displayed[key] = value
    end
    self.m_buildingId = ""
    self.m_readFormulaIds = {}
    self.m_crafts = { displayed }
    self.view.scrollList:UpdateCount(1)
end"#;

pub(super) fn open_pinned_recipe(source: &str) -> Option<String> {
    if source.contains("panel:AliciaShowPinnedRecipe") {
        return None;
    }
    source.split_once("FacMainCtrl._OnPinFormulaBtnClick = HL.Method() << function(self)")?;
    replace_once(source, WIKI_CLICK, RECIPE_CLICK)
}

pub(super) fn show_pinned_recipe(source: &str) -> Option<String> {
    if source.contains("FormulaCtrl.AliciaShowPinnedRecipe") {
        return None;
    }
    // Insert ahead of the annotations for the original building recipe list.
    let anchor = "---@param self FormulaCtrl\n---@param buildingId string\n---@return void\n";
    let signature = format!("{anchor}{FORMULA_METHOD}");
    let replacement = format!("{PINNED_RECIPE}\n\n{signature}");
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    replace_once(source, &signature.replace('\n', newline), &replacement)
}

fn replace_once(source: &str, anchor: &str, replacement: &str) -> Option<String> {
    if source.matches(anchor).count() != 1 {
        return None;
    }
    let newline = if source.contains("\r\n") { "\r\n" } else { "\n" };
    Some(source.replacen(anchor, &replacement.replace('\n', newline), 1))
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn card_keeps_the_unlocked_wiki_route_and_has_a_recipe_fallback() {
        let source = format!(
            "FacMainCtrl._OnPinFormulaBtnClick = HL.Method() << function(self)\n{WIKI_CLICK}\nend"
        );
        let patched = open_pinned_recipe(&source).unwrap();
        assert!(patched.contains("QueryWikiEntryStatus(entryId) ~= 0"));
        assert!(patched.contains(WIKI_CLICK.trim()));
        assert!(patched.contains("panel:AliciaShowPinnedRecipe(self.m_pinFormulaData)"));
        assert!(open_pinned_recipe(&patched).is_none());
        assert!(open_pinned_recipe(WIKI_CLICK).is_none());
    }

    #[test]
    fn formula_panel_keeps_the_building_list_and_shows_one_copied_recipe() {
        let source = format!(
            "---@param self FormulaCtrl\n---@param buildingId string\n---@return void\n{FORMULA_METHOD}\nend"
        );
        for source in [source.clone(), source.replace('\n', "\r\n")] {
            let patched = show_pinned_recipe(&source).unwrap();
            assert!(patched.ends_with(&source));
            assert!(patched.contains("displayed[key] = value"));
            assert!(patched.contains("self.m_crafts = { displayed }"));
            assert!(show_pinned_recipe(&patched).is_none());
        }
    }
}

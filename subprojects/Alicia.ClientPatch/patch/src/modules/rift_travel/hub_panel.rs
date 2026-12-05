pub(super) fn keep_hub_panel_open(source: &str) -> Option<String> {
    const METHOD: &str = "FacBackground._RefreshCharSet = HL.Method() << function(self)";
    const STAFF: &str =
        "    local characterList = GameInstance.player.facCharacterSystem:GetCharList(self.nodeId)";
    const SAFE_STAFF: &str = r#"    local characterList
    if self:GetPanelId() == PanelId.FacHUB then
        local ok
        ok, characterList = pcall(function()
            return GameInstance.player.facCharacterSystem:GetCharList(self.nodeId)
        end)
        if not ok or not characterList then
            self.view.charSet.gameObject:SetActiveIfNecessary(false)
            return
        end
    else
        characterList = GameInstance.player.facCharacterSystem:GetCharList(self.nodeId)
    end"#;
    let refresh = source.split_once(METHOD)?.1;
    if !refresh.starts_with(['\r', '\n']) || source.matches(STAFF).count() != 1 || !refresh.contains(STAFF) {
        return None;
    }

    let replacement = if source.contains("\r\n") {
        std::borrow::Cow::Owned(SAFE_STAFF.replace('\n', "\r\n"))
    } else {
        std::borrow::Cow::Borrowed(SAFE_STAFF)
    };
    Some(source.replacen(STAFF, &replacement, 1))
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn missing_staff_is_optional_only_in_the_protocol_core_panel() {
        let source = r#"FacBackground._RefreshCharSet = HL.Method() << function(self)
    local characterList = GameInstance.player.facCharacterSystem:GetCharList(self.nodeId)
    self.view.charNode:InitFacCharNode(self.nodeId, characterList)
end"#;
        assert!(keep_hub_panel_open(&source.replace("_RefreshCharSet", "_OtherMethod")).is_none());
        for source in [source.to_owned(), source.replace('\n', "\r\n")] {
            let patched = keep_hub_panel_open(&source).unwrap();
            assert!(patched.contains("if self:GetPanelId() == PanelId.FacHUB then"));
            assert!(patched.contains("ok, characterList = pcall(function()"));
            assert!(patched.contains("if not ok or not characterList then"));
            assert!(patched.contains("self.view.charSet.gameObject:SetActiveIfNecessary(false)"));
            assert!(patched.contains("self.view.charNode:InitFacCharNode(self.nodeId, characterList)"));
            assert_eq!(patched.matches("GetCharList(self.nodeId)").count(), 2);
            assert!(keep_hub_panel_open(&patched).is_none());
        }
    }
}

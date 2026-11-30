
local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.Wiki
---@class WikiCtrl:UICtrl
---@field s_messages table
---@field _SetupButtonUnlock fun(self:WikiCtrl, suffix:string, isLocked:boolean)
---@field OnCreate fun(self:WikiCtrl, arg:any)
---@field _OnShowWikiEntry fun(args:table)
---@field OnShow fun(self:WikiCtrl)
---@field OnClose fun(self:WikiCtrl)
WikiCtrl = HL.Class('WikiCtrl', uiCtrl.UICtrl)
-- local mp = require_ex("UI/Panels/Wiki/WikiModelProvider")

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
WikiCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.SHOW_WIKI_ENTRY] = { '_OnShowWikiEntry', false },
}

local function _SetupEntryButton(btn, text, key, panelId)
    local mp = UIUtils.wikiGetModelProvider()
    if text ~= nil then
        local model = mp.getWikiTitleModel()
        local entry = model[key]
        local t = ""
        if entry ~= nil then
            t = entry.typeName
        end
        text.text = t
    end
    btn.onClick:AddListener(function()
        UIManager:Open(panelId)
    end)
end

---@param self WikiCtrl
---@param suffix string
---@param isLocked boolean
---@return void
WikiCtrl._SetupButtonUnlock = HL.Method(HL.String, HL.Boolean) << function(self, suffix, isLocked)
    self.view["lock"..suffix].gameObject:SetActive(isLocked)
    self.view["light"..suffix].gameObject:SetActive(not isLocked)
    self.view["btnEntry"..suffix].interactable = not isLocked
end

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self WikiCtrl
---@param arg any
---@return void
WikiCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self.view.btnClose.onClick:AddListener(function()
        self:PlayAnimationOutAndClose()
    end)
    _SetupEntryButton(self.view.btnEntryWeapon, self.view.labelWeapon, "wiki_type_weapon", PanelId.WikiWeapon)
    _SetupEntryButton(self.view.btnEntryEquip, self.view.labelEquip, "wiki_type_equip", PanelId.WikiEquip)
    _SetupEntryButton(self.view.btnEntryItem, self.view.labelItem, "wiki_type_item", PanelId.WikiItem)
    _SetupEntryButton(self.view.btnEntryEnemy, self.view.labelEnemy, "wiki_type_monster", PanelId.WikiMonster)
    _SetupEntryButton(self.view.btnEntryBuilding, self.view.labelBuilding, "wiki_type_building", PanelId.WiKiBuilding)
    _SetupEntryButton(self.view.btnEntryTutorial, self.view.labelTutorial, "wiki_type_tutorial", PanelId.WikiGuide)

    self.view.redDotWeapon:InitRedDot("WikiCategoryWeapon")
    self.view.redDotEquip:InitRedDot("WikiCategoryEquip")
    self.view.redDotItem:InitRedDot("WikiCategoryGeneral", "wiki_type_item")
    self.view.redDotEnemy:InitRedDot("WikiCategroyMonster")
    self.view.redDotBuilding:InitRedDot("WikiCategoryGeneral", "wiki_type_building")
    self.view.redDotTutorial:InitRedDot("WikiCategoryGeneral", "wiki_type_tutorial")

    AudioManager.PlaySound2D("au_ui_menu_wiki_open")
end

---@param args table
---@return void
WikiCtrl._OnShowWikiEntry = HL.StaticMethod(HL.Table) << function(args)
    local panelId, entryId = UIUtils.wikiParsePanelIdAndEntryIdFromInputId(args)
    if panelId and entryId then
        local status = GameInstance.player.wikiSystem:QueryWikiEntryStatus(entryId)
        if status == 0 then
            Notify(MessageConst.SHOW_TOAST, Language.LUA_WIKI_ENTRY_LOCKED_TOAST)
        else
            if UIManager:IsShow(panelId) then
                Notify(MessageConst.WIKI_SELECT_ENTRY, entryId)
            else
                if UIManager:IsOpen(PanelId.WikiWeapon) then
                    UIManager:Close(PanelId.WikiWeapon)
                end
                if UIManager:IsOpen(PanelId.WikiEquip) then
                    UIManager:Close(PanelId.WikiEquip)
                end
                if UIManager:IsOpen(PanelId.WikiItem) then
                    UIManager:Close(PanelId.WikiItem)
                end
                if UIManager:IsOpen(PanelId.WikiMonster) then
                    UIManager:Close(PanelId.WikiMonster)
                end
                if UIManager:IsOpen(PanelId.WiKiBuilding) then
                    UIManager:Close(PanelId.WiKiBuilding)
                end
                if UIManager:IsOpen(PanelId.WikiGuide) then
                    UIManager:Close(PanelId.WikiGuide)
                end
                UIManager:Open(panelId, { entryId = entryId })
            end
        end
    else
    end
end

---@param self WikiCtrl
---@return void
WikiCtrl.OnShow = HL.Override() << function(self)
    local mp = UIUtils.wikiGetModelProvider()
    local listModel = nil

    listModel = mp.getWikiListModel_Weapon()
    local weaponSystemUnlocked = Utils.isSystemUnlocked(GEnums.UnlockSystemType.Weapon)
    local locked = true
    if weaponSystemUnlocked then
        for i, v in ipairs(listModel) do
            if not v.locked then
                locked = false
                break
            end
        end
    end
    self:_SetupButtonUnlock("Weapon", locked)

    listModel = mp.getWikiListModel_Equip()
    self:_SetupButtonUnlock("Equip", #(listModel[1].equipSets) == 0 and #(listModel[2].entries) == 0)

    listModel = mp.getWikiListModel_Item()
    locked = true
    for i, v in ipairs(listModel) do
        if #v.entries > 0 then
            locked = false
            break
        end
    end
    self:_SetupButtonUnlock("Item", locked)

    listModel = mp.getWikiListModel_Enemy()
    locked = true
    for i, v in ipairs(listModel) do
        if not v.locked then
            locked = false
            break
        end
    end
    self:_SetupButtonUnlock("Enemy", locked)

    listModel = mp.getWikiListModel_Building()
    locked = true
    for i, v in ipairs(listModel) do
        if #v.entries > 0 then
            locked = false
            break
        end
    end
    self:_SetupButtonUnlock("Building", locked)

    listModel = mp.getWikiListModel_Tutorial()
    locked = true
    for i, v in ipairs(listModel) do
        if #v.entries > 0 then
            locked = false
            break
        end
    end
    self:_SetupButtonUnlock("Tutorial", locked)
end
-- WikiCtrl.OnHide = HL.Override() << function(self)
-- end

 ---@param self WikiCtrl
 ---@return void
 WikiCtrl.OnClose = HL.Override() << function(self)
     AudioManager.PlaySound2D("au_ui_menu_wiki_close")
 end

-- WikiCtrl.XXX = HL.Method() << function(self)
-- end

HL.Commit(WikiCtrl)

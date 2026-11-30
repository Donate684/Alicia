local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.CharInfoEquipSlot
---@class CharInfoEquipSlotCtrl:UICtrl
---@field m_charInfo table
---@field m_curMainControlTab number
---@field m_curEquips userdata
---@field m_equipType2equipCell table
---@field m_curSelectSlotIndex number
---@field state number
---@field s_messages table
---@field OnCreate fun(self:CharInfoEquipSlotCtrl, arg:any)
---@field _InitActionEvent fun(self:CharInfoEquipSlotCtrl)
---@field _RefreshEquipSlotGroup fun(self:CharInfoEquipSlotCtrl, curSelectSlotIndex:number, needRefresh:boolean)
---@field _RefreshEquipSlot fun(self:CharInfoEquipSlotCtrl, cell:table, equipInstId:number, isSelectEquip:boolean, needRefresh:boolean)
---@field RefreshCharInfo fun(self:CharInfoEquipSlotCtrl, charInfo:table)
---@field OnPutOnEquip fun(self:CharInfoEquipSlotCtrl, arg:table)
---@field OnPutOffEquip fun(self:CharInfoEquipSlotCtrl, arg:table)
---@field OnCharInfoToggleExpandList fun(self:CharInfoEquipSlotCtrl, isOn:boolean)
---@field OnSelectCharChange fun(self:CharInfoEquipSlotCtrl, charInfo:table)
---@field OnSelectTabChange fun(self:CharInfoEquipSlotCtrl, tabType:number)
---@field _SelectSlot fun(self:CharInfoEquipSlotCtrl, offset:number)
---@field _OnClickSlotCell fun(self:CharInfoEquipSlotCtrl, slotIndex:number)
---@field SetState fun(self:CharInfoEquipSlotCtrl, state:number)
---@field OnShow fun(self:CharInfoEquipSlotCtrl)
CharInfoEquipSlotCtrl = HL.Class('CharInfoEquipSlotCtrl', uiCtrl.UICtrl)

---@type table
CharInfoEquipSlotCtrl.m_charInfo = HL.Field(HL.Table)

---@type number
CharInfoEquipSlotCtrl.m_curMainControlTab = HL.Field(HL.Number) << UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW

---@type userdata
CharInfoEquipSlotCtrl.m_curEquips = HL.Field(HL.Userdata)

---@type table
CharInfoEquipSlotCtrl.m_equipType2equipCell = HL.Field(HL.Table)

---@type number
CharInfoEquipSlotCtrl.m_curSelectSlotIndex = HL.Field(HL.Number) << -1

---@type number
CharInfoEquipSlotCtrl.state = HL.Field(HL.Number) << UIConst.CHAR_INFO_EQUIP_STATE.Normal

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
CharInfoEquipSlotCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.P_CHAR_INFO_SELECT_CHAR_CHANGE] = { 'OnSelectCharChange' },
    [MessageConst.P_CHAR_INFO_TOGGLE_EXPAND_LIST] = { 'OnCharInfoToggleExpandList' },
    [MessageConst.ON_PUT_ON_EQUIP] = { 'OnPutOnEquip', true },
    [MessageConst.ON_PUT_OFF_EQUIP] = { 'OnPutOffEquip', true },
}

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self CharInfoEquipSlotCtrl
---@param arg any
---@return void
CharInfoEquipSlotCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self:_InitActionEvent()

    local initCharInfo = arg.initCharInfo or CharInfoUtils.getLeaderCharInfo()
    local mainControlTab = arg.mainControlTab or UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW

    self.m_charInfo = initCharInfo
    self.m_curMainControlTab = mainControlTab
    self:_RefreshEquipSlotGroup(self.m_curSelectSlotIndex)
end

---@param self CharInfoEquipSlotCtrl
---@return void
CharInfoEquipSlotCtrl._InitActionEvent = HL.Method() << function(self)
    local equipType2equipCell = {}
    equipType2equipCell[UIConst.CHAR_INFO_EQUIP_SLOT_MAP.BODY] = self.view.equipBody
    equipType2equipCell[UIConst.CHAR_INFO_EQUIP_SLOT_MAP.HAND] = self.view.equipHand
    equipType2equipCell[UIConst.CHAR_INFO_EQUIP_SLOT_MAP.EDC_1] = self.view.equipEDC_1
    equipType2equipCell[UIConst.CHAR_INFO_EQUIP_SLOT_MAP.EDC_2] = self.view.equipEDC_2

    self.m_equipType2equipCell = equipType2equipCell

    for slotIndex, cell in pairs(equipType2equipCell) do
        cell.button.onClick:RemoveAllListeners()
        cell.button.onClick:AddListener(function()
            self:_OnClickSlotCell(slotIndex)
        end)
    end
    self.view.commonEmptyButton.onClick:AddListener(function()
        self:Notify(MessageConst.P_CHAR_INFO_EMPTY_BUTTON_CLICK)
    end)

    self.view.prevSlotBtn.onClick:AddListener(function()
        self:_SelectSlot(-1)
    end)
    self.view.nextSlotBtn.onClick:AddListener(function()
        self:_SelectSlot(1)
    end)
    self.view.changeSlotNode.gameObject:SetActive(false)
end


---@param self CharInfoEquipSlotCtrl
---@param curSelectSlotIndex number
---@param needRefresh boolean
---@return void
CharInfoEquipSlotCtrl._RefreshEquipSlotGroup = HL.Method(HL.Number, HL.Opt(HL.Boolean)) << function(self,
                                                                                                    curSelectSlotIndex, needRefresh)
    local instId = self.m_charInfo.instId
    local charInst = CharInfoUtils.getPlayerCharInfoByInstId(instId)
    local equips = charInst.equipCol

    self.m_curEquips = equips

    for slotIndex, config in pairs(UIConst.EQUIP_PART_TYPE_2_CELL_CONFIG) do
        local isSelectEquip = curSelectSlotIndex == slotIndex
        local cell = self.m_equipType2equipCell[slotIndex]
        local hasValue, equipInstId = equips:TryGetValue(slotIndex)
        --if isSelectEquip and compareInstId and compareInstId > 0 then
        --    equipInstId = compareInstId
        --end
        cell.redDot:InitRedDot("Equip", {instId, slotIndex})

        self:_RefreshEquipSlot(cell, equipInstId, isSelectEquip, needRefresh and isSelectEquip)
    end

    self.view.bodyTitle.titleText.text = Language.LUA_CHAR_EQUIP_LIST_NAME_1
    self.view.armTitle.titleText.text = Language.LUA_CHAR_EQUIP_LIST_NAME_2
    self.view.edcTitle1.titleText.text = Language.LUA_CHAR_EQUIP_LIST_NAME_3
    self.view.edcTitle2.titleText.text = Language.LUA_CHAR_EQUIP_LIST_NAME_4
    self.m_curSelectSlotIndex = curSelectSlotIndex
end

---@param self CharInfoEquipSlotCtrl
---@param cell table
---@param equipInstId number
---@param isSelectEquip boolean
---@param needRefresh boolean
---@return void
CharInfoEquipSlotCtrl._RefreshEquipSlot = HL.Method(HL.Table, HL.Opt(HL.Number, HL.Boolean, HL.Boolean)) << function(self,
                                                                                                                     cell,
                                                                                                                     equipInstId, isSelectEquip, needRefresh)
    if not cell then
        return
    end

    local hasValue = equipInstId > 0
    cell.selectedMark.gameObject:SetActive(isSelectEquip)
    cell.iconRaw.gameObject:SetActive(hasValue)
    cell.plusIcon.gameObject:SetActive(not hasValue)
    cell.colorDeco.gameObject:SetActive(hasValue)
    cell.equipmentLogo.gameObject:SetActive(false)
    if not hasValue then
        return
    end

    local equipInst = CharInfoUtils.getEquipByInstId(equipInstId)
    local hasEquip = equipInst ~= nil
    cell.iconRaw.gameObject:SetActive(hasEquip)
    if hasEquip then
        local equipTemplateId = equipInst.templateId
        local _, equipData = Tables.equip.equipBasicTable:TryGetValue(equipTemplateId)
        if equipData.partType:ToInt() > 3 then
            -- TODO 装备那边还没迭代完，等做完再换正式的
            cell.gameObject.SetActive(false)
        end

        local data = Tables.item.itemTable:GetValue(equipTemplateId)
        cell.iconRaw.texture = self.loader:LoadTexture(UIUtils.getSpritePath(UIConst.UI_SPRITE_ITEM_BIG, data.iconId))

        local suitId = equipData.suitID
        local isSuit, suitList = Tables.equip.equipSuitTable:TryGetValue(suitId)
        -- 是套装
        if isSuit then
            local suitData = suitList.list[0]
            -- 刷新厂牌显示
            cell.equipmentLogo.sprite = self.loader:LoadSprite(UIUtils.getSpritePath(
                UIConst.UI_SPRITE_EQUIPMENT_LOGO,
                suitData.suitIcon))
            cell.equipmentLogo.gameObject:SetActive(true)
        else
            cell.equipmentLogo.gameObject:SetActive(false)
        end

        if needRefresh then
            cell.iconRaw:GetComponent("Animation"):Play("equipmentitem_icon_in")
        end
    else
        cell.equipmentLogo.gameObject:SetActive(false)
    end

    local equipTemplateId = equipInst.templateId
    local itemData = Tables.item.itemTable:GetValue(equipTemplateId)
    local rarity = itemData.rarity
    local color = UIUtils.getItemRarityColor(rarity)
    cell.colorDeco.color = color
end


---@param self CharInfoEquipSlotCtrl
---@param charInfo table
---@return void
CharInfoEquipSlotCtrl.RefreshCharInfo = HL.Method(HL.Table) << function(self, charInfo)
    self.m_charInfo = charInfo
    self:_RefreshEquipSlotGroup(self.m_curSelectSlotIndex)
end

---@param self CharInfoEquipSlotCtrl
---@param arg table
---@return void
CharInfoEquipSlotCtrl.OnPutOnEquip = HL.Method(HL.Table) << function(self, arg)
    self:_RefreshEquipSlotGroup(self.m_curSelectSlotIndex, true)
end

---@param self CharInfoEquipSlotCtrl
---@param arg table
---@return void
CharInfoEquipSlotCtrl.OnPutOffEquip = HL.Method(HL.Table) << function(self, arg)
    self:_RefreshEquipSlotGroup(self.m_curSelectSlotIndex, true)
end

---@param self CharInfoEquipSlotCtrl
---@param isOn boolean
---@return void
CharInfoEquipSlotCtrl.OnCharInfoToggleExpandList = HL.Method(HL.Boolean) << function(self, isOn)
    self.view.commonEmptyButton.gameObject:SetActive(isOn)
end

---@param self CharInfoEquipSlotCtrl
---@param charInfo table
---@return void
CharInfoEquipSlotCtrl.OnSelectCharChange = HL.Method(HL.Table) << function(self, charInfo)
    self.m_charInfo = charInfo
    self:_RefreshEquipSlotGroup(self.m_curSelectSlotIndex)
end

---@param self CharInfoEquipSlotCtrl
---@param tabType number
---@return void
CharInfoEquipSlotCtrl.OnSelectTabChange = HL.Method(HL.Number) << function(self, tabType)
    local controlTabBefore = self.m_curMainControlTab

    self.m_curMainControlTab = tabType

    if tabType ~= UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.EQUIP then
        self.m_curSelectSlotIndex = -1
        if controlTabBefore == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.EQUIP then
            self:PlayAnimationOut(UIConst.PANEL_PLAY_ANIMATION_OUT_COMPLETE_ACTION_TYPE.Hide)
        else
            self:Hide()
        end
    else
        self:Show()
    end
end

---@param self CharInfoEquipSlotCtrl
---@param offset number
---@return void
CharInfoEquipSlotCtrl._SelectSlot = HL.Method(HL.Number) << function(self, offset)
    if self.m_curSelectSlotIndex < 0 then
        self:_OnClickSlotCell(UIConst.CHAR_INFO_EQUIP_SLOT_MAP.BODY)
        return
    end
    local newIndex = (self.m_curSelectSlotIndex + offset) % UIConst.CHAR_INFO_EQUIP_SLOT_COUNT
    self:_OnClickSlotCell(newIndex)
end

---@param self CharInfoEquipSlotCtrl
---@param slotIndex number
---@return void
CharInfoEquipSlotCtrl._OnClickSlotCell = HL.Method(HL.Number) << function(self, slotIndex)
    local isInFight = Utils.isInFight()
    if isInFight then
        Notify(MessageConst.SHOW_TOAST, Language.LUA_CHAR_INFO_IN_FIGHT_FORBID_INTERACT_TOAST)
        return
    end

    if slotIndex == self.m_curSelectSlotIndex then
        return
    end

    self:Notify(MessageConst.P_CHAR_INFO_SELECT_EQUIP_SLOT_CHANGE, {
        slotIndex = slotIndex
    })

    self:SetState(UIConst.CHAR_INFO_EQUIP_STATE.Detail)
    self:Notify(MessageConst.P_CHAR_INFO_EQUIP_OPEN)
    self:_RefreshEquipSlotGroup(slotIndex)
end

---@param self CharInfoEquipSlotCtrl
---@param state number
---@return void
CharInfoEquipSlotCtrl.SetState = HL.Method(HL.Number) << function(self, state)
    if self.state == state  then
        return
    end

    local wrapper = self:GetAnimationWrapper()
    if state == UIConst.CHAR_INFO_EQUIP_STATE.Normal then
        wrapper:PlayWithTween("charinfoequip3d_out")
        self:_RefreshEquipSlotGroup(-1)
        self.view.changeSlotNode.gameObject:SetActive(false)
    else
        wrapper:SkipInAnimation()
        wrapper:PlayWithTween("charinfoequip3d_in")
        self.view.changeSlotNode.gameObject:SetActive(true)
    end

    self.state = state
end


---@param self CharInfoEquipSlotCtrl
---@return void
CharInfoEquipSlotCtrl.OnShow = HL.Override() << function(self)
    self:RefreshCharInfo(self.m_charInfo)
end

HL.Commit(CharInfoEquipSlotCtrl)

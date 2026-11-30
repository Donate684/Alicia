local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.ItemTips
---@class ItemTipsCtrl:UICtrl
---@field s_messages table
---@field m_itemId string
---@field m_instId number
---@field m_data userdata
---@field m_autoCloseTime number
---@field m_stopCheckClose boolean
---@field m_args table
---@field m_slotIndex number
---@field m_slotCount number
---@field m_productCellCache UIListCache
---@field m_tagCellCache UIListCache
---@field m_isShowBlueprintProduct boolean
---@field m_weaponRarityCellCache UIListCache
---@field m_cachedArgs table
---@field m_autoClose boolean
---@field m_firstShow boolean
---@field m_craftCellCache UIListCache
---@field m_extraSafeAreas table
---@field m_updateCor thread
---@field m_detailContentTopPadding number
---@field OnCreate fun(self:ItemTipsCtrl, arg:any)
---@field ShowItemTips fun(args:table)
---@field HideItemTips fun(self:ItemTipsCtrl)
---@field ToggleItemTipsAutoClose fun(self:ItemTipsCtrl, autoClose:any)
---@field _ShowTips fun(self:ItemTipsCtrl, args:table)
---@field _IsFullScreen fun(self:ItemTipsCtrl):boolean
---@field _ClearArgs fun(self:ItemTipsCtrl)
---@field OnShow fun(self:ItemTipsCtrl)
---@field OnClose fun(self:ItemTipsCtrl)
---@field OnHide fun(self:ItemTipsCtrl)
---@field _Update fun(self:ItemTipsCtrl)
---@field _RefreshContent fun(self:ItemTipsCtrl, itemId:string, instId:number)
---@field _RefreshPickUpNode fun(self:ItemTipsCtrl, itemId:string)
---@field _RefreshWeaponNode fun(self:ItemTipsCtrl, itemId:string, instId:number, itemType:userdata)
---@field _RefreshEquipNode fun(self:ItemTipsCtrl, itemId:string, instId:number, itemType:userdata)
---@field _RefreshGemNode fun(self:ItemTipsCtrl, itemId:string, instId:number, itemType:userdata)
---@field _RefreshCountNode fun(self:ItemTipsCtrl, itemId:string, itemType:userdata)
---@field _RefreshProductNode fun(self:ItemTipsCtrl, itemId:string, itemType:userdata)
---@field _RefreshEmptyNode fun(self:ItemTipsCtrl, itemId:string, itemType:userdata)
---@field _RefreshTagInfoNode fun(self:ItemTipsCtrl, itemId:string, itemType:userdata)
---@field _OnDetailContentSizeChanged fun(self:ItemTipsCtrl)
---@field _UpdateCount fun(self:ItemTipsCtrl)
---@field _OnClickObtainCell fun(self:ItemTipsCtrl)
---@field _CheckShouldAutoClose fun(self:ItemTipsCtrl)
---@field _HasActionOnOtherArea fun(self:ItemTipsCtrl):boolean,boolean
---@field _CloseTips fun(self:ItemTipsCtrl, skipAnim:boolean)
---@field _AddItemTipsSafeArea fun(self:ItemTipsCtrl, rect:CS.UnityEngine.RectTransform)
---@field _RemoveItemTipsSafeArea fun(self:ItemTipsCtrl, rect:CS.UnityEngine.RectTransform)
---@field _RegisterCallback fun(self:ItemTipsCtrl)
---@field _ClearRegister fun(self:ItemTipsCtrl)
---@field OnItemCountChanged fun(self:ItemTipsCtrl, arg:any)
---@field _StartPlace fun(self:ItemTipsCtrl)
---@field _DropItem fun(self:ItemTipsCtrl)
---@field _TryJump fun(self:ItemTipsCtrl)
---@field _UseItem fun(self:ItemTipsCtrl)
---@field _ShowSplit fun(self:ItemTipsCtrl)
---@field _ShowWiki fun(self:ItemTipsCtrl)
---@field _TryGetTagList fun(self:ItemTipsCtrl, itemId:any, itemType:any):boolean,any
---@field _CheckIfCanJump fun(self:ItemTipsCtrl, itemId:string, itemType:userdata, instId:number):boolean,function
---@field _JumpToWeaponGem fun(self:ItemTipsCtrl, gemTemplateId:string, gemInstId:number)
---@field _JumpToWeapon fun(self:ItemTipsCtrl, weaponTemplateId:string, weaponInstId:number)
---@field _CheckIfShowEmptyNode fun(self:ItemTipsCtrl, itemId:any, itemType:any):boolean,boolean,any,any
---@field _TryGetProductionItemList fun(self:ItemTipsCtrl, itemId:any, itemType:any):boolean,boolean,any,any
---@field _OnDetailScroll fun(self:ItemTipsCtrl)
---@field _ToggleProductContent fun(self:ItemTipsCtrl)
ItemTipsCtrl = HL.Class('ItemTipsCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数
---@type table
ItemTipsCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.SHOW_ITEM_TIPS] = { 'ShowItemTips', false },
    [MessageConst.HIDE_ITEM_TIPS] = { 'HideItemTips', true },
    [MessageConst.TOGGLE_ITEM_TIPS_AUTO_CLOSE] = { 'ToggleItemTipsAutoClose', true },
    [MessageConst.ON_ITEM_COUNT_CHANGED] = { 'OnItemCountChanged', true },
}

---@type string
ItemTipsCtrl.m_itemId = HL.Field(HL.String) << ""

---@type number
ItemTipsCtrl.m_instId = HL.Field(HL.Number) << 0

---@type userdata
ItemTipsCtrl.m_data = HL.Field(HL.Userdata)

---@type number
ItemTipsCtrl.m_autoCloseTime = HL.Field(HL.Number) << -1

---@type boolean
ItemTipsCtrl.m_stopCheckClose = HL.Field(HL.Boolean) << false

---@type table
ItemTipsCtrl.m_args = HL.Field(HL.Table)

---@type number
ItemTipsCtrl.m_slotIndex = HL.Field(HL.Number) << -1

---@type number
ItemTipsCtrl.m_slotCount = HL.Field(HL.Number) << -1

---@type UIListCache
ItemTipsCtrl.m_productCellCache = HL.Field(HL.Forward("UIListCache"))

---@type UIListCache
ItemTipsCtrl.m_tagCellCache = HL.Field(HL.Forward("UIListCache"))

---@type boolean
ItemTipsCtrl.m_isShowBlueprintProduct = HL.Field(HL.Boolean) << true

---@type UIListCache
ItemTipsCtrl.m_weaponRarityCellCache = HL.Field(HL.Forward("UIListCache"))

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self ItemTipsCtrl
---@param arg any
---@return void
ItemTipsCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self.view.maskBtn.onClick:AddListener(function()
        self:_CloseTips(false)
    end)

    self.view.placeButton.onClick:AddListener(function()
        self:_StartPlace()
    end)
    self.view.dropButton.onClick:AddListener(function()
        self:_DropItem()
    end)
    self.view.splitButton.onClick:AddListener(function()
        self:_ShowSplit()
    end)

    self.view.jumpButton.onClick:AddListener(function()
        self:_TryJump()
    end)
    self.view.useButton.onClick:AddListener(function()
        self:_UseItem()
    end)
    self.view.wikiBtn.onClick:AddListener(function()
        self:_ShowWiki()
    end)

    self.view.detailScroll.onValueChanged:AddListener(function()
        self:_OnDetailScroll()
    end)
    self.view.productNode.titleContent.onClick:AddListener(function()
        self:_ToggleProductContent()
    end)

    self:BindInputPlayerAction("item_tips_close", function()
        self:_CloseTips(false)
    end)

    self.m_extraSafeAreas = {}

    self.m_detailContentTopPadding = self.view.detailContentVerticalLayoutGroup.padding.top

    self.m_productCellCache = UIUtils.genCellCache(self.view.productNode.itemCell)
    self.m_tagCellCache = UIUtils.genCellCache(self.view.tagInfoNode.tagCell)
    self.m_weaponRarityCellCache = UIUtils.genCellCache(self.view.weaponRarityCell)

    if BEYOND_DEBUG then
        self.view.debugIDButton.gameObject:SetActive(true)
        self.view.debugIDButton.onClick:AddListener(function()
            Unity.GUIUtility.systemCopyBuffer = self.m_itemId
            Notify(MessageConst.SHOW_TOAST, string.format("DEBUG: 已复制ID %s", self.m_itemId))--IgnoreCodeCheckChinese
        end)
        self.view.countNode.debugAddButton.gameObject:SetActive(true)
        self.view.countNode.debugAddButton.onClick:AddListener(function()
            local itemData = Tables.item.itemTable[self.m_itemId]
            local isMoney = GameInstance.player.inventory:IsMoneyType(itemData.type)
            if isMoney then
                local msg = CS.Proto.CS_GM_COMMAND()
                msg.Command = "AddMoney " .. self.m_itemId .. " 1000000"
                CS.Beyond.Network.NetBus.instance.defaultSender:Send(msg)
                Notify(MessageConst.SHOW_TOAST, string.format("DEBUG: 支付宝到账 一百万%s", self.m_data.name))--IgnoreCodeCheckChinese
            else
                local msg = CS.Proto.CS_GM_COMMAND()
                msg.Command = "AddMultiItemsToItemBagSystem " .. self.m_itemId .. ",50"
                CS.Beyond.Network.NetBus.instance.uiSender:Send(msg)
                Notify(MessageConst.SHOW_TOAST, string.format("DEBUG: 已添加道具 %s 50个", self.m_data.name))--IgnoreCodeCheckChinese
            end
        end)
        self.view.countNode.debugAddButton.onLongPress:AddListener(function()
            local msg = CS.Proto.CS_GM_COMMAND()
            msg.Command = "AddMultiItemsToItemBagSystem " .. self.m_itemId .. ",1"
            CS.Beyond.Network.NetBus.instance.uiSender:Send(msg)
            Notify(MessageConst.SHOW_TOAST, string.format("DEBUG: 已添加道具 %s 50个", self.m_data.name))--IgnoreCodeCheckChinese
        end)
    else
        self.view.debugIDButton.gameObject:SetActive(false)
        self.view.countNode.debugAddButton.gameObject:SetActive(false)
    end

    self.view.controllerHintPlaceholder:InitControllerHintPlaceholder({self.view.inputGroup.groupId})
end

--[[
    args = {
        -- 显示位置信息
        transform,
        posType,
        safeArea,
        padding,

        -- 如果是工厂仓库
        repository,
        itemId,

        -- 如果是工厂Storage里的
        backpack,
        slotIndex,

        fromDepot, -- Depot
        slotIndex, -- ItemBag

        -- 通用参数
        canPlace,
        canDrop,
        canSplit,
        onClose,
    }
 ]]
---@param args table
---@return void
ItemTipsCtrl.ShowItemTips = HL.StaticMethod(HL.Table) << function(args)
    local isShowing = UIManager:IsShow(PANEL_ID)
    local self = UIManager:AutoOpen(PANEL_ID)
    if isShowing then
        self:_ClearArgs()
        if not self:InAnimationOut() then
            self:PlayAnimationOutWithCallback(function()
                self:_ShowTips(args)
            end)
        else
            self.m_cachedArgs = args
        end
    else
        self:_ShowTips(args)
    end
end

---@type table
ItemTipsCtrl.m_cachedArgs = HL.Field(HL.Table)

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl.HideItemTips = HL.Method() << function(self)
    self:_CloseTips()
end

-- 因为在引导中有可能希望Tips不要自动关掉，所以暴露了这个接口

---@type boolean
ItemTipsCtrl.m_autoClose = HL.Field(HL.Boolean) << true

---@param self ItemTipsCtrl
---@param autoClose any
---@return void
ItemTipsCtrl.ToggleItemTipsAutoClose = HL.Method(HL.Any) << function(self, autoClose)
    logger.info("ToggleItemTipsAutoClose", inspect(autoClose))
    if type(autoClose) == "table" then
        self.m_autoClose = unpack(autoClose)
    else
        self.m_autoClose = autoClose
    end
end

---@type boolean
ItemTipsCtrl.m_firstShow = HL.Field(HL.Boolean) << true
---@param self ItemTipsCtrl
---@param args table
---@return void
ItemTipsCtrl._ShowTips = HL.Method(HL.Table) << function(self, args)
    self:_ClearArgs()

    self.m_args = args
    self.m_cachedArgs = nil
    if args.safeArea then
        self:_AddItemTipsSafeArea(args.safeArea)
    end

    self.m_autoCloseTime = -1

    local itemId = args.itemId
    local instId = args.instId or 0
    if args.slotIndex then
        self.m_slotIndex = args.slotIndex
        local itemBundle = GameInstance.player.inventory.itemBag.slots[args.slotIndex]
        itemId = itemBundle.id
        instId = itemBundle.instId
        self.m_slotCount = itemBundle.count
    else
        self.m_slotIndex = -1
        self.m_slotCount = -1
    end

    if self.m_firstShow then
        --[[
            TODO
            Tips第一次出现的时候可能是因为刷新大小时某些Mono还没初始化好，会导致大小计算失误，所以这里等一帧再刷新
            后面再打开就不会有这个问题
            尝试了多种方法去修复，但是目前还没看出是哪的问题，所以先临时处理下
        ]]
        self.m_firstShow = false
        self:_StartCoroutine(function()
            self.view.content.anchoredPosition = Vector2(99999, 99999) -- 因为还没刷新，所以先移出屏幕
            coroutine.step()
            self:_RefreshContent(itemId, instId)
        end)
    else
        self:_RefreshContent(itemId, instId)
    end

    if not string.isEmpty(args.prefixDesc) then
        self.view.prefixDescInfo.gameObject:SetActiveIfNecessary(true)
        self.view.prefixDescTxt.gameObject:SetActiveIfNecessary(true)
        self.view.prefixDescTxt.text = args.prefixDesc
    else
        self.view.prefixDescInfo.gameObject:SetActiveIfNecessary(false)
        self.view.prefixDescTxt.gameObject:SetActiveIfNecessary(false)
    end

    if args.autoClose ~= nil then
        self:ToggleItemTipsAutoClose(args.autoClose)
    else
        self:ToggleItemTipsAutoClose(true)
    end
    UIManager:SetTopOrder(PANEL_ID)

    local isFullScreen = self:_IsFullScreen()
    self.view.controllerHintPlaceholder.gameObject:SetActive(isFullScreen)
    self:ChangeCurPanelBlockSetting(isFullScreen)

    local State = CS.Beyond.UI.CustomUIStyle.OverrideValidState
    self.view.maskBtnCustomUIStyle.overrideValidState = self.m_args.isSideTips and State.ForceNotValid or State.None
    local curState = self.m_args.isSideTips and State.ForceValid or State.None
    self.view.wikiBtnCustomUIStyle.overrideValidState = curState
    self.view.bottomButtonsCustomUIStyle.overrideValidState = curState

    self:PlayAnimationIn()
end

---@param self ItemTipsCtrl
---@return boolean
ItemTipsCtrl._IsFullScreen = HL.Method().Return(HL.Boolean) << function(self)
    return InputManagerInst.usingController and not self.m_args.isSideTips
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._ClearArgs = HL.Method() << function(self)
    if self.m_args then
        if self.m_args.onClose then
            self.m_args.onClose()
            self.m_args.onClose = nil
        end
        if self.m_args.safeArea then
            self:_RemoveItemTipsSafeArea(self.m_args.safeArea)
        end
    end
    self.m_args = nil
    self.m_itemId = ""
    self.m_instId = 0
    self.m_data = nil
    self.m_slotIndex = -1
    self.m_slotCount = -1
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl.OnShow = HL.Override() << function(self)
    self:_RegisterCallback()
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl.OnClose = HL.Override() << function(self)
    self:_ClearArgs()
    self:_ClearRegister()
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl.OnHide = HL.Override() << function(self)
    self:_ClearArgs()
    self:_ClearRegister()
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._Update = HL.Method() << function(self)
    self:_CheckShouldAutoClose()
end


--region 内容处理

---@type UIListCache
ItemTipsCtrl.m_craftCellCache = HL.Field(HL.Forward("UIListCache"))
---@param self ItemTipsCtrl
---@param itemId string
---@param instId number
---@return void
ItemTipsCtrl._RefreshContent = HL.Method(HL.String, HL.Number) << function(self, itemId, instId)
    local data = Tables.item.itemTable:GetValue(itemId)
    local itemType = data.type
    local maxBackpackStackCount = data.maxBackpackStackCount

    self.m_itemId = itemId
    self.m_instId = instId
    self.m_data = data

    UIUtils.displayItemBasicInfos(self.view, self.loader, itemId, instId)
    if self.view.itemIcon.sprite then
        self.view.itemIconImageBlur:OnChangeSprite()
    end
    self.view.itemObtainWays:InitItemObtainWays(itemId, instId, function()
        self:_OnDetailContentSizeChanged()
    end)


    self:_RefreshWeaponNode(itemId, instId, itemType)
    self:_RefreshEquipNode(itemId, instId, itemType)
    self:_RefreshGemNode(itemId, instId, itemType)
    self:_RefreshCountNode(itemId, itemType)
    self:_RefreshTagInfoNode(itemId, itemType)
    self:_RefreshProductNode(itemId, itemType)
    self:_RefreshEmptyNode(itemId, itemType)
    self:_RefreshPickUpNode(itemId)

    local wikiEntryId = UIUtils.getWikiEntryIdFromItemId(itemId)
    self.view.wikiBtn.gameObject:SetActive(wikiEntryId ~= nil)

    local isExp = itemType == GEnums.ItemType.CardExp
    local jumpText = ""
    if isExp then
        jumpText = Language.LUA_EXP_CARD_JUMP
    elseif isEquip then
        jumpText = Language.LUA_EQUIP_JUMP
    end
    if not string.isEmpty(jumpText) then
        self.view.jumpButton.text = jumpText
    end

    local isOpen, _ = UIManager:IsOpen(PanelId.Inventory)
    local isUseItem, _ = Tables.item.useItem:TryGetValue(itemId)
    local count = Utils.getItemCount(itemId)
    local canUse = isUseItem and self.m_args.canUse and isOpen and count > 0 and Utils.isSystemUnlocked(GEnums.UnlockSystemType.ItemUse)
    self.view.useButton.gameObject:SetActiveIfNecessary(canUse)

    local isBuilding, buildingId = FactoryUtils.isBuilding(itemId)
    local canPlace = self.m_args.canPlace and isBuilding and FactoryUtils.canPlaceBuildingOnCurRegion(buildingId)
    local canDrop = false -- fixme 没时间做，先隐藏
    local canSplit = self.m_args.canSplit and maxBackpackStackCount > 1 and self.m_slotCount > 1
    local canJump = self:_CheckIfCanJump(itemId, itemType, instId)
    self.view.placeButton.gameObject:SetActive(canPlace)
    self.view.dropButton.gameObject:SetActive(canDrop)
    self.view.splitButton.gameObject:SetActive(canSplit)
    self.view.jumpButton.gameObject:SetActive(canJump)

    local hasBottomButton = canPlace or canDrop or canSplit or canUse or canJump
    self.view.bottomButtons.gameObject:SetActive(hasBottomButton)

    local extraHeight = self.view.basicInfoNode.rect.size.y
    if hasBottomButton then
        extraHeight = extraHeight + self.view.bottomButtons.transform.rect.size.y
    end

    self.view.detailContentLayoutElement.enabled = false
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.detailContent)
    local detailContentHeight = self.view.detailContent.rect.size.y
    local detailShowHeight = lume.clamp(detailContentHeight, self.view.config.MIN_CONTENT_HEIGHT - extraHeight, self.view.config.MAX_CONTENT_HEIGHT - extraHeight)
    self.view.detailScrollLayoutElement.preferredHeight = detailShowHeight
    local canScroll = detailContentHeight > detailShowHeight
    if canScroll then
        -- 如果可以滚动则要求必须能把文字滚到最上面
        self.view.detailContentLayoutElement.minHeight = detailShowHeight + self.m_detailContentTopPadding
        self.view.detailContentLayoutElement.enabled = true
        LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.detailContent)
    end
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.content)

    self.view.detailScroll.normalizedPosition = Vector2(0, 1)
    self:_OnDetailScroll()

    local padding = self.m_args.padding
    if not padding then
        padding = {
            bottom = 50 + (self:_IsFullScreen() and 50 or 0) -- 手柄提示条需要额外空间
        }
    end
    UIUtils.updateTipsPosition(self.view.content, self.m_args.transform, self.view.rectTransform, self.uiCamera, self.m_args.posType, padding)

    self.view.lockToggle:InitLockToggle(itemId, instId)
end

---@param self ItemTipsCtrl
---@param itemId string
---@return void
ItemTipsCtrl._RefreshPickUpNode = HL.Method(HL.String) << function(self, itemId)
    local isPickUp, _ = Tables.item.useItem:TryGetValue(itemId)
    self.view.pickUpNode.gameObject:SetActive(isPickUp)
end

---@param self ItemTipsCtrl
---@param itemId string
---@param instId number
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshWeaponNode = HL.Method(HL.String, HL.Number, HL.Userdata) << function(self, itemId, instId, itemType)
    local isWeapon = itemType == GEnums.ItemType.Weapon

    self.view.weaponGemNode.gameObject:SetActive(isWeapon)
    self.view.tipWeaponAttrNode.gameObject:SetActive(isWeapon)
    self.view.tipWeaponLevelNode.gameObject:SetActive(isWeapon)
    self.view.weaponSkillNode.gameObject:SetActive(isWeapon)
    self.view.weaponRarityGroup.gameObject:SetActive(isWeapon)

    self.view.weaponEquippedNode.gameObject:SetActive(false)

    if not isWeapon then
        return
    end

    if instId and instId > 0 then
        local weaponExhibitInfo = CharInfoUtils.getWeaponExhibitBasicInfo(itemId, instId)
        local weaponInst = weaponExhibitInfo.weaponInst
        local itemCfg = weaponExhibitInfo.itemCfg
        self.view.weaponGemNode:InitWeaponGemNode(weaponInst.attachedGemInstId)
        self.view.tipWeaponAttrNode:InitTipWeaponAttrNode(instId)
        self.view.tipWeaponLevelNode:InitTipWeaponLevelNode(itemId, instId)
        self.view.weaponSkillNode:InitWeaponSkillNode(instId)
        self.m_weaponRarityCellCache:Refresh(itemCfg.rarity)

        local isEquipped = weaponInst.equippedCharServerId > 0
        self.view.weaponEquippedNode.gameObject:SetActive(isEquipped)
        if isEquipped then
            local charEntityInfo = CharInfoUtils.getPlayerCharInfoByInstId(weaponInst.equippedCharServerId)
            local charTemplateId = charEntityInfo.templateId
            local spriteName = UIConst.UI_CHAR_HEAD_PREFIX .. charTemplateId
            local characterTable = Tables.character.characterTable
            local data = characterTable:GetValue(charTemplateId)

            self.view.weaponEquippedNode.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_CHAR_HEAD, spriteName)
            self.view.weaponEquippedNode.nameTxt.text = data.name
        end
    else
        local wikiModelProvider = UIUtils.wikiGetModelProvider()
        local weaponWikiInfo = wikiModelProvider.getWeaponInfoByItemId(itemId)
        local statsBasic = weaponWikiInfo.statsBasic
        local skillDesc = statsBasic.skill and statsBasic.skill.desc
        local skillName = statsBasic.skill and statsBasic.skill.name

        self.view.weaponGemNode.gameObject:SetActive(false)
        self.view.tipWeaponAttrNode:InitTipWeaponAttrNodeNoInst(statsBasic.main ,statsBasic.sub)
        self.view.tipWeaponLevelNode:InitTipWeaponLevelNodeNoInst(1, weaponWikiInfo.maxLevel, 0, weaponWikiInfo.maxBreakthroughLevel)
        self.view.weaponSkillNode:InitWeaponSkillNodeNoInst(skillName, skillDesc)
    end
end

---@param self ItemTipsCtrl
---@param itemId string
---@param instId number
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshEquipNode = HL.Method(HL.String, HL.Number, HL.Userdata) << function(self, itemId, instId, itemType)
    local isEquip = itemType == GEnums.ItemType.Equip

    self.view.tipEquipAttrNode.gameObject:SetActive(isEquip)
    self.view.suitDescCell.gameObject:SetActive(isEquip)
    self.view.suitBuildCell.gameObject:SetActive(isEquip)
    self.view.suitEmptyNode.gameObject:SetActive(isEquip)
    self.view.equipTierNode.gameObject:SetActive(isEquip)
    self.view.charEquippedNode.gameObject:SetActive(isEquip)
    if not isEquip then
        self.view.equipmentLogo.gameObject:SetActive(false)
        return
    end

    local _, equipTemplate = Tables.equip.equipBasicTable:TryGetValue(itemId)
    local equipTier = equipTemplate.tierId
    local _, tierConfig = Tables.equip.equipTierTable:TryGetValue(equipTier)
    self.view.equipTierNode.minWearLevelText.text = tierConfig.minWearLv
    self.view.equipTierNode.tagDescText.text = tierConfig.tierDesc

    self.view.tipEquipAttrNode:InitTipEquipAttrNode(itemId, instId)
    self.view.suitDescCell:InitSuitDescCellByEquipTemplateId(itemId)
    self.view.suitBuildCell:InitSuitBuildCell(itemId)

    local _, equipTemplate = Tables.equip.equipBasicTable:TryGetValue(itemId)
    local suitId = equipTemplate.suitID
    local hasSuit, equipSuitClientDataList = Tables.equip.equipSuitTable:TryGetValue(suitId)
    self.view.suitEmptyNode.gameObject:SetActive(not hasSuit)

    if hasSuit then
        local suitData = equipSuitClientDataList.list[0]
        -- 刷新厂牌显示
        self.view.equipmentLogo.sprite = self.loader:LoadSprite(UIUtils.getSpritePath(
            UIConst.UI_SPRITE_EQUIPMENT_LOGO,
            suitData.suitIcon))
        self.view.equipmentLogo.gameObject:SetActive(true)
    else
        self.view.equipmentLogo.gameObject:SetActive(false)
    end

    local equipInst = CharInfoUtils.getEquipByInstId(instId)
    local isEquipped = equipInst and equipInst.equippedCharServerId > 0
    self.view.charEquippedNode.gameObject:SetActive(isEquipped)
    if isEquipped then
        local charEntityInfo = CharInfoUtils.getPlayerCharInfoByInstId(equipInst.equippedCharServerId)
        local charTemplateId = charEntityInfo.templateId
        local spriteName = UIConst.UI_CHAR_HEAD_PREFIX .. charTemplateId
        local characterTable = Tables.character.characterTable
        local data = characterTable:GetValue(charTemplateId)

        self.view.charEquippedNode.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_CHAR_HEAD, spriteName)
        self.view.charEquippedNode.nameTxt.text = data.name
    end
end

---@param self ItemTipsCtrl
---@param itemId string
---@param instId number
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshGemNode = HL.Method(HL.String, HL.Number, HL.Userdata) << function(self, itemId, instId, itemType)
    local isGem = itemType == GEnums.ItemType.WeaponGem
    local hasGemInst = instId and instId > 0

    self.view.tipGemAttrNode.gameObject:SetActive(isGem and hasGemInst)
    self.view.gemSkillNode.gameObject:SetActive(isGem and hasGemInst)
    self.view.gemEquippedNode.gameObject:SetActive(isGem and hasGemInst)

    if not isGem or not hasGemInst then
        return
    end

    self.view.tipGemAttrNode:InitTipGemAttrNode(instId)
    self.view.gemSkillNode:InitGemSkillNode(instId)

    local gemInst = CharInfoUtils.getGemByInstId(instId)
    local isEquipped = gemInst.weaponInstId and gemInst.weaponInstId > 0
    self.view.gemEquippedNode.gameObject:SetActive(isEquipped)
    if isEquipped then
        local weaponInst = CharInfoUtils.getWeaponByInstId(gemInst.weaponInstId)
        local _, itemCfg = Tables.item.itemTable:TryGetValue(weaponInst.templateId)
        self.view.gemEquippedNode.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_ITEM, itemCfg.iconId)
        self.view.gemEquippedNode.nameTxt.text = string.format(Language.LUA_WEAPON_EXHIBIT_GEM_ATTACHED_MARK, itemCfg.name)
    end
end

---@param self ItemTipsCtrl
---@param itemId string
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshCountNode = HL.Method(HL.String, HL.Userdata) << function(self, itemId, itemType)
    local forceNoCount = Const.NOT_SHOW_COUNT_ITEM_TYPES[itemType]
    self.view.countNode.gameObject:SetActive(not forceNoCount)
    self.view.countSpace.gameObject:SetActive(not forceNoCount)

    if forceNoCount then
        return
    end

    --local isInSafeZone = Utils.isInSafeZone()
    local isPlaceInBag = GameInstance.player.inventory:IsPlaceInBag(itemType)
    local isMoney = GameInstance.player.inventory:IsMoneyType(itemType)

    if not isMoney then
        local depotCount = Utils.getDepotItemCount(itemId)
        if isPlaceInBag then
            local bagCount = Utils.getBagItemCount(itemId)
            self.view.countNode.depotCountText.text = depotCount
            self.view.countNode.bagCountText.text = bagCount
        else
            self.view.countNode.valuableCountText.text = depotCount
        end
    else
        self.view.countNode.valuableCountText.text = Utils.getItemCount(itemId)
    end

    self.view.countNode.depotInfoNode.gameObject:SetActiveIfNecessary(isPlaceInBag)
    self.view.countNode.bagInfoNode.gameObject:SetActiveIfNecessary(isPlaceInBag)
    self.view.countNode.valuableInfoNode.gameObject:SetActiveIfNecessary(not isPlaceInBag)
end

---@param self ItemTipsCtrl
---@param itemId string
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshProductNode = HL.Method(HL.String, HL.Userdata) << function(self, itemId, itemType)
    local isShowProductNode, isFabricator, productIds, machineName = self:_TryGetProductionItemList(itemId, itemType)
    self.view.productNode.gameObject:SetActive(isShowProductNode)
    if isShowProductNode then
        local isShowMoreDeco = productIds.Count > self.view.config.MAX_BLUEPRINT_PRODUCT_COUNT
        local showCount = lume.clamp(productIds.Count, 0, self.view.config.MAX_BLUEPRINT_PRODUCT_COUNT)

        self.m_productCellCache:Refresh(showCount, function(cell, index)
            local productId = productIds[CSIndex(index)]
            local itemData = Tables.item.itemTable:GetValue(productId)

            UIUtils.setItemSprite(cell.image, productId, self)
            cell.rarityImg.color = UIUtils.getItemRarityColor(itemData.rarity)
        end)
        self.view.productNode.indicatorOn.gameObject:SetActive(not self.m_isShowBlueprintProduct)
        self.view.productNode.indicatorOff.gameObject:SetActive(self.m_isShowBlueprintProduct)
        self.view.productNode.title.text = isFabricator and string.format(Language.LUA_ITEM_TIPS_FABRICATOR_PRODUCT_TITLE_FORMAT, machineName)
                or string.format(Language.LUA_ITEM_TIPS_MINER_TITLE_FORMAT, machineName)
        self.view.productNode.moreDeco.transform:SetAsLastSibling()
        self.view.productNode.moreDeco.gameObject:SetActive(isShowMoreDeco)
    end
end

---@param self ItemTipsCtrl
---@param itemId string
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshEmptyNode = HL.Method(HL.String, HL.Userdata) << function(self, itemId, itemType)
    local isShowEmptyNode = self:_CheckIfShowEmptyNode(itemId, itemType)

    self.view.emptyNode.gameObject:SetActive(isShowEmptyNode)
end

---@param self ItemTipsCtrl
---@param itemId string
---@param itemType userdata
---@return void
ItemTipsCtrl._RefreshTagInfoNode = HL.Method(HL.String, HL.Userdata) << function(self, itemId, itemType)
    local isShowTagNode, tagList = self:_TryGetTagList(itemId, itemType)
    self.view.tagInfoNode.gameObject:SetActive(isShowTagNode)
    if isShowTagNode then
        local tagCount = tagList.Count
        self.m_tagCellCache:Refresh(math.min(tagCount, self.view.config.MAX_TAG_COUNT), function(cell, index)
            local tagId = tagList[CSIndex(index)]
            local tagData = FactoryTable.ingredientTagData:GetValue(tagId)
            local isShowGreyBg = not itemType == GEnums.ItemType.NormalBuilding

            -- TODO 这里要接下工厂建筑是否解锁
            cell.whiteBG.gameObject:SetActive(not isShowGreyBg)
            cell.greyBG.gameObject:SetActive(isShowGreyBg)
            cell.text.text = tagData.tagLabel

            cell.gameObject.name = "Tag-" .. tagId
        end)
    end
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._OnDetailContentSizeChanged = HL.Method() << function(self)
    self.view.detailContentLayoutElement.enabled = false
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.detailContent)
    local detailContentHeight = self.view.detailContent.rect.size.y
    local detailShowHeight = self.view.detailScrollLayoutElement.preferredHeight
    local canScroll = detailContentHeight > detailShowHeight
    if canScroll then
        -- 如果可以滚动则要求必须能把文字滚到最上面
        self.view.detailContentLayoutElement.minHeight = detailShowHeight + self.m_detailContentTopPadding
        self.view.detailContentLayoutElement.enabled = true
        LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.detailContent)
    end
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._UpdateCount = HL.Method() << function(self)
    self.view.countNode.depotCountText.text = Utils.getDepotItemCount(self.m_itemId)
    self.view.countNode.bagCountText.text = Utils.getBagItemCount(self.m_itemId)
end
--endregion


--region Obtain
---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._OnClickObtainCell = HL.Method() << function(self)
end
--endregion

--region 关闭处理
---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._CheckShouldAutoClose = HL.Method() << function(self)
    if self:_IsFullScreen() then
        return
    end

    if self.m_autoCloseTime > 0 then
        if Time.unscaledTime >= self.m_autoCloseTime then
            self:_CloseTips()
            return
        end
    end

    if self.m_autoClose then
        local hasCloseAction, isClick = self:_HasActionOnOtherArea()
        if hasCloseAction then
            if not isClick then
                self:_CloseTips()
            else
                local isClickUp = InputManager.GetMouseButtonUp(0)
                if isClickUp then
                    -- 如果收到了鼠标松开的操作，则下一帧就关闭自己
                    -- 之所以不是这一帧是因为可能还会触发道具Icon的点击事件，如果这一帧关了就会在同一帧再被打开
                    -- 不等待 AUTO_CLOSE_DELAY 是因为可能会导致面板关了 Tips 还在一小段时间
                    self.m_autoCloseTime = Time.unscaledTime
                else
                    if self.m_autoCloseTime <= 0 then
                        self.m_autoCloseTime = Time.unscaledTime + self.view.config.AUTO_CLOSE_DELAY
                    end
                end
            end
        end
    end
end

-- Return: 是否在其他区域有操作，操作是否是点击
---@param self ItemTipsCtrl
---@return boolean,boolean
ItemTipsCtrl._HasActionOnOtherArea = HL.Method().Return(HL.Boolean, HL.Opt(HL.Boolean)) << function(self)
    if self.m_stopCheckClose then
        return false
    end

    -- 当玩家有任意按键、点击等操作时，都要关闭Tips
    -- 除非是鼠标左键点击或鼠标滑动在Tips区域
    local scrolling = math.abs(InputManager.mouseScrollDelta.y) > 0
    if (InputManager.anyKeyDown and not InputManagerInst.usingController) or scrolling then
        local isInputValidInSafeArea = false
        if InputManager.GetMouseButton(0) then
            isInputValidInSafeArea = true
        elseif InputManager.GetMouseButton(1) then
            isInputValidInSafeArea = true
        elseif scrolling then
            isInputValidInSafeArea = true
        end
        if not isInputValidInSafeArea then
            -- 不是点击鼠标左键或鼠标滑动，直接关闭
            return true
        else
            -- 如果是鼠标左键或鼠标滑动，需要判断是否在Tips区域
            local canvasSize = self.view.rectTransform.rect.size
            local mousePos = InputManager.mousePosition
            local isClickSelf = UIUtils.isScreenPosInRectTransform(mousePos, self.view.content, self.uiCamera)
            if not isClickSelf then
                for rect, _ in pairs(self.m_extraSafeAreas) do
                    local isSafe = UIUtils.isScreenPosInRectTransform(mousePos, rect, self.uiCamera)
                    if isSafe then
                        isClickSelf = true
                        break
                    end
                end
            end
            return not isClickSelf, true
        end
    end

    return false
end

---@param self ItemTipsCtrl
---@param skipAnim boolean
---@return void
ItemTipsCtrl._CloseTips = HL.Method(HL.Opt(HL.Boolean)) << function(self, skipAnim)
    self:_ClearArgs()
    if skipAnim then
        self:Hide()
    else
        self:PlayAnimationOutWithCallback(function()
            if self.m_cachedArgs == nil then
                self:Hide()
            else
                self:_ShowTips(self.m_cachedArgs)
            end
        end)
    end
end

---@type table
ItemTipsCtrl.m_extraSafeAreas = HL.Field(HL.Table)

---@param self ItemTipsCtrl
---@param rect CS.UnityEngine.RectTransform
---@return void
ItemTipsCtrl._AddItemTipsSafeArea = HL.Method(RectTransform) << function(self, rect)
    self.m_extraSafeAreas[rect] = true
end

---@param self ItemTipsCtrl
---@param rect CS.UnityEngine.RectTransform
---@return void
ItemTipsCtrl._RemoveItemTipsSafeArea = HL.Method(RectTransform) << function(self, rect)
    self.m_extraSafeAreas[rect] = nil
end

--endregion


--region 监听

---@type thread
ItemTipsCtrl.m_updateCor = HL.Field(HL.Thread)
---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._RegisterCallback = HL.Method() << function(self)
    self.m_updateCor = self:_StartCoroutine(function()
        coroutine.step()
        while true do
            coroutine.step()
            if self:IsShow() and not self:InAnimationOut() then
                self:_Update()
            end
        end
    end)
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._ClearRegister = HL.Method() << function(self)
    self:_ClearCoroutine(self.m_updateCor)
    self.m_updateCor = nil
end

---@param self ItemTipsCtrl
---@param arg any
---@return void
ItemTipsCtrl.OnItemCountChanged = HL.Method(HL.Any) << function(self, arg)
    if string.isEmpty(self.m_itemId) then
        return
    end
    local itemId2DiffCount = unpack(arg)
    if itemId2DiffCount:ContainsKey(self.m_itemId) then
        self:_UpdateCount()
    end
end
--endregion


--region 按钮功能
---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._StartPlace = HL.Method() << function(self)
    Notify(MessageConst.FAC_ENTER_BUILDING_MODE, {
        itemId = self.m_itemId,
        slotIndex = self.m_args.slotIndex,
        fromDepot = self.m_args.fromDepot,
    })
    self:_CloseTips(true)
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._DropItem = HL.Method() << function(self)
    self:Notify(MessageConst.SHOW_TOAST, Language.LUA_FEATURE_NOT_AVAILABLE)
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._TryJump = HL.Method() << function(self)
    local canJump, jumpFunction = self:_CheckIfCanJump(self.m_itemId, self.m_data.type, self.m_instId)
    if not canJump then
        return
    end

    jumpFunction(self, self.m_itemId, self.m_instId)
    if canJump then
        self:_CloseTips(true)
    end
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._UseItem = HL.Method() << function(self)
    if UIUtils.useItemOnTip(self.m_itemId) then
        self:_CloseTips(true)
    end
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._ShowSplit = HL.Method() << function(self)
    local toSlot = GameInstance.player.inventory.itemBag:GetFirstEmptySlotIndex()
    if toSlot < 0 then
        Notify(MessageConst.SHOW_TOAST, Language.LUA_ITEM_TIPS_TOAST_1)
        return
    end
    local curArgs = self.m_args
    UIManager:Open(PanelId.ItemSplit, {
        slotIndex = self.m_slotIndex,
        --onComplete = function()
        --    -- 因为 OnHide 会清理参数，而且打开的界面也可能会点出Tips，所以这里只能是重新唤起
        --    ItemTipsCtrl.ShowItemTips(curArgs)
        --end
    })
    self:Hide()
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._ShowWiki = HL.Method() << function(self)
    Notify(MessageConst.SHOW_WIKI_ENTRY, { itemId = self.m_itemId })
    self:_CloseTips(true)
end
--endregion

---@param self ItemTipsCtrl
---@param itemId any
---@param itemType any
---@return boolean,any
ItemTipsCtrl._TryGetTagList = HL.Method(HL.Any, HL.Any).Return(HL.Boolean, HL.Opt(HL.Any)) << function(self, itemId, itemType)
    return UIUtils.tryGetTagList(itemId, itemType)
end

---@param self ItemTipsCtrl
---@param itemId string
---@param itemType userdata
---@param instId number
---@return boolean,function
ItemTipsCtrl._CheckIfCanJump = HL.Method(HL.String, HL.Userdata, HL.Opt(HL.Number)).Return(HL.Boolean, HL.Opt(HL.Function)) << function(self, itemId, itemType, instId)
    if self.m_args and self.m_args.noJump then
        return false
    end

    if not instId or instId <= 0 then
        return false
    end

    local isWeapon = itemType == GEnums.ItemType.Weapon
    if isWeapon then
        return true, self._JumpToWeapon
    end

    local isWeaponGem = itemType == GEnums.ItemType.WeaponGem
    if not isWeaponGem then
        return false
    end

    local gemInst = CharInfoUtils.getGemByInstId(instId)
    if not gemInst then
        return false
    end

    local weaponInstId = gemInst.weaponInstId
    if not weaponInstId or weaponInstId <= 0 then
        return false
    end

    return true, self._JumpToWeaponGem
end

---@param self ItemTipsCtrl
---@param gemTemplateId string
---@param gemInstId number
---@return void
ItemTipsCtrl._JumpToWeaponGem = HL.Method(HL.String, HL.Number) << function(self, gemTemplateId, gemInstId)
    local gemInst = CharInfoUtils.getGemByInstId(gemInstId)
    if not gemInst then
        return
    end

    local attachedWeaponInstId = gemInst.weaponInstId
    if not attachedWeaponInstId then
        return
    end

    local weaponInst = CharInfoUtils.getWeaponByInstId(attachedWeaponInstId)
    if not weaponInst then
        return
    end

    PhaseManager:OpenPhase(PhaseId.WeaponInfo, {
        weaponTemplateId = weaponInst.templateId,
        weaponInstId = weaponInst.instId,
        pageType = UIConst.WEAPON_EXHIBIT_PAGE_TYPE.GEM
    }, nil)
end

---@param self ItemTipsCtrl
---@param weaponTemplateId string
---@param weaponInstId number
---@return void
ItemTipsCtrl._JumpToWeapon = HL.Method(HL.String, HL.Number) << function(self, weaponTemplateId, weaponInstId)
    PhaseManager:OpenPhase(PhaseId.WeaponInfo, {
        weaponTemplateId = weaponTemplateId,
        weaponInstId = weaponInstId,
    }, nil)
end

---@param self ItemTipsCtrl
---@param itemId any
---@param itemType any
---@return boolean,boolean,any,any
ItemTipsCtrl._CheckIfShowEmptyNode = HL.Method(HL.Any, HL.Any).Return(HL.Boolean, HL.Opt(HL.Boolean, HL.Any, HL.Any)) << function(self, itemId, itemType)
    if itemType == GEnums.ItemType.Material or itemType == GEnums.ItemType.NormalBuilding then
        local isShowTagNode = self:_TryGetTagList(itemId, itemType)
        return not isShowTagNode
    end

    if itemType == GEnums.ItemType.Weapon then
        return false
    end

    if itemType == GEnums.ItemType.WeaponGem then
        -- TODO 宝珠可能显示可涂层信息，现在先不接
        return true
    end

    if itemType == GEnums.ItemType.Equip then
        return false
    end

    return true
end

---@param self ItemTipsCtrl
---@param itemId any
---@param itemType any
---@return boolean,boolean,any,any
ItemTipsCtrl._TryGetProductionItemList = HL.Method(HL.Any, HL.Any).Return(HL.Boolean, HL.Opt(HL.Boolean, HL.Any, HL.Any)) << function(self, itemId, itemType)
    local isBlueprint = itemType == GEnums.ItemType.Blueprint
    if not isBlueprint then
        return false
    end

    local _, productData = Tables.Item.machineBlueprint2ProductTable:TryGetValue(itemId)
    if not productData then
        return false
    end

    local productIds = productData.productIds
    if not productIds or productIds.Count <= 0 then
        return false
    end

    local _, machineData = Tables.Item.machineBlueprint2MachineItemTable:TryGetValue(itemId)
    local machineItemId = machineData and machineData.itemId
    if not machineItemId then
        return false
    end

    local _, machineData = Tables.item.itemTable:TryGetValue(machineItemId)
    if not machineData then
        return false
    end

    return true, productData.isFabricator, productIds, machineData.name
end

--region 滑动表现

---@type number
ItemTipsCtrl.m_detailContentTopPadding = HL.Field(HL.Number) << 0
---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._OnDetailScroll = HL.Method() << function(self)
    local y = math.max(0, self.m_detailContentTopPadding - self.view.detailContent.anchoredPosition.y)
    local percent = 1 - (y / self.m_detailContentTopPadding)
    self.view.contentAnimationWrapper:SampleClipAtPercent("item_tips_scroll", percent)
    --self.view.detailBG.anchoredPosition = Vector2(0, -y)
end

---@param self ItemTipsCtrl
---@return void
ItemTipsCtrl._ToggleProductContent = HL.Method() << function(self)
    self.m_isShowBlueprintProduct = not self.m_isShowBlueprintProduct

    self.view.productNode.productContent.gameObject:SetActive(self.m_isShowBlueprintProduct)

    self.view.productNode.indicatorOn.gameObject:SetActive(not self.m_isShowBlueprintProduct)
    self.view.productNode.indicatorOff.gameObject:SetActive(self.m_isShowBlueprintProduct)
end

--endregion


HL.Commit(ItemTipsCtrl)

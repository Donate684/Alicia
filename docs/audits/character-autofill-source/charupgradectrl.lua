local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.CharUpgrade
---@class CharUpgradeCtrl:UICtrl
---@field m_charInfo table
---@field m_curMainControlTab number
---@field m_upgradeItemCostDict table
---@field m_expCardInfoList table
---@field m_curGenerateExp number
---@field m_upgradeItemCellCache UIListCache
---@field m_breakItemCellCache UIListCache
---@field m_level2RequireExpDict table
---@field m_level2RequireGoldDict table
---@field m_fromLevel number
---@field m_toLevel number
---@field m_fromBreakStage number
---@field m_toBreakStage number
---@field s_messages table
---@field OnCreate fun(self:CharUpgradeCtrl, arg:any)
---@field OnHide fun(self:CharUpgradeCtrl)
---@field OnClose fun(self:CharUpgradeCtrl)
---@field OnShow fun(self:CharUpgradeCtrl)
---@field OnCharGainExp fun(self:CharUpgradeCtrl, arg:table)
---@field OnCharLevelUp fun(self:CharUpgradeCtrl, arg:table)
---@field OnCharBreak fun(self:CharUpgradeCtrl, arg:table)
---@field OnCloseLevelUpPopup fun(self:CharUpgradeCtrl)
---@field OnUpgradeConfirm fun(self:CharUpgradeCtrl)
---@field AddUpgradeItem fun(self:CharUpgradeCtrl, itemId:string, count:number)
---@field _RefreshUpgradePanel fun(self:CharUpgradeCtrl, charInfo:table, tabType:number)
---@field OnItemCountChangedImm fun(self:CharUpgradeCtrl, arg:table)
---@field _RefreshUpgradeNode fun(self:CharUpgradeCtrl, charInfo:table)
---@field _GetCurAddOnExp fun(self:CharUpgradeCtrl):number
---@field _CalcLevelByExp fun(self:CharUpgradeCtrl, addExp:number, curLevel:number, maxLevel:number):number,number
---@field _RefreshItemCell fun(self:CharUpgradeCtrl, cell:table, itemId:string, canAddItem:boolean)
---@field _AutoFillUpgradeItem fun(self:CharUpgradeCtrl):table
---@field _GenerateExpCardInfoList fun(self:CharUpgradeCtrl, charInstId:number):table
---@field _TryFillUpgradeItem fun(self:CharUpgradeCtrl, expGain:number, inventoryCount:number, expRequire:number):number,number,number
---@field _RefreshBreakNode fun(self:CharUpgradeCtrl, charInfo:table)
---@field _InitUpgradeCache fun(self:CharUpgradeCtrl, charInfo:table)
---@field _InitActionEvent fun(self:CharUpgradeCtrl)
---@field _SetCostUpgradeItemDict fun(self:CharUpgradeCtrl, costItemTable:table)
CharUpgradeCtrl = HL.Class('CharUpgradeCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数
---@type table
CharUpgradeCtrl.m_charInfo = HL.Field(HL.Table)

---@type number
CharUpgradeCtrl.m_curMainControlTab = HL.Field(HL.Number) << UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW

---@type table
CharUpgradeCtrl.m_upgradeItemCostDict = HL.Field(HL.Table)

---@type table
CharUpgradeCtrl.m_expCardInfoList = HL.Field(HL.Table)

---@type number
CharUpgradeCtrl.m_curGenerateExp = HL.Field(HL.Number) << 0

---@type UIListCache
CharUpgradeCtrl.m_upgradeItemCellCache = HL.Field(HL.Forward("UIListCache"))

---@type UIListCache
CharUpgradeCtrl.m_breakItemCellCache = HL.Field(HL.Forward("UIListCache"))

---@type table
CharUpgradeCtrl.m_level2RequireExpDict = HL.Field(HL.Table)

---@type table
CharUpgradeCtrl.m_level2RequireGoldDict = HL.Field(HL.Table)

---@type number
CharUpgradeCtrl.m_fromLevel = HL.Field(HL.Number) << 0

---@type number
CharUpgradeCtrl.m_toLevel = HL.Field(HL.Number) << 0

---@type number
CharUpgradeCtrl.m_fromBreakStage = HL.Field(HL.Number) << 0

---@type number
CharUpgradeCtrl.m_toBreakStage = HL.Field(HL.Number) << 0

---@type table
CharUpgradeCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.P_CHAR_INFO_UPGRADE_CONFIRM] = { 'OnUpgradeConfirm' },
    [MessageConst.ON_CHAR_GAIN_EXP] = { 'OnCharGainExp', true },
    [MessageConst.ON_CHAR_LEVEL_UP] = { 'OnCharLevelUp', true },
    [MessageConst.ON_CHAR_BREAK] = { 'OnCharBreak', true },
    [MessageConst.CLOSE_LEVEL_UP_POPUP] = { 'OnCloseLevelUpPopup', true },
    [MessageConst.ON_ITEM_COUNT_CHANGED_IMM] = { 'OnItemCountChangedImm', true },
}

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self CharUpgradeCtrl
---@param arg any
---@return void
CharUpgradeCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    local initCharInfo = arg.initCharInfo or CharInfoUtils.getLeaderCharInfo()
    local mainControlTab = arg.mainControlTab or UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW

    self.m_charInfo = initCharInfo
    self.m_curMainControlTab = mainControlTab

    self:_InitActionEvent()
end

---@param self CharUpgradeCtrl
---@return void
CharUpgradeCtrl.OnHide = HL.Override() << function(self)
    Notify(MessageConst.HIDE_ITEM_TIPS)
end

---@param self CharUpgradeCtrl
---@return void
CharUpgradeCtrl.OnClose = HL.Override() << function(self)
    Notify(MessageConst.HIDE_ITEM_TIPS)
end


---@param self CharUpgradeCtrl
---@return void
CharUpgradeCtrl.OnShow = HL.Override() << function(self)
    local initCharInfo = self.m_charInfo
    local mainControlTab = self.m_curMainControlTab

    self.view.walletBarPlaceholder:InitWalletBarPlaceholder(UIConst.INVENTORY_MONEY_IDS)
    self:_RefreshUpgradePanel(initCharInfo, mainControlTab, true)

    local isBreak = mainControlTab == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.BREAK
    if isBreak then -- 如果是突破页就触发这个Trigger
        CS.Beyond.Gameplay.Conditions.OnCharBreakPanelOpen.Trigger()
    end
end


---@param self CharUpgradeCtrl
---@param arg table
---@return void
CharUpgradeCtrl.OnCharGainExp = HL.Method(HL.Table) << function(self, arg)
    local charInfo = self.m_charInfo
    local tabType = self.m_curMainControlTab
    self:_RefreshUpgradePanel(charInfo, tabType)
end

---@param self CharUpgradeCtrl
---@param arg table
---@return void
CharUpgradeCtrl.OnCharLevelUp = HL.Method(HL.Table) << function(self, arg)
    self:Notify(MessageConst.SHOW_LEVEL_UP_POPUP, {
        instId = self.m_charInfo.instId,

        fromLevel = self.m_fromLevel,
        toLevel = self.m_toLevel,
        fromBreakStage = self.m_fromBreakStage,
        toBreakStage = self.m_fromBreakStage,
    })
    AudioAdapter.PostEvent("au_ui_char_level_up")
    Utils.triggerVoice("chrup_level", self.m_charInfo.templateId)
end

---@param self CharUpgradeCtrl
---@param arg table
---@return void
CharUpgradeCtrl.OnCharBreak = HL.Method(HL.Table) << function(self, arg)
    self:Notify(MessageConst.SHOW_BREAK_POPUP, {
        instId = self.m_charInfo.instId,

        fromLevel = self.m_fromLevel,
        toLevel = self.m_toLevel,
        fromBreakStage = self.m_fromBreakStage,
        toBreakStage = self.m_toBreakStage,
    })
    AudioAdapter.PostEvent("au_ui_char_level_break")
    local _, stage, _ = unpack(arg)
    if stage == 1 then
        Utils.triggerVoice("chrup_promt_lv01", self.m_charInfo.templateId)
    elseif stage == 4 then
        Utils.triggerVoice("chrup_promt_lv04", self.m_charInfo.templateId)
    else
        Utils.triggerVoice("chrup_promt_lower", self.m_charInfo.templateId)
    end
end

-----@param self CharUpgradeCtrl
---@return void
CharUpgradeCtrl.OnCloseLevelUpPopup = HL.Method() << function(self)
    if self.m_curMainControlTab == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.BREAK then
        self:Notify(MessageConst.P_CHAR_INFO_SELECT_TAB_CHANGE, UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW)
        return
    end

    if self.m_curMainControlTab == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.UPGRADE then
        local toLevel = self.m_toLevel
        local curExp, levelUpExp, curLevel, maxLevel, expCards = CharInfoUtils.getCharExpInfo(self.m_charInfo.instId)
        if toLevel >= maxLevel then
            self:Notify(MessageConst.P_CHAR_INFO_SELECT_TAB_CHANGE, UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW)
            return
        end
    end

    self:_RefreshUpgradePanel(self.m_charInfo, self.m_curMainControlTab)
end

---@param self CharUpgradeCtrl
---@return void
CharUpgradeCtrl.OnUpgradeConfirm = HL.Method(HL.Any) << function(self)
    if self.m_curMainControlTab == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.UPGRADE then
        GameInstance.player.charBag:CharLevelUp(self.m_charInfo.instId, self.m_upgradeItemCostDict)
    else
        GameInstance.player.charBag:CharBreak(self.m_charInfo.instId, self.m_fromBreakStage)
    end
end

---@param self CharUpgradeCtrl
---@param itemId string
---@param count number
---@return void
CharUpgradeCtrl.AddUpgradeItem = HL.Method(HL.String, HL.Number) << function(self, itemId, count)
    if self.m_upgradeItemCostDict[itemId] then
        self.m_upgradeItemCostDict[itemId] = self.m_upgradeItemCostDict[itemId] + count
    else
        self.m_upgradeItemCostDict[itemId] = count
    end
end

---@param self CharUpgradeCtrl
---@param charInfo table
---@param tabType number
---@return void
CharUpgradeCtrl._RefreshUpgradePanel = HL.Method(HL.Table, HL.Number, HL.Opt(HL.Boolean)) << function(self, charInfo, tabType)
    local isUpgrade = tabType == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.UPGRADE
    local isBreak = tabType == UIConst.CHAR_INFO_MAIN_CONTROL_TAB_TYPE.BREAK

    self.view.upgradeNode.gameObject:SetActive(isUpgrade)
    self.view.breakNode.gameObject:SetActive(isBreak)
    if isUpgrade then
        self:_InitUpgradeCache(charInfo)
        self:_RefreshUpgradeNode(charInfo)
    else
        self:_RefreshBreakNode(charInfo)
    end
end

---@param self CharUpgradeCtrl
---@param arg table
---@return void
CharUpgradeCtrl.OnItemCountChangedImm = HL.Method(HL.Table) << function(self, arg)
    --self:_RefreshUpgradePanel(self.m_charInfo, self.m_curMainControlTab)
end

---@param self CharUpgradeCtrl
---@param charInfo table
---@return void
CharUpgradeCtrl._RefreshUpgradeNode = HL.Method(HL.Table) << function(self, charInfo)
    local charInstId = charInfo.instId
    local charInstInfo = CharInfoUtils.getPlayerCharInfoByInstId(charInstId)
    local curExp, levelUpExp, curLevel, maxLevel, expCards = CharInfoUtils.getCharExpInfo(charInstId)
    self.view.upgradeNode.maxLevel.text = maxLevel
    self.view.upgradeNode.levelText.text = curLevel
    self.view.upgradeNode.levelTextShadow.text = curLevel

    local curGenerateExp = self:_GetCurAddOnExp(curExp)
    local curAddExp = curGenerateExp + curExp
    local targetLevel, expLeft = self:_CalcLevelByExp(curAddExp, curLevel, maxLevel)
    local levelExpData = Tables.character.characterConst.levelUpExp
    local targetLevelExp = levelExpData[CSIndex(targetLevel)]
    local curLevelExp = levelExpData[CSIndex(curLevel)]

    self.view.upgradeNode.originExpSlider.value = targetLevel > curLevel and 0 or curExp / targetLevelExp
    self.view.upgradeNode.maxExp.text = curLevelExp
    self.view.upgradeNode.expText.text = curExp
    self.view.upgradeNode.addExpSlider.value = targetLevel > curLevel and 1 or expLeft / targetLevelExp
    local deltaLevel = targetLevel - curLevel
    self.view.upgradeNode.levelPlusShadow.gameObject:SetActive(deltaLevel > 0)
    if deltaLevel > 0 then
        self.view.upgradeNode.levelPlus.text = "+" .. deltaLevel
        self.view.upgradeNode.levelPlusShadow.text = "+" .. deltaLevel
    end

    self.view.upgradeNode.expPlus.text = "+" .. curGenerateExp

    local gold = self.m_level2RequireGoldDict[targetLevel] or 0
    local goldData = {
        gold = gold,
    }
    self:Notify(MessageConst.P_CHAR_INFO_UPGRADE_REFRESH_GOLD, goldData)

    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.upgradeNode.expInfo)
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.upgradeNode.levelInfo)

    self.m_upgradeItemCellCache:Refresh(math.max(self.view.config.MIN_UPGRADE_ITEM_COUNT, #expCards), function(cell, index)
        local itemId = expCards.Count > CSIndex(index) and expCards[CSIndex(index)] or ""
        local canAddItem = (not string.isEmpty(itemId)) and targetLevel < maxLevel
        self:_RefreshItemCell(cell, itemId, canAddItem)
    end)

    self:Notify(MessageConst.P_CHAR_INFO_UPGRADE_PREVIEW_LEVEL, { targetLevel, charInstInfo.breakStage,
                                                                  curGenerateExp > 0, true })

    self.m_fromLevel = charInstInfo.level
    self.m_toLevel = targetLevel
    self.m_fromBreakStage = charInstInfo.breakStage
    self.m_toBreakStage = charInstInfo.breakStage
end

---@param self CharUpgradeCtrl
---@return number
CharUpgradeCtrl._GetCurAddOnExp = HL.Method(HL.Number).Return(HL.Number) << function(self)
    local expSum = 0
    local expItemDataMap = Tables.item.expItemDataMap
    for itemId, itemCount in pairs(self.m_upgradeItemCostDict) do
        local _, expItemData = expItemDataMap:TryGetValue(itemId)
        local exp = expItemData.expGain
        expSum = expSum + exp * itemCount
    end

    return expSum
end

---@param self CharUpgradeCtrl
---@param addExp number
---@param curLevel number
---@param maxLevel number
---@return number,number
CharUpgradeCtrl._CalcLevelByExp = HL.Method(HL.Number, HL.Number, HL.Number).Return(HL.Number, HL.Number) << function(self, addExp, curLevel, maxLevel)
    local level2RequireExpDict = self.m_level2RequireExpDict

    if addExp >= level2RequireExpDict[maxLevel] then
        return maxLevel, addExp - level2RequireExpDict[maxLevel]
    end

    for level = maxLevel, curLevel + 1, -1 do
        local requireExp = level2RequireExpDict[level]
        if addExp >= requireExp then
            return level, addExp - requireExp
        end
    end

    return curLevel, addExp
end

---@param self CharUpgradeCtrl
---@param cell table
---@param itemId string
---@param canAddItem boolean
---@return void
CharUpgradeCtrl._RefreshItemCell = HL.Method(HL.Table, HL.String, HL.Boolean) << function(self, cell, itemId, canAddItem)
    cell.itemEmpty.gameObject:SetActive(string.isEmpty(itemId))
    cell.itemBigBlack.gameObject:SetActive(not string.isEmpty(itemId))
    if itemId == nil or string.isEmpty(itemId) then
        return
    end

    local costCount = self.m_upgradeItemCostDict[itemId] or 0
    local inventoryCount = Utils.getItemCount(itemId)
    local data = Tables.item.itemTable:GetValue(itemId)

    cell.itemBigBlack.view.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_ITEM, itemId)
    cell.itemBigBlack.view.count.text = UIUtils.setCountColor(UIUtils.getNumString(inventoryCount), inventoryCount <= 0)
    cell.itemBigBlack.view.selectNum.text = costCount > 0 and costCount or ""
    cell.itemBigBlack.view.selectModeBG.gameObject:SetActive(costCount > 0)
    cell.itemBigBlack.view.selectNode.gameObject:SetActive(costCount > 0)
    cell.itemBigBlack.view.buttonMinus.gameObject:SetActive(costCount > 0)
    if cell.itemBigBlack.view.rarityLight then
        local rarityColor = UIUtils.getItemRarityColor(data.rarity)
        cell.itemBigBlack.view.rarityLight.color = rarityColor
        cell.itemBigBlack.view.rarityLine.color = rarityColor
    end

    if inventoryCount > 0 then
        cell.itemBigBlack.view.button.onClick:RemoveAllListeners()
        cell.itemBigBlack.view.button.onClick:AddListener(function()
            if not canAddItem then
                return
            end

            if costCount >= inventoryCount then
                return
            end

            self:AddUpgradeItem(itemId, 1)
            self:_RefreshUpgradeNode(self.m_charInfo)
        end)
    end

    if inventoryCount > 0 then
        cell.itemBigBlack:SetIconTransparent(UIConst.ITEM_EXIST_TRANSPARENCY)
    else
        cell.itemBigBlack:SetIconTransparent(UIConst.ITEM_MISSING_TRANSPARENCY)
    end

    cell.itemBigBlack.view.button.onLongPress:RemoveAllListeners()

    cell.itemBigBlack.view.button.onLongPress:AddListener(function()
        Notify(MessageConst.SHOW_ITEM_TIPS, {
            transform = cell.itemBigBlack.transform,
            itemId = itemId,
            safeArea = self.view.upgradeNode.itemList,
            onClose = function()
                cell.itemBigBlack:SetSelected(false)
            end
        })
        cell.itemBigBlack:SetSelected(true)
    end)

    if inventoryCount > 0 then
        cell.itemBigBlack.view.buttonMinus.onClick:RemoveAllListeners()
        cell.itemBigBlack.view.buttonMinus.onClick:AddListener(function()
            if costCount <= 0 then
                return
            end

            self:AddUpgradeItem(itemId, -1)
            self:_RefreshUpgradeNode(self.m_charInfo)
        end)
    end
end

---@param self CharUpgradeCtrl
---@return table
CharUpgradeCtrl._AutoFillUpgradeItem = HL.Method().Return(HL.Table) << function(self)
    local charInstId = self.m_charInfo.instId
    local costItemTable = {}
    local expCardInfoList = self.m_expCardInfoList
    local curExp, levelUpExp, curLevel, maxLevel, expCards = CharInfoUtils.getCharExpInfo(charInstId)

    local targetLevel = maxLevel
    local expRequire = self.m_level2RequireExpDict[targetLevel] - curExp
    local expOverflow = 0
    local fillCount = 0

    for i = #expCardInfoList, 1, -1 do
        if expOverflow > 0 then
            local canGenerateExp = 0
            for j = i, 1, -1 do
                canGenerateExp = canGenerateExp + expCardInfoList[j].inventoryCount * expCardInfoList[j].expGain
            end

            if canGenerateExp > expOverflow + expCardInfoList[i + 1].expGain then
                costItemTable[expCardInfoList[i + 1].itemId] = costItemTable[expCardInfoList[i + 1].itemId] - 1
                fillCount, expRequire, expOverflow = self:_TryFillUpgradeItem(expCardInfoList[i].expGain, expCardInfoList[i].inventoryCount, expCardInfoList[i + 1].expGain - expOverflow)
                costItemTable[expCardInfoList[i].itemId] = fillCount
            else
                return costItemTable
            end
        else
            fillCount, expRequire, expOverflow = self:_TryFillUpgradeItem(expCardInfoList[i].expGain, expCardInfoList[i].inventoryCount, expRequire)
            costItemTable[expCardInfoList[i].itemId] = fillCount
        end
    end

    return costItemTable
end

---@param self CharUpgradeCtrl
---@param charInstId number
---@return table
CharUpgradeCtrl._GenerateExpCardInfoList = HL.Method(HL.Number).Return(HL.Table) << function(self, charInstId)
    local expItemDataMap = Tables.item.expItemDataMap
    local expCardInfoList = {}
    local curExp, levelUpExp, curLevel, maxLevel, expCards = CharInfoUtils.getCharExpInfo(charInstId)
    for _, cardItemId in pairs(expCards) do
        local _, expItemData = expItemDataMap:TryGetValue(cardItemId)
        local expGain = expItemData.expGain
        local inventoryCount = Utils.getItemCount(cardItemId)

        table.insert(expCardInfoList, {
            itemId = cardItemId,
            expGain = expGain,
            inventoryCount = inventoryCount,
        })
    end
    expCardInfoList = lume.sort(expCardInfoList, function(a, b)
        return a.expGain < b.expGain
    end)
    return expCardInfoList
end

---@param self CharUpgradeCtrl
---@param expGain number
---@param inventoryCount number
---@param expRequire number
---@return number,number,number
CharUpgradeCtrl._TryFillUpgradeItem = HL.Method(HL.Number, HL.Number, HL.Number).Return(HL.Number, HL.Number, HL.Number) << function(self, expGain, inventoryCount, expRequire)
    local wishCount = math.ceil(expRequire / expGain)
    local costCount = math.min(wishCount, inventoryCount)
    local generateExp = costCount * expGain

    local expLeft = expRequire - generateExp
    local expOverflow = generateExp - expRequire

    return costCount, expLeft, expOverflow
end

---@param self CharUpgradeCtrl
---@param charInfo table
---@return void
CharUpgradeCtrl._RefreshBreakNode = HL.Method(HL.Table) << function(self, charInfo)
    local charTemplateId = charInfo.templateId
    local charInstInfo = CharInfoUtils.getPlayerCharInfoByInstId(charInfo.instId)
    local data = Tables.character.characterTable:GetValue(charTemplateId)
    local curStage = charInstInfo.breakStage
    local targetStage = curStage + 1
    local curStageData = data.breakData[charInstInfo.breakStage]
    local nextStageData = data.breakData[charInstInfo.breakStage + 1]

    local allItemEnough = true
    local breakItemTable = {}
    for _, itemInfo in pairs(nextStageData.requiredItem) do
        local itemId = itemInfo.id
        local count = itemInfo.count
        local inventoryCount = Utils.getItemCount(itemId)

        if inventoryCount < count then
            allItemEnough = false
        end

        table.insert(breakItemTable, {
            itemId = itemInfo.id,
            count = itemInfo.count,
            inventoryCount = inventoryCount,
        })
    end

    local breakCfg = Tables.character.characterConst.breakData[charInstInfo.breakStage + 1]
    local curGold = Utils.getItemCount(UIConst.INVENTORY_MONEY_IDS[1])
    local goldEnough = curGold > breakCfg.goldCost
    if not goldEnough then
        allItemEnough = false
    end

    self.m_fromLevel = charInstInfo.level
    self.m_toLevel = charInstInfo.level
    self.m_fromBreakStage = charInstInfo.breakStage
    self.m_toBreakStage = targetStage

    self.view.breakNode.breakText.text = string.format(Language.LUA_CHAR_BREAK_STEP, UIUtils.getNumTextByLanguage(targetStage))

    self.view.breakNode.fromLevelText.text = curStageData.maxLevel
    self.view.breakNode.fromLevelTextShadow.text = curStageData.maxLevel
    self.view.breakNode.fromLevelText2.text = curStageData.maxLevel
    self.view.breakNode.fromLevelTextShadow2.text = curStageData.maxLevel
    self.view.breakNode.toLevelText.text = curStageData.maxLevel
    self.view.breakNode.toLevelTextShadow.text = curStageData.maxLevel
    self.view.breakNode.toLevelText2.text = nextStageData.maxLevel
    self.view.breakNode.toLevelTextShadow2.text = nextStageData.maxLevel

    local gold = breakCfg.goldCost
    local goldData = {
        gold = gold,
        goldEnough = goldEnough,
    }
    self:Notify(MessageConst.P_CHAR_INFO_UPGRADE_REFRESH_GOLD, goldData)

    self.view.breakNode.levelBreakNode:InitLevelBreakNode(curStage, true)
    self.view.breakNode.levelBreakNodeShadow:InitLevelBreakNode(curStage, true)
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.breakNode.levelInfo.transform)

    self.m_breakItemCellCache:Refresh(#breakItemTable, function(cell, index)
        local ItemBigBlack = cell.itemBigBlack

        local itemId = breakItemTable[index].itemId
        local count = breakItemTable[index].count
        local inventoryCount = breakItemTable[index].inventoryCount
        local itemCfg = Tables.item.itemTable:GetValue(itemId)

        UIUtils.setItemStorageCountText(cell.storageNode, itemId, count)

        ItemBigBlack.view.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_ITEM, itemId)
        ItemBigBlack.view.selectNumber.gameObject:SetActive(false)
        ItemBigBlack.view.buttonMinus.gameObject:SetActive(false)

        if inventoryCount > 0 then
            ItemBigBlack:SetIconTransparent(UIConst.ITEM_EXIST_TRANSPARENCY)
        else
            ItemBigBlack:SetIconTransparent(UIConst.ITEM_MISSING_TRANSPARENCY)
        end

        if cell.itemBigBlack.view.rarityLight then
            local rarityColor = UIUtils.getItemRarityColor(itemCfg.rarity)
            ItemBigBlack.view.rarityLight.color = rarityColor
            ItemBigBlack.view.rarityLine.color = rarityColor
        end
        --UIUtils.setItemStorageCountText(ItemBigBlack.view.count, itemId, count)

        ItemBigBlack.view.count.text = UIUtils.setCountColor(UIUtils.getNumString(count), inventoryCount < count)

        ItemBigBlack.view.button.onClick:RemoveAllListeners()
        ItemBigBlack.view.button.onClick:AddListener(function()
            Notify(MessageConst.SHOW_ITEM_TIPS, {
                transform = ItemBigBlack.transform,
                safeArea = self.view.breakNode.itemList,
                itemId = itemId,
                onClose = function()
                    ItemBigBlack:SetSelected(false)
                end
            })
            ItemBigBlack:SetSelected(true)
        end)
    end)

    self:Notify(MessageConst.P_CHAR_INFO_UPGRADE_PREVIEW_LEVEL, { charInstInfo.level, targetStage, true,
                                                                  allItemEnough })
end

---@param self CharUpgradeCtrl
---@param charInfo table
---@return void
CharUpgradeCtrl._InitUpgradeCache = HL.Method(HL.Table) << function(self, charInfo)
    local charInstId = charInfo.instId
    local curExp, levelUpExp, curLevel, maxLevel, expCards = CharInfoUtils.getCharExpInfo(charInstId)
    local expData = Tables.character.characterConst.levelUpExp
    local goldData = Tables.character.characterConst.levelUpGold

    local startExp = expData[CSIndex(curLevel)]
    local startGold = goldData[CSIndex(curLevel)]

    local level2RequireExpDict = {}
    local level2RequireGoldDict = {}
    for levelIndex = curLevel + 1, maxLevel do
        level2RequireExpDict[levelIndex] = startExp
        level2RequireGoldDict[levelIndex] = startGold
        startExp = startExp + expData[CSIndex(levelIndex)]
        startGold = startGold + goldData[CSIndex(levelIndex)]
    end

    self.m_upgradeItemCostDict = {}
    self.m_level2RequireGoldDict = level2RequireGoldDict
    self.m_level2RequireExpDict = level2RequireExpDict
    self.m_expCardInfoList = self:_GenerateExpCardInfoList(charInstId)
end

---@param self CharUpgradeCtrl
---@return void
CharUpgradeCtrl._InitActionEvent = HL.Method() << function(self)
    self.m_upgradeItemCellCache = UIUtils.genCellCache(self.view.upgradeNode.upgradeItemCell)
    self.m_breakItemCellCache = UIUtils.genCellCache(self.view.breakNode.itemCell)

    self.view.upgradeNode.resetButton.onClick:AddListener(function()
        self.m_upgradeItemCostDict = {}
        self:_RefreshUpgradeNode(self.m_charInfo)

    end)
    self.view.upgradeNode.fillButton.onClick:AddListener(function()
        self.m_upgradeItemCostDict = self:_AutoFillUpgradeItem()
        self:_RefreshUpgradeNode(self.m_charInfo)
    end)
end

---@param self CharUpgradeCtrl
---@param costItemTable table
---@return void
CharUpgradeCtrl._SetCostUpgradeItemDict = HL.Method(HL.Table) << function(self, costItemTable)
    --self.m_upgradeItemCostDict = costItemTable
end

HL.Commit(CharUpgradeCtrl)

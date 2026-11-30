local UIWidgetBase = require_ex('Common/Core/UIWidgetBase')

---@class ItemObtainWays:UIWidgetBase|[global UIWidgetBase]
---@field hasObtainWay boolean
---@field m_obtainCells UIListCache
---@field m_onContentChange function
---@field _OnFirstTimeInit fun(self:ItemObtainWays)
---@field InitItemObtainWays fun(self:ItemObtainWays, itemId:string, instId:number, onContentChange:function)
---@field _GenerateObtainInfoList fun(self:ItemObtainWays, itemId:string):table
---@field _RefreshObtainCell fun(self:ItemObtainWays, cell:any, info:table, index:number)
---@field _InsertCrafts fun(self:ItemObtainWays, obtainInfoList:table, craftInfoList:table)
---@field _UpdateCraftCellExpand fun(self:ItemObtainWays, cell:table, info:table)
ItemObtainWays = HL.Class('ItemObtainWays', UIWidgetBase)

---@type boolean
ItemObtainWays.hasObtainWay = HL.Field(HL.Boolean) << false

---@type UIListCache
ItemObtainWays.m_obtainCells = HL.Field(HL.Forward('UIListCache'))

---@type function
ItemObtainWays.m_onContentChange = HL.Field(HL.Function)


-- 为了防止拿来做初始Cell的节点自动注册一堆消息，所以把一些一次性初始化放到函数里，真正调用 Init 时再尝试调用
---@param self ItemObtainWays
---@return void
ItemObtainWays._OnFirstTimeInit = HL.Override() << function(self)
    self.m_obtainCells = UIUtils.genCellCache(self.view.obtainCell)
end

---@param self ItemObtainWays
---@param itemId string
---@param instId number
---@param onContentChange function
---@return void
ItemObtainWays.InitItemObtainWays = HL.Method(HL.String, HL.Opt(HL.Number, HL.Function)) <<
function(self, itemId, instId, onContentChange)
    self:_FirstTimeInit()

    self.m_onContentChange = onContentChange

    local obtainInfoList = self:_GenerateObtainInfoList(itemId)
    local itemCfg = Tables.item.itemTable:GetValue(itemId)
    self.hasObtainWay = next(obtainInfoList) ~= nil
    self.view.emptyNode.gameObject:SetActive(not self.hasObtainWay)
    if itemCfg.noObtainWayHint and not string.isEmpty(itemCfg.noObtainWayHint) then
        self.view.emptyNode.nameTxt.text = itemCfg.noObtainWayHint
    else
        self.view.emptyNode.nameTxt.text = Language.LUA_ITEM_TIPS_DEFAULT_EMPTY_OBTAIN_WAY_HINT
    end
    self.m_obtainCells:Refresh(#obtainInfoList, function(cell, index)
        local obtainInfo = obtainInfoList[index]
        self:_RefreshObtainCell(cell, obtainInfo, index)
    end)

    LayoutRebuilder.ForceRebuildLayoutImmediate(self.transform)
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.emptyNode.nameTxt.transform)
end

---@param self ItemObtainWays
---@param itemId string
---@return table
ItemObtainWays._GenerateObtainInfoList = HL.Method(HL.String).Return(HL.Table) << function(self, itemId)
    -- 准备数据
    local obtainInfoList = {}

    -- 自定义途径
    local itemCfg = Tables.item.itemTable:GetValue(itemId)
    if itemCfg.obtainWayIds then
        for _, obtainWayId in pairs(itemCfg.obtainWayIds) do
            local _, obtainWayCfg = Tables.item.itemObtainWays:TryGetValue(obtainWayId)
            if obtainWayCfg then
                local isUnlock = obtainWayCfg.bindSystem == GEnums.UnlockSystemType.None or Utils.isSystemUnlocked(obtainWayCfg.bindSystem)
                if isUnlock then
                    table.insert(obtainInfoList, {
                        name = obtainWayCfg.desc,
                        mapId = obtainWayCfg.mapId,
                        iconFolder = UIConst.UI_SPRITE_ITEM_TIPS,
                        iconId = obtainWayCfg.iconId,
                        isUnlock = true,
                    })
                end
            end
        end
    end

    -- 配方
    local craftInfoList, canCraft = FactoryUtils.getItemCrafts(itemId)
    local hasFormula = next(craftInfoList) ~= nil
    if canCraft and hasFormula then
        self:_InsertCrafts(obtainInfoList, craftInfoList)
    end

    return obtainInfoList
end

---@param self ItemObtainWays
---@param cell any
---@param info table
---@param index number
---@return void
ItemObtainWays._RefreshObtainCell = HL.Method(HL.Any, HL.Table, HL.Number) << function(self, cell, info, index)
    local iconId = info.iconId
    local iconFolder = info.iconFolder
    cell.normalNode.icon.gameObject:SetActive(iconId ~= nil and iconFolder ~= nil)
    cell.lockNode.icon.gameObject:SetActive(iconId ~= nil and iconFolder ~= nil)
    if iconId ~= nil and iconFolder ~= nil then
        cell.normalNode.icon.sprite = self:LoadSprite(info.iconFolder, info.iconId)
        cell.lockNode.icon.sprite = self:LoadSprite(info.iconFolder, info.iconId)
    end

    local isUnlock = info.isUnlock
    cell.normalNode.gameObject:SetActive(isUnlock)
    cell.lockNode.gameObject:SetActive(not isUnlock)

    cell.expand = info.crafts ~= nil and isUnlock
    self:_UpdateCraftCellExpand(cell, info)

    local isMapUnlock = info.mapId and GameInstance.player.mapManager:HasMarkIcon(info.mapId)
    cell.normalNode.button.onClick:RemoveAllListeners()
    cell.normalNode.button.enabled = not string.isEmpty(info.buildingId) or isMapUnlock;
    if string.isEmpty(info.buildingId) then
        if isMapUnlock then
            cell.normalNode.button.onClick:AddListener(function()
                if UIManager:IsOpen(PanelId.ItemTips) then
                    UIManager:Close(PanelId.ItemTips)
                end
                UIUtils.openMap(info.mapId)
            end)
        end
    else
        cell.normalNode.button.onClick:AddListener(function()
            if UIManager:IsOpen(PanelId.ItemTips) then
                UIManager:Close(PanelId.ItemTips)
            end
            Notify(MessageConst.SHOW_WIKI_ENTRY, { buildingId = info.buildingId })

            -- TODO: 一测版本取消展开功能，Wiki跳转直接用normalNode
            --cell.expand = not cell.expand
            --self:_UpdateCraftCellExpand(cell, info)
            --if self.m_onContentChange then
            --    self.m_onContentChange()
            --end
        end)
    end

    if not isUnlock then
        return
    end

    cell.normalNode.nameTxt.text = info.name
    cell.normalNode.jumpBtn.gameObject:SetActive(not string.isEmpty(info.buildingId) or isMapUnlock)

    LayoutRebuilder.ForceRebuildLayoutImmediate(cell.transform)

    cell.gameObject.name = "ObtainWay-" .. index
end

---@param self ItemObtainWays
---@param obtainInfoList table
---@param craftInfoList table
---@return void
ItemObtainWays._InsertCrafts = HL.Method(HL.Table, HL.Table) << function(self, obtainInfoList, craftInfoList)
    local craftsByBuilding = {}
    local manualCrafts = {}
    local manualCraftIsUnlock = false
    for _, info in pairs(craftInfoList) do
        local buildingId = info.buildingId
        if not buildingId then
            if info.isUnlock then
                table.insert(manualCrafts, info)
                manualCraftIsUnlock = true
            end
        else
            if info.isUnlock then
                if not craftsByBuilding[buildingId] then
                    craftsByBuilding[buildingId] = {}
                end
                table.insert(craftsByBuilding[buildingId], info)
            end
        end
    end

    if next(manualCrafts) then
        table.insert(obtainInfoList, {
            name = Language.LUA_OBTAIN_WAYS_MANUAL_CRAFT_NAME,
            crafts = manualCrafts,
            iconFolder = UIConst.UI_SPRITE_ITEM_TIPS,
            iconId = "icon_tips_manualcraft",
            isUnlock = manualCraftIsUnlock,
        })
    end

    for buildingId, crafts in pairs(craftsByBuilding) do
        local buildingData = FactoryTable.buildingData:GetValue(buildingId)
        local groupInfo = {
            buildingId = buildingId,
            name = buildingData.name,
            iconFolder = UIConst.UI_SPRITE_FAC_BUILDING_PANEL_ICON,
            iconId = buildingData.iconOnPanel,
        }
        for _, info in pairs(crafts) do
            if info.isUnlock then
                groupInfo.isUnlock = true
                if buildingData.type ~= GEnums.FacBuildingType.Miner then
                    if not groupInfo.crafts then
                        groupInfo.crafts = {}
                    end
                    table.insert(groupInfo.crafts, info)
                end
            end
        end
        table.insert(obtainInfoList, groupInfo)
    end


end

---@param self ItemObtainWays
---@param cell table
---@param info table
---@return void
ItemObtainWays._UpdateCraftCellExpand = HL.Method(HL.Table, HL.Table) << function(self, cell, info)
    if not cell.craftCells then
        cell.craftCells = UIUtils.genCellCache(cell.craftCell)
    end

    local expand = cell.expand
    --cell.normalNode.indicatorOn.gameObject:SetActive(info.crafts and not expand)
    --cell.normalNode.indicatorOff.gameObject:SetActive(info.crafts and expand)
    if not expand then
        cell.craftCells:Refresh(0)
        return
    end

    local craftCount = #info.crafts
    cell.craftCells:Refresh(craftCount, function(craftCell, craftIndex)
        local craftInfo = info.crafts[craftIndex]
        if not craftCell.itemCells then
            craftCell.itemCells = UIUtils.genCellCache(craftCell.itemCell)
        end
        local incomeCount = craftInfo.incomes and #craftInfo.incomes or 0
        local outcomeCount = craftInfo.outcomes and #craftInfo.outcomes or 0
        craftCell.itemCells:Refresh(incomeCount + outcomeCount, function(itemCell, itemIndex)
            local bundle
            if itemIndex <= incomeCount then
                bundle = craftInfo.incomes[itemIndex]
            else
                bundle = craftInfo.outcomes[itemIndex - incomeCount]
            end
            itemCell:InitItem(bundle, self.view.config.IS_ITEM_SHOW_TIPS)
            itemCell.transform:SetSiblingIndex(itemIndex)
            itemCell.gameObject.name = "Item-" .. bundle.id
        end)
        craftCell.arrow.transform:SetSiblingIndex(incomeCount + 1)
        craftCell.line.gameObject:SetActive(craftIndex ~= craftCount)

        craftCell.gameObject.name = "Craft-" .. craftInfo.craftId

        if self.view.config.IS_SHOW_PIN_BUTTON then
            craftCell.pinBtn.gameObject:SetActive(true)
            craftCell.pinBtn:InitPinBtn(craftInfo.craftId, CS.Beyond.Gameplay.PinSystem.PinType.Formula)
        else
            craftCell.pinBtn.gameObject:SetActive(false)
        end

        if self.view.config.IS_SHOW_CRAFT_TIME then
            if craftInfo.time then
                craftCell.time.text = string.format("%.1fs", craftInfo.time)
                craftCell.time.gameObject:SetActive(true)
            else
                craftCell.time.gameObject:SetActive(false)
            end
        else
            craftCell.time.gameObject:SetActive(false)
        end
    end)
end

HL.Commit(ItemObtainWays)
return ItemObtainWays


local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.PRTSRecord

local FILTER_TYPE_ALL = ""

---@class PRTSRecordCtrl:UICtrl
---@field s_messages table
---@field m_prtsSystem any
---@field m_displayHierarchy table
---@field m_selectedRecordId string
---@field m_selectedRecordIdx table
---@field m_getFirstLevelCellFunc function
---@field m_filterType any
---@field m_recordIdOnCreate any
---@field OnShowRecord fun(args:any)
---@field OnCreate fun(self:PRTSRecordCtrl, arg:any)
---@field _InitFilterTab fun(self:PRTSRecordCtrl)
---@field _RefreshFilterType fun(self:PRTSRecordCtrl)
---@field _RefreshList fun(self:PRTSRecordCtrl)
---@field _RefreshRecordContent fun(self:PRTSRecordCtrl, recordId:string)
---@field _SelectRecord fun(self:PRTSRecordCtrl, oldIdx:table, newIdx:table)
PRTSRecordCtrl = HL.Class('PRTSRecordCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
PRTSRecordCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.SHOW_PRTS_RECORD_PANEL] = { 'OnShowRecord', false },
    --[MessageConst.] = { '', true },
}

---@param args any
---@return void
PRTSRecordCtrl.OnShowRecord = HL.StaticMethod(HL.Any) << function(args)
    local ctrl = UIManager:AutoOpen(PANEL_ID, args)
end

---@type any
PRTSRecordCtrl.m_prtsSystem = HL.Field(HL.Any)

---@type table
PRTSRecordCtrl.m_displayHierarchy = HL.Field(HL.Table)

---@type string
PRTSRecordCtrl.m_selectedRecordId = HL.Field(HL.String) << ""

---@type table
PRTSRecordCtrl.m_selectedRecordIdx = HL.Field(HL.Table)

---@type function
PRTSRecordCtrl.m_getFirstLevelCellFunc = HL.Field(HL.Function)

---@type any
PRTSRecordCtrl.m_filterType = HL.Field(HL.Any) << ""

---@type any
PRTSRecordCtrl.m_recordIdOnCreate = HL.Field(HL.Any)  -- 初始选中的Record


-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self PRTSRecordCtrl
---@param arg any
---@return void
PRTSRecordCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)

    -- closeBtn
    self.view.closeBtn.onClick:AddListener(function()
        self:PlayAnimationOutWithCallback(function()
            self:Close()
        end)
    end)

    self.m_prtsSystem = GameInstance.player.prts
    self.m_getFirstLevelCellFunc = UIUtils.genCachedCellFunction(self.view.scrollList)

    if arg then
        self.m_recordIdOnCreate = unpack(arg)
    end

    self:_InitFilterTab()
    --self:_RefreshList()
    --self:_RefreshRecordContent()

    self.m_recordIdOnCreate = nil
end

---@param self PRTSRecordCtrl
---@return void
PRTSRecordCtrl._InitFilterTab = HL.Method() << function(self)

    local selectCategoryIdx = 1
    local selectCategoryId = nil
    if self.m_recordIdOnCreate then
        local _, recordInfo = Tables.prtsRecord:TryGetValue(self.m_recordIdOnCreate)
        if recordInfo then
            local firstLvId = recordInfo.firstLvId
            local _, firstLvInfo = Tables.prtsFirstLv:TryGetValue(firstLvId)
            if firstLvInfo then
                selectCategoryId = firstLvInfo.categoryId
            end
        end
    end

    local categorys = {}
    for _, categoryInfo in pairs(Tables.prtsCategory) do
        table.insert(categorys, {categoryId = categoryInfo.categoryId, name = categoryInfo.name, tabIcon = categoryInfo.tabIcon, order = categoryInfo.order})
    end

    table.sort(categorys, Utils.genSortFunction({"order", "categoryId"}, true))

    local filterCellCache = UIUtils.genCellCache(self.view.filterTab.tabCell)
    filterCellCache:Refresh(#categorys, function(cell, luaIdx)
        if categorys[luaIdx].categoryId == selectCategoryId then
            selectCategoryIdx = luaIdx
        end
        cell.defaultIcon.sprite = self:LoadSprite("PRTS", categorys[luaIdx].tabIcon)
        cell.selectedIcon.sprite = self:LoadSprite("PRTS", categorys[luaIdx].tabIcon)
        cell.toggle.onValueChanged:AddListener(function(isOn)
            if isOn then
                self.m_filterType = categorys[luaIdx].categoryId
                self:_RefreshFilterType()
            end
        end)
        local categoryId = categorys[luaIdx].categoryId
        cell.redDot:InitRedDot("PRTSRecordType", categoryId)
        --cell.selectedIcon.sprite = self:LoadSprite(UIConst.UI_SPRITE_MISSION_TYPE_ICON, config.icon)
        --cell.defaultIcon.sprite = self:LoadSprite(UIConst.UI_SPRITE_MISSION_TYPE_ICON, config.icon)
    end)
    local isOn = filterCellCache:Get(selectCategoryIdx).toggle.isOn
    if not isOn then
        filterCellCache:Get(selectCategoryIdx).toggle.isOn = true
    else
        self.m_filterType = categorys[selectCategoryIdx].categoryId
        self:_RefreshFilterType()
    end

end

---@param self PRTSRecordCtrl
---@return void
PRTSRecordCtrl._RefreshFilterType = HL.Method() << function(self)
    local _, categoryInfo = Tables.prtsCategory:TryGetValue(self.m_filterType)
    if categoryInfo then
        self.view.listTitleNode.titleTxt.text = categoryInfo.name
        self.m_selectedRecordId = "" -- 切换分页时候更换选择的Record
        self:_RefreshList()
        -- 收集数量
        --self.view.listTitleNode
        local unlockCount, totalCount = self.m_prtsSystem:GetRecordUnlockAndTotalCountByCategoryId(self.m_filterType)
        self.view.listTitleNode.unlockCountTxt.text = tostring(unlockCount)
        self.view.emptyNode.gameObject:SetActive(unlockCount <= 0)
        --self.view.listTitleNode.totalCountTxt.text = "/" .. tostring(b)
    end
end

---@param self PRTSRecordCtrl
---@return void
PRTSRecordCtrl._RefreshList = HL.Method() << function(self)
    local unfoldFirstLvId = nil
    if self.m_recordIdOnCreate then
        local _, recordInfo = Tables.prtsRecord:TryGetValue(self.m_recordIdOnCreate)
        if recordInfo then
            unfoldFirstLvId = recordInfo.firstLvId
        end
    end
    local unlockFirstLvIds = self.m_prtsSystem:GetUnlockRecordFirstLvIds()
    self.m_displayHierarchy = self.m_displayHierarchy or {}
    self.m_displayHierarchy[self.m_filterType] = self.m_displayHierarchy[self.m_filterType] or {}
    local display = self.m_displayHierarchy[self.m_filterType]
    for _, firstLvId in pairs(unlockFirstLvIds) do
        local _, firstLvInfo = Tables.prtsFirstLv:TryGetValue(firstLvId)
        if firstLvInfo and firstLvInfo.categoryId == self.m_filterType then
            display[firstLvId] = display[firstLvId] or {id = firstLvId, unfold = false, recordIds = {}}
            if display[firstLvId].id == unfoldFirstLvId then
                display[firstLvId].unfold = true
            end
            --unfoldFirstLvId
            local allRecordIdsInFirstLv = self.m_prtsSystem:GetAllRecordIdsByFirstLvId(firstLvId)
            local l = display[firstLvId].recordIds
            if #l == 0 then
                for _, recordId in pairs(allRecordIdsInFirstLv) do
                    table.insert(l, recordId)
                end
            end
            table.sort(l, function(a, b)
                local _, recordInfoA = Tables.prtsRecord:TryGetValue(a)
                local _, recordInfoB = Tables.prtsRecord:TryGetValue(b)
                return recordInfoA.order < recordInfoB.order
            end)
        end
    end
    local firstLvIds = {}
    for firstLvId, _ in pairs(display) do
        table.insert(firstLvIds, firstLvId)
    end
    table.sort(firstLvIds, function(a, b)
        local _, firstLvInfoA = Tables.prtsFirstLv:TryGetValue(a)
        local _, firstLvInfoB = Tables.prtsFirstLv:TryGetValue(b)
        return firstLvInfoA.order < firstLvInfoB.order
    end)
    -- 默认选一个
    if self.m_recordIdOnCreate then
        self.m_selectedRecordId = self.m_recordIdOnCreate
    else
        if string.isEmpty(self.m_selectedRecordId) then
            for _, firstLvId in pairs(firstLvIds) do
                local unlockRecordIds = self.m_prtsSystem:GetUnlockRecordIdsByFirstLvId(firstLvId)
                if unlockRecordIds.Count > 0 then
                    self.m_selectedRecordId = unlockRecordIds[0]
                    display[firstLvId].unfold = true
                    break
                end
            end
        end
    end

    -- 刷新scrollList
    self.view.scrollList.getCellSize = function(csIdx)
        local luaIdx = LuaIndex(csIdx)
        if display[firstLvIds[luaIdx]].unfold then
            local c = #display[firstLvIds[luaIdx]].recordIds
            if c == 1 then
                -- 如果只有一个子prts, 直接显示在firstLv上
                c = c - 1
            else
                c = self.m_prtsSystem:GetUnlockRecordIdsByFirstLvId(firstLvIds[luaIdx]).Count
            end
            return 122 + c * 62
        else
            return 122
        end
    end
    self.view.scrollList.onUpdateCell:RemoveAllListeners()
    self.view.scrollList.onUpdateCell:AddListener(function(gameObject, csIdx)
        local luaIdx = LuaIndex(csIdx)
        local firstLvId = firstLvIds[luaIdx]
        local _, firstLvInfo = Tables.prtsFirstLv:TryGetValue(firstLvId)
        if firstLvInfo then
            local cell = self.m_getFirstLevelCellFunc(gameObject)
            -- first lv
            if #display[firstLvId].recordIds == 1 then
                --如果只有一个子prts, 则不显示层级结构
                local recordId = display[firstLvId].recordIds[1]
                cell.firstLevelNode.nameTxt.text = firstLvInfo.name
                cell.firstLevelNode.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_PRTS_ICON, firstLvInfo.icon)
                cell.firstLevelNode.arrow.gameObject:SetActive(false)
                cell.firstLevelNode.bg.onClick:RemoveAllListeners()
                cell.firstLevelNode.bg.onClick:AddListener(function()
                    if self.m_selectedRecordId ~= recordId then
                        local oldIdx = self.m_selectedRecordIdx
                        self.m_selectedRecordId = recordId
                        self.m_selectedRecordIdx = {csIdx, -1}
                        self:_RefreshRecordContent(recordId)
                        --self:_RefreshList()
                        self:_SelectRecord(oldIdx, self.m_selectedRecordIdx)
                    end
                end)
                local selected = recordId == self.m_selectedRecordId
                if selected then
                    self.m_selectedRecordIdx = {csIdx, -1}
                end
                cell.firstLevelNode.selectBG.gameObject:SetActive(selected)
                cell.recordCellCache = cell.recordCellCache or UIUtils.genCellCache(cell.recordCell)
                cell.firstLevelNode.redDot:InitRedDot("PRTSItem", recordId)
                cell.recordCellCache:Refresh(0, function(documentCell, documentCellLuaIdx) end)
            else
                cell.firstLevelNode.nameTxt.text = firstLvInfo.name
                cell.firstLevelNode.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_PRTS_ICON, firstLvInfo.icon)
                cell.firstLevelNode.arrow.gameObject:SetActive(true)
                local unlockRecordIds = self.m_prtsSystem:GetUnlockRecordIdsByFirstLvId(firstLvId)
                local unlockCount = unlockRecordIds.Count
                --if self.m_recordIdOnCreate then
                --    self.m_selectedRecordId = self.m_recordIdOnCreate
                --    self:_RefreshRecordContent(self.m_recordIdOnCreate)
                --elseif unlockCount > 0 then
                --    if string.isEmpty(self.m_selectedRecordId) then
                --        self.m_selectedRecordId = unlockRecordIds[0]
                --        display[firstLvId].unfold = true
                --        self:_RefreshRecordContent(unlockRecordIds[0])
                --    end
                --end
                local totalCount = #display[firstLvId].recordIds
                cell.firstLevelNode.bg.onClick:RemoveAllListeners()
                cell.firstLevelNode.bg.onClick:AddListener(function()
                    display[firstLvId].unfold = not display[firstLvId].unfold
                    self:_RefreshList()
                end)
                cell.firstLevelNode.selectBG.gameObject:SetActive(false)
                cell.firstLevelNode.redDot:InitRedDot("PRTSFirstLv", firstLvId)
                -- record cell
                cell.recordCellCache = cell.recordCellCache or UIUtils.genCellCache(cell.recordCell)
                if display[firstLvId].unfold then
                    cell.firstLevelNode.arrow.transform.localRotation = Quaternion.Euler(0, 0, 90)
                    cell.recordCellCache:Refresh(totalCount, function(recordCell, recordCellLuaIdx)
                        local recordId = display[firstLvId].recordIds[recordCellLuaIdx]
                        recordCell.redDot:InitRedDot("PRTSItem", recordId)
                        local selected = false
                        if unlockRecordIds:Contains(recordId) then
                            -- 解锁的Doc
                            recordCell.gameObject:SetActive(true)
                            recordCell.selectBtn.interactable = true
                            recordCell.selectBtn.onClick:RemoveAllListeners()
                            recordCell.selectBtn.onClick:AddListener(function()
                                if self.m_selectedRecordId ~= recordId then
                                    local oldIdx = self.m_selectedRecordIdx
                                    self.m_selectedRecordId = recordId
                                    self.m_selectedRecordIdx = {csIdx, recordCellLuaIdx}
                                    self:_RefreshRecordContent(recordId)
                                    --self:_RefreshList()
                                    self:_SelectRecord(oldIdx, self.m_selectedRecordIdx)
                                end
                            end)
                            if self.m_selectedRecordId == recordId then
                                selected = true
                            end
                            recordCell.lockBG.gameObject:SetActive(false)
                        else
                            -- 未解锁的Record
                            recordCell.gameObject:SetActive(false)
                            recordCell.selectBtn.interactable = false
                            recordCell.lockBG.gameObject:SetActive(true)
                        end
                        if selected then
                            self.m_selectedRecordIdx = {csIdx, recordCellLuaIdx}
                        end
                        recordCell.selectBG.gameObject:SetActive(selected)
                        --recordCell.numTxt.text = tostring(recordCellLuaIdx)
                        local _, recordInfo = Tables.prtsRecord:TryGetValue(recordId)
                        if recordInfo then
                            --local _, contentInfo = Tables.richContentTable:TryGetValue(recordInfo.contentId)
                            recordCell.nameTxt.text = recordInfo.name
                        end
                    end)
                else
                    cell.firstLevelNode.arrow.transform.localRotation = Quaternion.Euler(0, 0, -90)
                    cell.recordCellCache:Refresh(0, function(documentCell, documentCellLuaIdx) end)
                end
            end

        end
    end)
    self.view.scrollList:UpdateCount(#firstLvIds)

    self:_RefreshRecordContent(self.m_selectedRecordId)

end

---@param self PRTSRecordCtrl
---@param recordId string
---@return void
PRTSRecordCtrl._RefreshRecordContent = HL.Method(HL.String) << function(self, recordId)
    self.m_prtsSystem:MarkRead(recordId)
    if not string.isEmpty(recordId) then
        self.view.richContent.gameObject:SetActive(true)
        local _, recordInfo = Tables.prtsRecord:TryGetValue(self.m_selectedRecordId)
        if recordInfo then
            self.view.richContent:SetContentById(recordInfo.contentId)
        end
    else
        self.view.richContent.gameObject:SetActive(false)
    end
end

---@param self PRTSRecordCtrl
---@param oldIdx table
---@param newIdx table
---@return void
PRTSRecordCtrl._SelectRecord = HL.Method(HL.Table, HL.Table) << function(self, oldIdx, newIdx)
    local setSelect = function(idx, selected)
        if idx then
            local go = self.view.scrollList:Get(idx[1])
            if go then
                local e = self.m_getFirstLevelCellFunc(go)
                if e then
                    if idx[2] >= 1 then
                        local cell = e.recordCellCache:Get(idx[2])
                        if cell then
                            cell.selectBG.gameObject:SetActive(selected)
                        end
                    else
                        e.firstLevelNode.selectBG.gameObject:SetActive(selected)
                    end
                end
            end
        end
    end
    setSelect(oldIdx, false)
    setSelect(newIdx, true)
end



--PRTSRecordCtrl.OnShow = HL.Override() << function(self)
--end
--PRTSRecordCtrl.OnHide = HL.Override() << function(self)
--end
--PRTSRecordCtrl.OnClose = HL.Override() << function(self)
--end

--PRTSRecordCtrl.XXX = HL.Method() << function(self)
--end

HL.Commit(PRTSRecordCtrl)

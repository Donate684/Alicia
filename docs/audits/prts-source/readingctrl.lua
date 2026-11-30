local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.Reading
---@class ReadingCtrl:UICtrl
---@field s_messages table
---@field m_tabCells UIListCache
---@field m_selectIndex number
---@field m_readingData any
---@field m_readingDataList HL.Tables
---@field OnOpenReadingPanel fun(args:table)
---@field OnCreate fun(self:ReadingCtrl, arg:any)
---@field _OnTabClick fun(self:ReadingCtrl, index:number)
---@field RefreshTabSelect fun(cell:table, select:boolean)
---@field _RefreshContent fun(self:ReadingCtrl)
---@field OpenReading fun(self:ReadingCtrl, readingId:string)
ReadingCtrl = HL.Class('ReadingCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
ReadingCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.ON_OPEN_PRTS_READING_PANEL] = { 'OnOpenReadingPanel', false },
}

---@type UIListCache
ReadingCtrl.m_tabCells = HL.Field(HL.Forward("UIListCache"))

---@type number
ReadingCtrl.m_selectIndex = HL.Field(HL.Number) << -1

---@type any
ReadingCtrl.m_readingData = HL.Field(HL.Any)

---@type HL.Tables
ReadingCtrl.m_readingDataList = HL.Field(HL.Table)

---@param args table
---@return void
ReadingCtrl.OnOpenReadingPanel = HL.StaticMethod(HL.Table) << function(args)
    local readingId = unpack(args)
    local ctrl = ReadingCtrl.AutoOpen(PANEL_ID, {})
    ctrl:OpenReading(readingId)
end

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self ReadingCtrl
---@param arg any
---@return void
ReadingCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self.view.btnClose.onClick:RemoveAllListeners()
    self.view.btnClose.onClick:AddListener(function()
        self:PlayAnimationOutAndClose()
    end)

    self.m_tabCells = UIUtils.genCellCache(self.view.tabCell)
    self.m_readingData = nil
end

-----@param self ReadingCtrl
-----@return void
--ReadingCtrl.OnShow = HL.Override() << function(self)
--end
--ReadingCtrl.OnHide = HL.Override() << function(self)
--end
--ReadingCtrl.OnClose = HL.Override() << function(self)
--end

---@param self ReadingCtrl
---@param index number
---@return void
ReadingCtrl._OnTabClick = HL.Method(HL.Number) << function(self, index)
    if self.m_selectIndex ~= index then
        local oldCell = self.m_tabCells:GetItem(self.m_selectIndex)
        if oldCell then
            ReadingCtrl.RefreshTabSelect(oldCell, false)
        end
        local newCell = self.m_tabCells:GetItem(index)
        if newCell then
            ReadingCtrl.RefreshTabSelect(newCell, true)
        end

        local uniqId = self.m_readingDataList[index].uniqId
        if not string.isEmpty(uniqId) then
            if not GameInstance.player.prts.prtsTerminalContentSet:Contains(uniqId) then
                GameInstance.player.prts:PRTSTerminalRead(uniqId)
            end
        end

        self.m_selectIndex = index
        self:_RefreshContent()
    end
end

---@param cell table
---@param select boolean
---@return void
ReadingCtrl.RefreshTabSelect = HL.StaticMethod(HL.Table, HL.Boolean) << function(cell, select)
    cell.selected.gameObject:SetActive(select)
    cell.default.gameObject:SetActive(not select)
end

---@param self ReadingCtrl
---@return void
ReadingCtrl._RefreshContent = HL.Method() << function(self)
    local readingData = self.m_readingDataList[self.m_selectIndex]
    local contentId = readingData.contentId
    self.view.richContent:SetContentById(contentId)
end

---@param self ReadingCtrl
---@param readingId string
---@return void
ReadingCtrl.OpenReading = HL.Method(HL.String) << function(self, readingId)
    local readingData = Tables.prtsReading:GetValue(readingId)
    self.m_readingData = readingData
    local list = {}
    for order, singleData in pairs(readingData.list) do
        table.insert(list, singleData)
    end

    table.sort(list, Utils.genSortFunction({ "order" }, true))

    self.m_readingDataList = list

    self:_OnTabClick(1)

    self.m_tabCells:Refresh(#self.m_readingDataList, function(cell, luaIndex)
        local select = luaIndex == self.m_selectIndex
        local data = self.m_readingDataList[luaIndex]
        ReadingCtrl.RefreshTabSelect(cell, select)
        cell.defaultTitle.text = data.name
        cell.selectedTitle.text = data.name
        cell.defaultTxt.text = data.subtitle
        cell.selectedTxt.text = data.subtitle
        cell.redDot:InitRedDot("PRTSReading", data.uniqId)
        cell.button.onClick:RemoveAllListeners()
        cell.button.onClick:AddListener(function()
            self:_OnTabClick(luaIndex)
        end)
    end)
end

HL.Commit(ReadingCtrl)

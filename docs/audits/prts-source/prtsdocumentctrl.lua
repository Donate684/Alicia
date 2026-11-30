
local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.PRTSDocument
---@class PRTSDocumentCtrl:UICtrl
---@field s_messages table
---@field m_prtsSystem any
---@field m_displayHierarchy table
---@field m_selectedDocumentId string
---@field m_getFirstLevelCellFunc function
---@field m_initDocumentId any
---@field m_selectedDocumentIdx table
---@field OnShowDocument fun(args:any)
---@field OnCreate fun(self:PRTSDocumentCtrl, arg:any)
---@field _RefreshList fun(self:PRTSDocumentCtrl)
---@field _RefreshDocumentInfo fun(self:PRTSDocumentCtrl, documentId:string)
---@field _RefreshSelectedDocument fun(self:PRTSDocumentCtrl)
---@field _SelectDocument fun(self:PRTSDocumentCtrl, oldIdx:table, newIdx:table)
PRTSDocumentCtrl = HL.Class('PRTSDocumentCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
PRTSDocumentCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.SHOW_PRTS_DOCUMENT_PANEL] = { 'OnShowDocument', false },
    --[MessageConst.] = { '', true },
}

---@param args any
---@return void
PRTSDocumentCtrl.OnShowDocument = HL.StaticMethod(HL.Any) << function(args)
    local ctrl = UIManager:AutoOpen(PANEL_ID, args)
end

---@type any
PRTSDocumentCtrl.m_prtsSystem = HL.Field(HL.Any)

---@type table
PRTSDocumentCtrl.m_displayHierarchy = HL.Field(HL.Table)

---@type string
PRTSDocumentCtrl.m_selectedDocumentId = HL.Field(HL.String) << ""

---@type function
PRTSDocumentCtrl.m_getFirstLevelCellFunc = HL.Field(HL.Function)

---@type any
PRTSDocumentCtrl.m_initDocumentId = HL.Field(HL.Any)

---@type table
PRTSDocumentCtrl.m_selectedDocumentIdx = HL.Field(HL.Table)

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self PRTSDocumentCtrl
---@param arg any
---@return void
PRTSDocumentCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    -- closeBtn
    self.view.closeBtn.onClick:AddListener(function()
        self:PlayAnimationOutWithCallback(function()
            self:Close()
        end)
    end)

    self.m_getFirstLevelCellFunc = UIUtils.genCachedCellFunction(self.view.scrollList)

    self.m_prtsSystem = GameInstance.player.prts

    if arg then
        self.m_initDocumentId = unpack(arg)
    end
    self:_RefreshList()
    self.m_initDocumentId = nil
end

---@param self PRTSDocumentCtrl
---@return void
PRTSDocumentCtrl._RefreshList = HL.Method() << function(self)

    local selectFirstLvId = nil
    if self.m_initDocumentId then
        local _, documentInfo = Tables.prtsDocument:TryGetValue(self.m_initDocumentId)
        if documentInfo then
            selectFirstLvId = documentInfo.firstLvId
        end
    end

    self.m_displayHierarchy = self.m_displayHierarchy or {}
    local unlockFirstLvIds = self.m_prtsSystem:GetUnlockDocumentFirstLvIds()
    for _, firstLvId in pairs(unlockFirstLvIds) do
        self.m_displayHierarchy[firstLvId] = self.m_displayHierarchy[firstLvId]
            or {id = firstLvId, unfold = false, documentIds = {}}
        if self.m_displayHierarchy[firstLvId].id == selectFirstLvId then
            self.m_displayHierarchy[firstLvId].unfold = true
        end
        local allDocumentIdsInFirstLv = self.m_prtsSystem:GetAllDocumentIdsByFirstLvId(firstLvId)
        local l = self.m_displayHierarchy[firstLvId].documentIds
        if #l == 0 then
            for _, documentId in pairs(allDocumentIdsInFirstLv) do
                table.insert(l, documentId)
            end
        end
        table.sort(l, function(a, b)
            local _, docInfoA = Tables.prtsDocument:TryGetValue(a)
            local _, docInfoB = Tables.prtsDocument:TryGetValue(b)
            return docInfoA.order < docInfoB.order
        end)
    end
    local firstLvIds = {}
    for firstLvId, _ in pairs(self.m_displayHierarchy) do
        table.insert(firstLvIds, firstLvId)
    end
    table.sort(firstLvIds, function(a, b)
        local _, firstLvInfoA = Tables.prtsFirstLv:TryGetValue(a)
        local _, firstLvInfoB = Tables.prtsFirstLv:TryGetValue(b)
        return firstLvInfoA.order < firstLvInfoB.order
    end)
    -- 默认选一个
    if self.m_initDocumentId then
        self.m_selectedDocumentId = self.m_initDocumentId
    else
        if string.isEmpty(self.m_selectedDocumentId) then
            for _, firstLvId in pairs(firstLvIds) do
                local unlockDocumentIds = self.m_prtsSystem:GetUnlockDocumentIdsByFirstLvId(firstLvId)
                if unlockDocumentIds.Count > 0 then
                    self.m_selectedDocumentId = unlockDocumentIds[0]
                    self.m_displayHierarchy[firstLvId].unfold = true
                    break
                end
            end
        end
    end

    self.view.scrollList.getCellSize = function(csIdx)
        local luaIdx = LuaIndex(csIdx)
        if self.m_displayHierarchy[firstLvIds[luaIdx]].unfold then
            local count = #self.m_displayHierarchy[firstLvIds[luaIdx]].documentIds
            return 156 + count * 65
        else
            return 156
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
            cell.firstLevelNode.nameTxt.text = firstLvInfo.name
            cell.firstLevelNode.subNameTxt.text = firstLvInfo.subName
            cell.firstLevelNode.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_PRTS_ICON, firstLvInfo.icon)
            local unlockDocumentIds = self.m_prtsSystem:GetUnlockDocumentIdsByFirstLvId(firstLvId)
            local unlockCount = unlockDocumentIds.Count
            --if unlockCount > 0 then
            --    if string.isEmpty(self.m_selectedDocumentId) then
            --        self.m_selectedDocumentId = unlockDocumentIds[0]
            --    end
            --end
            local totalCount = #self.m_displayHierarchy[firstLvId].documentIds
            cell.firstLevelNode.unlockCountTxt.text = tostring(unlockCount)
            cell.firstLevelNode.totalCountTxt.text = "/" .. tostring(totalCount)
            local firstUnlockDocumentId
            if unlockCount > 0 then
                firstUnlockDocumentId = unlockDocumentIds[0]
            end
            cell.firstLevelNode.bg.onClick:RemoveAllListeners()
            cell.firstLevelNode.bg.onClick:AddListener(function()
                self.m_displayHierarchy[firstLvId].unfold = not self.m_displayHierarchy[firstLvId].unfold
                if self.m_displayHierarchy[firstLvId].unfold then
                    -- 默认选中第一个
                    if unlockCount > 0 then
                        self.m_selectedDocumentId = firstUnlockDocumentId
                    end
                end
                self:_RefreshList()
            end)
            -- document cell
            cell.documentCellCache = cell.documentCellCache or UIUtils.genCellCache(cell.documentCell)
            if self.m_displayHierarchy[firstLvId].unfold then
                cell.firstLevelNode.arrow.transform.localRotation = Quaternion.Euler(0, 0, 90)
                cell.documentCellCache:Refresh(totalCount, function(documentCell, documentCellLuaIdx)
                    local documentId = self.m_displayHierarchy[firstLvId].documentIds[documentCellLuaIdx]
                    --documentCell.selectBG.gameObject:SetActive(self.m_selectedDocumentId == documentId)
                    documentCell.redDot:InitRedDot("PRTSItem", documentId)
                    local selected = false
                    if unlockDocumentIds:Contains(documentId) then
                        -- 解锁的Doc
                        documentCell.selectBtn.interactable = true
                        documentCell.selectBtn.onClick:RemoveAllListeners()
                        documentCell.selectBtn.onClick:AddListener(function()
                            --self.m_prtsSystem:MarkRead(documentId)
                            if documentId ~= self.m_selectedDocumentId then
                                local oldSelectIdx = self.m_selectedDocumentIdx
                                self.m_selectedDocumentId = documentId
                                self.m_selectedDocumentIdx = {csIdx, documentCellLuaIdx}
                                --self:_RefreshList()
                                self:_SelectDocument(oldSelectIdx, self.m_selectedDocumentIdx)
                                self:_RefreshSelectedDocument()
                            end
                        end)
                        if self.m_selectedDocumentId == documentId then
                            selected = true
                        end
                        documentCell.lockBG.gameObject:SetActive(false)
                        local _, documentInfo = Tables.prtsDocument:TryGetValue(documentId)
                        if documentInfo then
                            documentCell.nameTxt.text = documentInfo.name
                        end
                    else
                        -- 未解锁的Doc
                        documentCell.selectBtn.interactable = false
                        documentCell.lockBG.gameObject:SetActive(true)
                        documentCell.lockBG.onClick:RemoveAllListeners()
                        documentCell.lockBG.onClick:AddListener(function()
                            self:Notify(MessageConst.SHOW_TOAST, Language.LUA_PRTS_LOCK)
                        end)
                        documentCell.nameTxt.text = Language.LUA_PRTS_DOCUMENT_LOCK
                    end
                    if selected then
                        self.m_selectedDocumentIdx = {csIdx, documentCellLuaIdx}
                    end
                    documentCell.selectBG.gameObject:SetActive(selected)
                    documentCell.numTxt.text = tostring(documentCellLuaIdx)

                end)
            else
                cell.firstLevelNode.arrow.transform.localRotation = Quaternion.Euler(0, 0, -90)
                cell.documentCellCache:Refresh(0, function(documentCell, documentCellLuaIdx) end)
            end
        end
    end)
    self.view.scrollList:UpdateCount(#firstLvIds)
    self:_RefreshSelectedDocument()
end

---@param self PRTSDocumentCtrl
---@param documentId string
---@return void
PRTSDocumentCtrl._RefreshDocumentInfo = HL.Method(HL.String) << function(self, documentId)
    self.m_prtsSystem:MarkRead(documentId)
    local _, documentInfo = Tables.prtsDocument:TryGetValue(documentId)
    if documentInfo then
        self.view.richContent:SetContentById(documentInfo.contentId)
    end
end

---@param self PRTSDocumentCtrl
---@return void
PRTSDocumentCtrl._RefreshSelectedDocument = HL.Method() << function(self)
    if not string.isEmpty(self.m_selectedDocumentId) then
        self.view.emptyNode.gameObject:SetActive(false)
        self.view.richContent.gameObject:SetActive(true)
        self:_RefreshDocumentInfo(self.m_selectedDocumentId)
    else
        self.view.emptyNode.gameObject:SetActive(true)
        self.view.richContent.gameObject:SetActive(false)
    end
end

---@param self PRTSDocumentCtrl
---@param oldIdx table
---@param newIdx table
---@return void
PRTSDocumentCtrl._SelectDocument = HL.Method(HL.Table, HL.Table) << function(self, oldIdx, newIdx)
    local setSelect = function(idx, select)
        if idx then
            local go = self.view.scrollList:Get(idx[1])
            if go then
                local e = self.m_getFirstLevelCellFunc(go)
                if e then
                    local cell = e.documentCellCache:Get(idx[2])
                    if cell then
                        cell.selectBG.gameObject:SetActive(select)
                    end
                end
            end
        end
    end
    setSelect(oldIdx, false)
    setSelect(newIdx, true)
end

--PRTSDocumentCtrl.OnShow = HL.Override() << function(self)
--end
--PRTSDocumentCtrl.OnHide = HL.Override() << function(self)
--end
--PRTSDocumentCtrl.OnClose = HL.Override() << function(self)
--end

--PRTSDocumentCtrl.XXX = HL.Method() << function(self)
--end

HL.Commit(PRTSDocumentCtrl)

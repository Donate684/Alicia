
local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local FactoryGlobalUnlockIndex = FacCoreNS.FactoryGlobalUnlockIndex
local MinerOutputMode = FacCoreNS.MinerOutputMode
local PANEL_ID = PanelId.FacMiner
---@class FacMinerCtrl:UICtrl
---@field s_messages table
---@field m_nodeId any
---@field m_uiInfo CS.Beyond.Gameplay.RemoteFactory.BuildingUIInfo_Collector
---@field m_hasDroneMode boolean
---@field OnCreate fun(self:FacMinerCtrl, arg:any)
---@field _InitProcessInfo fun(self:FacMinerCtrl)
---@field _isOriginiumOre fun(self:FacMinerCtrl):boolean
---@field _isNotOriginiumOre fun(self:FacMinerCtrl):boolean
---@field _ChangeBeltMode fun(self:FacMinerCtrl, isBeltMode:boolean)
---@field _RefreshModeNodes fun(self:FacMinerCtrl, isBeltMode:boolean)
---@field _OnStateChanged fun(self:FacMinerCtrl, state:number)
---@field _UpdateMiningPercent fun(self:FacMinerCtrl)
FacMinerCtrl = HL.Class('FacMinerCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数
---@type table
FacMinerCtrl.s_messages = HL.StaticField(HL.Table) << {
}


---@type any
FacMinerCtrl.m_nodeId = HL.Field(HL.Any)

---@type CS.Beyond.Gameplay.RemoteFactory.BuildingUIInfo_Collector
FacMinerCtrl.m_uiInfo = HL.Field(CS.Beyond.Gameplay.RemoteFactory.BuildingUIInfo_Collector)

---@type boolean
FacMinerCtrl.m_hasDroneMode = HL.Field(HL.Boolean) << false


-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self FacMinerCtrl
---@param arg any
---@return void
FacMinerCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self.m_uiInfo = arg.uiInfo
    local nodeId = self.m_uiInfo.nodeId
    self.m_nodeId = nodeId
    local buildingId = self.m_uiInfo.buildingId

    self.view.buildingCommon:InitBuildingCommon(self.m_uiInfo, {
        onStateChanged = function(state)
            self:_OnStateChanged(state)
        end
    })

    self.view.storageArea:InitStorageArea()

    local minerData = FactoryTable.minerData[buildingId]
    self.m_hasDroneMode = minerData.hasDroneMode
    local isBeltMode = not self.m_uiInfo.cacheTransport.inUse
    self.view.beltToggle.gameObject:SetActive(self.m_hasDroneMode)
    self.view.beltToggle.isOn = isBeltMode
    self.view.beltToggle.onValueChanged:AddListener(function(isOn)
        self:_ChangeBeltMode(isOn)
    end)
    self:_RefreshModeNodes(isBeltMode)

    local efficiency = self.m_uiInfo.speedPercentage
    self.view.efficiency.efficiencyText.text = tostring(efficiency)
    self.view.efficiencyShadow.efficiencyText.text = tostring(efficiency)

    self.view.mineItem:InitItem({id = self.m_uiInfo.collectingItemId, count = 1}, true)

    self:_InitProcessInfo()

    if self.m_uiInfo.cache then
        self.view.outcomeCacheRepo:InitMachineCacheRepo(self.m_uiInfo.cache, nil, false, 1, true)
        self:BindInputPlayerAction("fac_quick_move_cache_content", function()
            AudioAdapter.PostEvent("au_ui_cursor_hover") -- 临时的
            self.view.outcomeCacheRepo:QuickMoveContent(0)
        end)
    end

    local buildingData = FactoryTable.buildingData:GetValue(buildingId)
    self.view.decoCostPower.gameObject:SetActive(buildingData.powerConsume > 0)
    self.view.decoCostNoPower.gameObject:SetActive(buildingData.powerConsume == 0)

    self.view.formulaNode:InitFormulaNode(self.m_uiInfo.buildingId)
end

---@param self FacMinerCtrl
---@return void
FacMinerCtrl._InitProcessInfo = HL.Method() << function(self)
    local frameRate = LogicFrameRate
    local totalProgress = self.m_uiInfo.totalProgress
    local time = totalProgress / (self.m_uiInfo.collector.progressIncreasePerMS * 1000)
    local skillBroad = self.m_uiInfo.skillBoard
    local colorstr = ""
    if skillBroad then
        if self:_isOriginiumOre() then
            if skillBroad.minerOrgDeltaScale > 0 then
                colorstr = UIConst.FAC_BUILDING_BUFF_COLOR_STR
            elseif skillBroad.minerOrgDeltaScale < 0 then
                colorstr = UIConst.FAC_BUILDING_DEBUFF_COLOR_STR
            end
        elseif self:_isNotOriginiumOre() then
            if skillBroad.minerUorgDeltaScale > 0 then
                colorstr = UIConst.FAC_BUILDING_BUFF_COLOR_STR
            elseif skillBroad.minerUorgDeltaScale < 0 then
                colorstr = UIConst.FAC_BUILDING_DEBUFF_COLOR_STR
            end
        end
    end
    if string.isEmpty(colorstr) then
        self.view.facProgressNode:InitFacProgressNode(time, totalProgress)
    else
        self.view.facProgressNode:InitFacProgressNode(time, totalProgress, colorstr)
    end
    self:_UpdateMiningPercent()

    self:_StartCoroutine(function()
        while true do
            coroutine.step()
            self:_UpdateMiningPercent()
        end
    end)
end

---@param self FacMinerCtrl
---@return boolean
FacMinerCtrl._isOriginiumOre = HL.Method().Return(HL.Boolean) << function(self)
    return GameInstance.player.facCharacterSystem:IsOriginiumOre(self.m_uiInfo.collectingItemId)
end

---@param self FacMinerCtrl
---@return boolean
FacMinerCtrl._isNotOriginiumOre = HL.Method().Return(HL.Boolean) << function(self)
    return GameInstance.player.facCharacterSystem:IsNotOriginiumOre(self.m_uiInfo.collectingItemId)
end


---@param self FacMinerCtrl
---@param isBeltMode boolean
---@return void
FacMinerCtrl._ChangeBeltMode = HL.Method(HL.Boolean) << function(self, isBeltMode)
    self.m_uiInfo.sender:Message_OpCacheTransportEnable(FactoryUtils.getCurRegionName(), self.m_uiInfo.cacheTransport.componentId, not isBeltMode)
end

---@param self FacMinerCtrl
---@param isBeltMode boolean
---@return void
FacMinerCtrl._RefreshModeNodes = HL.Method(HL.Boolean) << function(self, isBeltMode)
    self.view.outcomeCacheRepo:ToggleWirelessMode(not isBeltMode)
end

---@param self FacMinerCtrl
---@param state number
---@return void
FacMinerCtrl._OnStateChanged = HL.Method(HL.Number) << function(self, state)
    local isBlocked = state == FacConst.FAC_BUILDING_STATE_TYPE.Blocked
    self.view.outcomeCacheRepo:ToggleBlockState(isBlocked)
end

---@param self FacMinerCtrl
---@return void
FacMinerCtrl._UpdateMiningPercent = HL.Method() << function(self)
    self.view.facProgressNode:UpdateProgress(self.m_uiInfo.currentProgress)

    local cacheTransport = self.m_uiInfo.cacheTransport
    self:_RefreshModeNodes(not cacheTransport.inUse)

    local state = FactoryUtils.getBuildingStateType(self.m_uiInfo.nodeId)
    if cacheTransport.inUse then
        local cdTime = 0
        if cacheTransport.progressIncreaseMS > 0 then
            cdTime = (cacheTransport.totalProgress - cacheTransport.currentProgress) / cacheTransport.progressIncreaseMS / 1000
        end

        self.view.outcomeCacheRepo:FreshCacheState(
            state, --工作状态
            cdTime,
            cacheTransport.currentProgress / cacheTransport.totalProgress)
    end
end

HL.Commit(FacMinerCtrl)

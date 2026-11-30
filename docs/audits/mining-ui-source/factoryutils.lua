function curPowerIsEnough()
    return not getCurRegionPowerInfo().IsStopByPower
end

-- 不耗电也需要接入电网的建筑
local NEED_LINK_POWER_BUILDING_TYPES = {
    [GEnums.FacBuildingType.PowerStation] = true,
    [GEnums.FacBuildingType.PowerPole] = true,
    [GEnums.FacBuildingType.Loader] = true,
    [GEnums.FacBuildingType.Unloader] = true,
    [GEnums.FacBuildingType.PowerPort] = true,
    [GEnums.FacBuildingType.PowerGate] = true,

}
function getBuildingStateType(nodeId)
    local node = getBuildingNodeHandler(nodeId).msg
    if node.IsDeactive then
        return FacConst.FAC_BUILDING_STATE_TYPE.Closed
    end

    local data = FactoryTable.buildingData[node.TemplateId]
    local needConsumePower = data.powerConsume > 0
    --[[
        1、电杆、发电机、供货和取货入口不耗电，但需要接入电网
        2、0耗电的建筑，不需要接入电网就可以工作
        3、非0耗电的建筑，需要接入电网
    ]]
    local needLinkPower = needConsumePower or NEED_LINK_POWER_BUILDING_TYPES[data.type]

    --SpBuilding
    local spBuilding = GameInstance.player.facSpMachineSystem:GetNode(nodeId)
    if spBuilding and spBuilding:IsIdle() then
        return FacConst.FAC_BUILDING_STATE_TYPE.Idle
    end

    -- Power
    if needLinkPower then
        local powerCptInfo = getTargetCpt(node, FacConst.USE_POWER_CPTS)
        if powerCptInfo then
            local name, pos = unpack(powerCptInfo)
            local _, cptId = node.ComponentPos:TryGetValue(pos)
            local cpt = getBuildingComponentHandler(cptId).msg[name]
            if not cpt.InPower then
                return FacConst.FAC_BUILDING_STATE_TYPE.NotLinkPower
            end
            if needConsumePower and not curPowerIsEnough() then
                return FacConst.FAC_BUILDING_STATE_TYPE.NoPower
            end
        end
    end

    -- Block State
    local blockCptInfo = getTargetCpt(node, FacConst.CAN_BLOCK_CPTS)
    if blockCptInfo then
        local name, pos = unpack(blockCptInfo)
        local _, cptId = node.ComponentPos:TryGetValue(pos)
        local cpt = getBuildingComponentHandler(cptId).msg[name]
        if cpt.InBlock then
            return FacConst.FAC_BUILDING_STATE_TYPE.Blocked
        end
    end

    -- Working State
    local nodeType = node.NodeType
    if nodeType == GEnums.FCNodeType.Producer:GetHashCode() then
        local _, cptId = node.ComponentPos:TryGetValue(GEnums.FCComponentPos.Producer:GetHashCode())
        local cpt = getBuildingComponentHandler(cptId).msg.Producer
        if string.isEmpty(cpt.FormulaId) then
            return FacConst.FAC_BUILDING_STATE_TYPE.Idle
        end
    elseif nodeType == GEnums.FCNodeType.BurnPower:GetHashCode() then
        local _, cptId = node.ComponentPos:TryGetValue(GEnums.FCComponentPos.BurnPower:GetHashCode())
        local cpt = getBuildingComponentHandler(cptId).msg.BurnPower
        if string.isEmpty(cpt.CurrentBurnItemId) then
            return FacConst.FAC_BUILDING_STATE_TYPE.Idle
        end
    end

    return FacConst.FAC_BUILDING_STATE_TYPE.Normal
end

local findCptCache = {}
function getTargetCpt(syncNode, targetCpts, findAll)
    local cache = findCptCache[targetCpts]
    if not cache then
        cache = {}
        findCptCache[targetCpts] = cache
    end
    local buildingId = syncNode.TemplateId
    local targetCptInfo = cache[buildingId]
    if targetCptInfo ~= nil then
        return targetCptInfo -- false or { cptName, cptPosValue }
    end

    if findAll then
        targetCptInfo = {}
    end
    for cptPosValue, cptName in pairs(targetCpts) do
        local succ, _ = syncNode.ComponentPos:TryGetValue(cptPosValue)
        if succ then
            if not findAll then
                targetCptInfo = { cptName, cptPosValue }
                cache[buildingId] = targetCptInfo
                return targetCptInfo
            else
                table.insert(targetCptInfo, { cptName, cptPosValue })
            end
        end
    end
    if findAll and #targetCptInfo > 0 then
        cache[buildingId] = targetCptInfo
        return targetCptInfo
    else
        cache[buildingId] = false
        return false
    end
end

function getCraftNeedTime(craftData)
    local machineCrafterData = FactoryTable.machineCrafterData:GetValue(craftData.machineId)
    return craftData.totalProgress / LogicFrameRate / machineCrafterData.speed
end

function getCurHub()
    return GameInstance.player.facSpMachineSystem:GetCurHubNodId()
end

function getPowerText(power, isEnergy)
    local unit = isEnergy and Language.LUA_FAC_POWER_UNIT or Language.LUA_FAC_MACHINE_CONSUME_POWER_UNIT
    return UIUtils.getNumString(power) .. unit
end

function getBuildingStateIconName(nodeId, state)
    state = state or getBuildingStateType(nodeId)
    return UIConst.UI_SPRITE_FAC_BUILDING_COMMON, FacConst.FAC_BUILDING_STATE_TO_SPRITE[state]
end

function getItemProductivityPerMinus(itemId)
    return 0
    -- local statisticSystem = FactoryModule.statisticSystem
    -- local productivity = statisticSystem:GetRecentProductivityOfItem(itemId, LogicFrameRate * 60) -- 每分钟的产率
    -- return productivity
end

function isBuilding(itemId)
    if string.isEmpty(itemId) then
        return false
    end

    local valid, data = FactoryTable.buildingItemData:TryGetValue(itemId)
    return valid, valid and data.buildingId or nil
end


-- 因为现在 Data 里的一些 struct 和工厂逻辑再用的是两个一模一样的类
-- 比如 RectIntData
-- 所以从 Data 里拿到的数据要转换成工厂里用的，
-- 但是这两个可能在后面会变成一个类，所以这个代码后面应该会干掉
function logicStruct(struct)
    if not struct then
        return
    end

    local structType = Cfg.GetType(struct)
    if structType == Cfg.Types.RectIntData then
        return FacCoreNS.RectIntData(struct.x, struct.y, struct.width, struct.height)
    elseif structType == Cfg.Types.Vector2IntData then
        return FacCoreNS.Vector2IntData(struct.x, struct.y)
    end
end

-- TODO 这个状态应该存到Phase里 or 某个Manager里？
function isInBuildMode()
    local opened, ctrl = UIManager:IsOpen(PanelId.FacBuildMode)
    if opened then
        return ctrl.m_mode ~= FacConst.FAC_BUILD_MODE.Normal, ctrl.m_buildingNodeId ~= nil
    else
        return false
    end
end

function getGridCargo(gridPos)
    -- TODO
    return
end

function getCurRegionName()
    return GameInstance.remoteFactoryManager.currentRegionName
end

---@return CS.Beyond.Gameplay.RemoteFactory.NodeHandler
function getBuildingNodeHandler(nodeId)
    return CSFactoryUtil.GetNodeHandlerByNodeId(nodeId)
end

---@return CS.Beyond.Gameplay.RemoteFactory.ComponentHandler
function getBuildingComponentHandler(componentId)
    return CSFactoryUtil.GetComponentHandlerByComponentId(componentId)
end

function getBuildingComponentHandlerAtPos(syncNode, cptPos)
    local succ, cptId = syncNode.ComponentPos:TryGetValue(cptPos:GetHashCode())
    if succ then
        return getBuildingComponentHandler(cptId)
    end
    return nil
end

function delBuilding(nodeId, onComplete, noConfirm)
    --if not PlayerDataUtil.IsSystemUnlocked(GEnums.SystemType.DelBuilding) then
    --    Notify(MessageConst.SHOW_TOAST, Language.LUA_DELETE_BUILDING_FAILED)
    --    return
    --end

    local clearAct
    if not noConfirm then
        local rootCpt = GameInstance.remoteFactoryManager.gameWorldAgent:QueryRemoteFactoryRootComponent(nodeId)
        if rootCpt then
            local trans = rootCpt.entity.modelCom.model.transform
            local buildingEntity = trans:GetComponent("BuildingEntity")
            buildingEntity:SetHighLight(true)
            clearAct = function()
                buildingEntity:RecoverMaterial()
            end
        end
    end

    local delBuildingAct = function()
        if clearAct then
            clearAct()
        end
        GameInstance.player.remoteFactory.core:Message_OpDismantle(nodeId, function()
            if onComplete then
                onComplete()
            end
        end)
    end

    if noConfirm then
        delBuildingAct()
    else
        Notify(MessageConst.SHOW_POP_UP, {
            content = Language.LUA_FAC_ASK_DELETE_BUILDING,
            hideBlur = true,
            onCancel = clearAct,
            onConfirm = delBuildingAct,
        })
    end
end

function getItemBuildingData(itemId)
    local succ, buildingItemData = FactoryTable.buildingItemData:TryGetValue(itemId)
    if not succ then
        return
    end
    local buildingData = FactoryTable.buildingData:GetValue(buildingItemData.buildingId)
    return buildingData
end

function getItemBuildingId(itemId)
    local succ, buildingItemData = FactoryTable.buildingItemData:TryGetValue(itemId)
    if not succ then
        return
    end
    return buildingItemData.buildingId
end

function getBuildingItemData(buildingId)
    local buildingItemData = FactoryTable.buildingItemReverseData:GetValue(buildingId)
    local itemData = Tables.item.itemTable:GetValue(buildingItemData.itemId)
    return itemData
end

function getBuildingItemId(buildingId)
    local buildingItemData = FactoryTable.buildingItemReverseData:GetValue(buildingId)
    return buildingItemData.itemId
end

function getCurBuildingConsumePower(nodeId)
    local node = getBuildingNodeHandler(nodeId).msg
    local powerCost = getBuildingConsumePower(node.TemplateId)
    local powerCptInfo = getTargetCpt(node, FacConst.USE_POWER_CPTS)
    if powerCptInfo then
        local name, pos = unpack(powerCptInfo)
        local _, cptId = node.ComponentPos:TryGetValue(pos)
        local cpt = getBuildingComponentHandler(cptId).msg[name]
        if cpt.PowerCost then
            powerCost = cpt.PowerCost
        end
    end
    return powerCost
end

function getBuildingConsumePower(buildingId)
    local data = FactoryTable.buildingData:GetValue(buildingId)
    return data.powerConsume
end

-- 获取该道具可合成的其他道具ID
function getItemOutputItemIds(itemId, ignoreUnlock)
    local outcomeIds = {}
    local facCore = GameInstance.player.remoteFactory.core

    do
        -- Machine Crafter
        local hasCraft, craftIds = FactoryTable.itemAsMachineCrafterIncomeTable:TryGetValue(itemId)
        if hasCraft then
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                    local craftData = FactoryTable.machineCraftData:GetValue(craftId)
                    local itemBundleGroupList = craftData.outcomes
                    for _, group in pairs(itemBundleGroupList) do
                        for _, bundle in pairs(group.group) do
                            outcomeIds[bundle.id] = true
                        end
                    end
                end
            end
        end
    end

    do
        -- Workshop
        local hasCraft, craftIds = FactoryTable.itemAsWorkshopIncomeTable:TryGetValue(itemId)
        if hasCraft then
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                    local craftData = FactoryTable.workshopCraftData:GetValue(craftId)
                    for _, bundle in pairs(craftData.outcomes) do
                        outcomeIds[bundle.id] = true
                    end
                end
            end
        end
    end

    do
        -- Manufact
        local hasCraft, craftIds = FactoryTable.itemAsManufactIncomeTable:TryGetValue(itemId)
        if hasCraft then
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                    local craftData = FactoryTable.manufactCraftData:GetValue(craftId)
                    for _, bundle in pairs(craftData.outcomes) do
                        outcomeIds[bundle.id] = true
                    end
                end
            end
        end
    end

    if not next(outcomeIds) then
        return
    end

    local outcomeIdList = {}
    for id, _ in pairs(outcomeIds) do
        table.insert(outcomeIdList, id)
    end
    return outcomeIdList
end

-- 获取以itemId的道具为输入的配方信息
function getItemAsInputRecipeIds(itemId, ignoreUnlock)
    local recipeIds = {}
    local canCraft = false

    do
        -- Machine Crafter
        local hasCraft, craftIds = FactoryTable.itemAsMachineCrafterIncomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                -- TODO 因为现在还没做连锁解锁，所以配方机是自动解锁所有的，后面加了可能接口不会再是 facSpMachineSystem:IsCraftUnlocked
                --if ignoreUnlock or GameInstance.player.facSpMachineSystem:IsCraftUnlocked(craftId) then
                table.insert(recipeIds, parseMachineCraftData(craftId))
                --end
            end
        end
    end

    do
        -- Workshop
        local hasCraft, craftIds = FactoryTable.itemAsWorkshopIncomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or GameInstance.player.facSpMachineSystem:IsCraftUnlocked(craftId) then
                    table.insert(recipeIds, parseWorkshopCraftData(craftId, true))
                end
            end
        end
    end

    do
        -- Manufact
        local hasCraft, craftIds = FactoryTable.itemAsManufactIncomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or GameInstance.player.facSpMachineSystem:IsCraftUnlocked(craftId) then
                    table.insert(recipeIds, parseManufactCraftData(craftId, true))
                end
            end
        end
    end

    do
        -- Manual Craft
        local manualCraftIdList = {}
        for k, v in pairs(FactoryTable.manualCraftData) do
            for i = 0, v.ingredients.Count - 1 do
                local ingredientItemId = v.ingredients[i].id
                if v.ingredients[i].id == itemId then
                    table.insert(manualCraftIdList, k)
                    break
                end
            end
        end
        if #manualCraftIdList > 0 then
            canCraft = true
            for _, craftId in pairs(manualCraftIdList) do
                if ignoreUnlock or GameInstance.player.facSpMachineSystem:IsCraftUnlocked(craftId) then
                    table.insert(recipeIds, parseManualCraftData(craftId, true))
                end
            end
        end

    end

    return recipeIds, canCraft
end

-- 获取某个建筑的可生产配方
function getBuildingCrafts(buildingId, ignoreUnlock, justId)
    local bData = FactoryTable.buildingData:GetValue(buildingId)
    local bType = bData.type
    local crafts = {}
    local facCore = GameInstance.player.remoteFactory.core
    local inventory = GameInstance.player.inventory

    if bType == GEnums.FacBuildingType.PowerStation then
        local powerStationData = FactoryTable.powerStationData:GetValue(buildingId)
        for fuelId, fuelData in pairs(FactoryTable.fuelItemData) do
            if ignoreUnlock or inventory:IsItemFound(fuelId) then
                if justId then
                    table.insert(crafts, fuelId)
                else
                    local info = {
                        incomes = { { id = fuelId, count = 1 } },
                        time = Tables.factoryConst.tickBasedTotalProgress / powerStationData.burnSpeed / LogicFrameRate,
                        outcomeText = string.format(Language.FUEL_OUTCOME_TEXT_FORMAT, powerStationData.powerProvide),
                        buildingId = buildingId,
                        craftId = fuelId,
                    }
                    table.insert(crafts, info)
                end
            end
        end
    elseif bType == GEnums.FacBuildingType.Workshop then
        local validGroups = FactoryTable.specialCraftGroupData:GetValue(buildingId).recipeGroupIdGroup
        for craftId, data in pairs(FactoryTable.workshopCraftData) do
            if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                local isValid -- TODO 用后处理，不要在遍历了
                for _, groupId in pairs(validGroups) do
                    if lume.find(data.belongingGroupIds, groupId) then
                        isValid = true
                        break
                    end
                end
                if isValid then
                    if justId then
                        table.insert(crafts, craftId)
                    else
                        local info = parseWorkshopCraftData(craftId)
                        info.buildingId = buildingId
                        table.insert(crafts, info)
                    end
                end
            end
        end
    elseif bType == GEnums.FacBuildingType.Manufact then
        for craftId, data in pairs(FactoryTable.manufactCraftData) do
            if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                if justId then
                    table.insert(crafts, craftId)
                else
                    local info = parseManufactCraftData(craftId)
                    info.buildingId = buildingId
                    table.insert(crafts, info)
                end
            end
        end
    elseif bType == GEnums.FacBuildingType.Miner then
        if ignoreUnlock or inventory:IsItemFound(getBuildingItemId(buildingId)) then
            local minerData = FactoryTable.minerData:GetValue(buildingId)
            for _, mineId in pairs(minerData.mineable) do
                if justId then
                    table.insert(crafts, mineId)
                else
                    local incomesId = "item_minepoint"..string.sub(mineId, string.find(mineId, "_"), -1)
                    local info = {
                        time = Tables.factoryConst.tickBasedTotalProgress / minerData.speed / LogicFrameRate,
                        incomes = { { id = incomesId, count = 1 } },
                        outcomes = { { id = mineId, count = 1 } },
                        buildingId = buildingId,
                        craftId = mineId,
                    }
                    table.insert(crafts, info)
                end
            end
        end
    elseif bType == GEnums.FacBuildingType.MachineCrafter then
        local machineCrafterData = FactoryTable.machineCrafterData:GetValue(buildingId)
        for _, craftId in pairs(machineCrafterData.craftList) do
            if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                if justId then
                    table.insert(crafts, craftId)
                else
                    table.insert(crafts, parseMachineCraftData(craftId))
                end
            end
        end
    end

    return crafts
end

-- 获取合成该道具的配方信息
function getItemCrafts(itemId, ignoreUnlock)
    local crafts = {}
    local canCraft = false

    local facCore = GameInstance.player.remoteFactory.core
    local inventory = GameInstance.player.inventory

    do
        -- Machine Crafter
        local hasCraft, craftIds = FactoryTable.itemAsMachineCrafterOutcomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                    table.insert(crafts, parseMachineCraftData(craftId))
                end
            end
        end
    end

    do
        -- Workshop
        local hasCraft, craftIds = FactoryTable.itemAsWorkshopOutcomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                    table.insert(crafts, parseWorkshopCraftData(craftId, true))
                end
            end
        end
    end

    do
        -- Manufact
        local hasCraft, craftIds = FactoryTable.itemAsManufactOutcomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                if ignoreUnlock or facCore:IsFormulaVisible(craftId) then
                    table.insert(crafts, parseManufactCraftData(craftId, true))
                end
            end
        end
    end

    do
        -- Manual Craft
        local hasCraft, craftIds = FactoryTable.itemAsManualCraftOutcomeTable:TryGetValue(itemId)
        if hasCraft then
            canCraft = true
            for _, craftId in pairs(craftIds.list) do
                table.insert(crafts, parseManualCraftData(craftId, true))
            end
        end

    end

    do
        -- Miner
        for buildingId, minerData in pairs(FactoryTable.minerData) do
            local buildingItemId = getBuildingItemId(buildingId)
            local isUnlock = inventory:IsItemFound(buildingItemId)
            if Cfg.Contains(minerData.mineable, itemId) then
                if ignoreUnlock or isUnlock then
                    canCraft = true
                    local info = {
                        time = Tables.factoryConst.tickBasedTotalProgress / minerData.speed / LogicFrameRate,
                        outcomes = { { id = itemId, count = 1 } },
                        buildingId = buildingId,
                        craftId = itemId,
                        isUnlock = isUnlock,
                    }
                    table.insert(crafts, info)
                end
            end
        end
    end

    return crafts, canCraft
end

function parseMachineCraftData(craftId)
    local craftData = FactoryTable.machineCraftData:GetValue(craftId)
    local machineCrafterData = FactoryTable.machineCrafterData:GetValue(craftData.machineId)

    local info = {
        incomes = {},
        time = craftData.totalProgress / machineCrafterData.speed / LogicFrameRate,
        outcomes = {},
        buildingId = craftData.machineId,
        craftId = craftId,
        isUnlock = GameInstance.player.remoteFactory.core:IsFormulaVisible(craftId),
    }
    for _, itemBundleGroup in pairs(craftData.ingredients) do
        for _, itemBundle in pairs(itemBundleGroup.group) do
            table.insert(info.incomes, { id = itemBundle.id, count = itemBundle.count })
        end
    end
    for _, itemBundleGroup in pairs(craftData.outcomes) do
        for _, itemBundle in pairs(itemBundleGroup.group) do
            table.insert(info.outcomes, { id = itemBundle.id, count = itemBundle.count })
        end
    end

    return info
end

function parseWorkshopCraftData(craftId, findBuilding)
    local craftData = FactoryTable.workshopCraftData:GetValue(craftId)
    local info = {
        incomes = {},
        outcomes = {},
        craftId = craftId,
        isUnlock = GameInstance.player.remoteFactory.core:IsFormulaVisible(craftId),
    }
    for _, itemBundle in pairs(craftData.ingredients) do
        table.insert(info.incomes, { id = itemBundle.id, count = itemBundle.count })
    end
    for _, itemBundle in pairs(craftData.outcomes) do
        table.insert(info.outcomes, { id = itemBundle.id, count = itemBundle.count })
    end
    if findBuilding then
        for _, groupId in pairs(craftData.belongingGroupIds) do
            for _, v in pairs(FactoryTable.specialCraftGroupData) do
                if lume.find(v.recipeGroupIdGroup, groupId) then
                    info.buildingId = v.machineId
                    return info
                end
            end
        end
    end
    return info
end

function parseManualCraftData(craftId, findBuilding)
    local craftData = FactoryTable.manualCraftData:GetValue(craftId)
    local info = {
        incomes = {},
        outcomes = {},
        craftId = craftId,
        isUnlock = GameInstance.player.remoteFactory.core:IsFormulaVisible(craftId)
    }
    for _, itemBundle in pairs(craftData.ingredients) do
        table.insert(info.incomes, { id = itemBundle.id, count = itemBundle.count })
    end
    for _, itemBundle in pairs(craftData.outcomes) do
        table.insert(info.outcomes, { id = itemBundle.id, count = itemBundle.count })
    end
    return info
end

function parseManufactCraftData(craftId, findBuilding)
    local craftData = FactoryTable.manufactCraftData:GetValue(craftId)
    local info = {
        incomes = {},
        outcomes = {},
        craftId = craftId,
        buildingId = FacConst.SP_BUILDING_IDS[GEnums.FacBuildingType.Manufact],
        isUnlock = GameInstance.player.remoteFactory.core:IsFormulaVisible(craftId),
        usableLevel = craftData.usableLevel
    }
    for _, itemBundle in pairs(craftData.ingredients) do
        table.insert(info.incomes, { id = itemBundle.id, count = itemBundle.count })
    end
    local itemBundle = craftData.outcome
    table.insert(info.outcomes, { id = itemBundle.id, count = itemBundle.count })
    if findBuilding then
        info.buildingId = FacConst.SP_BUILDING_IDS[GEnums.FacBuildingType.Manufact]
    end
    return info
end

function isSpecialBuilding(buildingId)
    local buildingData = FactoryTable.buildingData:GetValue(buildingId)
    local isSpBuilding = lume.find(FacConst.SP_BUILDING_TYPES, buildingData.type) ~= nil
    return isSpBuilding
end

function isInTopView()
    local ctrl = UIManager.cfgs.FacMainLeft.ctrl
    return ctrl and ctrl.m_inTopView or false
end

function isCraftPinned(craftType, craftId)
    -- TODO
    return false
end

function isBuildingPinned(nodeId)
    -- TODO
    return false
end

function canPlaceBuildingOnCurRegion(buildingId)
    local isInMainRegion = GameInstance.remoteFactoryManager:IsPlayerPositionInMainRegion()
    if isInMainRegion then
        return true
    end
    local buildingData = FactoryTable.buildingData:GetValue(buildingId)
    return not buildingData.onlyShowOnMain
end

---@return CS.Proto.SCD_FACTORY_SYNC_REGION
function getCurRegionInfo()
    return GameInstance.remoteFactoryManager.curRegion
end

---@return CS.Proto.SCD_FACTORY_SYNC_BLACKBOARD_POWER
function getCurRegionPowerInfo()
    return getCurRegionInfo().Blackboard.Power
end

function getMedicProgress(nodeId)
    return GameInstance.remoteFactoryManager.medicalTowerManager:GetCurrentProgress(nodeId)
end

-- return succ, targetNodeId, targetBuildingCpt
function findNearestBuilding(buildingId)
    return CS.Beyond.Gameplay.RemoteFactory.RemoteFactoryUtil.FindNearestBuilding(buildingId)
end

---@type CS.Beyond.Gameplay.RemoteFactory.SceneHandler
function getCurSceneHandler()
    return CSFactoryUtil.GetSceneHandler()
end

function isPlayerOutOfRangeManual()
    local level = PhaseManager.m_phaseSet[PhaseId.Level]
    if not level then
        return true
    end
    return level.isPlayerOutOfRangeManual
end

function isPlayerAtLockedDivision()
    local level = PhaseManager.m_phaseSet[PhaseId.Level]
    if not level then
        return true
    end
    return level.isPlayerAtLockedDivision
end

function canPlayerEnterFacMode()
    local level = PhaseManager.m_phaseSet[PhaseId.Level]
    if not level then
        return false
    end
    return not (level.isPlayerOutOfRangeManual or level.isPlayerAtLockedDivision or GameInstance.world.battle.isSquadInFight)
end

function gameEventFactoryItemPush(nodeId, itemId, count, curItems)
    local buildingNode = FactoryUtils.getBuildingNodeHandler(nodeId).msg
    local worldPos = GameInstance.remoteFactoryManager.visual:BuildingGridToWorld(
            Vector2(buildingNode.Transform.Position.X, buildingNode.Transform.Position.Y))
    EventLogManagerInst:GameEvent_FactoryItemPush(buildingNode.NodeId, buildingNode.TemplateId,
            GameInstance.remoteFactoryManager.currentSceneName, worldPos,
            itemId, count, curItems)
end

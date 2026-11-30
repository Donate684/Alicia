
local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.Map

local ForbidMapReason = {
    None = 0,
    Battle = 1,
    Dungeon = 2,
    Cinematic = 3,
    Dialog = 4,
    Video = 5,
    Custom = 6,
}

---@class MapCtrl:UICtrl
---@field s_messages table
---@field s_forbidHint table
---@field s_animKey number
---@field m_getRewardItemCellsFunc function
---@field OnCreate fun(self:MapCtrl, arg:any)
---@field OnClose fun(self:MapCtrl)
---@field ShowMap fun(args:table)
---@field CloseMap fun(self:MapCtrl)
---@field SwitchToRegionMap fun(self:MapCtrl)
---@field RefreshMap fun(self:MapCtrl, arg:table)
---@field ShowMarkInfo fun(self:MapCtrl, args:any)
---@field _CommonShow fun(self:MapCtrl, markData:CS.Beyond.Gameplay.MapMarkInsData)
---@field _DungeonShow fun(self:MapCtrl, markData:CS.Beyond.Gameplay.MapMarkInsData)
---@field _CheckForbidMap fun():number
---@field _GetForbidTeleportHint fun(reason:number):string
MapCtrl = HL.Class('MapCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
MapCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.SHOW_MAP] = { 'ShowMap', false },
    [MessageConst.CLOSE_MAP] = { 'CloseMap', true },
    [MessageConst.SWITCH_TO_REGION_MAP] = { 'SwitchToRegionMap', true },
    [MessageConst.SHOW_MARK_INFO] = { 'ShowMarkInfo', true },
}

---@type table
MapCtrl.s_forbidHint = HL.StaticField(HL.Table) << {
    [ForbidMapReason.Battle] = "LUA_MAP_TELEPORT_FORBID_REASON_BATTLE",
    [ForbidMapReason.Dungeon] = "LUA_MAP_TELEPORT_FORBID_REASON_DUNGEON",
    [ForbidMapReason.Cinematic] = "LUA_MAP_TELEPORT_FORBID_REASON_CINEMATIC",
    [ForbidMapReason.Dialog] = "LUA_MAP_TELEPORT_FORBID_REASON_DIALOG",
    [ForbidMapReason.Video] = "LUA_MAP_TELEPORT_FORBID_REASON_CG",
    [ForbidMapReason.Custom] = "LUA_MAP_TELEPORT_FORBID_REASON_CUSTOM",
}

---@type number
MapCtrl.s_animKey = HL.StaticField(HL.Number) <<-1

---@type function
MapCtrl.m_getRewardItemCellsFunc = HL.Field(HL.Function)


-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self MapCtrl
---@param arg any
---@return void
MapCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    --PhaseManager:ExitPhaseFast(PhaseId.Watch)
    self.m_getRewardItemCellsFunc = UIUtils.genCachedCellFunction(self.view.markInfo.dungeonScrollList)
    self:BindInputPlayerAction("common_open_map", function()
        self:CloseMap()
    end)
    self.view.btnClose.onClick:AddListener(function()
        self:CloseMap()
    end)
    self.view.regionMapBtn.onClick:AddListener(function()
        PhaseManager:OpenPhase(PhaseId.RegionMap)
    end)
    self:RefreshMap(arg)
end

---@param self MapCtrl
---@return void
MapCtrl.OnClose = HL.Override() << function(self)
    MapCtrl.s_animKey = UIManager:RecoverScreen(MapCtrl.s_animKey)
    self.view.uiMapPanel:ClearData()
end

---@param args table
---@return void
MapCtrl.ShowMap = HL.StaticMethod(HL.Opt(HL.Table)) << function(args)
    local isShowing = UIManager:IsShow(PANEL_ID)
    if isShowing then
        local self = MapCtrl.AutoOpen(PANEL_ID, args, false)
        self:RefreshMap(args)
    else
        UIManager:ClearScreenWithOutAnimation(function(key)
            MapCtrl.s_animKey = key
            MapCtrl.AutoOpen(PANEL_ID, args, false)
        end)
    end
end

---@param self MapCtrl
---@return void
MapCtrl.CloseMap = HL.Method() << function(self)
    self:PlayAnimationOutWithCallback(function()
        self:Close()
    end)
end

---@param self MapCtrl
---@return void
MapCtrl.SwitchToRegionMap = HL.Method() << function(self)
    PhaseManager:OpenPhase(PhaseId.RegionMap)
end

---@param self MapCtrl
---@param arg table
---@return void
MapCtrl.RefreshMap = HL.Method(HL.Table) << function(self, arg)
    local data = arg or {}
    local insId = data.insId
    local levelId
    if insId ~= nil then
        local markInsData = GameInstance.player.mapManager:GetMarkData(insId)
        if markInsData ~= nil then
            levelId = markInsData.levelId
        end
    end
    if levelId == nil then
        levelId = data.levelId or GameInstance.world.curLevelId
    end
    self.view.uiMapPanel:InitData(levelId, insId)
end

--显示图标信息
---@param self MapCtrl
---@param args any
---@return void
MapCtrl.ShowMarkInfo = HL.Method(HL.Any) << function(self, args)
    local markData = unpack(args)
    local markInfo = self.view.markInfo
    markInfo.commonRoot.gameObject:SetActiveIfNecessary(false)
    markInfo.dungeonRoot.gameObject:SetActiveIfNecessary(false)
    if markData.markType == GEnums.MarkInfoType.Dungeon then
        self:_DungeonShow(markData)
    else
        self:_CommonShow(markData)
    end
    local isTrack = markData:IsTrack()
    local trackText = "LUA_MAP_TOAST_TRACK"
    if isTrack then
        trackText = "LUA_MAP_TOAST_CANCEL"
    end
    markInfo.text.text = Language[trackText]
    markInfo.btnTeleport.onClick:RemoveAllListeners()
    if markData.state == GEnums.MarkState.Active then
        if markData.markType == GEnums.MarkInfoType.Campfire then
            markInfo.btnTeleport.gameObject:SetActiveIfNecessary(true)
            markInfo.btnTrack.gameObject:SetActiveIfNecessary(false)
            markInfo.btnTeleport.onClick:AddListener(function()
                local forbidReason = MapCtrl._CheckForbidMap()
                if forbidReason ~= ForbidMapReason.None then
                    Notify(MessageConst.SHOW_TOAST, MapCtrl._GetForbidTeleportHint(forbidReason))
                    return
                else
                    CS.Beyond.Gameplay.Actions.GameAction.TeleportToEntity(GEnums.TeleportReason.Map, markData.levelId, markData.logicId)
                end
                self:CloseMap()
                PhaseManager:ExitPhaseFast(PhaseId.Watch)
            end)
        elseif markData.markType == GEnums.MarkInfoType.HUB then
            markInfo.btnTeleport.gameObject:SetActiveIfNecessary(true)
            markInfo.btnTrack.gameObject:SetActiveIfNecessary(false)
            local dir = Quaternion.Euler(markData.eularAngle)
            local pos = markData.pos + dir * Vector3.forward * 5
            local faceDir = Quaternion.LookRotation(markData.pos - pos)
            markInfo.btnTeleport.onClick:AddListener(function()
                local forbidReason = MapCtrl._CheckForbidMap()
                if forbidReason ~= ForbidMapReason.None then
                    Notify(MessageConst.SHOW_TOAST, MapCtrl._GetForbidTeleportHint(forbidReason))
                    return
                else
                    CS.Beyond.Gameplay.Actions.GameAction.TeleportToPosition(markData.levelId, GEnums.TeleportReason.Map, pos, faceDir)
                end
                self:CloseMap()
                PhaseManager:ExitPhaseFast(PhaseId.Watch)
            end)
        else
            markInfo.btnTeleport.gameObject:SetActiveIfNecessary(false)
            markInfo.btnTrack.gameObject:SetActiveIfNecessary(true)
        end
    else
        markInfo.btnTeleport.gameObject:SetActiveIfNecessary(false)
        markInfo.btnTrack.gameObject:SetActiveIfNecessary(true)
    end
    local isValid, tblData = Tables.mapMarkTypeTable:TryGetValue(markData.markType)
    if isValid then
        if tblData.category ~= GEnums.MarkCategory.Mission then
            markInfo.btnTrack.onClick:RemoveAllListeners()
            markInfo.btnTrack.onClick:AddListener(function()
                self.view.uiMapPanel:OnTrackClick(markData,not isTrack)
            end)
        else
            markInfo.btnTrack.gameObject:SetActiveIfNecessary(false)
        end
    end
    markInfo.rectTransform.gameObject:SetActiveIfNecessary(true)
    markInfo.animWap:ClearTween();
    markInfo.animWap:PlayInAnimation();
end

---@param self MapCtrl
---@param markData CS.Beyond.Gameplay.MapMarkInsData
---@return void
MapCtrl._CommonShow = HL.Method(CS.Beyond.Gameplay.MapMarkInsData) << function(self, markData)
    local markInfo = self.view.markInfo
    markInfo.commonRoot.gameObject:SetActiveIfNecessary(true)
    local isValid, sceneData = Tables.sceneTable:TryGetValue(markData.levelId)
    if isValid then
        markInfo.levelShowName.text = sceneData.showName
    else
        markInfo.levelShowName.text = nil
    end
    markInfo.markName.text = markData.name
    markInfo.desc.text = markData.desc
    markInfo.specialDesc.text = nil --看看后面还要不要
    markInfo.icon.sprite = self:LoadSprite(UIConst.UI_SPRITE_MAP_ICON, markData.icon)
    markInfo.icon.color = markData.color
    markInfo.iconBg.sprite = self:LoadSprite(UIConst.UI_SPRITE_MAP_ICON, markData.icon)
end

---@param self MapCtrl
---@param markData CS.Beyond.Gameplay.MapMarkInsData
---@return void
MapCtrl._DungeonShow = HL.Method(CS.Beyond.Gameplay.MapMarkInsData) << function(self, markData)
    if markData.logicId > 0 then
        local fullDataValid, fullData = GameInstance.world.entityFullDataManager:TryGetInteractiveFullData(markData.levelId, markData.logicId)
        if not fullDataValid then
            return
        end
        local dungeonSIdValid, dungeonSId = fullData.fullDataProperties:TryGetStringValue(PropertyKeys.ID)
        if not dungeonSIdValid then
            return
        end
        local dungeonSDataValid, dungeonSData = Tables.dungeonSeriesTable:TryGetValue(dungeonSId)
        if not dungeonSDataValid then
            return
        end
        local markInfo = self.view.markInfo
        markInfo.dungeonRoot.gameObject:SetActiveIfNecessary(true)
        markInfo.dungeonName.text = dungeonSData.name
        markInfo.dungeonDesc.text = dungeonSData.desc
        markInfo.dungeonStamina.text = dungeonSData.staminaText
        markInfo.stamina.gameObject:SetActiveIfNecessary(not string.isEmpty(dungeonSData.staminaText))
        markInfo.walletBarPlaceholder:InitWalletBarPlaceholder(UIConst.REGION_MAP_STAMINA_IDS)
        markInfo.dungeonScrollList:UpdateCount(0)
        markInfo.dungeonScrollList.onUpdateCell:RemoveAllListeners()
        local dungeonSRewardCount = dungeonSData.rewardIds.Count
        if dungeonSRewardCount > 0 then
            local rewardItemBundles = {}
            for _,v in pairs(dungeonSData.rewardIds) do
                table.insert(rewardItemBundles,{id = v})
            end
            markInfo.dungeonScrollList.onUpdateCell:AddListener(function(gameObject, index)
                local rewardCell = self.m_getRewardItemCellsFunc(gameObject)
                local luaIdx = LuaIndex(index)
                rewardCell.item:InitItem(rewardItemBundles[luaIdx], true)
                rewardCell.getNode.gameObject:SetActive(false)
            end)
            markInfo.dungeonScrollList:UpdateCount(#rewardItemBundles)
        else
            if dungeonSData.includeDungeonIds.Count == 0 then
                return
            end
            local dungeonId = dungeonSData.includeDungeonIds[0]
            local dungeonDataValid, dungeonData = Tables.dungeonTable:TryGetValue(dungeonId)
            if not dungeonDataValid then
                return
            end
            local count = dungeonData.probRewardItemIds.Count
            local rewardItemBundles = {}
            if count > 0 then
                for _,v in pairs(dungeonData.probRewardItemIds) do
                    local completed = GameInstance.dungeonManager:IsDungeonCompleted(dungeonId)
                    table.insert(rewardItemBundles,{id = v, isCompleted = completed})
                end
            end
            if not string.isEmpty(dungeonData.rewardId) then
                local rewardDataValid, rewardData = Tables.rewardTable:TryGetValue(dungeonData.rewardId)
                if rewardDataValid then
                    if rewardData.itemBundles.Count > 0 then
                        for _,v in pairs(rewardData.itemBundles) do
                            table.insert(rewardItemBundles,{id = v.id, count = v.count, isCompleted = false})
                        end
                    end
                end
            end
            if #rewardItemBundles > 0 then
                markInfo.dungeonScrollList.onUpdateCell:AddListener(function(gameObject, index)
                    local rewardCell = self.m_getRewardItemCellsFunc(gameObject)
                    local luaIdx = LuaIndex(index)
                    rewardCell.item:InitItem(rewardItemBundles[luaIdx], true)
                    rewardCell.getNode.gameObject:SetActive(rewardItemBundles[luaIdx].isCompleted)
                end)
                markInfo.dungeonScrollList:UpdateCount(#rewardItemBundles)
            end
        end
    end
end

---@return number
MapCtrl._CheckForbidMap = HL.StaticMethod().Return(HL.Number) << function()
    if GameInstance.world.battle.isSquadInFight then
        return ForbidMapReason.Battle
    end

    if GameInstance.dungeonManager.inDungeon then
        return ForbidMapReason.Dungeon
    end

    if GameInstance.cinematicManager.isPlaying then
        return ForbidMapReason.Cinematic
    end

    if GameInstance.dialogManager.isPlaying then
        return ForbidMapReason.Dialog
    end

    if GameInstance.videoManager.isPlayingCG then
        return ForbidMapReason.Video
    end

    if GameInstance.playerController.forbidMapTeleport then
        return ForbidMapReason.Custom
    end

    return ForbidMapReason.None
end

---@param reason number
---@return string
MapCtrl._GetForbidTeleportHint = HL.StaticMethod(HL.Number).Return(HL.String) << function(reason)
    local key =  MapCtrl.s_forbidHint[reason]
    if not key then
        return ""
    else
        return Language[key]
    end
end


HL.Commit(MapCtrl)

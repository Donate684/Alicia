
local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.PRTSMultimedia
---@class PRTSMultimediaCtrl:UICtrl
---@field s_messages table
---@field m_prtsSystem any
---@field m_voiceManager any
---@field m_selectedMultimediaId string
---@field m_cellCache UIListCache
---@field m_radioCellCache UIListCache
---@field m_playCoroutine thread
---@field m_audioPlayingId number
---@field OnShowMultimedia fun(args:any)
---@field OnCreate fun(self:PRTSMultimediaCtrl, arg:any)
---@field _RefreshList fun(self:PRTSMultimediaCtrl)
---@field _ShowMultimediaContent fun(self:PRTSMultimediaCtrl)
---@field _PlayAudio fun(self:PRTSMultimediaCtrl, audioId:string)
---@field _StopAudio fun(self:PRTSMultimediaCtrl)
---@field _CloseMultimediaContent fun(self:PRTSMultimediaCtrl)
PRTSMultimediaCtrl = HL.Class('PRTSMultimediaCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
PRTSMultimediaCtrl.s_messages = HL.StaticField(HL.Table) << {
    [MessageConst.SHOW_PRTS_MULTIMEDIA_PANEL] = { 'OnShowMultimedia', false },
    --[MessageConst.] = { '', true },
}

---@param args any
---@return void
PRTSMultimediaCtrl.OnShowMultimedia = HL.StaticMethod(HL.Any) << function(args)
    local multimediaId = unpack(args)
    local ctrl = UIManager:AutoOpen(PANEL_ID)
end

---@type any
PRTSMultimediaCtrl.m_prtsSystem = HL.Field(HL.Any)

---@type any
PRTSMultimediaCtrl.m_voiceManager = HL.Field(HL.Any)

---@type string
PRTSMultimediaCtrl.m_selectedMultimediaId = HL.Field(HL.String) << ""

---@type UIListCache
PRTSMultimediaCtrl.m_cellCache = HL.Field(HL.Forward("UIListCache"))

---@type UIListCache
PRTSMultimediaCtrl.m_radioCellCache = HL.Field(HL.Forward("UIListCache"))

---@type thread
PRTSMultimediaCtrl.m_playCoroutine = HL.Field(HL.Thread)

---@type number
PRTSMultimediaCtrl.m_audioPlayingId = HL.Field(HL.Number) << 0

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self PRTSMultimediaCtrl
---@param arg any
---@return void
PRTSMultimediaCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    -- closeBtn
    self.view.closeBtn.onClick:AddListener(function()
        self:PlayAnimationOutWithCallback(function()
            self:Close()
        end)
    end)

    self.m_prtsSystem = GameInstance.player.prts
    self.m_voiceManager = CS.Beyond.Gameplay.Audio.VoiceManager.instance
    self.m_cellCache = UIUtils.genCellCache(self.view.itemCell)
    self.view.audioTapeNode.closeBtn.onClick:AddListener(function()
        self:_CloseMultimediaContent()
    end)
    self.m_radioCellCache = UIUtils.genCellCache(self.view.audioTapeNode.radioCell)
    self.view.audioTapeNode.gameObject:SetActive(false)

    self:_RefreshList()
end

---@param self PRTSMultimediaCtrl
---@return void
PRTSMultimediaCtrl._RefreshList = HL.Method() << function(self)
    local unlockMultimediaFirstLvIds = self.m_prtsSystem:GetUnlockMultimediaFirstLvIds() -- 目前只有一个FirstLvId
    -- 暂时显示所有
    local allUnlockMultimediaIds = {}
    for _, firstLvId in pairs(unlockMultimediaFirstLvIds) do
        local unlockMultimediaIds = self.m_prtsSystem:GetUnlockMultimediaIdsByFirstLvId(firstLvId)
        for _, id in pairs(unlockMultimediaIds) do
            table.insert(allUnlockMultimediaIds, id)
        end
    end
    local unlockCount = #allUnlockMultimediaIds
    if unlockCount > 0 then
        self.view.emptyNode.gameObject:SetActive(false)
        self.view.scrollList.gameObject:SetActive(true)
        self.view.listTitleNode.gameObject:SetActive(true)
        self.m_cellCache:Refresh(unlockCount, function(cell, luaIdx)
            local multimediaId = allUnlockMultimediaIds[luaIdx]
            local _, multimediaInfo = Tables.prtsMultimedia:TryGetValue(multimediaId)
            cell.redDot:InitRedDot("PRTSItem", multimediaId)
            if multimediaInfo then
                cell.nameTxt.text = multimediaInfo.name
                cell.selectBtn.onClick:RemoveAllListeners()
                cell.selectBtn.onClick:AddListener(function()
                    self.m_selectedMultimediaId = multimediaId
                    self:_ShowMultimediaContent()
                end)
            end
        end)
    else
        self.view.emptyNode.gameObject:SetActive(true)
        self.view.scrollList.gameObject:SetActive(false)
        self.view.listTitleNode.gameObject:SetActive(false)
    end
    self.view.unlockCountTxt.text = tostring(unlockCount)
end

---@param self PRTSMultimediaCtrl
---@return void
PRTSMultimediaCtrl._ShowMultimediaContent = HL.Method() << function(self)
    self.view.audioTapeNode.gameObject:SetActive(true)
    self.m_prtsSystem:MarkRead(self.m_selectedMultimediaId)
    local _, multimediaInfo = Tables.prtsMultimedia:TryGetValue(self.m_selectedMultimediaId)
    if multimediaInfo then
        self.view.audioTapeNode.nameTxt.text = multimediaInfo.name
        self.view.audioTapeNode.descTxt.text = multimediaInfo.desc
        local _, radioInfo = Tables.radioTable:TryGetValue(multimediaInfo.contentId)
        if radioInfo then
            --self.view.audioTapeNode.radioScroll
            local count = radioInfo.radioSingleDataList.Count
            local totalDuration = 0
            local radioTable = {}
            for _, singleData in pairs(radioInfo.radioSingleDataList) do
                table.insert(radioTable, {startTime = totalDuration, audioId = singleData.audio})
                local audioValid, duration = self.m_voiceManager:TryGetVoiceDuration(singleData.audio or "")
                if not audioValid then
                    duration = singleData.duration
                end
                totalDuration = totalDuration + duration
            end
            self.m_radioCellCache:Refresh(count, function(cell, luaIdx)
                local csIdx = CSIndex(luaIdx)
                if luaIdx == 1 then
                    cell.dialogTxt.color = self.view.config.AUDIO_PLAYING_TEXT_COLOR
                else
                    cell.dialogTxt.color = self.view.config.AUDIO_NORMAL_TEXT_COLOR
                end
                local radioSingleData = radioInfo.radioSingleDataList[csIdx]
                local actorName = radioSingleData.actorName
                if string.isEmpty(actorName) then
                    local actorId = radioSingleData.actorId
                    if not string.isEmpty(actorId) then
                        actorName = CS.Beyond.Gameplay.Core.DialogUtils.GetActorName(actorId)
                    end
                end
                cell.nameTxt.text = UIUtils.resolveTextStyle(actorName)
                cell.dialogTxt.text = UIUtils.resolveTextStyle(radioSingleData.radioText)
            end)
            -- 协程会延迟一帧播放,需要初始化一次播放位置
            local scrollTrans = self.view.audioTapeNode.scrollList.transform
            local scrollListHeight = self.view.audioTapeNode.scrollList.transform.rect.height - 50
            self.view.audioTapeNode.scrollList.padding.top = 0 + scrollListHeight
            LayoutRebuilder.MarkLayoutForRebuild(scrollTrans)
            self.view.audioTapeNode.totalTimeTxt.text = "/" .. UIUtils.getRemainingText(totalDuration)
            self.m_playCoroutine = self:_StartCoroutine(function()
                local startTime = Time.time
                local idx = 1
                local playTime = 0
                if not string.isEmpty(radioTable[idx].audioId) then
                    self:_PlayAudio(radioTable[idx].audioId)
                end
                while playTime < totalDuration do
                    playTime = Time.time - startTime
                    local nextIdx = idx + 1
                    if nextIdx <= #radioTable and playTime >= radioTable[nextIdx].startTime then
                        idx = nextIdx
                        self.m_radioCellCache:Get(idx - 1).dialogTxt.color = self.view.config.AUDIO_NORMAL_TEXT_COLOR
                        self.m_radioCellCache:Get(idx).dialogTxt.color = self.view.config.AUDIO_PLAYING_TEXT_COLOR
                        if not string.isEmpty(radioTable[idx].audioId) then
                            self:_PlayAudio(radioTable[idx].audioId)
                        end
                    end
                    local percent = playTime / totalDuration
                    local contentHeight = self.view.audioTapeNode.content.rect.height
                    self.view.audioTapeNode.scrollList.padding.top = math.floor(-percent * contentHeight) + scrollListHeight
                    LayoutRebuilder.MarkLayoutForRebuild(scrollTrans)
                    self.view.audioTapeNode.progressBar.size = percent
                    self.view.audioTapeNode.playTimeTxt.text = UIUtils.getRemainingText(playTime)
                    coroutine.step()
                end
                self.m_playCoroutine = nil
            end)
        end
    end
end


---@param self PRTSMultimediaCtrl
---@param audioId string
---@return void
PRTSMultimediaCtrl._PlayAudio = HL.Method(HL.String) << function(self, audioId)
    self:_StopAudio()
    self.m_audioPlayingId = self.m_voiceManager:SpeakUnmanaged(audioId)
end

---@param self PRTSMultimediaCtrl
---@return void
PRTSMultimediaCtrl._StopAudio = HL.Method() << function(self)
    self.m_voiceManager:StopSpeakUnmanaged(self.m_audioPlayingId)
    self.m_audioPlayingId = 0
end

---@param self PRTSMultimediaCtrl
---@return void
PRTSMultimediaCtrl._CloseMultimediaContent = HL.Method() << function(self)
    self.view.audioTapeNode.gameObject:SetActive(false)
    self:_ClearCoroutine(self.m_playCoroutine)
    self:_StopAudio()
end

--PRTSMultimediaCtrl.OnShow = HL.Override() << function(self)
--end
--PRTSMultimediaCtrl.OnHide = HL.Override() << function(self)
--end
--PRTSMultimediaCtrl.OnClose = HL.Override() << function(self)
--end

--PRTSMultimediaCtrl.XXX = HL.Method() << function(self)
--end

HL.Commit(PRTSMultimediaCtrl)

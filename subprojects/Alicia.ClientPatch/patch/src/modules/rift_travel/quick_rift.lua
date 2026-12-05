local quickRiftButtons = setmetatable({}, { __mode = "k" })
local quickRiftReceipts = {}
local quickRiftPending
local quickRiftRussian = @RUSSIAN@
local quickRiftTitle = quickRiftRussian and "Быстрое прохождение" or "Quick Clear"

local function canQuickClear(ctrl, dungeonId)
    local found, dungeon = Tables.dungeonTable:TryGetValue(dungeonId or "")
    if not found or dungeon.dungeonType ~= "resource" or not ctrl.m_dungeonManager:IsDungeonPassed(dungeonId) then
        return false
    end
    return ctrl:_IsDungeonUnlock(dungeonId) and dungeon.rewardId ~= ""
end

local function refreshQuickRiftButton(ctrl)
    local button = quickRiftButtons[ctrl]
    if button then
        local visible = canQuickClear(ctrl, ctrl.m_dungeonId)
        button.gameObject:SetActiveIfNecessary(visible)
        if visible then
            local function updateLabels()
                local labels = button.gameObject:GetComponentsInChildren(typeof(CS.TMPro.TMP_Text), false)
                for index = 0, labels.Length - 1 do
                    local label = labels[index]
                    if not string.isEmpty(label.text) and label.text ~= quickRiftTitle then
                        label.text = quickRiftTitle
                    end
                end
            end
            updateLabels()
            -- The cloned button's native localization can run on its first layout pass.
            ctrl:_StartTimer(0.1, function()
                if button.gameObject.activeInHierarchy then
                    updateLabels()
                end
            end, true)
        end
    end
end

local function showQuickRiftReward(dungeonId)
    local _, dungeon = Tables.dungeonTable:TryGetValue(dungeonId)
    local found, reward = Tables.rewardTable:TryGetValue(dungeon.rewardId)
    if not found then
        return
    end
    local items = {}
    for _, bundle in pairs(reward.itemBundles) do
        table.insert(items, { id = bundle.id, count = bundle.count })
    end
    Notify(MessageConst.SHOW_SYSTEM_REWARDS, { title = quickRiftTitle, items = items })
end

local function requestQuickRift(ctrl)
    local dungeonId = ctrl.m_dungeonId
    if not canQuickClear(ctrl, dungeonId) then
        return
    end
    if quickRiftPending and Time.realtimeSinceStartup < quickRiftPending.deadline then
        return
    end

    local requestId = quickRiftReceipts[dungeonId]
    if not requestId then
        local guid = CS.System.Guid.NewGuid()
        requestId = "alicia:quick:" .. dungeonId .. ":" .. guid:ToString("N")
        quickRiftReceipts[dungeonId] = requestId
    end
    local pending = { deadline = Time.realtimeSinceStartup + 8 }
    quickRiftPending = pending
    AliciaWatchQuickRift(requestId)

    local function checkResult()
        if quickRiftPending ~= pending then
            return
        end
        local success = AliciaTakeQuickRiftResult(requestId)
        if success ~= nil then
            quickRiftPending = nil
            quickRiftReceipts[dungeonId] = nil
            if success then
                showQuickRiftReward(dungeonId)
            else
                Notify(MessageConst.SHOW_TOAST, quickRiftRussian and "Быстрое прохождение недоступно" or "Quick clear unavailable")
            end
        elseif Time.realtimeSinceStartup >= pending.deadline then
            quickRiftPending = nil
            Notify(MessageConst.SHOW_TOAST, quickRiftRussian and "Нет ответа. Нажмите ещё раз" or "No response. Try again")
        else
            ctrl:_StartTimer(0.15, checkResult, true)
        end
    end

    local sent = pcall(function()
        local msg = CS.Proto.CS_DUNGEON_REWARD()
        msg.DungeonId = requestId
        CS.Beyond.Network.NetBus.instance.defaultSender:Send(msg)
    end)
    if not sent then
        pending.deadline = 0
    end
    checkResult()
end

local function createQuickRiftButton(ctrl)
    local source = ctrl.view.enterDungeonBtn
    local clone
    local ok, detail = pcall(function()
        clone = CS.UnityEngine.Object.Instantiate(source.gameObject, source.transform.parent, false)
        local button = clone:GetComponent(typeof(CS.Beyond.UI.UIButton))
        local rectType = typeof(CS.UnityEngine.RectTransform)
        local rect = clone:GetComponent(rectType)
        local sourceRect = source.gameObject:GetComponent(rectType)
        local offset = sourceRect.rect.width + 12
        local origin = sourceRect.anchoredPosition
        local layout = clone:GetComponent(typeof(CS.UnityEngine.UI.LayoutElement))
        if layout then
            layout.ignoreLayout = true
        end
        clone.name = "AliciaQuickRiftButton"
        rect.anchoredPosition = Vector2(origin.x - offset, origin.y)
        button.onClick:RemoveAllListeners()
        button.onClick:AddListener(function()
            requestQuickRift(ctrl)
        end)
        quickRiftButtons[ctrl] = button
        clone:SetActive(false)
    end)
    if not ok then
        if clone then
            CS.UnityEngine.Object.Destroy(clone)
        end
        logger.error("[QuickRift] " .. tostring(detail))
    end
end


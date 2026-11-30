local stateProvider = {}

-- 0 : locked
-- 1 : unlocked and unread
-- 2 : unlocked and read
function stateProvider.QueryWikiEntryStatus(id)
    local status = GameInstance.player.wikiSystem:QueryWikiEntryStatus(id)
    return status
end

function stateProvider.QueryWeaponEntryVisible(id)
    -- todo
    return true
end

function stateProvider.SendWikiEntryViewed(id, callback)
    local ret = GameInstance.player.wikiSystem:MarkWikiRead({id})
    if callback then
        callback(ret)
    end
end

return stateProvider
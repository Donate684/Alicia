function generateBasicAttributeShowInfoList(allAttributes, isAttributeDiff)
    local basicAttributeInfoList = {}
    for _, attributeType in pairs(Tables.globalConst.charInfoBasicAttrs) do
        local attributeValue = allAttributes[attributeType]
        local attributeShowInfo = AttributeUtils.generateAttributeShowInfo(attributeType, attributeValue, {
            isAttributeDiff = isAttributeDiff
        })
        if attributeShowInfo then
            table.insert(basicAttributeInfoList, attributeShowInfo)
        end
    end

    return basicAttributeInfoList
end

function generateAdditionalAttributeShowInfoList(allAttributes, isAttributeDiff)
    local additionalAttributeInfoList = {}
    for _, attributeType in pairs(Tables.globalConst.charInfoAdditionalAttrs) do
        local attributeValue = allAttributes[attributeType]
        local attributeShowInfo = AttributeUtils.generateAttributeShowInfo(attributeType, attributeValue, {
            isAttributeDiff = isAttributeDiff,
        })
        if attributeShowInfo then
            table.insert(additionalAttributeInfoList, attributeShowInfo)
        end
    end

    return additionalAttributeInfoList
end

function checkIsCardInSlot(instId)
    local curSquadSlot = GameInstance.player.squadManager:GetSlotInCurSquad(instId)
    return curSquadSlot ~= nil
end

function getPlayerBreakInfoList()
    local breakData = Tables.character.characterConst.breakData
    local breakInfoList = {}
    -- 实际突破从第二阶开始
    for i = 2, breakData.Count do
        local breakCfg = breakData[CSIndex(i)]
        local breakStatus = breakCfg.breakStatus
        table.insert(breakInfoList, {
            isHide = breakStatus == 0,
            isBigBreak = breakStatus == 1,
        })
    end
    return breakInfoList
end

function getPlayerCharInfo(charId)
    local charBag = GameInstance.player.charBag
    return charBag:GetCharInfoByTemplateId(charId)
end

function getPlayerCharInfoByInstId(charInstId)
    local charBag = GameInstance.player.charBag
    return charBag:GetCharInfo(charInstId)
end

function getCharSkillLevel(charTemplateId, skillId)
    local charInfo = getPlayerCharInfo(charTemplateId)
    for _, skillInfo in pairs(charInfo.skillLevelInfoList) do
        if skillInfo.skillId == skillId then
            return skillInfo.level
        end
    end
    return 1
end

function getCharMaxLevel(charInstId)
    local charInfo = getPlayerCharInfoByInstId(charInstId)
    local breakStage = charInfo.breakStage
    local breakCfg = Tables.character.characterConst.breakData[breakStage]

    return breakCfg.maxLevel
end

function getCharExpInfo(charInstId)
    local charInfo = getPlayerCharInfoByInstId(charInstId)
    local breakStage = charInfo.breakStage
    local charConst = Tables.character.characterConst

    local breakCfg = Tables.character.characterConst.breakData[breakStage]
    local maxLevel = breakCfg.maxLevel
    local availableExpItems = breakCfg.availableExpItems
    local curLevel = charInfo.level
    local curExp = charInfo.exp
    local levelUpExp = charConst.levelUpExp[(CSIndex(curLevel))]

    return curExp, levelUpExp, curLevel, maxLevel, availableExpItems
end

function getEquipInstListByType(slotPartType, curEquipInstId, charInstId)
    local equipInstList = {}
    local equipDepot = GameInstance.player.inventory.valuableDepots[GEnums.ItemValuableDepotType.Equip]
    if not equipDepot then
        return equipInstList
    end

    local curInst
    local equipDataList = {}

    local equipInstDict = equipDepot.instItems
    for _, itemBundle in pairs(equipInstDict) do
        local equipInst = itemBundle.instData
        local templateId = equipInst.templateId

        local res, equipTemplate = Tables.equip.equipBasicTable:TryGetValue(templateId)
        local itemData = Tables.item.itemTable:GetValue(templateId)
        if not res then
            logger.error(ELogChannel.Cfg, "EquipTemplateId: " .. templateId .. " not in equipBasicTable!!!")
        end

        local equipTier = equipTemplate.tierId
        local _, tierConfig = Tables.equip.equipTierTable:TryGetValue(equipTier)
        local level = tierConfig.minWearLv

        local _, equipData = Tables.equip.equipBasicTable:TryGetValue(templateId)
        local charInfo = getPlayerCharInfoByInstId(charInstId)
        if equipData.partType == slotPartType then
            local data = {
                equipInst = equipInst,
                sortId2 = itemData.sortId2,
                canEquip = charInfo and charInfo.level >= level and 0 or 1,
                canEquipReversed = charInfo and charInfo.level >= level and 1 or 0,
                level = Tables.character.characterConst.maxLevel - level,
                levelReversed = level,
                equipTier = equipTier,
                equipped = 1,
                equippedReversed = 0,
            }
            if curEquipInstId and curEquipInstId > 0 and curEquipInstId == equipInst.instId then
                data.equipped = 0
                data.equippedReversed = 1
            end

            table.insert(equipDataList, data)
        end
    end

    table.sort(equipDataList, Utils.genSortFunction(UIConst.EQUIP_SORT_OPTION[1].reverseKeys))

    return equipDataList
end

function getEquipByInstId(equipInstId)
    local _, equipInst = GameInstance.player.inventory:TryGetEquipInst(equipInstId)
    if not equipInst then
        return
    end

    local equipInstanceData = equipInst.instData
    return equipInstanceData
end

function getEquipShowAttributes(instanceId)
    local equipInstanceData = getEquipByInstId(instanceId)
    local equipTemplateId = equipInstanceData.templateId

    return getEquipTemplateShowAttributes(equipTemplateId, equipInstanceData.attributeModifiers)
end

function getEquipTemplateShowAttributes(equipTemplateId, attrTupleList)
    local equipAllAttributes = {}
    if attrTupleList then
        for i = 0, attrTupleList.Count - 1 do
            local attrTuple = attrTupleList[i]
            local attrType, modifierType, attrValue = attrTuple.Item1, attrTuple.Item2, attrTuple.Item3
            equipAllAttributes[attrType] = {
                attrValue = attrValue,
                modifierType = modifierType,
            }
        end
    else
        equipAllAttributes = getEquipTemplateAllAttributes(equipTemplateId, attrTupleList)
    end

    return AttributeUtils.generateAttributeShowInfoList(equipAllAttributes)
end

function getEquipTemplateAllAttributes(templateId, attrTupleList)
    local _, equipBasicTemplate = Tables.equip.equipBasicTable:TryGetValue(templateId)
    if not equipBasicTemplate then
        return
    end
    -- 精工和普通装备用同一组属性配置
    local realEquipId = (not string.isEmpty(equipBasicTemplate.enhanceFrom)) and equipBasicTemplate.enhanceFrom or templateId
    local _, equipTemplate = Tables.equip.equipTable:TryGetValue(realEquipId)
    local res = {}
    local equipShowAttributes = equipTemplate.attrModifiers
    for _, attrInfo in pairs(equipShowAttributes) do
        res[attrInfo.attrType] = {
            attrValue = attrInfo.attrValue,
            modifierType = attrInfo.modifierType or 0
        }
        -- enhance part
        for i = 0, equipTemplate.enhanceInfos.Count - 1 do
            if equipTemplate.enhanceInfos[i].attrType == attrInfo.attrType then
                local ratios = equipTemplate.enhanceInfos[i].ratios
                if ratios.Count == 0 then
                    ratios = Tables.globalConst.equipEnhanceRatios
                end
                local min = nil
                local max = nil
                for i1 = 0, ratios.Count - 1 do
                    local ratio = ratios[i1]
                    if not min or min > ratio then
                        min = ratio
                    end
                    if not max or max < ratio then
                        max = ratio
                    end
                end
                res[attrInfo.attrType].attrValueMin = attrInfo.attrValue * min
                res[attrInfo.attrType].attrValueMax = attrInfo.attrValue * max
                break
            end
        end
    end

    return res
end

function getCharActiveSuitInfoList(instId)
    local charEntityInfo = getPlayerCharInfoByInstId(instId)
    local activeSuitInfoList = {}
    for suitId, count in pairs(charEntityInfo.equipSuit) do
        table.insert(activeSuitInfoList, {
            suitId = suitId,
            suitCount = count,
        })
    end

    lume.sort(activeSuitInfoList, function(a, b)
        return a.suitCount < b.suitCount
    end)

    return activeSuitInfoList
end

function getCharSuitInfoList(instId, focusSuitId)
    local suitInfoList = {}
    local charEntityInfo = getPlayerCharInfoByInstId(instId)
    local equipCol = charEntityInfo.equipCol

    local suitTable = {}
    local suit2Slots = {}
    for slotIndex, equipInstId in pairs(equipCol) do
        local equipInstanceData = getEquipByInstId(equipInstId)
        local templateId = equipInstanceData.templateId
        local _, equipData = Tables.equip.equipBasicTable:TryGetValue(templateId)
        local suitId = equipData.suitID
        if not suit2Slots[suitId] then
            suit2Slots[suitId] = {}
        end
        if not focusSuitId or focusSuitId == suitId then
            suitTable[suitId] = suitTable[suitId] and suitTable[suitId] + 1 or 1
            suit2Slots[suitId][slotIndex] = true
        end
    end

    for suitId, suitCount in pairs(suitTable) do
        table.insert(suitInfoList, {
            suitId = suitId,
            suitCount = suitCount,
        })
    end

    suitInfoList = lume.sort(suitInfoList, function(a, b)
        return a.suitCount > b.suitCount
    end)

    return suitInfoList, suit2Slots
end

function getCharTableData(charTemplateId)
    local tableData = nil
    local res, characterData = Tables.character.characterTable:TryGetValue(charTemplateId)
    if res then
        tableData = characterData
    end
    return tableData
end

-- Base 底值
function getCharBaseAttributes(instId, baseTypeMask)
    local curSquadSlot = GameInstance.player.squadManager:GetSlotInCurSquad(instId)
    if curSquadSlot and curSquadSlot.character.isValid then
        return _getSlotBaseAttributes(curSquadSlot, baseTypeMask)
    end

    local charInfo = getPlayerCharInfoByInstId(instId)
    local weaponInst = getWeaponByInstId(charInfo.weaponInstId)
    local armedTypeMask = UIConst.CHAR_INFO_ATTRIBUTE_NONE_FILTER_MASK
    return getCharPaperAttributes(charInfo.templateId, charInfo.level, charInfo.breakStage, {}, charInfo.weaponInstId, weaponInst.attachedGemInstId, true, armedTypeMask)
end

function getCharArmedAttributes(instId, armedTypeMask, baseTypeMask)
    local curSquadSlot = GameInstance.player.squadManager:GetSlotInCurSquad(instId)
    if curSquadSlot and curSquadSlot.character.isValid then
        return _getSlotArmedAttributes(curSquadSlot, armedTypeMask, baseTypeMask)
    end

    local charInfo = getPlayerCharInfoByInstId(instId)
    local equipList = {}
    for _, equipInstId in pairs(charInfo.equipCol) do
        table.insert(equipList, equipInstId)
    end
    local weaponInst = getWeaponByInstId(charInfo.weaponInstId)
    return getCharPaperAttributes(charInfo.templateId, charInfo.level, charInfo.breakStage, equipList, charInfo.weaponInstId, weaponInst.attachedGemInstId, false, armedTypeMask)
end

function getCharFinalAttributes(instId)
    local curSquadSlot = GameInstance.player.squadManager:GetSlotInCurSquad(instId)
    if curSquadSlot and curSquadSlot.character.isValid then
        return _getSlotFinalAttributes(curSquadSlot)
    end

    local charInfo = getPlayerCharInfoByInstId(instId)
    local equipList = {}
    for _, equipInstId in pairs(charInfo.equipCol) do
        table.insert(equipList, equipInstId)
    end
    local weaponInst = getWeaponByInstId(charInfo.weaponInstId)
    return getCharPaperAttributes(charInfo.templateId, charInfo.level, charInfo.breakStage, equipList, charInfo.weaponInstId, weaponInst.attachedGemInstId, false)
end

function checkCharInTeam(charId, teamIndex)
    if not teamIndex or teamIndex <= 0 then
        return -1
    end

    local teamInfo = GameInstance.player.charBag.teamList[CSIndex(teamIndex)]
    local memberList = teamInfo.memberList
    for index = 1, memberList.Count do
        local teamMember = memberList[CSIndex(index)]
        local instId = teamMember.charId
        if instId == charId then
            return index
        end
    end
    return -1
end

function getCharInfoList(csTeamIndex)
    local charBag = GameInstance.player.charBag
    local charInfoList = {}
    local playerChars = charBag.charInfos
    if csTeamIndex == nil then
        csTeamIndex = GameInstance.player.squadManager.curSquadIndex
    end
    local teamInfo = charBag.teamList[csTeamIndex]
    local memberList = teamInfo.memberList

    for i = 1, memberList.Count do
        local teamMember = memberList[CSIndex(i)]
        local instId = teamMember.charId
        local charInfo = playerChars[instId]
        local templateId = charInfo.templateId
        local charData = getCharTableData(templateId)
        local item = {
            instId = instId,
            templateId = charInfo.templateId,
            level = charInfo.level,
            ownTime = charInfo.ownTime,
            rarity = charData.rarity,
            slotIndex = i,
            slotReverseIndex = Const.BATTLE_SQUAD_MAX_CHAR_NUM - i,
        }
        table.insert(charInfoList, item)
    end

    for instId, charInfo in pairs(playerChars) do
        if checkCharInTeam(instId, LuaIndex(csTeamIndex)) <= 0 then
            local templateId = charInfo.templateId
            local charData = getCharTableData(templateId)

            local item = {
                instId = instId,
                templateId = templateId,
                ownTime = charInfo.ownTime,
                level = charInfo.level,
                rarity = charData.rarity,
                slotIndex = Const.BATTLE_SQUAD_MAX_CHAR_NUM + 1,
                slotReverseIndex = -1,
            }
            table.insert(charInfoList, item)
        end
    end

    return charInfoList
end

function getDeltaAtrributesData(tmpAttributeData, curAttributeData, getAll)
    if tmpAttributeData == nil or curAttributeData == nil then
        return {}, false
    end

    local attributeTable = {}
    local tmpAttributeIds = {}
    local hasDiff = false
    for attributeId, v in pairs(tmpAttributeData) do
        local value = v
        local info = {
            attributeId = attributeId,
            value = value,
            mode = UIConst.AttributeShowNumMode.ShowDeltaNum,
        }
        local curValue = 0
        if curAttributeData[attributeId] ~= nil then
            curValue = curAttributeData[attributeId]
        end
        if curValue ~= value then
            hasDiff = true
            info.value = value
            info.curValue = curValue
            tmpAttributeIds[attributeId] = true
            table.insert(attributeTable, info)
        elseif getAll then
            info.value = value
            info.curValue = curValue
            table.insert(attributeTable, info)
            tmpAttributeIds[attributeId] = true
        end
    end

    for attributeId, v in pairs(curAttributeData) do
        local curValue = v
        local value = 0
        if (tmpAttributeData[attributeId] == nil or getAll) and not tmpAttributeIds[attributeId] then

            local info = {
                attributeId = attributeId,
                value = value,
                curValue = curValue,
                mode = UIConst.AttributeShowNumMode.ShowDeltaNum,
            }
            table.insert(attributeTable, info)
            hasDiff = true
        end
    end

    return attributeTable, hasDiff
end

function getCharNum()
    local troopNum = GameInstance.player.charBag.charCount
    local totalNum = #Tables.character.characterTable
    return troopNum, totalNum
end

function getEquipTbDataByEquipInfo(equipInfo)
    local res = nil
    if equipInfo then
        local itemId = equipInfo.itemId
        local _, equipData = Tables.equip.equipBasicTable:TryGetValue(itemId)
        res = equipData
    end

    return res
end

function getLeaderCharInfo()
    local leaderIndex = GameInstance.player.squadManager.leaderIndex
    local curSquad = GameInstance.player.squadManager.curSquad
    local slot = curSquad.slots[leaderIndex]
    local charId = slot.charId

    local playerChar = getPlayerCharInfo(charId)
    if playerChar ~= nil then
        local charInfo = {
            instId = playerChar.instId,
            templateId = playerChar.templateId,
        }
        return charInfo
    else
        return nil
    end
end

function getResPartNum(partNum)
    local res = partNum
    if partNum == Tables.globalConst.charEquipSlotPartTypes.Count then
        res = res - 1
    end
    return math.floor(res)
end

function getCharDisplayData(charId, charInstId)
    if charInstId and not charId then
        local charInfo = getPlayerCharInfoByInstId(charInstId)
        charId = charInfo.charId
    end
    local data
    local res, displayData = DataManager.characterDisplayConfig.data:TryGetValue(charId)
    if res then
        data = displayData
    end
    return data
end

function getCharHeightData(charHeight)
    local res, displayData = DataManager.characterHeightConfig.heightDataDict:TryGetValue(charHeight)
    if not res then
        return
    end

    return displayData
end

function getCharCurAttributeData(charId)
    local charInfo = getPlayerCharInfo(charId)
    local level = charInfo.level
    local equipItemIds = {}
    local attributeData = getPlayerCharAllAttributes(charId, level, equipItemIds)
    return attributeData
end

function getCharHeadSpriteName(templateId)
    return UIConst.UI_SPRITE_CHAR_HEAD, UIConst.UI_CHAR_HEAD_PREFIX .. templateId
end

function getCharPaperAttributes(templateId, level, breakStage, equips, weaponInstId, gemInstId, onlyBase, armedTypeMask)
    if onlyBase == nil then
        onlyBase = true
    end
    if armedTypeMask == nil then
        armedTypeMask = UIConst.CHAR_INFO_ATTRIBUTE_ALL_FILTER_MASK
    end
    local attributes = {}
    local hasAttribute, attributeData = CS.Beyond.Gameplay.DataManager.instance
                                          .characterAttributeTable:TryGetPaperDataForLua(templateId, level, breakStage, equips, weaponInstId, gemInstId, armedTypeMask) -- 最后一个参数传 true (仅计算装备ADD属性)

    if not hasAttribute then
        if not weaponInstId then
            weaponInstId = "nil"
        end
        logger.error("CharInfoUtils->Can't get char attributes, templateId:" .. templateId
                .. ", level:" .. level
                .. ", breakStage:" .. breakStage
                .. ", equips:" .. inspect(equips)
                .. ", weaponInstId:" .. weaponInstId
        )
        return attributes
    end

    for _, attributeType in ipairs(UIConst.CHAR_INFO_ALL_SHOW_ATTRIBUTES) do
        local attributeName = Const.ATTRIBUTE_TYPE_2_ATTRIBUTE_DATA_KEY[attributeType]
        if attributeData[attributeName] then
            local attributeValue = attributeData[attributeName]
            attributes[attributeType] = attributeValue
        end
    end

    return attributes
end

function _getSlotBaseAttributes(slot, typeMask)
    if typeMask == nil then
        typeMask = UIConst.CHAR_INFO_ATTRIBUTE_ALL_FILTER_MASK
    end

    local attributes = {}
    local abilityCom = slot.character.obj.abilityCom
    for _, attributeType in ipairs(UIConst.CHAR_INFO_ALL_SHOW_ATTRIBUTES) do
        attributes[attributeType] = abilityCom.attributes:GetBaseValue(attributeType, typeMask)
    end
    return attributes
end

function _getSlotArmedAttributes(slot, armedTypeMask, baseTypeMask)
    if armedTypeMask == nil then
        armedTypeMask = UIConst.CHAR_INFO_ATTRIBUTE_ALL_FILTER_MASK
    end

    if baseTypeMask == nil then
        baseTypeMask = UIConst.CHAR_INFO_ATTRIBUTE_ALL_FILTER_MASK
    end

    local attributes = {}
    local abilityCom = slot.character.obj.abilityCom

    for _, attributeType in ipairs(UIConst.CHAR_INFO_ALL_SHOW_ATTRIBUTES) do
        attributes[attributeType] = abilityCom.attributes:GetArmedValue(attributeType, armedTypeMask, baseTypeMask)
    end
    return attributes
end

function _getSlotFinalAttributes(slot)
    local attributes = {}
    local abilityCom = slot.character.obj.abilityCom

    for _, attributeType in ipairs(UIConst.CHAR_INFO_ALL_SHOW_ATTRIBUTES) do
        attributes[attributeType] = abilityCom.attributes:GetValue(attributeType)
    end
    return attributes
end



--region weapon
function getAllWeaponList(weaponType)
    local weaponList = {}
    local res, weaponInstDict = GameInstance.player.inventory:TryGetAllWeaponInstItems()
    if res then
        for weaponInstId, itemBundle in pairs(weaponInstDict) do
            local instInfo = getWeaponInstInfo(weaponInstId)
            local weaponInfo = FilterUtils.processWeapon(instInfo.weaponTemplateId, instInfo.weaponInstId)
            weaponInfo.instInfo = instInfo

            if not weaponType or instInfo.weaponCfg.weaponType == weaponType then
                table.insert(weaponList, weaponInfo)
            end
        end
    end
    return weaponList
end

function getWeaponInstInfo(weaponInstId)
    local res, weaponInstDict = GameInstance.player.inventory:TryGetAllWeaponInstItems()
    local itemBundle = weaponInstDict[weaponInstId]
    local weaponInst = itemBundle.instData
    local weaponTemplateId = weaponInst.templateId
    local _, itemCfg = Tables.item.itemTable:TryGetValue(weaponTemplateId)
    local weaponExhibitInfo = CharInfoUtils.getWeaponExhibitBasicInfo(weaponTemplateId, weaponInstId)
    local mainAttributeList, subAttributeList = CharInfoUtils.getWeaponShowAttributes(weaponInstId)
    local _, weaponCfg = Tables.weapon.weaponBasicTable:TryGetValue(weaponTemplateId)
    local data = {
        weaponInst = weaponInst,
        weaponInstId = weaponInst.instId,
        weaponTemplateId = weaponTemplateId,
        weaponExhibitInfo = weaponExhibitInfo,
        mainAttributeList = mainAttributeList,
        subAttributeList = subAttributeList,
        itemCfg = itemCfg,
        weaponCfg = weaponCfg,
    }
    return data
end

function getCharCurWeapon(charInstId)
    local charInfo = getPlayerCharInfoByInstId(charInstId)
    local weaponInstId = charInfo.weaponInstId
    return getWeaponInstInfo(weaponInstId)
end

function getWeaponByInstId(weaponInstId)
    local _, weaponInst = GameInstance.player.inventory:TryGetWeaponInst(weaponInstId)
    if not weaponInst then
        return
    end

    local equipInstanceData = weaponInst.instData
    return equipInstanceData
end

function getGemByInstId(gemInstId)
    local _, getInst = GameInstance.player.inventory:TryGetGemInst(gemInstId)
    if not getInst then
        return
    end

    local gemInstData = getInst.instData
    return gemInstData
end

function getWeaponBreakthroughInfo(weaponInstId, breakthroughLevel)
    local _, weaponInst = GameInstance.player.inventory:TryGetWeaponInst(weaponInstId)
    local weaponInstData = weaponInst.instData
    if not weaponInstData then
        logger.error("CharInfoUtils->Can't get weapon inst from inventory, weaponInstId: " .. weaponInstId)
        return
    end
    if not breakthroughLevel then
        breakthroughLevel = weaponInstData.breakthroughLv
    end

    local weaponTemplateId = weaponInst.id
    local _, weaponCfg = Tables.weapon.weaponBasicTable:TryGetValue(weaponTemplateId)
    if not weaponCfg then
        logger.error("CharInfoUtils->Can't get weapon basic info, templateId: " .. weaponTemplateId)
        return
    end

    local breakthroughTemplateId = weaponCfg.breakthroughTemplateId
    local _, breakthroughTemplateCfg = Tables.weapon.weaponBreakThroughTemplateTable:TryGetValue(breakthroughTemplateId)
    if not breakthroughTemplateCfg then
        logger.error("CharInfoUtils->Can't get weapon breakthrough info, breakthroughTemplateId: " .. breakthroughTemplateId)
        return
    end

    return breakthroughTemplateCfg.list[breakthroughLevel]
end

-- TODO 其实感觉这个接口传一个InstId也够了，后续可以改一下
function getWeaponExhibitBasicInfo(weaponTemplateId, weaponInstId)
    local _, weaponCfg = Tables.weapon.weaponBasicTable:TryGetValue(weaponTemplateId)
    if not weaponCfg then
        logger.error("CharInfoUtils->Can't get weapon basic info, templateId: " .. weaponTemplateId)
        return
    end

    local _, weaponItemCfg = Tables.item.itemTable:TryGetValue(weaponTemplateId)
    if not weaponItemCfg then
        logger.error("CharInfoUtils->Can't get weapon item info, templateId: " .. weaponTemplateId)
        return
    end

    local breakthroughTemplateId = weaponCfg.breakthroughTemplateId
    local _, breakthroughTemplateCfg = Tables.weapon.weaponBreakThroughTemplateTable:TryGetValue(breakthroughTemplateId)
    if not breakthroughTemplateCfg then
        logger.error("CharInfoUtils->Can't get weapon breakthrough info, breakthroughTemplateId: " .. breakthroughTemplateId)
        return
    end
    local weaponInst = getWeaponByInstId(weaponInstId)

    local levelUpTemplateId = weaponCfg.levelTemplateId
    local _, levelUpCfg = Tables.weapon.weaponUpgradeTemplateTable:TryGetValue(levelUpTemplateId)
    local nextLvExp = -1
    local nextLvGold = -1
    if levelUpCfg.list.Count >= CSIndex(weaponInst.weaponLv + 1) then
        nextLvExp = levelUpCfg.list[CSIndex(weaponInst.weaponLv)].lvUpExp
        nextLvGold = levelUpCfg.list[CSIndex(weaponInst.weaponLv)].lvUpGold
    end

    -- 武器实际突破等级从0开始，跳过第一行
    local maxLv = weaponCfg.maxLv
    local weaponBreakthroughLv = weaponInst.breakthroughLv
    local stageLv = breakthroughTemplateCfg.list[CSIndex(1)].breakthroughLv -- 默认值
    local maxBreakthroughLv = 0
    local breakthroughInfoList = {}
    for i = 2, breakthroughTemplateCfg.list.Count do
        local breakLevelCfg = breakthroughTemplateCfg.list[CSIndex(i)]
        local realBreakthroughLv = breakLevelCfg.breakthroughShowLv - 1
        if weaponBreakthroughLv >= realBreakthroughLv then
            stageLv = breakLevelCfg.breakthroughLv
        end
        if maxLv >= breakLevelCfg.breakthroughLv then
            maxBreakthroughLv = realBreakthroughLv
            table.insert(breakthroughInfoList, {
                isHide = false,
                isBigBreak = false,
            })
        end
    end

    local gemItemCfg
    local gemInst
    if weaponInst.attachedGemInstId and weaponInst.attachedGemInstId > 0 then
        gemInst = getGemByInstId(weaponInst.attachedGemInstId)
        local gemTemplateId = gemInst.templateId
        gemItemCfg = Tables.item.itemTable:GetValue(gemTemplateId)
    end

    local weaponExhibitInfo = {}
    weaponExhibitInfo.weaponInst = weaponInst
    weaponExhibitInfo.weaponCfg = weaponCfg
    weaponExhibitInfo.itemCfg = weaponItemCfg
    weaponExhibitInfo.gemItemCfg = gemItemCfg
    weaponExhibitInfo.gemInst = gemInst

    weaponExhibitInfo.curLv = weaponInst.weaponLv
    weaponExhibitInfo.maxLv = maxLv
    weaponExhibitInfo.stageLv = math.min(stageLv, maxLv)

    weaponExhibitInfo.nextLvGold = nextLvGold
    weaponExhibitInfo.nextLvExp = nextLvExp
    weaponExhibitInfo.curExp = weaponInst.exp

    weaponExhibitInfo.breakthroughGold = breakthroughTemplateCfg.list[weaponBreakthroughLv].breakthroughGold
    weaponExhibitInfo.curBreakthroughLv = weaponInst.breakthroughLv
    weaponExhibitInfo.maxBreakthroughLv = maxBreakthroughLv
    weaponExhibitInfo.breakthroughTemplateCfg = breakthroughTemplateCfg
    weaponExhibitInfo.breakthroughInfoList = breakthroughInfoList

    return weaponExhibitInfo
end

function mergeWeaponShowAttributes(mainAttributeTuple, subAttributeTupleList)
    local mainAttrDict = {}
    local mainAttrData = _generateWeaponAttributeData(mainAttributeTuple)
    mainAttrDict[mainAttrData.attrType] = {
        [mainAttrData.modifierType] = mainAttrData,
    }
    local subAttrDict = {}
    for _, subAttributeTuple in pairs(subAttributeTupleList) do
        local subAttrData = _generateWeaponAttributeData(subAttributeTuple)
        if mainAttrDict[subAttrData.attrType] and mainAttrDict[subAttrData.attrType][subAttrData.modifierType] then
            local mainAttrData = mainAttrDict[subAttrData.attrType][subAttrData.modifierType]
            mainAttrData.attrValue = mainAttrData.attrValue + subAttrData.attrValue
            mainAttrDict[subAttrData.attrType][subAttrData.modifierType] = mainAttrData
        elseif subAttrDict[subAttrData.attrType] then
            if subAttrDict[subAttrData.attrType][subAttrData.modifierType] then
                local otherSubAttrData = subAttrDict[subAttrData.attrType][subAttrData.modifierType]
                otherSubAttrData.attrValue = otherSubAttrData.attrValue + subAttrData.attrValue
                subAttrDict[subAttrData.attrType][subAttrData.modifierType] = otherSubAttrData
            else
                subAttrDict[subAttrData.attrType][subAttrData.modifierType] = subAttrData
            end
        else
            subAttrDict[subAttrData.attrType] = {
                [subAttrData.modifierType] = subAttrData,
            }
        end
    end
    return mainAttrDict, subAttrDict
end

function getWeaponShowAttributes(instanceId, gemInstId, level, breakthroughLevel)
    local mainAttrDict, subAttrDict = getWeaponShowAttributeDict(instanceId, gemInstId, level, breakthroughLevel)

    local mainAttrShowAttributes = AttributeUtils.generateAttributeShowInfoListByModifierGroup(mainAttrDict)
    local subAttrShowAttributes = AttributeUtils.generateAttributeShowInfoListByModifierGroup(subAttrDict)

    return mainAttrShowAttributes, subAttrShowAttributes
end

function getWeaponShowAttributesByTemplateId(templateId, level, breakthroughLevel)
    local hasValue, mainAttributeTuple, subAttributeTupleList = CS.Beyond.Gameplay.WeaponUtil.TryGetWeaponAttributeModifierDataByTemplateAndLevel(templateId, level, breakthroughLevel)
    if hasValue then
        local mainAttrDict, subAttrDict = mergeWeaponShowAttributes(mainAttributeTuple, subAttributeTupleList)

        local mainAttrShowAttributes = AttributeUtils.generateAttributeShowInfoListByModifierGroup(mainAttrDict)
        local subAttrShowAttributes = AttributeUtils.generateAttributeShowInfoListByModifierGroup(subAttrDict)

        return mainAttrShowAttributes, subAttrShowAttributes
    end
end

function getWeaponShowAttributesByTemplateIdWithBasicLevel(templateId)
    return getWeaponShowAttributesByTemplateId(templateId, 1, 0)
end

function getWeaponShowAttributesByTemplateIdWithMaxLevel(templateId)
    local result0, basicData = Tables.weapon.weaponBasicTable:TryGetValue(templateId)
    if result0 then
        local result1, breakThroughTemplateData = Tables.weapon.weaponBreakThroughTemplateTable:TryGetValue(basicData.breakthroughTemplateId)
        if result1 then
            return getWeaponShowAttributesByTemplateId(templateId, basicData.maxLv, #(breakThroughTemplateData.list))
        end
    end
end

function getWeaponShowAttributeDict(instanceId, gemInstId, level, breakthroughLevel)
    local hasValue, mainAttributeTuple, subAttributeTupleList
    if level and breakthroughLevel then
        hasValue, mainAttributeTuple, subAttributeTupleList = CS.Beyond.Gameplay.WeaponUtil.TryGetTargetLevelWeaponAttributeModifierData(instanceId, gemInstId, level, breakthroughLevel)
    else
        hasValue, mainAttributeTuple, subAttributeTupleList = CS.Beyond.Gameplay.WeaponUtil.TryGetWeaponAttributeModifierData(instanceId, gemInstId)
    end
    if not hasValue then
        logger.error("CharInfoUtils->Can't get weapon attributes, instanceId:" .. instanceId)
        return
    end

    local originMainAttributeTuple, originSubAttributeTupleList
    if level and breakthroughLevel then
        hasValue, originMainAttributeTuple, originSubAttributeTupleList = CS.Beyond.Gameplay.WeaponUtil.TryGetTargetLevelWeaponAttributeModifierData(instanceId, nil, level, breakthroughLevel)
    else
        hasValue, originMainAttributeTuple, originSubAttributeTupleList = CS.Beyond.Gameplay.WeaponUtil.TryGetWeaponAttributeModifierData(instanceId)
    end

    local newMainAttributes, newSubAttributes = mergeWeaponShowAttributes(mainAttributeTuple, subAttributeTupleList)
    local originMainAttributes, originSubAttributes = mergeWeaponShowAttributes(originMainAttributeTuple, originSubAttributeTupleList)

    -- 如果加了宝珠后有属性变化
    for attrType, modifierDict in pairs(newMainAttributes) do
        for modifierType, attrData in pairs(modifierDict) do
            local hasOriginAttr = originMainAttributes[attrType] ~= nil and originMainAttributes[attrType][modifierType] ~= nil
            local diffOriginAttrValue = (not hasOriginAttr) or math.abs(originMainAttributes[attrType][modifierType].attrValue - attrData.attrValue) > 0.0001

            if diffOriginAttrValue then
                attrData.extraInfo = {
                    hasGemAddOn = true,
                }
            end
        end
    end

    for attrType, modifierDict in pairs(newSubAttributes) do
        for modifierType, attrData in pairs(modifierDict) do
            local hasOriginAttr = originSubAttributes[attrType] ~= nil and originSubAttributes[attrType][modifierType] ~= nil
            local diffOriginAttrValue = (not hasOriginAttr) or math.abs(originSubAttributes[attrType][modifierType].attrValue - attrData.attrValue) > 0.0001

            if diffOriginAttrValue then
                attrData.extraInfo = {
                    hasGemAddOn = true,
                }
            end
        end
    end

    return newMainAttributes, newSubAttributes
end

--function _mergeWeaponAttributeTuple(mainAttrDict, subAttrDict)
--    local newSubAttrDict = {}
--    for subAttrType, subAttrData in pairs(subAttrDict) do
--        if mainAttrDict[subAttrType] then
--            local mainModifier = mainAttrDict[subAttrType].modifierType
--            local subModifier = subAttrData.modifierType
--            if mainModifier == subModifier then
--                local mainAttrData = mainAttrDict[subAttrType]
--                mainAttrData.attrValue = mainAttrData.attrValue + subAttrData.attrValue
--                mainAttrDict[subAttrType] = mainAttrData
--            else
--                newSubAttrDict[subAttrType] = subAttrData
--            end
--        else
--            newSubAttrDict[subAttrType] = subAttrData
--        end
--    end
--
--    return mainAttrDict, newSubAttrDict
--end

function _generateWeaponAttributeData(attrTuple)
    local attrData = {}
    local attrType, modifierType, attrValue = attrTuple.Item1, attrTuple.Item2, attrTuple.Item3

    attrData.attrType = attrType
    attrData.modifierType = modifierType
    attrData.attrValue = attrValue
    return attrData
end
--endregion


--region talent
function getCharCurTalent(instId)
    local charInfo = getPlayerCharInfoByInstId(instId)
    local charId = charInfo.templateId
    local breakStage = charInfo.breakStage
    local talents = getCharActiveTalent(charId, breakStage)
    return talents
end

function getCharTalentInTable(templateId, breakStage)
    local charData = getCharTableData(templateId)
    local talentDataBundle = charData.talentDataBundle
    local talents = {}
    for _, talentData in pairs(talentDataBundle) do
        local talentBreakStage = talentData.breakStage
        if talentBreakStage <= breakStage then
            table.insert(talents, talentData)
        end
    end
    return talents
end

function getCharBreakStageTalents(templateId, breakStage, targetBreakStage, needCurrent)
    local talents = getCharActiveTalent(templateId, breakStage)
    local targetTalents = getCharTalentInTable(templateId, targetBreakStage)

    local unlockTalents = {}
    local enhancedTalents = {}

    local tmpUnlockTalents = {}
    local tmpEnhancedTalents = {}

    for _, targetTalent in pairs(targetTalents) do
        local tmpBreakStage = targetTalent.breakStage
        local targetIndex = targetTalent.talentIndex
        local tmpUnlockTalent = tmpUnlockTalents[targetIndex]
        local tmpEnhancedTalent = tmpEnhancedTalents[targetIndex]
        -- 新解锁的
        if not talents:ContainsKey(targetIndex) then
            if not tmpUnlockTalent then
                tmpUnlockTalents[targetIndex] = targetTalent
            elseif tmpUnlockTalent.breakStage > tmpBreakStage then
                tmpUnlockTalents[targetIndex] = targetTalent
            end
            -- 强化的
        elseif talents[targetIndex].breakStage < targetTalent.breakStage or needCurrent then
            if not tmpEnhancedTalent then
                tmpEnhancedTalents[targetIndex] = targetTalent
            elseif tmpEnhancedTalent.breakStage == talents[targetIndex].breakStage then
                tmpEnhancedTalents[targetIndex] = targetTalent
            elseif targetTalent.breakStage ~= talents[targetIndex].breakStage and tmpEnhancedTalent.breakStage >
                    targetTalent.breakStage then
                tmpEnhancedTalents[targetIndex] = targetTalent
            end
        end
    end

    for _, talent in pairs(tmpUnlockTalents) do
        table.insert(unlockTalents, {
            talentData = talent
        })
    end

    for targetIndex, talent in pairs(tmpEnhancedTalents) do
        table.insert(enhancedTalents, {
            talentData = needCurrent and talents[targetIndex] or talent,
            nextBreakStage = talent.breakStage,
        })
    end

    local resTalents = {
        unlockTalents = unlockTalents,
        enhancedTalents = enhancedTalents,
    }

    return resTalents

end

function getCharFacSkillUnlockBreakStage(templateId, facSkillId)
    local breakStage = -1
    local facSkills = Tables.character.characterTable:GetValue(templateId).facSkills
    for _, facSkill in pairs(facSkills) do
        if facSkill.skillId == facSkillId then
            breakStage = facSkill.breakStage
            break
        end
    end
    return breakStage
end

function getFacSkillSlotIndex(templateId)
    local index2skill = {}
    local skill2Index = {}
    local charData = getCharTableData(templateId)
    local facSkills = charData.facSkills

    for _, facSkill in pairs(facSkills) do
        local skillIndex = facSkill.skillIndex
        local skillId = facSkill.skillId
        if not index2skill[skillIndex] then
            index2skill[skillIndex] = {}
        end
        skill2Index[skillId] = skillIndex
        index2skill[skillIndex][skillId] = facSkill
    end

    return index2skill, skill2Index
end

function getCharBreakStageFacSkills(templateId, breakStage, targetBreakStage, needCurrent)
    local skills = GameInstance.player.facCharacterSystem:GetSkill(templateId, breakStage)
    local targetSkills = GameInstance.player.facCharacterSystem:GetSkill(templateId, targetBreakStage)
    local unlockFacSkills = {}
    local upgradeFacSkills = {}
    local curSkills = {}
    local tmpSkills = {}

    local index2skill, skill2Index = getFacSkillSlotIndex(templateId)

    for _, facSkillId in pairs(skills) do
        local skillIndex = skill2Index[facSkillId]
        curSkills[skillIndex] = facSkillId
    end

    for _, facSkillId in pairs(targetSkills) do
        local skillIndex = skill2Index[facSkillId]
        tmpSkills[skillIndex] = facSkillId
    end

    for skillIndex, facSkillId in pairs(tmpSkills) do
        if not curSkills[skillIndex] then
            local skillData = Tables.factoryTable.skillData:GetValue(facSkillId)
            table.insert(unlockFacSkills, skillData)
        end
    end

    for skillIndex, facSkillId in pairs(curSkills) do
        local res, needBreakStage = GameInstance.player.facCharacterSystem:HaveAdvancedSkill(templateId, facSkillId)
        local skillData = Tables.factoryTable.skillData:GetValue(facSkillId)
        if needCurrent then
            table.insert(upgradeFacSkills, skillData)
        elseif (res and needBreakStage == targetBreakStage) then
            local nextSkillId = tmpSkills[skillIndex]
            skillData = Tables.factoryTable.skillData:GetValue(nextSkillId)
            table.insert(upgradeFacSkills, skillData)
        end
    end

    local facSkills = {
        unlockFacSkills = unlockFacSkills,
        upgradeFacSkills = upgradeFacSkills,
    }
    return facSkills
end

function getCharActiveTalent(templateId, breakStage)
    local res, talents = DataManager:TryGetCharacterValidTalent(templateId, breakStage, 0)
    return talents
end

function getTalentSkillData(talentData)
    local skillDatas = {}
    for _, talentEffect in pairs(talentData.talentEffects) do
        if talentEffect.talentEffectType == GEnums.TalentEffectType.AddPassiveSkill then
            local skillId = talentEffect.passiveSkillId
            local level = talentEffect.passiveSkillLevel
            local res, skillPatchData = DataManager:TryGetSkillPatchData(skillId, level)
            if res then
                table.insert(skillDatas, skillPatchData)
            end
        end
    end
    return skillDatas
end

function getTalentMaxBreakStage(templateId, talentIndex)
    local characterData = getCharTableData(templateId)
    local maxBreakStage = -1
    local talentDataBundle = characterData.talentDataBundle
    for luaIndex = 1, talentDataBundle.Count do
        local talent = talentDataBundle[CSIndex(luaIndex)]
        if talent.talentIndex == talentIndex then
            maxBreakStage = math.max(maxBreakStage, talent.breakStage)
        end
    end
    return maxBreakStage
end
--endregion

--region skill

function getSkillType(templateId, skillId)
    local res, skillTable = Tables.skillLockTable:TryGetValue(templateId)
    if res then
        local bundleData = skillTable.BundleData
        for _, skillData in pairs(bundleData) do
            if skillData.skillId == skillId then
                return skillData.skillType
            end
        end
    end
    return nil
end

function getPlayerCharSkillByTypeUnlock(charInstId, templateId, skillType, level, teamIndex)
    return getPlayerCharSkillByType(charInstId, templateId, skillType, level, true, teamIndex)
end

function getSkillDataById(templateId, skillId, level)
    local _, skillPatchData = DataManager:TryGetSkillPatchData(skillId, level)
    local _, skillTable = Tables.skillLockTable:TryGetValue(templateId)
    local bundleData

    for index = 1, skillTable.BundleData.Count do
        local data = skillTable.BundleData[CSIndex(index)]
        if data.skillId == skillId then
            bundleData = data
            break
        end
    end

    local skillData = {
        patchData = skillPatchData,
        bundleData = bundleData,
        level = level,
    }
    return skillData
end

function getPlayerCharSkillByType(charInstId, templateId, skillType, level, onlyUnlock, teamIndex)
    -- 获取一下CharInfo
    local charInfo
    if charInstId ~= nil and not templateId then
        charInfo = getPlayerCharInfoByInstId(charInstId)
        templateId = charInfo.templateId
    elseif templateId ~= nil then
        local playerChar = getPlayerCharInfo(templateId)
        charInfo = playerChar
    end

    -- 先读下表里的数据
    local _, skillTable = Tables.skillLockTable:TryGetValue(templateId)
    local bundleData
    if skillTable then
        bundleData = skillTable.BundleData
    end

    local skills = {}
    local skillLevelUpData = getCharSkillLevelData(templateId)

    local index = checkCharInTeam(charInstId, teamIndex)
    local teamNormalSkillId
    if index > 0 then
        local teamInfo = GameInstance.player.charBag.teamList[CSIndex(teamIndex)]
        local memberList = teamInfo.memberList
        local teamMember = memberList[CSIndex(index)]
        teamNormalSkillId = teamMember.normalSkillId
    end

    if skillTable and bundleData then
        for index = 1, bundleData.Count do
            local maxLevel = level
            local data = bundleData[CSIndex(index)]
            if data.skillType == skillType then
                local skillId = data.skillId
                local inUse = true
                if skillType == Const.SkillTypeEnum.NormalSkill then
                    if teamNormalSkillId then
                        inUse = skillId == teamNormalSkillId
                    else
                        inUse = skillId == charInfo.normalSkillId
                    end
                end

                local res, skillInfo = GameInstance.player.charBag:TryGetCharSkillInfo(charInstId, skillId)
                local unlock = res or skillType == Const.SkillTypeEnum.NormalAttack
                if res then
                    if not level then
                        level = skillInfo.level
                    end
                    maxLevel = skillInfo.maxLevel
                else
                    if not level then
                        level = 1
                    end
                    maxLevel = level
                end

                local realMaxLevel = skillLevelUpData[skillId] and skillLevelUpData[skillId].realMaxLevel or maxLevel

                local find, skillData = Tables.skillPatchTable:TryGetValue(skillId)
                if find and skillData then
                    local _, skillPatchData = DataManager:TryGetSkillPatchData(skillId, level)
                    local btnSkillInfo = {
                        skillId = skillId,
                        patchData = skillPatchData,
                        bundleData = data,
                        level = level,
                        maxLevel = maxLevel,
                        inUse = inUse,
                        unlock = unlock,
                        realMaxLevel = realMaxLevel,
                        breakStage = data.breakStage,
                    }
                    if not onlyUnlock or (onlyUnlock and unlock) then
                        table.insert(skills, btnSkillInfo)
                    end
                end
            end
        end
    end

    -- 需要对unlock和非unlock排序
    table.sort(skills, Utils.genSortFunction({ "breakStage" }, true))

    return skills
end

function getPlayerCharCurSkills(charInstId, templateId, teamIndex)
    local skills = {}
    for skillType, btnIndex in pairs(UIConst.SKILL_TYPE_2_BTN_INDEX) do
        local skillList = getPlayerCharSkillByType(charInstId, templateId, skillType, nil, nil, teamIndex)
        skills[btnIndex] = skillList
    end
    return skills
end

function getUltimateSkillId(templateId)
    local _, skillTable = Tables.skillLockTable:TryGetValue(templateId)
    local bundleData = skillTable.BundleData
    if not bundleData then
        return nil
    end

    local skillId = nil
    for _, data in pairs(bundleData) do
        if data.skillType == GEnums.SkillType.UltimateSkill then
            return data.skillId
        end
    end
    return nil
end

function getSkillDataByTemplateId(templateId, skillType, level)
    local _, skillTable = Tables.skillLockTable:TryGetValue(templateId)
    local bundleData = skillTable.BundleData
    if not bundleData then
        return nil
    end

    local index = skillType:ToInt()
    if index < 0 or index >= Const.CHAR_SKILL_NUM then
        return nil
    end

    local skillId = nil
    for _, data in pairs(bundleData) do
        if data.skillType == skillType then
            skillId = data.skillId
        end
    end
    if skillId == nil then
        return nil
    end
    local _, skillData = Tables.skillPatchTable:TryGetValue(skillId)
    if not skillData then
        return nil
    end

    if not level then
        level = 1
    end
    return skillData.SkillPatchDataBundle[CSIndex(level)]
end

function getCharSkillLevelData(templateId)
    local data = {}
    local charData = getCharTableData(templateId)
    local skillLevelUp = charData.skillLevelUp
    for _, skillLevelData in pairs(skillLevelUp) do
        local skillId = skillLevelData.skillID
        local level = skillLevelData.level
        if not data[skillId] then
            data[skillId] = {
                realMaxLevel = 1,
            }
        end
        data[skillId][level] = skillLevelData
        data[skillId].realMaxLevel = math.max(data[skillId].realMaxLevel, level)
    end
    return data
end

function getSkillTypeName(skillType)
    local skillTypeText
    if skillType == Const.SkillTypeEnum.NormalSkill then
        skillTypeText = Language.LUA_NORMAL_SKILL
    elseif skillType == Const.SkillTypeEnum.UltimateSkill then
        skillTypeText = Language.LUA_ULTIMATE_SKILL
    else
        skillTypeText = Language.LUA_NORMAL_ATTACK
    end
    return skillTypeText
end

function getBreakStageUnlockSkills(templateId, breakStage)
    local charTable = getCharTableData(templateId)
    local skills = {}
    local res, breakStageEffectData = charTable.breakStageEffect:TryGetValue(breakStage)
    if res then
        skills = breakStageEffectData.skillUnlock
    end
    return skills
end

function getCharSkillUpgradeNextBreakStage(templateId, breakStage, skillType)
    local targetBreakStage
    local charTable = getCharTableData(templateId)
    local maxBreakStage = Tables.character.characterConst.maxBreak
    if maxBreakStage == breakStage then
        return targetBreakStage
    end

    for i = breakStage + 1, maxBreakStage do
        local res, breakStageEffectData = charTable.breakStageEffect:TryGetValue(i)
        if res then
            for _, data in pairs(breakStageEffectData.skillEffect) do
                if data.skillType == skillType then
                    targetBreakStage = i
                    break
                end
            end
        end

        if targetBreakStage then
            break
        end
    end
    return targetBreakStage
end

function classifyGemTerm(gemInst)
    local attributeTermList = {}
    local skillTermList = {}
    local termList = gemInst.termList
    for index = 1, termList.Count do
        local term = termList[CSIndex(index)]
        local termId = term.termId
        local termCost = term.cost

        local hasGem2Term, gem2TermData = Tables.weapon.GemTable:TryGetValue(termId)
        if not hasGem2Term then
            logger.error("GemInfoNode-> Can't get gem2TermData in [GemTable] for id " .. termId)
            return
        end

        local hasTermCurve, termCurve = Tables.weapon.GemTermTable:TryGetValue(gem2TermData.termEffect)
        if not hasTermCurve then
            logger.error("GemInfoNode-> Can't get termCurve in [GemTermTable] for id " .. termId)
            return
        end

        local termCfg = nil
        if hasTermCurve then
            for _, dataBundle in pairs(termCurve.dataBundle) do
                if dataBundle.cost == termCost then
                    termCfg = dataBundle
                end
            end
            if not termCfg then
                logger.error(string.format("GemInfoNode-> Can't get termCurve.dataBundle in [GemTermTable], termId[%s], termEffectId[%s], termCost[%s]", termId, gem2TermData.termEffect, termCost))
                return
            end
        end

        if hasGem2Term and hasTermCurve and termCfg then
            local _, termEffectCfg = Tables.weapon.TermEffectTable:TryGetValue(termCfg.effectId)
            if termEffectCfg and termEffectCfg.effectType == GEnums.GemEffectType.Attribute then
                local param = termCfg.param
                table.insert(attributeTermList, {
                    termEffectCfg = termEffectCfg,
                    param = param,
                })
            end

            if termEffectCfg and termEffectCfg.effectType == GEnums.GemEffectType.PassiveSkill then
                local param = termCfg.param
                table.insert(skillTermList, {
                    termEffectCfg = termEffectCfg,
                    param = param,
                })
            end
        end
    end
    return attributeTermList, skillTermList
end

--endregion

--region CharInfoProfile
function getCharInfoProfile(templateId)
    local profile = {}
    local charTable = getCharTableData(templateId)
    if charTable then
        profile = {
            profileVoice = charTable.profileVoice,
            profileRecord = charTable.profileRecord,
        }
    end
    return profile
end

--endregion
local UI_ASSETS_PATH = "Gameplay/UI/"
UI_NODE_PREFAB_PATH = UI_ASSETS_PATH .. "Prefabs/UINode.prefab"
UI_PANEL_PREFAB_PATH = UI_ASSETS_PATH .. "Prefabs/%s/%sPanel.prefab"
UI_PC_PANEL_PREFAB_PATH = UI_ASSETS_PATH .. "Prefabs/%s/%sPanel_PC.prefab"
UI_CONTROLLER_PANEL_PREFAB_PATH = UI_ASSETS_PATH .. "Prefabs/%s/%sPanel_Controller.prefab"
UI_ROOT_PREFAB_PATH = UI_ASSETS_PATH .. "Prefabs/%s/%sRoot.prefab"
UI_PANEL_CTRL_FILE_PATH = "UI/Panels/%s/%sCtrl"
UI_PANEL_MODEL_FILE_PATH = "UI/Panels/%s/%sModel"

-- TODO 如果Runtime改了 CUR_STANDARD，要再手动设置下这个值
CANVAS_DEFAULT_WIDTH = CS.Beyond.UI.CUR_STANDARD_HORIZONTAL_RESOLUTION
CANVAS_DEFAULT_HEIGHT = CS.Beyond.UI.CUR_STANDARD_VERTICAL_RESOLUTION

MARK_PROJECTILE_PREFAB_PATH = "Gameplay/Prefabs/Misc/Projectiles/MarkLineHint.prefab"

GUIDE_HIGHLIGHT_EFFECT_PATH = "Gameplay/Effects/DevOnly/Prefabs/GuideHighlightEffect.prefab"

UI_SPRITE_PATH = "Gameplay/UI/Sprites/%s.png"
UI_SPRITE_ITEM = "ItemIcon"
UI_SPRITE_ITEM_BIG = "ItemIconBig"
UI_SPRITE_ITEM_TIPS = "ItemTips"
UI_SPRITE_EQUIPMENT_LOGO = "EquipmentLogo"
UI_SPRITE_EQUIPMENT_LOGO_BIG = "EquipmentLogoBig"
UI_SPRITE_SKILL_ICON = "SkillIcon"
UI_SPRITE_CHAR_HEAD = "CharIcon"
UI_SPRITE_CHAR_PROFESSION = "CharProfessionIcon"
UI_SPRITE_CHAR_ELEMENT = "ElementIcon"
UI_SPRITE_CHAR_INFO = "CharInfo"
UI_SPRITE_WEAPON_EXHIBIT = "WeaponExhibit"
UI_SPRITE_WIKI_WEAPON_IMAGE = "Wiki/WeaponImage"
UI_SPRITE_PRTS = "PRTS"
UI_SPRITE_PRTS_ICON = "PRTS/Icon"

UI_SPRITE_ROUND_CHAR_HEAD = "CharRoundIcon"
UI_SPRITE_ATTRIBUTE_ICON = "AttributeIcon"
UI_SPRITE_EQUIP = "Equip"
UI_SPRITE_EQUIP_SUIT = "Suit"
UI_CHAR_HEAD_PREFIX = "icon_"
UI_CHAR_PROFESSION_PREFIX = "icon_profession_"
UI_CHAR_ELEMENT_PREFIX = "icon_element_"
UI_CHAR_ELEMENT_WHITE_PREFIX = "icon_element_white_"

UI_ROUND_CHAR_HEAD_PREFIX = "icon_round_"
UI_ATTRIBUTE_ICON_PREFIX = "icon_attribute_"
UI_EQUIP_PART_ICON_PREFIX = "icon_equip_part_"
UI_CHAR_INFO_CHAR_BG_PREFIX = "bg_charinfo_"
UI_SPRITE_MAP_ICON = "Map"
UI_SPRITE_GUIDE = "Guide"
UI_SPRITE_HEAD_LABEL_ICON = "HeadLabelIcon"
UI_SPRITE_CURRENCY_ICON = "MoneyIcon"
UI_SPRITE_WIKI_ICON = "Wiki"
UI_SPRITE_LEVEL_COLLECTION = "LevelCollection"
UI_SPRITE_REWARDS = "Rewards"
UI_SPRITE_INTERACT_OPTION_ICON = "InteractOptionIcon"

UI_SPRITE_MISSION_TYPE_ICON = "Mission/TypeIcon"
UI_SPRITE_MISSION_TITLE_BACKGROUND = "Mission/TitleBackground"

UI_SPRITE_GAME_SETTING = "GameSetting"

UI_SPRITE_CHAR_IMAGE_510 = "CharImg510"

ITEM_DEPOT_TYPE = {
    Factory = 1,
    Equip = 2,
    ExpCard = 4,

    MissionItem = 5,
}

FACTORY_DEPOT_SHOWING_TYPES = {
    GEnums.ItemShowingType.Ore,
    GEnums.ItemShowingType.Plant,
    GEnums.ItemShowingType.Intermediate,
    GEnums.ItemShowingType.Product,
    GEnums.ItemShowingType.Usable,
    GEnums.ItemShowingType.NormalBuilding,
    GEnums.ItemShowingType.SpecialBuilding,
}

do
    -- Drag & Drop
    UI_DRAG_DROP_SOURCE_TYPE = {
        Storage = 1,
        Repository = 2,
        QuickBar = 3,
        ItemBag = 4,
        FactoryDepot = 5,
        UseItemBar = 6,
        BuildModeSelect = 7,
    }

    -- 越大的越优先
    UI_CONTROLLER_DRAG_DROP_SOURCE_PRIORITY = {
        [UI_DRAG_DROP_SOURCE_TYPE.ItemBag] = 1,
        [UI_DRAG_DROP_SOURCE_TYPE.FactoryDepot] = 1,
        [UI_DRAG_DROP_SOURCE_TYPE.Repository] = 2,
        [UI_DRAG_DROP_SOURCE_TYPE.Storage] = 2,
    }
    UI_CONTROLLER_DRAG_DROP_SOURCE_PRIORITY_MAX = 100 -- UI_CONTROLLER_DRAG_DROP_SOURCE_PRIORITY 里的值必须小于这个值

    --工厂自己的存储接受的类型
    FACTORY_REPO_DROP_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.Storage,
            UI_DRAG_DROP_SOURCE_TYPE.Repository,
            UI_DRAG_DROP_SOURCE_TYPE.ItemBag,
            UI_DRAG_DROP_SOURCE_TYPE.FactoryDepot,
        },
        types = {
            GEnums.ItemType.Material,
        },
    }

    FACTORY_STORAGER_DROP_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.FactoryDepot,
            UI_DRAG_DROP_SOURCE_TYPE.Storage,
            UI_DRAG_DROP_SOURCE_TYPE.ItemBag,
        },
    }

    FACTORY_QUICK_BAR_DROP_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.Storage,
            UI_DRAG_DROP_SOURCE_TYPE.Repository,
            UI_DRAG_DROP_SOURCE_TYPE.ItemBag,
            UI_DRAG_DROP_SOURCE_TYPE.FactoryDepot,
            UI_DRAG_DROP_SOURCE_TYPE.QuickBar,
            UI_DRAG_DROP_SOURCE_TYPE.BuildModeSelect,
        },
        types = {
            GEnums.ItemType.NormalBuilding,
            GEnums.ItemType.SpecialBuilding,
            GEnums.ItemType.Logistics,
        },
    }

    ITEM_BAG_DROP_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.Storage,
            UI_DRAG_DROP_SOURCE_TYPE.Repository,
            UI_DRAG_DROP_SOURCE_TYPE.ItemBag,
            UI_DRAG_DROP_SOURCE_TYPE.FactoryDepot,
        },
    }

    ITEM_BAG_DROP_MASK_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.Storage,
            UI_DRAG_DROP_SOURCE_TYPE.Repository,
        },
    }

    USE_ITEM_BAR_DROP_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.ItemBag,
            UI_DRAG_DROP_SOURCE_TYPE.UseItemBar,
        },
    }

    FACTORY_DEPOT_DROP_ACCEPT_INFO = {
        sources = {
            UI_DRAG_DROP_SOURCE_TYPE.Storage,
            UI_DRAG_DROP_SOURCE_TYPE.Repository,
            UI_DRAG_DROP_SOURCE_TYPE.ItemBag,
        }
    }
end

UI_SPRITE_MAIN_HUD = "MainHud"
UI_SPRITE_FAC_COMMON = "Factory/Common"
UI_SPRITE_FAC_BUILDING_COMMON = "Factory/BuildingCommon"
UI_SPRITE_INVENTORY = "Inventory"
UI_SPRITE_FAC_MACHINE_CRAFTER = "Factory/MachineCrafter"
UI_SPRITE_FAC_WORKSHOP_CRAFT_TYPE_ICON = "Factory/WorkshopCraftTypeIcon"
UI_SPRITE_FAC_BUILDING_PANEL_ICON = "Factory/BuildingPanelIcon"
UI_SPRITE_FAC_SPECIAL_BUILDING_BIG_ICON = "Factory/SpecialBuildingBigIcon"
UI_SPRITE_FAC_CONTRACT = "Factory/Contract"
UI_SPRITE_CONTRACT_TYPE = "Factory/ContractType"
UI_SPRITE_FAC_SKILL_ICON = "Factory/FacSkillIcon"
UI_SPRITE_FAC_HUB_ICON = "Factory/FacHUB"
UI_SPRITE_BATTLE_SKILL_ICON = "SkillIcon"
UI_SPRITE_BATTLE_BUFF_ICON = "BuffIcon"
UI_SPRITE_BATTLE_USP_BG = "UspBg"
UI_SPRITE_KEY_ICON = "KeyIcon"
UI_SPRITE_EQUIP_PART_ICON = "Equip"
UI_SPRITE_DIALOG_OPTION_ICON = "Dialog/Option"
UI_SPRITE_FAC_BUILDING_ICON = "Factory/BuildingIcon"
UI_SPRITE_CHAR_FORMATION_ICON = "CharFormation"
UI_SPRITE_DIALOG_BG = "Dialog/BG"
UI_SPRITE_WALLET = "WalletIcon"
UI_SPRITE_BLOC_ICON = "Bloc"
UI_SPRITE_ITEM_ATTACH = "ItemAttach"
UI_SPRITE_WIKI_MONSTER = "Wiki/MonsterImage"
UI_SPRITE_FAC_MATERIAL_TYPE_ICON = "Factory/FacHUB"
UI_SPRITE_FAC_TECH_ICON = "Factory/TechIcon"
UI_SPRITE_MONSTER_ICON = "MonsterIcon"

COMMON_UI_TIME_UPDATE_INTERVAL = 1
FAC_COMMON_UI_UPDATE_INTERVAL = 0.1
FAC_COMMON_UI_MIDDLE_UPDATE_INTERVAL = 0.15
FAC_COMMON_UI_LARGER_UPDATE_INTERVAL = 0.2
FAC_HUB_UPDATE_INTERVAL = 1
NUMBER_SELECTOR_COUNT_REFRESH_INTERVAL = 0.5
NUMBER_SELECTOR_COUNT_REFRESH_AMOUNT = 10
AUTO_CLOSE_DELAY = 0.15
CINEMATIC_TWEEN_TIME = 0.5

LOCK_ALPHA = 100 / 255

UI_TIPS_POS_TYPE = {
    MidBottom = 1, -- Tips 的上边贴着目标区域的下边中点
    LeftTop = 2, -- Tips 的右边贴着目标区域的左边顶点
    RightTop = 3, -- Tips 的左边贴着目标区域的右边顶点
    RightDown = 4, -- Tips 的左上角贴着目标区域的右下角
    LeftDown = 5, -- Tips 的左下角贴着目标区域的右上角
    MidTop = 6, -- Tips 的下边贴着目标区域的上边中点
    LeftMid = 7, -- Tips 的右边贴着目标区域的左边中点
    RightMid = 8, -- Tips 的左边贴着目标区域的右边中点
    GuideTips = 9, -- 类似 LeftTop，但是要确保不会遮挡目标区域
}

UI_COMMON_MASK_TYPE = CS.Beyond.Gameplay.CommonMaskType
UI_COMMON_MASK_FADE_TYPE = CS.Beyond.Gameplay.CommonMaskFadeType

UI_CHAR_FORMATION_STATE = {
    TeamWaitSet = 1, -- 队伍出战
    TeamHasSet = 2, -- 队伍 已出站
    CharChange = 3, -- 保存编队
    SingleChar = 4, -- 单人
}

UI_CHAR_FORMATION_SINGLE_STATE = {
    None = 0, -- 空状态, 即不在单人模式
    Current = 1, -- 当前角色已出站, 可以撤下
    OtherInTeam = 2, -- 其他已出战角色
    OtherDead = 3, -- 其他死亡角色
    OtherAvailable = 4, -- 其他可用角色
}

LAYERS = {
    Enemy = Unity.LayerMask.GetMask("Enemy"),
    UIInteract = Unity.LayerMask.GetMask("UIInteract"),
    WalkAndClimb = Unity.LayerMask.GetMask("Walkable", "Climbable"),
    Building = Unity.LayerMask.GetMask("Building"),
    BuildingAndClimb = Unity.LayerMask.GetMask("Building", "Climbable"),
    UISelect = Unity.LayerMask.GetMask("UISelect"),
    UIPP = Unity.LayerMask.GetMask("UI","UIPP"),
    Nothing = Unity.LayerMask.GetMask("Nothing")
}

do
    -- CharInfo

    CharInfoTabEnum = {
        Info = 1,
        Unit = 2,
    }

    CharInfoCameraEnum = {
        Default = 0,
        Equip = 1,
        Far = 2,
        SkillUpgrade = 3,
    }

    CAM_TWEEN_TIME = 0.5
end

CharListMode = {
    Single = 1, -- 单选
    MultiSelect = 2, -- 多选
}

COUNT_NOT_ENOUGH_COLOR_STR = "FFAAAA"

FAC_BUILDING_BUFF_COLOR_STR = "22BBFF"
FAC_BUILDING_DEBUFF_COLOR_STR = "FF7D7D"

COLOR_STRING_FORMAT = "<color=#%s>%s</color>"
COLOR_NUMBER_FORMAT = "<color=#%s>%d</color>"

ITEM_COIN_ID = "item_collection_ether"
ITEM_MOON_ID = "item_collection_instance"

SHOW_MISSION_HIGH_TIPS_HEIGHT_MIN = 1
SHOW_MISSION_HIGH_TIPS_DISTANCE_MAX = 100

SHOW_REWARD_ITEM_MAX_COUNT = 3

FAC_DEPOT_SORT_OPTIONS = {
    {
        name = Language.LUA_FAC_DEPOT_SORT_NAME,
        keys = { "rarity", "sortId1", "sortId2", "id" },
    }
}

CHAR_INFO_DEFAULT_SHOW_ATTRIBUTES = { "hp", "atk", "def" }

JumpId = {
    Equip = "char_info_equip",
    LevelUpgrade = "char_info_level_upgrade",
    LevelBreak = "char_info_level_break",
}

AttributeShowNumMode = {
    Default = 0,
    ShowDeltaNum = 1, -- 显示delta值
    ShowDeltaCurNum = 2, -- 显示当前值，但又delta比较
}

DUNGEON_REWARDS_DEFAULT_ICON = "icon_obtain_task01"

ITEM_RARITY_COLOR_STR = {
    [1] = "CABED1",
    [2] = "CABED1",
    [3] = "A3B031",
    [4] = "1EA8ED",
    [5] = "AE59B2",
    [6] = "FDCA01",
}

-- 从面板的层级分组到动态图集的层级分组
-- 动态图集现在是从0到3，一共4组，下面大致根据面板图片数量分组
PANEL_ORDER_TO_PANEL_LEVEL = {
    [Types.EPanelOrderTypes.UI3D] = 0,
    [Types.EPanelOrderTypes.BottomScreenEffect] = 0,
    [Types.EPanelOrderTypes.LowerHud] = 0,
    [Types.EPanelOrderTypes.Hud] = 0,
    [Types.EPanelOrderTypes.TopScreenEffect] = 0,

    [Types.EPanelOrderTypes.Window] = 1,

    [Types.EPanelOrderTypes.PopUp] = 2,
    [Types.EPanelOrderTypes.Toast] = 2,
    [Types.EPanelOrderTypes.Guide] = 2,
    [Types.EPanelOrderTypes.Loading] = 2,
    [Types.EPanelOrderTypes.System] = 2,
    [Types.EPanelOrderTypes.Debug] = 2,
}

PANEL_PLAY_ANIMATION_OUT_COMPLETE_ACTION_TYPE = {
    Close = 1,
    Hide = 2,
}

TIPS_CUSTOM_POS_TYPE = {
    Center = 1,
    RightTop = 2,
    RightBottom = 3,
    LeftTop = 4,
    LeftBottom = 5,
    MiddleTop = 6,
    MiddleBottom = 7,
}

COMMON_TOAST_SHOW_LIGHT_RARITY = 6
COMMON_TOAST_EXP_ICON_ID = "exp"
DEPOT_DESTROY_MAX_COUNT = 100

INVENTORY_MONEY_IDS = { "item_gold" }
DESTROY_ITEM_COUNT_FORMAT = "<color=#ff5458>%s</color>/%s"
REGION_MAP_STAMINA_IDS = { "item_ap" }

INPUT_FIELD_CHARACTER_LIMIT = 10

ITEM_MISSING_TRANSPARENCY = 0.5
ITEM_EXIST_TRANSPARENCY = 1
ITEM_TIP_PRODUCT_NODE_MAX_SHOW_COUNT = 6

COMMON_SERVER_UPDATE_TIME = 4 -- 每天凌晨4点服务器会刷新玩家数据

FAC_BELT_MAX_SHOW_ITEM_COUNT = 3

CHAR_INFO_DEFAULT_MODIFIER_TYPE = GEnums.ModifierType.Addition

CHAR_INFO_MAIN_CONTROL_TAB_TYPE = {
    OVERVIEW = 1,
    WEAPON = 2,
    EQUIP = 3,
    SKILL = 4,
    TALENT = 5,
    PROFILE = 6,
    UPGRADE = 7,
    BREAK = 8,
    SKILL_UPGRADE = 9,
    PROFILE_SHOW = 10,
}
PHASE_CHAR_ITEM_ENABLE_SWITCH_FORMATION = "EnableSwitchFormation"
PHASE_CHAR_ITEM_SKIP_PARAM_NAME = "SkipIn"
PHASE_CHAR_ITEM_ENABLE_SWITCH = "EnableSwitch"
PHASE_CHAR_ITEM_FROM_INDEX = "FromIndex"
PHASE_CHAR_ITEM_TO_INDEX = "ToIndex"
PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT = {
    OVERVIEW = 0,
    WEAPON = 1,
    EQUIP = 2,
    SKILL = 3,
    DOCUMENT = 4,
    UPGRADE = 5,
    BREAK = 6,
}
PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT = {
    OVERVIEW = "overview",
    WEAPON = "weapon",
    EQUIP = "equip",
    SKILL = "skill",
    DOCUMENT = "document",
    UPGRADE = "upgrade",
}
PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT = {
    OVERVIEW = "overview",
    WEAPON = "weapon",
    EQUIP = "equip",
    SKILL = "skill",
    DOCUMENT = "document",
    UPGRADE = "upgrade",
}

CHAR_INFO_MAIN_CONTROL_TAB_2_CAMERA_POSTFIX = {
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.OVERVIEW,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.WEAPON] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.WEAPON,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.EQUIP] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.EQUIP,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.SKILL] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.SKILL,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.TALENT] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.SKILL,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.PROFILE] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.DOCUMENT,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.UPGRADE] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.UPGRADE,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.BREAK] = PHASE_CHAR_ITEM_CAMERA_POSTFIX_DICT.UPGRADE,
}

CHAR_INFO_MAIN_CONTROL_TAB_2_ANIMATOR_INDEX_DICT = {
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.OVERVIEW] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.OVERVIEW,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.WEAPON] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.WEAPON,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.EQUIP] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.EQUIP,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.SKILL] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.SKILL,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.TALENT] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.SKILL,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.PROFILE] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.DOCUMENT,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.UPGRADE] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.UPGRADE,
    [CHAR_INFO_MAIN_CONTROL_TAB_TYPE.BREAK] = PHASE_CHAR_ITEM_ANIMATOR_INDEX_DICT.BREAK,
}

CHAR_INFO_TAB_NAME_LANGUAGE_PREFIX = "LUA_CHAR_INFO_MAIN_CONTROL_TAB_"
CHAR_INFO_TAB_ICON_PREFIX = "icon_mainmenu_0"
CHAR_INFO_ALL_SHOW_ATTRIBUTES = {
    GEnums.AttributeType.Hp,
    GEnums.AttributeType.Atk,
    GEnums.AttributeType.Def,
    GEnums.AttributeType.Pen,
    GEnums.AttributeType.CooldownMultiplier,
    GEnums.AttributeType.PhysicalResistance,
    GEnums.AttributeType.FireResistance,
    GEnums.AttributeType.PulseResistance,
    GEnums.AttributeType.CrystResistance,
    GEnums.AttributeType.CriticalRate,
    GEnums.AttributeType.CriticalDamage,
}

CHAR_INFO_BRIEF_ATTRIBUTE_MASK = {
    [GEnums.AttributeType.Hp] = true,
    [GEnums.AttributeType.Atk] = true,
    [GEnums.AttributeType.Def] = true,
    [GEnums.AttributeType.Pen] = true,
}

CHAR_INFO_OTHER_ATTRIBUTE_MASK = {
    [GEnums.AttributeType.CooldownMultiplier] = true,
    [GEnums.AttributeType.PhysicalResistance] = true,
    [GEnums.AttributeType.FireResistance] = true,
    [GEnums.AttributeType.PulseResistance] = true,
    [GEnums.AttributeType.CrystResistance] = true,
    [GEnums.AttributeType.CriticalRate] = true,
    [GEnums.AttributeType.CriticalDamage] = true,
}

CHAR_INFO_TAB_ICON_PREFIX = "icon_mainmenu_0"

WEAPON_EXHIBIT_TAB_ICON_PREFIX = "icon_weapon_exhibit_0"
WEAPON_EXHIBIT_WEAPON_TYPE_ICON_PREFIX = "icon_weapontype_0"

WEAPON_EXHIBIT_TAB_TYPE = {
    OVERVIEW = 1,
    GEM = 2,
    TALENT = 3,
    DOCUMENT = 4,
}

WEAPON_EXHIBIT_PAGE_TYPE = {
    OVERVIEW = 1,
    UPGRADE = 2,
    GEM = 3,
    DOCUMENT = 4,
    TALENT = 5,
}

WEAPON_EXHIBIT_CAM_INDEX = {
    OVERVIEW = 1,
    UPGRADE = 2,
    GEM = 3,
    GEM_NEAR = 4,
    DOCUMENT = 5,
    TALENT = 6,
}

WEAPON_EXHIBIT_PAGE_TYPE_2_CAM_INDEX = {
    [WEAPON_EXHIBIT_PAGE_TYPE.OVERVIEW] = WEAPON_EXHIBIT_CAM_INDEX.OVERVIEW,
    [WEAPON_EXHIBIT_PAGE_TYPE.UPGRADE] = WEAPON_EXHIBIT_CAM_INDEX.UPGRADE,
    [WEAPON_EXHIBIT_PAGE_TYPE.GEM] = WEAPON_EXHIBIT_CAM_INDEX.GEM,
    [WEAPON_EXHIBIT_PAGE_TYPE.DOCUMENT] = WEAPON_EXHIBIT_CAM_INDEX.DOCUMENT,
    [WEAPON_EXHIBIT_PAGE_TYPE.TALENT] = WEAPON_EXHIBIT_CAM_INDEX.TALENT,
}

WEAPON_EXHIBIT_UPGRADE_MIN_SLOT_NUM = 5
WEAPON_EXHIBIT_UPGRADE_ITEM_MAX_COUNT = 100
WEAPON_EXHIBIT_REFUND_ICON = "icon_weapon_upgrade"


CHAR_INFO_ATTRIBUTE_ALL_FILTER_MASK = CS.Beyond.Gameplay.Core.Attributes.FilterTypeCategories.ALL
CHAR_INFO_ATTRIBUTE_NONE_FILTER_MASK = CS.Beyond.Gameplay.Core.Attributes.FilerTypeMask.None
CHAR_INFO_ATTRIBUTE_EQUIP_FILTER_MASK = CS.Beyond.Gameplay.Core.Attributes.FilerTypeMask.Equipment
CHAR_INFO_EQUIP_SLOT_MAP = {
    HAND = 0,
    BODY = 1,
    EDC_1 = 2,
    EDC_2 = 3,
}
CHAR_INFO_EQUIP_SLOT_COUNT = 4

CHAR_INFO_EQUIP_COMPARE_SLOT_TYPE = {
    BIG = 1,
    SMALL = 2,
}
CHAR_INFO_EQUIP_TYPE_TILE_PREFIX = "LUA_CHAR_EQUIP_LIST_NAME_"
CHAR_INFO_EQUIP_LIST_SPRITE_NAME_PREFIX = "icon_equipmenttype_0"
CHAR_ICON_DEFAULT = "icon_chr_default"

BLOC_MAX_REWARD_ITEM_COUNT = 4

DEPOT_FILTER_CALC_TYPE = {
    AND = 1,
    OR = 2,
}
COUNT_ICON_ITEM_BAG = "count_icon_01"
COUNT_ICON_DEPOT = "count_icon_02"
COUNT_ICON_ALL = "count_icon_03"

GUIDE_STEP_MIN_INTERVAL = 0.5

COMMON_MASK_STATE = {
    None = 0,
    WaitFade = 1,
    FadingIn = 2,
    Masking = 3,
    FadingOut = 4,
    WaitEnd = 5,
    End = 6,
}

SKILL_TYPE_2_BTN_INDEX = {
    [Const.SkillTypeEnum.NormalAttack] = 1,
    [Const.SkillTypeEnum.UltimateSkill] = 3,
    [Const.SkillTypeEnum.NormalSkill] = 2,
}

SKILL_BTN_INDEX_2_TYPE = {
    [1] = Const.SkillTypeEnum.NormalAttack,
    [2] = Const.SkillTypeEnum.NormalSkill,
    [3] = Const.SkillTypeEnum.UltimateSkill,
}

CHAR_SKILL_MODE = {
    Default = 1,
    ShowSkillTypeName = 2,
}

TALENT_COLUMN_NUM = 2

CHAR_INFO_PROFILE_TAB_ENUM = {
    Files = 1,
    Voice = 2,
    TotalNum = 2,
}

RED_DOT_TYPE = {
    New = 1,
    Normal = 2,
}
RED_DOT_TYPE_MAX = RED_DOT_TYPE.Normal
RED_DOT_DEFAULT_PENETRATE = RED_DOT_TYPE.Normal

CHAR_INFO_WEAPON_STATE = {
    Normal = 1,
    Detail = 2,
}

CHAR_INFO_EQUIP_STATE = {
    Normal = 1,
    Detail = 2,
}

CHAR_INFO_WEAPON_INFO_NODE_STATE = {
    Normal = 1,
    DetailSingleEquipped = 2,
    DetailPluralEquipped = 3,
    DetailPluralWaitEquip = 4,
}

ATTRIBUTE_GENERATE_FORCE_PERCENT = {
    DO_NOT_CARE = 0,
    NO_PERCENT = 1,
    HAS_PERCENT = 2,
}
ATTRIBUTE_GENERATE_FORCE_DIFF_FROM_DEFAULT = {
    DO_NOT_CARE = 0,
    NO_PERCENT = 1,
    HAS_PERCENT = 2,
}

EQUIP_PART_TYPE_2_CELL_CONFIG = {
    [CHAR_INFO_EQUIP_SLOT_MAP.HAND] = {
        equipPostfix = "Hand",
        slotPartType = GEnums.PartType.Hand,
        compareNodeType = CHAR_INFO_EQUIP_COMPARE_SLOT_TYPE.BIG,
    },
    [CHAR_INFO_EQUIP_SLOT_MAP.BODY] = {
        equipPostfix = "Body",
        slotPartType = GEnums.PartType.Body,
        compareNodeType = CHAR_INFO_EQUIP_COMPARE_SLOT_TYPE.BIG,
    },
    [CHAR_INFO_EQUIP_SLOT_MAP.EDC_1] = {
        equipPostfix = "EDC_1",
        slotPartType = GEnums.PartType.EDC,
        compareNodeType = CHAR_INFO_EQUIP_COMPARE_SLOT_TYPE.SMALL,
    },
    [CHAR_INFO_EQUIP_SLOT_MAP.EDC_2] = {
        equipPostfix = "EDC_2",
        slotPartType = GEnums.PartType.EDC,
        compareNodeType = CHAR_INFO_EQUIP_COMPARE_SLOT_TYPE.SMALL,
    },
}

CHAR_SORT_OPTION = {
    {
        name = Language.LUA_CHAR_SORT_1, -- 默认
        keys = {"slotIndex", "level", "templateId" },
        reverseKeys = {"slotReverseIndex", "level", "templateId" },
    },
    {
        name = Language.LUA_CHAR_SORT_2, -- 稀有度
        keys = {"slotIndex","rarity", "level" },
        reverseKeys = {"slotReverseIndex","rarity", "level" },
    },
    {
        name = Language.LUA_CHAR_SORT_3, -- 加入时间
        keys = {"slotIndex", "ownTime", "level" },
        reverseKeys = {"slotReverseIndex", "ownTime", "level" },
    },
}

EQUIP_SORT_OPTION = {
    {
        name = Language.LUA_EQUIP_SORT_1, -- 默认
        keys = {"canEquip", "levelReversed", "sortId2", "tier" },
        reverseKeys = {"canEquipReversed", "levelReversed", "sortId2", "tier" },
    },
    {
        name = Language.LUA_EQUIP_SORT_2, -- Tier
        keys = {"canEquip", "levelReversed", "tier", "sortId2" },
        reverseKeys = {"canEquipReversed", "levelReversed", "tier", "sortId2" },
    },
}

WEAPON_SORT_OPTION = {
    {
        name = Language.LUA_DEPOT_SORT_OPTION_RARITY,
        keys = { "rarity", "sortId1", "sortId2", "id" },
    },
    {
        name = Language.LUA_DEPOT_SORT_OPTION_WEAPON_LV,
        keys = { "weaponLv", "rarity", "sortId1", "sortId2", "id" },
    },
}

WEAPON_GEM_SORT_OPTION = {
    {
        name = Language.LUA_DEPOT_SORT_OPTION_RARITY,
        keys = { "rarity", "sortId1", "sortId2", "id" },
    },
}

COMMON_ITEM_LIST_TYPE = {
    EXHIBIT_WEAPON_GEM = "exhibitWeaponGem",
    CHAR_INFO_WEAPON = "charInfoWeapon",
}

ITEM_DRAG_AUDIOS = {
    [GEnums.ItemShowingType.Ore] = "au_ui_drag_mineral",
    [GEnums.ItemShowingType.Plant] = "au_ui_drag_plant",
    [GEnums.ItemShowingType.Intermediate] = "au_ui_drag_intermediate",
    [GEnums.ItemShowingType.Product] = "au_ui_drag_product",
    [GEnums.ItemShowingType.Usable] = "au_ui_drag_usable",
    [GEnums.ItemShowingType.NormalBuilding] = "au_ui_drag_building",
    [GEnums.ItemShowingType.SpecialBuilding] = "au_ui_drag_sp_building",
}
ITEM_DROP_AUDIOS = {
    [GEnums.ItemShowingType.Ore] = "au_ui_put_mineral",
    [GEnums.ItemShowingType.Plant] = "au_ui_put_plant",
    [GEnums.ItemShowingType.Intermediate] = "au_ui_put_intermediate",
    [GEnums.ItemShowingType.Product] = "au_ui_put_product",
    [GEnums.ItemShowingType.Usable] = "au_ui_put_usable",
    [GEnums.ItemShowingType.NormalBuilding] = "au_ui_put_building",
    [GEnums.ItemShowingType.SpecialBuilding] = "au_ui_put_sp_building",
}

ITEM_BG_TYPE_COLORS = {
    [GEnums.ItemBgType.Black] = "2B2B2B",
}

BLOC_LEVEL_COLOR = {
    "ededed",
    "e5ecce",
    "d1ec89",
    "daed26",
    "fdd700",
    "ffae00",
}

COMMON_CLICK_HINT_ACTION_ID = "virtual_mouse_common_click"
CLICK_SHOW_ITEM_TIPS_HINT_ACTION_ID = "virtual_mouse_click_item"
CLICK_ITEM_IN_DESTROY_MODE_HINT_ACTION_ID = "virtual_mouse_click_item_in_destroy_mode"
LONG_PRESS_SHOW_ITEM_TIPS_HINT_ACTION_ID = "virtual_mouse_long_press_show_item_tips"
DRAG_ITEM_HINT_ACTION_ID = "virtual_mouse_drag_item"

CONTROLLER_HINT_POS_TYPE = {
    Center = 1,
    Left = 2,
    Right = 3,
}

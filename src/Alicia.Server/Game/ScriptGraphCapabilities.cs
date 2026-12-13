namespace Alicia.Server.Game;

/// <summary>Conservative static catalogue. "Implemented" means a handler exists, not that
/// every parameter form or client/server ownership has been proven.</summary>
public static class ScriptGraphCapabilities
{
    public static readonly IReadOnlySet<string> Headers = new HashSet<string>(StringComparer.Ordinal)
    {
        "OnScriptStart", "OnScriptActive", "OnScriptEnd", "OnCustomEvent", "OnAnyEntityDie", "OnEntityDie",
        "OnSpecificEntityDie", "OnSpecificEntityListDie", "OnGuideGroupComplete", "OnPropertyChanged",
        "OnQuestStateChanged", "OnMissionStateChanged", "OnServerDialogExit"
    };
    public static readonly IReadOnlySet<string> Actions = new HashSet<string>(StringComparer.Ordinal)
    {
        "Branch", "Split", "Split2Action", "Split3Action", "CheckBoolIfTrue", "CheckBoolIfFalse",
        "BoolCompare", "CheckBool", "CheckInt",
        "IfElseAction", "SwitchInt", "ShowEntity", "ShowEntityList", "HideEntity", "HideEntityList", "DestroyEntity",
        "SetBool", "BlackboardSetBool", "SetInt", "BlackboardSetInt", "SetIntIncrease",
        "BlackboardSetIntIncrease", "BlackboardSetIntInc", "SetTargetPropertyBool", "SetTargetPropertyInt", "SetTargetPropertyString",
        "RaiseScriptEvent", "RaiseLevelEvent", "TriggerServerEvent", "SetNpcTransform", "ResetEntity", "ResetEntityList", "UnlockPrts",
        "PushableBoxReset", "SetTargetForceInFight"
    };
    public static readonly IReadOnlySet<string> Boundaries = new HashSet<string>(StringComparer.Ordinal)
    {
        "PlayFmvAction", "PlayCutsceneAction", "MainCharMoveTo", "StartDialogAction", "ShowUIReadingPopPanel"
    };

    internal static readonly IReadOnlySet<string> ClientPresentationActions = new HashSet<string>(StringComparer.Ordinal)
    {
        "ShowUIToast", "ShowUIToast_DevOnly", "ToggleUI_DevOnly", "BlackScreenSpecAction", "OverrideCameraParams", "ShowMapName", "CameraShake", "ExitCamera",
        // DynamicEnvironment assets are applied by the client's copy of the level graph.
        "ChangeEnvironment", "ShowSceneDecoration", "ShowHideEntireHUD", "BlendIntoCameraNoReturn", "BlendOutFromCamera", "BlendToCamera",
        "PlayRadio", "PlayAudiAtPosition",
        "SwitchToCamera", "SetCameraTarget", "SetCameraLookAt", "SetLookatCameraHorizontalVerticalValue",
        "SetCharacterGait", "RestoreCharacterGait", "ManuallyStartGuideGroup", "NpcPatrolStart", "CreateEffectAtPosition",
        "FinishEffect", "PlayAudioOnTarget", "PlayAudio", "BlockBattleMusic", "PreLoadAction", "SetTriggerIsActive", "ScanInteractive"
    };
    internal static readonly IReadOnlySet<string> ClientInputActions = new HashSet<string>(StringComparer.Ordinal)
    {
        "SetEnablePlayerMove", "SetEnablePlayerAction", "SetMoveAxisLimit", "EnterSplineMove", "LeaveSplineMove"
    };
    public static readonly IReadOnlySet<string> Getters = new HashSet<string>(StringComparer.Ordinal)
    {
        "BoolGetter", "BoolGetterInvert", "BoolGetterAnd", "BoolGetterOr", "BoolGetterMultOr", "BooleanCompare",
        "GetTargetPropertyBool", "GetTargetPropertyInt", "GetLevelScriptPropertyBool", "GetEntityExist", "GetConditionResult",
        "StringEqual", "StringConcat", "StringGetterFloatToString",
        "IntCompare", "IntEqual", "IntNotEqual", "EntityCompare",
        "FloatNewCompare", "FloatGetter", "FloatGetterMinus", "FloatGetterMultiply", "FloatGetterDivide", "FloatGetterIntToFloat",
        "IntGetter", "IntGetterPlus", "IntGetterMinus", "EntityListGetLength", "StringGetter",
        "GetQuestState", "GetMissionState", "CompareQuestState", "CompareMissionState",
        "CheckMissionOrQuestIsProcessing", "CheckMissionQuestIdIsProcessing", "CheckMissionOrQuestIsComplete", "GetCurSquadAllDead"
    };

    public static string Describe(string kind, string type) => kind switch
    {
        "header" when type == "OnScriptEnd" => "server-dispatch-client-reset-or-deactivate",
        "header" when Headers.Contains(type) => "server-dispatch",
        // Client-physics TriggerObserver events (213 OnLeaderEnterTrigger, 44 OnLeaderLeaveTrigger):
        // 34 targets lack server geometry (shape-only map01_dg005/1, map01_dg010/1, map01_dg011/4..13;
        // empty int_mission_area_box map01_lv002/10016; empty int_gameplay_anchorwave map01_lv006/30001..30003;
        // missing logicId=0/20957 in map01_lv002/40006, map01_lv006/50000,90007..90012), 14 use _targetEntityList,
        // and the rest propagate state via client TriggerObserver -> CsSceneUpdateLevelScriptProperty.
        "header" when type is "OnLeaderEnterTrigger" or "OnLeaderLeaveTrigger" => "not-dispatched-by-server-interpreter",
        "action" when type == "SetNpcTransform" => "implemented-constant-parameters",
        "action" when type == "UnlockPrts" => "implemented-literal-id-known-catalog-only",
        "action" when type == "SetTargetPropertyInt" => "implemented-literal-local-target-single-key-integer-only",
        "action" when type == "SetTargetPropertyString" => "implemented-literal-local-target-single-key-string-only",
        "action" when type == "ShowEntity" => "implemented-local-or-native-callback-boundary",
        "action" when type == "ShowEntityList" => "implemented-local-list-or-native-callback-boundary",
        "action" when type == "SpawnTempEntity" => "reviewed-native-interactive-request-or-unsupported",
        "action" when type == "HideEntityList" => "implemented-local-constant-or-blackboard-list-no-callback",
        "action" when type == "PushableBoxReset" => "client-physics-literal-source",
        "action" when type == "SetTargetForceInFight" => "client-combat-literal-target-and-flag",
        "action" when type is "RefreshSkillCooldown" or "FillCharacterUsp" or "SpawnEnergyShared" or "DestroyAbilityEntity" => "client-combat",
        "action" when type is "WaitForOneFrame" or "TeleportToTarget" => "client-presentation",
        "action" when type == "SetCheckpoint" => "client-owned",
        "action" when type is "AddBuffToTarget" or "AddBuffsToTargetSelves" or "FinishBuff" or "FinishBuffs" or "PrepareSubBlackboard" or "SetFloat" => "reviewed-native-buff-contract-or-unsupported",
        "action" when type == "RepeatAction" => "native-npc-talk-loop-or-unsupported",
        "action" when Actions.Contains(type) => "implemented",
        "action" when Boundaries.Contains(type) => "client-boundary",
        "action" when ClientPresentationActions.Contains(type) => "client-presentation",
        "action" when ClientInputActions.Contains(type) => "client-input",
        "action" when type == "WaitForSeconds" => "native-terminal-buff-lifetime-or-scheduled-ge5s-and-reviewed-short-waits-or-approximate-other-lt5s",
        "getter" when Getters.Contains(type) => "implemented-partial-parameters",
        "condition" when type == "CheckGuideGroupComplete" => "implemented-in-GetConditionResult",
        "condition" when type == "CheckTalkFinish" => "implemented-for-current-dialog-exit-and-literal-trunk",
        "header" => "not-dispatched-by-server-interpreter",
        "action" => "unsupported-legacy-pass-through",
        _ => "unsupported-blocks-evaluation"
    };
}

namespace Alicia.Server.Game;

/// <summary>Conservative static catalogue. "Implemented" means a handler exists, not that
/// every parameter form or client/server ownership has been proven.</summary>
public static class ScriptGraphCapabilities
{
    public static readonly IReadOnlySet<string> Headers = new HashSet<string>(StringComparer.Ordinal)
    {
        "OnScriptStart", "OnScriptActive", "OnCustomEvent", "OnAnyEntityDie", "OnEntityDie",
        "OnSpecificEntityDie", "OnGuideGroupComplete", "OnPropertyChanged", "OnQuestStateChanged",
        "OnMissionStateChanged", "OnServerDialogExit"
    };
    public static readonly IReadOnlySet<string> Actions = new HashSet<string>(StringComparer.Ordinal)
    {
        "Branch", "Split", "Split2Action", "Split3Action", "CheckBoolIfTrue", "CheckBoolIfFalse",
        "IfElseAction", "SwitchInt", "ShowEntity", "ShowEntityList", "HideEntity", "HideEntityList", "DestroyEntity",
        "SetBool", "BlackboardSetBool", "SetInt", "BlackboardSetInt", "SetIntIncrease",
        "BlackboardSetIntIncrease", "BlackboardSetIntInc", "SetTargetPropertyBool", "SetTargetPropertyInt",
        "RaiseScriptEvent", "TriggerServerEvent", "SetNpcTransform", "ResetEntity", "ResetEntityList", "UnlockPrts"
    };
    public static readonly IReadOnlySet<string> Boundaries = new HashSet<string>(StringComparer.Ordinal)
    {
        "PlayFmvAction", "PlayCutsceneAction", "MainCharMoveTo", "StartDialogAction", "ShowUIReadingPopPanel"
    };
    public static readonly IReadOnlySet<string> Getters = new HashSet<string>(StringComparer.Ordinal)
    {
        "BoolGetter", "BoolGetterInvert", "BoolGetterAnd", "BoolGetterOr", "BoolGetterMultOr", "BooleanCompare",
        "GetTargetPropertyBool", "GetConditionResult", "StringEqual", "IntCompare", "IntEqual", "EntityCompare",
        "IntGetter", "IntGetterPlus", "IntGetterMinus", "EntityListGetLength", "StringGetter",
        "GetQuestState", "GetMissionState", "CompareQuestState", "CompareMissionState",
        "CheckMissionOrQuestIsProcessing", "CheckMissionOrQuestIsComplete", "GetCurSquadAllDead"
    };

    public static string Describe(string kind, string type) => kind switch
    {
        "header" when type is "OnEntityDie" or "OnSpecificEntityDie" => "handler-only-missing-server-producer",
        "header" when Headers.Contains(type) => "server-dispatch",
        "action" when type == "SetNpcTransform" => "implemented-constant-parameters",
        "action" when type == "UnlockPrts" => "implemented-literal-id-known-catalog-only",
        "action" when type == "SetTargetPropertyInt" => "implemented-literal-local-target-single-key-integer-only",
        "action" when type is "ShowEntityList" or "HideEntityList" => "implemented-local-constant-or-blackboard-list-no-callback",
        "action" when Actions.Contains(type) => "implemented",
        "action" when Boundaries.Contains(type) => "client-boundary",
        "action" when type == "WaitForSeconds" => "approximate-timing",
        "getter" when Getters.Contains(type) => "implemented-partial-parameters",
        "condition" when type == "CheckGuideGroupComplete" => "implemented-in-GetConditionResult",
        "header" => "not-dispatched-by-server-interpreter",
        "action" => "unsupported-legacy-pass-through",
        _ => "unsupported-blocks-evaluation"
    };
}

using System.Security.Cryptography;
using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>Repairs the captured startup getter defect through the original pure
/// OnScriptActive assignment. Never restarts a wave/cutscene or resets a dead core.</summary>
public static class WaveCoreStartupStateService
{
    private const string Map = "map01_lv006", Quest = "mission_mai_e2m7_q#6c5683";
    private const int Owner = 30002;
    private const ulong Core = 30164;
    private const string Hash = "303F847803FE336A84EA0E166262C22CFBC48D5ED14452D1833A19E731B1B06C";

    public static async Task SyncAsync(SessionContext ctx, SceneData? scene)
    {
        var player = ctx.Interest;
        if (scene?.SceneId != Map || player.CurrentScene != Map || player.PendingTeleportOnSceneLoad ||
            !player.Missions.IsQuestProcessing(Quest) || player.IsEntityDead(Core) || !player.IsEntityVisible(Core) ||
            !player.TryGetInteractiveBool(Core, "is_on", out bool on) || !on ||
            !scene.InteractivesById.TryGetValue(Core, out var actor) || actor.BelongLevelScriptId != Owner ||
            actor.EntityDataIdKey != "int_attacked_WaveCore" || !scene.ScriptsById.TryGetValue(Owner, out var script) ||
            string.IsNullOrEmpty(script.EmbeddedActionMap) ||
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(script.EmbeddedActionMap))) != Hash ||
            player.LevelScripts.GetSceneRuntimes(Map)?.GetValueOrDefault(Owner) is not { State: LevelScriptState.Active } runtime ||
            runtime.CommittedCacheSteps != 0 || runtime.ConsumedProgressionFlags.Count != 0 || runtime.ConsumedServerEvents.Count != 0 ||
            !runtime.Blackboard.TryGetValue("stop", out var stop) || stop.ValueIntList.Count != 1 || stop.ValueIntList[0] != 0 ||
            !IsFlag(player, "Used", true) || !IsFlag(player, "TimeLineFinished", false) || !IsFlag(player, "DialogFinished", false)) return;
        var condition = ctx.Tables.Missions.GetQuest(Quest)?.Objectives.SingleOrDefault()?.Condition;
        if (condition is not { Type: "CheckLevelScriptPropertyBool", ScriptId: Owner,
                PropertyKey: "DialogFinished", TargetBool: true, ConditionId: "6fb27bbb", SceneId: Map }) return;

        // Source179→180 sets Used = invert(GetTargetPropertyBool30164.is_on).
        // Only this pure false projection is restored. No header/event is replayed.
        var value = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [false] };
        var scripts = player.LevelScripts.ExportSave();
        scripts.PropertiesByScene[Map][Owner]["Used"] = SavedDynamicParam.FromDynamic(value);
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new() { LevelScripts = scripts })) return;
        player.LevelScripts.UpdateProperties(Map, Owner, new() { ["Used"] = value }, scene);
        await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty, new ScSceneUpdateLevelScriptProperty
            { SceneName = Map, ScriptId = Owner, Properties = new() { ["Used"] = value }, ClientOperate = false });
        ctx.Log("INFO", "WaveCore", "Reconciled unused live core30164 startup property from original getter.");
    }

    private static bool IsFlag(SceneInterestManager player, string name, bool expected) =>
        player.LevelScripts.GetProperty(Map, Owner, name) is { ValueType: 1, ValueBoolList.Count: 1 } value &&
        value.ValueBoolList[0] == expected;
}

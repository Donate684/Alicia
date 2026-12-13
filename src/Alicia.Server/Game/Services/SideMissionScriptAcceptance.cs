using System.Security.Cryptography;
using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

internal static class SideMissionScriptAcceptance
{
    private const string Scene = "map01_lv006";
    private const string AcceptedProperty = "missionaccepted";
    internal const string MissionId = "mission_sid_e2m3";
    internal const string EventName = "acceptmission_sid_e2m3";
    private sealed record Source(string Mission, string Event, int Owner, ulong Trigger, string Hash);

    private static readonly Source[] Sources =
    [
        new(MissionId, EventName, 90000, 90018, "2B757C06296C0309AE4E52FC47D2B0F6E6E76A3C06A8A06E84B410383E0B620D"),
        new(FungusSideMission.MissionId, "acceptmission_sid_e2m2", 110000, 110008, "01E0EA8E26EFA175537303A6F6F67135740DEC9E82D128EDF5F1FA4CCCF2754C")
    ];

    internal static bool IsAcceptanceEvent(string eventName) => Sources.Any(source => source.Event == eventName);
    internal static bool RequiresScriptAcceptance(string missionId) => Sources.Any(source => source.Mission == missionId);

    internal static IEnumerable<LvInteractive> GetAvailableMapEntries(SceneData? scene, MissionManager missions,
        MissionConfigLoader catalog)
    {
        foreach (var source in Sources)
            if (HasAvailableEntry(scene, missions, catalog, source))
                yield return scene!.InteractivesById[source.Trigger];
    }

    internal static async Task AcceptAsync(SessionContext ctx, SceneData? scene,
        CsSceneLevelScriptEventTrigger request, QuestSyncService questSync)
    {
        var player = ctx.Interest;
        var catalog = ctx.Tables.Missions;
        var source = Sources.FirstOrDefault(source => source.Event == request.EventName);
        if (source == null || !player.IsAuthenticated || player.PendingTeleportOnSceneLoad ||
            player.CurrentScene != Scene || request.SceneName != Scene || request.ScriptId != source.Owner ||
            player.LevelScripts.GetScriptState(Scene, source.Owner) != LevelScriptState.Active ||
            !HasAvailableEntry(scene, player.Missions, catalog, source)) return;

        var before = player.CaptureDiagnosticCheckpoint();
        var update = player.Missions.AcceptScriptSideMission(source.Mission, catalog, SessionContext.BuildRoleBaseInfo(player));
        var value = player.LevelScripts.SetBoolProperty(Scene, source.Owner, AcceptedProperty, true, scene) ?? AcceptedValue(true);
        if (!PlayerSaveManager.TrySaveBatch(player.Uid, new()
        {
            Missions = player.Missions.ExportSave(),
            LevelScripts = player.LevelScripts.ExportSave()
        }))
        {
            player.RestoreDiagnosticCheckpoint(player.Uid, before, ctx.Tables);
            return;
        }

        await ctx.NotifyAsync(CmdId.ScSceneUpdateLevelScriptProperty, new ScSceneUpdateLevelScriptProperty
        {
            SceneName = Scene,
            ScriptId = source.Owner,
            Properties = new() { [AcceptedProperty] = value },
            ClientOperate = false
        });
        await questSync.DispatchMissionUpdateNotificationsAsync(ctx, update, sendReplyAsNotify: true);
        PlayerSaveManager.SaveMissions(player.Uid, player.Missions.ExportSave());
        ctx.Log("INFO", "Mission", $"Accepted '{source.Mission}' from {Scene}/{source.Owner}/{source.Event}.");
    }

    internal static void ProjectSavedAcceptance(SceneInterestManager player, SceneData? scene)
    {
        foreach (var source in Sources.Where(source => HasSource(scene, source)))
            player.LevelScripts.SetBoolProperty(Scene, source.Owner, AcceptedProperty, player.Missions.HasMission(source.Mission), scene);
    }

    internal static bool NormalizeClientProperties(SceneInterestManager player, string scene, int scriptId,
        Dictionary<string, DynamicParameter> properties)
    {
        if (scene != Scene || !properties.ContainsKey(AcceptedProperty) ||
            Sources.FirstOrDefault(source => source.Owner == scriptId) is not { } source) return false;
        properties[AcceptedProperty] = AcceptedValue(player.Missions.HasMission(source.Mission));
        return true;
    }

    private static DynamicParameter AcceptedValue(bool value) =>
        new() { ValueType = 1, RealType = 1, ValueBoolList = [value] };

    private static bool HasFirstQuest(MissionDefinition mission) => mission.ProgressionQuests.FirstOrDefault(q => !q.Hidden) switch
    {
        { QuestId: MissionId + "_q#0", Objectives: [{ Condition: { Type: "CheckTalkFinish", DialogId: "dlg_sid_e2m3q2" } }] } => true,
        { QuestId: FungusSideMission.Setup, AutoSucceed: true, NextHiddenQuestNum: 4, Objectives.Count: 0 } => true,
        _ => false
    };

    private static bool HasAvailableEntry(SceneData? scene, MissionManager missions, MissionConfigLoader catalog, Source source) =>
        !missions.HasMission(source.Mission) &&
        catalog.Get(source.Mission) is { SceneId: Scene, MissionType: 1, AcceptMode: 1, RequirePrev: false } mission &&
        HasFirstQuest(mission) && HasSource(scene, source);

    private static bool HasSource(SceneData? scene, Source source) =>
        scene?.SceneId == Scene &&
        scene.InteractivesById.GetValueOrDefault(source.Trigger) is { EntityDataIdKey: "int_trigger_volume" } trigger &&
        trigger.BelongLevelScriptId == source.Owner &&
        scene.ScriptsById.GetValueOrDefault(source.Owner)?.EmbeddedActionMap is { Length: > 0 } graph &&
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(graph))) == source.Hash;
}

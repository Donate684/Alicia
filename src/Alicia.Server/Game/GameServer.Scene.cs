using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task HandleSceneLoadFinishAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneLoadFinish>(bodyMs);
        OnLog?.Invoke("SUCCESS", "Scene", $"Client scene load finish: '{req.SceneName}'");

        string sceneName = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        ulong sceneId = _tables.GetSceneId(sceneName);
        if (sceneId == 0) sceneId = interest.CurrentSceneId;

        var sceneData = _levelData.GetScene(sceneName);
        bool activateTowerCutinAfterLoad = PrepareSceneForActiveQuests(sceneName, sceneData, interest);
        var spawnPos = interest.Position;
        var spawnRot = interest.Rotation;
        var (monsters, interactives) = interest.InitializeScene(sceneData, sceneName, sceneId, spawnPos, spawnRot, resetDead: false);
        var sceneChars = CreateSceneCharacters(interest.TeamChars, spawnPos, spawnRot);
        var levelScripts = interest.LevelScripts.PackedLevelScripts(sceneName, sceneData);

        // 1. Push ScObjectEnterView with active squad entities + nearby world entities
        var enterView = new ScObjectEnterView
        {
            SceneName = sceneName,
            SceneId = sceneId,
            Detail = new SceneObjectDetailContainer
            {
                CharList = sceneChars,
                MonsterList = monsters,
                InteractiveList = interactives
            },
            HasExtraObject = false
        };
        ulong seq = Interlocked.Increment(ref _serverNotifySeqId);
        await SendPacketAsync(stream, CmdId.ScObjectEnterView, seq, enterView, ct);

        // 2. Push character status & attributes for owned operators
        for (ulong id = 1; id <= (ulong)interest.OwnedChars.Count; id++)
        {
            seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScSyncAttr, seq, new ScSyncAttr
            {
                ObjId = id,
                AttrList = CreateDefaultAttributes()
            }, ct);

            seq = Interlocked.Increment(ref _serverNotifySeqId);
            await SendPacketAsync(stream, CmdId.ScCharSyncStatus, seq, new ScCharSyncStatus
            {
                ObjId = id,
                IsDead = false,
                BattleInfo = new BattleInfo { Hp = 1500.0, UltimateSp = 0.0f }
            }, ct);
        }

        // 3. Reply to CsSceneLoadFinish with ScSelfSceneInfo carrying the request's UpSeqId
        var selfScene = new ScSelfSceneInfo
        {
            SceneName = sceneName,
            SceneId = sceneId,
            Detail = new SceneObjectDetailContainer
            {
                CharList = sceneChars
            },
            LastCampId = 0,
            LevelScripts = levelScripts,
            UnlockArea = [sceneName],
            SelfInfoReason = 0,
            Empty = new SceneImplEmpty(),
            RevivalMode = 0
        };
        await SendPacketAsync(stream, CmdId.ScSelfSceneInfo, head.UpSeqId, selfScene, ct);

        if (activateTowerCutinAfterLoad && sceneData != null)
        {
            var (activated, effects) = interest.LevelScripts.ActivateScriptsWithRuntime(sceneName, [13], sceneData);
            if (activated.Count > 0)
            {
                OnLog?.Invoke("INFO", "Mission", $"Activated prologue tower script [13] in '{sceneName}' after spawn recovery.");
                await ApplyScriptEffectsAsync(stream, interest, sceneName, activated, effects, ct);
            }
        }

        OnLog?.Invoke("SUCCESS", "Scene", $"World spawned into '{sceneName}' (Id={sceneId}) at ({spawnPos.X:F1}, {spawnPos.Y:F1}, {spawnPos.Z:F1}) with {sceneChars.Count} operator(s), {monsters.Count} enemies, {interactives.Count} interactives, {levelScripts.Count} levelScript(s).");
    }

    private static List<AttrInfo> CreateDefaultAttributes() =>
    [
        new() { AttrType = 0, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 1, BasicValue = 1500.0, Value = 1500.0 },
        new() { AttrType = 2, BasicValue = 250.0, Value = 250.0 },
        new() { AttrType = 3, BasicValue = 120.0, Value = 120.0 },
        new() { AttrType = 4, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 5, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 6, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 7, BasicValue = 0.0, Value = 0.0 },
        new() { AttrType = 8, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 9, BasicValue = 0.05, Value = 0.05 },
        new() { AttrType = 10, BasicValue = 1.5, Value = 1.5 },
        new() { AttrType = 11, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 12, BasicValue = 2.0, Value = 2.0 },
        new() { AttrType = 13, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 14, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 15, BasicValue = 1.0, Value = 1.0 },
        new() { AttrType = 24, BasicValue = 100.0, Value = 100.0 },
        new() { AttrType = 26, BasicValue = 100.0, Value = 100.0 }
    ];

    private static List<SceneCharacter> CreateSceneCharacters(List<string> teamChars, Vector spawnPos, Vector spawnRot)
    {
        var list = new List<SceneCharacter>(teamChars.Count);
        for (int i = 0; i < teamChars.Count; i++)
            list.Add(CreateSceneCharacter((ulong)(i + 1), teamChars[i], spawnPos, spawnRot));
        return list;
    }

    private static SceneCharacter CreateSceneCharacter(ulong id, string templateId, Vector pos, Vector rot) => new()
    {
        CommonInfo = new SceneObjectCommonInfo
        {
            Id = id,
            TemplateId = templateId,
            Position = new Vector(pos.X, pos.Y, pos.Z),
            Rotation = new Vector(rot.X, rot.Y, rot.Z),
            Type = 8
        },
        Level = 1,
        Name = "Player"
    };

    private static bool EnsurePrologueSpawnConsistency(SceneInterestManager interest)
    {
        if (!string.Equals(interest.CurrentScene, "map01_dg003", StringComparison.OrdinalIgnoreCase) ||
            !interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"))
        {
            return false;
        }

        const float towerX = 596.0f;
        const float towerY = 10.0f;
        const float towerZ = 1163.0f;
        float dx = interest.Position.X - towerX;
        float dy = interest.Position.Y - towerY;
        float dz = interest.Position.Z - towerZ;
        if (dx * dx + dy * dy + dz * dz <= 60.0f * 60.0f && interest.Position.Y >= 5.0f)
            return false;

        interest.Position = new Vector(towerX, towerY, towerZ);
        interest.Rotation = new Vector(0.0f, -105.0f, 0.0f);
        return true;
    }

    private bool PrepareSceneForActiveQuests(string sceneName, Data.SceneData? sceneData, SceneInterestManager interest)
    {
        if (sceneData == null) return false;

        // If player is past q#13 in prologue, ensure barrier/arena scripts 19 & 10000 stay disabled so exit trigger 189 does not loop teleport
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            (interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#14") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#15") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#16") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#99") ||
             interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17")))
        {
            interest.LevelScripts.DeactivateScripts(sceneName, [19, 10000]);
        }

        bool activateTowerCutinAfterLoad = false;
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) &&
            interest.Missions.IsQuestProcessing("mission_mai_e0m1_q#17"))
        {
            if (EnsurePrologueSpawnConsistency(interest))
                Data.PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

            // Keep script 13 Enabled in ScSelfSceneInfo so post-load ScSceneLevelScriptStateNotify fires OnScriptStart (InnerTower env + camera)
            interest.LevelScripts.SetClientActive(sceneName, 13, false, sceneData);
            activateTowerCutinAfterLoad = true;
        }

        var initEffects = interest.LevelScripts.EnsureActiveScriptGraphsInitialized(sceneName, sceneData);
        foreach (var (eid, props) in initEffects.UpdatedInteractiveProperties)
            interest.UpdateInteractiveProperties(eid, props);

        var revealIds = new List<ulong>(initEffects.ShowEntityIds);
        foreach (string areaId in interest.Missions.GetRequiredMissionAreaIds(_tables.Missions, sceneName))
        {
            var inter = sceneData.FindInteractiveByMissionArea(areaId);
            if (inter != null) revealIds.Add(inter.LevelLogicId);
        }

        var reqScripts = interest.Missions.GetRequiredActiveScriptIds(_tables.Missions, sceneName);
        if (activateTowerCutinAfterLoad)
            reqScripts.Remove(13);
        if (string.Equals(sceneName, "map01_dg003", StringComparison.OrdinalIgnoreCase) && reqScripts.Contains(10001))
        {
            var p20006 = interest.LevelScripts.GetProperty(sceneName, 20006, "isOver");
            if (p20006 != null && LevelScriptManager.IsBoolTrue(p20006))
                reqScripts.Remove(10001);
            else
                interest.LevelScripts.DeactivateScripts(sceneName, [20006]);
        }
        if (reqScripts.Count > 0)
        {
            var (_, effects) = interest.LevelScripts.ActivateScriptsWithRuntime(sceneName, reqScripts, sceneData);
            foreach (var (eid, props) in effects.UpdatedInteractiveProperties)
                interest.UpdateInteractiveProperties(eid, props);
            revealIds.AddRange(effects.ShowEntityIds);
        }

        if (revealIds.Count > 0)
            interest.MarkEntitiesRevealed(revealIds);

        return activateTowerCutinAfterLoad;
    }
}

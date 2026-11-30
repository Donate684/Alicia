using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    private const float EnterRadius = 80.0f;
    private const float LeaveRadius = 120.0f;
    private const float MinSweepMoveDelta = 3.0f;

    private const float EnterRadiusSq = EnterRadius * EnterRadius;
    private const float LeaveRadiusSq = LeaveRadius * LeaveRadius;
    private const float MinSweepMoveDeltaSq = MinSweepMoveDelta * MinSweepMoveDelta;

    private readonly Dictionary<ulong, (int EntityType, LvVector3 Position)> _visible = [];
    private readonly HashSet<ulong> _deadEntities = [];
    private readonly HashSet<ulong> _revealedHiddenEntities = [];
    private readonly Dictionary<ulong, Dictionary<string, DynamicParameter>> _interactiveProps = [];
    private readonly Dictionary<string, Dictionary<ulong, Dictionary<string, DynamicParameter>>> _savedInteractivePropsByScene =
        new(StringComparer.OrdinalIgnoreCase);
    private ulong _nextDynamicEntityId = 900_000;
    private Vector _lastSweepPos = new();
    private bool _hasSwept;

    public string Uid { get; set; } = "default";
    public string CurrentScene { get; private set; } = "map01_dg003";
    public ulong CurrentSceneId { get; private set; } = 11;
    public ulong LeaderObjId { get; set; } = 1;
    public bool PendingTeleportOnSceneLoad { get; set; }
    public Vector Position { get; set; } = new(825.11f, 14.602f, 421.61f);
    public Vector Rotation { get; set; } = new(0.0f, -101.1418f, 0.0f);
    public List<string> OwnedChars { get; } = ["chr_0003_endmin"];
    public List<string> TeamChars { get; } = ["chr_0003_endmin"];
    public MissionManager Missions { get; } = new();
    public DungeonSaveState Dungeons { get; set; } = new();
    public LevelScriptManager LevelScripts { get; } = new();
    public HashSet<string> AcceptedGuideGroups { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, SceneMapMark> DynamicMapMarks { get; } = new(StringComparer.Ordinal);
    public string TrackPointMarkInstId { get; set; } = string.Empty;

    public void ResetToPrologue(TableAssetsLoader tables)
    {
        UnlockedSceneAreas.Clear();
        Dungeons = new();
        CurrentScene = "map01_dg003";
        ulong sid = tables.GetSceneId("map01_dg003");
        CurrentSceneId = sid != 0 ? sid : 11;
        Position = new Vector(825.11f, 14.602f, 421.61f);
        Rotation = new Vector(0.0f, -101.1418f, 0.0f);
        LastCampId = 0;
        RevivalMode = 0;
        CheckpointScene = string.Empty;
        CheckpointPos = new Vector();
        OwnedChars.Clear();
        OwnedChars.Add("chr_0003_endmin");
        TeamChars.Clear();
        TeamChars.Add("chr_0003_endmin");
        Teams.Clear();
        CharProfiles.Clear();
        Inventory.Clear();
        EnsureCharProfilesAndTeams(tables);
        _deadEntities.Clear();
        _hiddenEntitiesByScene.Clear();
        _revealedHiddenEntities.Clear();
        _inactiveSceneEntities.Clear();
        _interactiveProps.Clear();
        _savedInteractivePropsByScene.Clear();
        AcceptedGuideGroups.Clear();
        LevelScripts.ResetAll();
        _npcTransforms.Clear();
        Missions.ResetToStarter(tables.Missions);
    }

    public void TransitionToScene(
        string sceneName,
        ulong sceneId,
        Vector position,
        Vector rotation,
        IEnumerable<string>? teamOverride = null)
    {
        SyncCurrentInteractivePropsToSaved();
        SwitchEntityScene(sceneName);
        CurrentScene = sceneName;
        CurrentSceneId = sceneId != 0 ? sceneId : CurrentSceneId;
        Position = position;
        Rotation = rotation;
        PendingTeleportOnSceneLoad = true;
        _visible.Clear();
        _interactiveProps.Clear();
        RestoreInteractivePropsForScene(sceneName);
        _hasSwept = false;

        if (teamOverride != null)
        {
            var nextTeam = teamOverride.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal).ToList();
            foreach (string id in nextTeam)
            {
                if (!OwnedChars.Contains(id, StringComparer.Ordinal))
                    OwnedChars.Add(id);
            }
            var teamIds = new List<ulong>();
            for (int i = 0; i < OwnedChars.Count; i++)
            {
                ulong objId = (ulong)(i + 1);
                if (!CharStates.ContainsKey(objId))
                    CharStates[objId] = (1500.0, 0.0f, false);
            }
            if (nextTeam.Count > 0)
            {
                TeamChars.Clear();
                TeamChars.AddRange(nextTeam);
                foreach (string tpl in nextTeam)
                {
                    int idx = OwnedChars.FindIndex(o => string.Equals(o, tpl, StringComparison.OrdinalIgnoreCase));
                    if (idx >= 0) teamIds.Add((ulong)(idx + 1));
                }
                if (Teams.Count > 0 && CurrTeamIndex >= 0 && CurrTeamIndex < Teams.Count)
                {
                    Teams[CurrTeamIndex].CharTeam = teamIds;
                    Teams[CurrTeamIndex].LeaderId = teamIds.Count > 0 ? teamIds[0] : 1;
                }
            }
            LeaderObjId = teamIds.Count > 0 ? teamIds[0] : 1;
        }
    }

    public void ResetToFreeroam(TableAssetsLoader tables)
    {
        Dungeons = new();
        _npcTransforms.Clear();
        CurrentScene = "map01_lv001";
        ulong sid = tables.GetSceneId("map01_lv001");
        CurrentSceneId = sid != 0 ? sid : 21;
        Position = new Vector(469.0f, 107.11f, 217.83f);
        Rotation = new Vector(0.0f, 0.0f, 0.0f);
        OwnedChars.Clear();
        OwnedChars.AddRange(["chr_0013_aglina", "chr_0004_pelica", "chr_0005_chen", "chr_0006_wolfgd"]);
        _hiddenEntitiesByScene.Clear();
        _inactiveSceneEntities.Clear();
        _revealedHiddenEntities.Clear();
        TeamChars.Clear();
        TeamChars.AddRange(OwnedChars);
        Teams.Clear();
        CharProfiles.Clear();
        EnsureCharProfilesAndTeams(tables);
        _deadEntities.Clear();
        _interactiveProps.Clear();
        _savedInteractivePropsByScene.Clear();
    }

    public Dictionary<ulong, (double Hp, float Sp, bool IsDead)> CharStates { get; } = new()
    {
        [1] = (1500.0, 0.0f, false)
    };

    private MissionConfigLoader? _activeMissionCatalog;
    public void BindMissionCatalog(MissionConfigLoader catalog)
    {
        _activeMissionCatalog = catalog;
        LevelScripts.BindDialogQuestOwnership(catalog);
        LevelScripts.StateContext = new ScriptStateContext
        {
            PlayerPosition = () => Position,
            SquadAllDead = () =>
            {
                var ids = CurrTeamIndex >= 0 && CurrTeamIndex < Teams.Count ? Teams[CurrTeamIndex].CharTeam :
                    TeamChars.Select(template => (ulong)(OwnedChars.IndexOf(template) + 1)).ToList();
                if (ids.Count == 0 || ids.Any(id => id == 0 || id > (ulong)OwnedChars.Count || !CharStates.ContainsKey(id))) return null;
                return ids.All(id => CharStates[id].IsDead);
            },
            QuestState = id => Missions.GetScriptQuestState(id, catalog),
            MissionState = Missions.GetScriptMissionState
        };
    }

    public (List<SceneMonster> Monsters, List<SceneInteractive> Interactives, List<SceneNpc> Npcs) InitializeScene(
        SceneData? scene, string sceneName, ulong sceneId, Vector spawnPos, Vector spawnRot, bool resetDead = true)
    {
        SwitchEntityScene(sceneName);
        CurrentScene = sceneName;
        CurrentSceneId = sceneId;
        Position = spawnPos;
        Rotation = spawnRot;
        _visible.Clear();
        if (resetDead)
        {
            SyncCurrentInteractivePropsToSaved();
            _deadEntities.Clear();
            _revealedHiddenEntities.Clear();
            _interactiveProps.Clear();
            RestoreInteractivePropsForScene(sceneName);
        }
        _lastSweepPos = new Vector(spawnPos.X, spawnPos.Y, spawnPos.Z);
        _hasSwept = true;

        var monsters = new List<SceneMonster>();
        var interactives = new List<SceneInteractive>();
        var npcs = new List<SceneNpc>();
        if (scene == null)
            return (monsters, interactives, npcs);

        foreach (var enemy in scene.Enemies)
        {
            if (!IsEligibleForStreaming(enemy))
                continue;

            if (DistanceSq(enemy.Position, spawnPos) > EnterRadiusSq)
                continue;

            _visible[enemy.LevelLogicId] = (enemy.EntityType, enemy.Position);
            monsters.Add(ToSceneMonster(enemy));
        }

        foreach (var item in EnumerateSceneInteractives(scene))
        {
            MergeDefaultInteractiveProperties(item);

            if (!IsEligibleForStreaming(item))
                continue;
            if (IsQuestLockBarrierCleared(item))
                continue;

            if (DistanceSq(item.Position, spawnPos) > EnterRadiusSq)
                continue;

            _visible[item.LevelLogicId] = (item.EntityType, item.Position);
            interactives.Add(ToSceneInteractive(item));
        }

        foreach (var npc in scene.Npcs)
        {
            if (!IsEligibleForStreaming(npc))
                continue;

            if (DistanceSq(GetNpcPosition(npc), spawnPos) > EnterRadiusSq)
                continue;

            _visible[npc.LevelLogicId] = (npc.EntityType, GetNpcPosition(npc));
            npcs.Add(ToSceneNpc(npc));
        }

        return (monsters, interactives, npcs);
    }
}

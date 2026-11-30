using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class SceneInterestManager
{
    public InventoryManager Inventory { get; } = new();
    public WalletSaveState Wallet { get; private set; } = new();
    public BitsetManager Bitsets { get; } = new();
    public HashSet<string> UnlockedSceneAreas { get; } = new(StringComparer.Ordinal);
    public MailManager Mail { get; } = new();

    public bool IsAuthenticated { get; set; }
    public int RoleLevel { get; set; } = 1;
    public int RoleExp { get; set; }

    public int LastCampId { get; set; }
    public int RevivalMode { get; set; }
    public string CheckpointScene { get; set; } = string.Empty;
    public Vector CheckpointPos { get; set; } = new();

    public int CurrTeamIndex { get; set; }
    public List<SavedTeam> Teams { get; } = [];
    public Dictionary<string, SavedCharProfile> CharProfiles { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void LoadSaves(
        string uid,
        WorldSaveState world,
        InventorySaveState inv,
        MissionsSaveState missions,
        LevelScriptSaveState levelScripts,
        TableAssetsLoader tables,
        WalletSaveState? wallet = null,
        BitsetSaveState? bitsets = null,
        MailSaveState? mail = null)
    {
        Uid = uid;
        UnlockedSceneAreas.Clear();
        UnlockedSceneAreas.UnionWith(world.UnlockedSceneAreas ?? []);
        Dungeons = new();
        _populationDemands.Clear();
        CurrentScene = string.IsNullOrWhiteSpace(world.SceneName) ? "map01_dg003" : world.SceneName;
        ulong resolvedId = tables.GetSceneId(CurrentScene);
        CurrentSceneId = resolvedId != 0 ? resolvedId : (CurrentScene == "map01_dg003" ? 11UL : 21UL);
        Position = new Vector(world.PosX, world.PosY, world.PosZ);
        Rotation = new Vector(world.RotX, world.RotY, world.RotZ);

        LastCampId = world.LastCampId;
        RoleLevel = Math.Clamp(world.RoleLevel, 1, 100);
        RoleExp = Math.Max(0, world.RoleExp);
        RevivalMode = world.RevivalMode;
        CheckpointScene = world.CheckpointScene ?? string.Empty;
        CheckpointPos = new Vector(world.CheckpointX, world.CheckpointY, world.CheckpointZ);

        OwnedChars.Clear();
        TeamChars.Clear();
        if (world.OwnedChars.Count > 0)
        {
            OwnedChars.AddRange(world.OwnedChars);
            TeamChars.AddRange(world.TeamChars.Count > 0 ? world.TeamChars : world.OwnedChars);
        }
        else if (string.Equals(CurrentScene, "map01_dg003", StringComparison.OrdinalIgnoreCase))
        {
            OwnedChars.Add("chr_0003_endmin");
            TeamChars.Add("chr_0003_endmin");
        }
        else
        {
            OwnedChars.AddRange(["chr_0013_aglina", "chr_0004_pelica", "chr_0005_chen", "chr_0006_wolfgd"]);
            TeamChars.AddRange(OwnedChars);
        }

        CharProfiles.Clear();
        foreach (var (tpl, prof) in world.CharProfiles)
            CharProfiles[tpl] = prof;

        CurrTeamIndex = Math.Clamp(world.CurrTeamIndex, 0, 4);
        Teams.Clear();
        Teams.AddRange(world.Teams);

        _deadEntities.Clear();
        _inactiveSceneEntities.Clear();
        if (world.InactiveSceneEntityStates != null)
            foreach (var (scene, state) in world.InactiveSceneEntityStates)
                if (!string.Equals(scene, CurrentScene, StringComparison.OrdinalIgnoreCase))
                    _inactiveSceneEntities[scene] = new() { Dead = [.. state.Dead], Revealed = [.. state.Revealed] };
        foreach (ulong deadId in world.DeadEntities)
            _deadEntities.Add(deadId);

        _revealedHiddenEntities.Clear();
        _hiddenEntitiesByScene.Clear();
        if (world.HiddenEntitiesByScene != null)
            foreach (var (scene, ids) in world.HiddenEntitiesByScene)
                _hiddenEntitiesByScene[scene] = [.. ids];
        foreach (ulong revId in world.RevealedEntities)
            _revealedHiddenEntities.Add(revId);

        LoadSavedInteractiveProperties(world);

        Inventory.LoadFromSave(inv, tables);
        Wallet = wallet ?? new WalletSaveState();
        Bitsets.LoadFromSave(bitsets ?? new BitsetSaveState());
        if (CurrentSceneId > 0)
            Bitsets.Set((int)Alicia.Core.Network.BitsetType.LevelHaveBeen, [(uint)CurrentSceneId]);
        Mail.LoadFromSave(mail ?? new MailSaveState());

        EnsureCharProfilesAndTeams(tables);
        Missions.LoadFromSave(missions, tables.Missions);
        LevelScripts.LoadFromSave(levelScripts);
        LoadNpcTransforms(world);
    }

    public WorldSaveState ExportWorldSave() => new()
    {
        UnlockedSceneAreas = UnlockedSceneAreas.Count == 0 ? null : new(UnlockedSceneAreas, StringComparer.Ordinal),
        SceneName = CurrentScene,
        RoleLevel = RoleLevel,
        RoleExp = RoleExp,
        PosX = Position.X,
        PosY = Position.Y,
        PosZ = Position.Z,
        RotX = Rotation.X,
        RotY = Rotation.Y,
        RotZ = Rotation.Z,
        OwnedChars = [.. OwnedChars],
        TeamChars = [.. TeamChars],
        DeadEntities = [.. _deadEntities],
        RevealedEntities = [.. _revealedHiddenEntities],
        LastCampId = LastCampId,
        RevivalMode = RevivalMode,
        CheckpointScene = CheckpointScene,
        CheckpointX = CheckpointPos.X,
        CheckpointY = CheckpointPos.Y,
        CheckpointZ = CheckpointPos.Z,
        CurrTeamIndex = CurrTeamIndex,
        Teams = [.. Teams],
        CharProfiles = new Dictionary<string, SavedCharProfile>(CharProfiles, StringComparer.OrdinalIgnoreCase),
        InteractivePropertiesByScene = ExportInteractivePropertiesByScene(),
        NpcTransformsByScene = ExportNpcTransforms(),
        InactiveSceneEntityStates = _inactiveSceneEntities.Count == 0 ? null :
            _inactiveSceneEntities.ToDictionary(p => p.Key, p => new SavedSceneEntityState
                { Dead = [.. p.Value.Dead], Revealed = [.. p.Value.Revealed] }, StringComparer.OrdinalIgnoreCase),
        HiddenEntitiesByScene = _hiddenEntitiesByScene.Count == 0 ? null :
            _hiddenEntitiesByScene.ToDictionary(p => p.Key, p => new HashSet<ulong>(p.Value), StringComparer.OrdinalIgnoreCase)
    };

    public InventorySaveState ExportInventorySave() => Inventory.ExportSave();

    public void EnsureCharProfilesAndTeams(TableAssetsLoader tables)
    {
        long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        CharStates.Clear();

        for (int i = 0; i < OwnedChars.Count; i++)
        {
            string tpl = OwnedChars[i];
            ulong objId = (ulong)(i + 1);

            EnsureOwnedCharProfile(tables, tpl, objId, now);
        }

        if (Teams.Count == 0)
        {
            var slotIds = TeamChars
                .Select(t => OwnedChars.FindIndex(o => string.Equals(o, t, StringComparison.OrdinalIgnoreCase)))
                .Where(idx => idx >= 0)
                .Select(idx => (ulong)(idx + 1))
                .Take(4)
                .ToList();

            Teams.Add(new SavedTeam
            {
                TeamName = "Squad 1",
                CharTeam = slotIds,
                LeaderId = slotIds.Count > 0 ? slotIds[0] : 1
            });
            for (int t = 1; t < 5; t++)
                Teams.Add(new SavedTeam { TeamName = $"Team {t + 1}", CharTeam = [], LeaderId = 0 });
            CurrTeamIndex = 0;
        }
        else
        {
            while (Teams.Count < 5)
                Teams.Add(new SavedTeam { TeamName = $"Team {Teams.Count + 1}", CharTeam = [], LeaderId = 0 });
        }

        SyncActiveTeamFromTeams();
    }

    internal void EnsureOwnedCharProfile(TableAssetsLoader tables, string tpl, ulong objId, long now)
    {
        if (!CharProfiles.TryGetValue(tpl, out var prof))
        {
            var stats = tables.GetCharStats(tpl, 1, 0);
            prof = new SavedCharProfile
            {
                Level = 1,
                Exp = 0,
                BreakStage = 0,
                Hp = stats?.Hp ?? 1500.0,
                UltimateSp = 0.0f,
                IsDead = false,
                OwnTime = now,
                NormalSkill = tables.GetNormalSkillId(tpl)
            };
            CharProfiles[tpl] = prof;
        }

        if (string.IsNullOrEmpty(prof.NormalSkill))
            prof.NormalSkill = tables.GetNormalSkillId(tpl);

        foreach (var bundle in tables.GetCharSkills(tpl))
        {
            string? firstId = bundle.Entries.FirstOrDefault()?.SkillId;
            if (!string.IsNullOrEmpty(firstId) && !prof.SkillLevels.ContainsKey(firstId))
                prof.SkillLevels[firstId] = 1;
        }

        if (Inventory.GetEquippedWeaponId(objId) == 0 && tables.Weapons.Count > 0)
        {
            int weaponType = tables.Characters.TryGetValue(tpl, out var cDef) ? cDef.WeaponType : 1;
            var wDef = tables.GetBestWeaponForChar(weaponType)
                ?? (tables.Weapons.TryGetValue("wpn_0002", out var defW) ? defW : tables.Weapons.Values.FirstOrDefault());
            if (wDef != null)
            {
                var inst = Inventory.AddWeapon(wDef.WeaponId, now);
                Inventory.EquipWeapon(objId, inst.InstId);
            }
        }

        CharStates[objId] = (prof.Hp, prof.UltimateSp, prof.IsDead);
    }

    public void SyncActiveTeamFromTeams()
    {
        if (CurrTeamIndex < 0 || CurrTeamIndex >= Teams.Count)
            CurrTeamIndex = 0;

        var active = Teams[CurrTeamIndex];
        TeamChars.Clear();
        foreach (ulong id in active.CharTeam)
        {
            int idx = (int)id - 1;
            if (idx >= 0 && idx < OwnedChars.Count)
                TeamChars.Add(OwnedChars[idx]);
        }

        if (active.CharTeam.Count > 0)
        {
            ulong leader = active.LeaderId;
            if (!active.CharTeam.Contains(leader))
            {
                leader = active.CharTeam[0];
                active.LeaderId = leader;
            }
            LeaderObjId = leader;
        }
    }

    public SavedCharProfile? GetCharProfileByObjId(ulong objId)
    {
        int idx = (int)objId - 1;
        if (idx < 0 || idx >= OwnedChars.Count) return null;
        return CharProfiles.TryGetValue(OwnedChars[idx], out var prof) ? prof : null;
    }

    public bool IsCharInActiveTeam(ulong objId)
    {
        if (CurrTeamIndex >= 0 && CurrTeamIndex < Teams.Count)
            return Teams[CurrTeamIndex].CharTeam.Contains(objId);
        return objId >= 1 && objId <= (ulong)TeamChars.Count;
    }

    public string? GetCharTemplateByObjId(ulong objId)
    {
        int idx = (int)objId - 1;
        return idx >= 0 && idx < OwnedChars.Count ? OwnedChars[idx] : null;
    }

    private void LoadSavedInteractiveProperties(WorldSaveState world)
    {
        _savedInteractivePropsByScene.Clear();
        _interactiveProps.Clear();
        foreach (var (scene, entityMap) in world.InteractivePropertiesByScene)
        {
            var sceneDict = new Dictionary<ulong, Dictionary<string, DynamicParameter>>();
            foreach (var (eid, propMap) in entityMap)
            {
                if (propMap.Count == 0) continue;
                sceneDict[eid] = propMap.ToDictionary(kv => kv.Key, kv => kv.Value.ToDynamic(), StringComparer.Ordinal);
            }
            if (sceneDict.Count > 0)
                _savedInteractivePropsByScene[scene] = sceneDict;
        }
        RestoreInteractivePropsForScene(CurrentScene);
    }

    private void SyncCurrentInteractivePropsToSaved()
    {
        if (string.IsNullOrWhiteSpace(CurrentScene) || _interactiveProps.Count == 0)
            return;

        if (!_savedInteractivePropsByScene.TryGetValue(CurrentScene, out var sceneDict))
        {
            sceneDict = [];
            _savedInteractivePropsByScene[CurrentScene] = sceneDict;
        }

        foreach (var (eid, props) in _interactiveProps)
        {
            if (props.Count == 0) continue;
            sceneDict[eid] = props.ToDictionary(kv => kv.Key, kv => SavedDynamicParam.FromDynamic(kv.Value).ToDynamic(), StringComparer.Ordinal);
        }
    }

    private void RestoreInteractivePropsForScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || !_savedInteractivePropsByScene.TryGetValue(sceneName, out var sceneDict))
            return;

        foreach (var (eid, props) in sceneDict)
            _interactiveProps[eid] = props.ToDictionary(kv => kv.Key, kv => SavedDynamicParam.FromDynamic(kv.Value).ToDynamic(), StringComparer.Ordinal);
    }

    private void MergeDefaultInteractiveProperties(LvInteractive item)
    {
        if (!_interactiveProps.TryGetValue(item.LevelLogicId, out var dict))
        {
            dict = [];
            _interactiveProps[item.LevelLogicId] = dict;
        }

        foreach (var (k, v) in LevelScriptManager.ConvertProperties(item.Properties))
            dict.TryAdd(k, v);

        if (string.Equals(item.EntityDataIdKey, "int_fixable_battary", StringComparison.OrdinalIgnoreCase))
            dict.TryAdd("is_broken", new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] });
    }

    private Dictionary<string, Dictionary<ulong, Dictionary<string, SavedDynamicParam>>> ExportInteractivePropertiesByScene()
    {
        SyncCurrentInteractivePropsToSaved();
        var result = new Dictionary<string, Dictionary<ulong, Dictionary<string, SavedDynamicParam>>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (scene, entityMap) in _savedInteractivePropsByScene)
        {
            var exportedEntities = new Dictionary<ulong, Dictionary<string, SavedDynamicParam>>();
            foreach (var (eid, propMap) in entityMap)
            {
                if (propMap.Count == 0) continue;
                exportedEntities[eid] = propMap.ToDictionary(kv => kv.Key, kv => SavedDynamicParam.FromDynamic(kv.Value), StringComparer.Ordinal);
            }
            if (exportedEntities.Count > 0)
                result[scene] = exportedEntities;
        }
        return result;
    }

    public double GetCharMaxHp(ulong objId, TableAssetsLoader tables)
    {
        string? tpl = GetCharTemplateByObjId(objId);
        if (tpl == null) return 1500.0;
        var prof = GetCharProfileByObjId(objId);
        int lv = prof?.Level ?? 1;
        int br = prof?.BreakStage ?? 0;
        return tables.GetCharStats(tpl, lv, br)?.Hp ?? 1500.0;
    }

    public void SyncCharStateToProfile(ulong objId)
    {
        var prof = GetCharProfileByObjId(objId);
        if (prof == null || !CharStates.TryGetValue(objId, out var st)) return;
        prof.Hp = st.Hp;
        prof.UltimateSp = st.Sp;
        prof.IsDead = st.IsDead;
    }
}

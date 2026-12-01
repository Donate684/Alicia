using Alicia.Server.Data;

namespace Alicia.Server.Game;

/// <summary>
/// Tracks owned operators, squad slots/teams, leader selection, and live HP/SP/death state.
/// </summary>
public sealed class CharacterRosterState
{
    public ulong LeaderObjId { get; set; } = 1;
    public int CurrTeamIndex { get; set; }
    public List<string> OwnedChars { get; } = ["chr_0003_endmin"];
    public List<string> TeamChars { get; } = ["chr_0003_endmin"];
    public Dictionary<ulong, (double Hp, float Sp, bool IsDead)> CharStates { get; } = new()
    {
        [1] = (1500.0, 0.0f, false)
    };
    public List<SavedTeam> Teams { get; } = [];
    public Dictionary<string, SavedCharProfile> CharProfiles { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void ResetToPrologue(InventoryManager inventory, TableAssetsLoader tables)
    {
        OwnedChars.Clear();
        OwnedChars.Add("chr_0003_endmin");
        TeamChars.Clear();
        TeamChars.Add("chr_0003_endmin");
        Teams.Clear();
        CharProfiles.Clear();
        inventory.Clear();
        EnsureCharProfilesAndTeams(inventory, tables);
    }

    public void ResetToFreeroam(InventoryManager inventory, TableAssetsLoader tables)
    {
        OwnedChars.Clear();
        OwnedChars.AddRange(["chr_0013_aglina", "chr_0004_pelica", "chr_0005_chen", "chr_0006_wolfgd"]);
        TeamChars.Clear();
        TeamChars.AddRange(OwnedChars);
        Teams.Clear();
        CharProfiles.Clear();
        EnsureCharProfilesAndTeams(inventory, tables);
    }

    public void LoadFromSave(WorldSaveState world, string currentScene)
    {
        OwnedChars.Clear();
        TeamChars.Clear();
        if (world.OwnedChars.Count > 0)
        {
            OwnedChars.AddRange(world.OwnedChars);
            TeamChars.AddRange(world.TeamChars.Count > 0 ? world.TeamChars : world.OwnedChars);
        }
        else if (string.Equals(currentScene, "map01_dg003", StringComparison.OrdinalIgnoreCase))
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
    }

    public void ApplyTeamOverride(IEnumerable<string> teamOverride)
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

    public bool? AreActiveSquadAllDead()
    {
        var ids = CurrTeamIndex >= 0 && CurrTeamIndex < Teams.Count
            ? Teams[CurrTeamIndex].CharTeam
            : TeamChars.Select(template => (ulong)(OwnedChars.IndexOf(template) + 1)).ToList();
        if (ids.Count == 0 || ids.Any(id => id == 0 || id > (ulong)OwnedChars.Count || !CharStates.ContainsKey(id)))
            return null;
        return ids.All(id => CharStates[id].IsDead);
    }

    public void EnsureCharProfilesAndTeams(InventoryManager inventory, TableAssetsLoader tables)
    {
        long now = Alicia.Server.Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeMilliseconds();
        CharStates.Clear();

        for (int i = 0; i < OwnedChars.Count; i++)
        {
            string tpl = OwnedChars[i];
            ulong objId = (ulong)(i + 1);

            EnsureOwnedCharProfile(inventory, tables, tpl, objId, now);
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

    internal void EnsureOwnedCharProfile(InventoryManager inventory, TableAssetsLoader tables, string tpl, ulong objId, long now)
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

        if (inventory.GetEquippedWeaponId(objId) == 0 && tables.Weapons.Count > 0)
        {
            int weaponType = tables.Characters.TryGetValue(tpl, out var cDef) ? cDef.WeaponType : 1;
            var wDef = tables.GetBestWeaponForChar(weaponType)
                ?? (tables.Weapons.TryGetValue("wpn_0002", out var defW) ? defW : tables.Weapons.Values.FirstOrDefault());
            if (wDef != null)
            {
                var inst = inventory.AddWeapon(wDef.WeaponId, now);
                inventory.EquipWeapon(objId, inst.InstId);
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

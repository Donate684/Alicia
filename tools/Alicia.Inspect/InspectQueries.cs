using System.Globalization;
using System.Text.Json;
using Alicia.Core.Network;
using Alicia.Server.Data;

namespace Alicia.Inspect;

internal static class InspectQueries
{
    public static int QueryQuest(string query)
    {
        string assetsRoot = ResolveAssetsRoot();
        var catalog = new MissionConfigLoader();
        catalog.LoadFromAssetsRoot(assetsRoot);

        var matchedMissions = catalog.All
            .Where(m => m.MissionId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        m.Quests.Any(q => q.QuestId.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .Take(8)
            .ToList();

        if (matchedMissions.Count == 0)
        {
            Console.WriteLine($"No missions/quests matching '{query}'.");
            return 1;
        }

        foreach (var m in matchedMissions)
        {
            Console.WriteLine($"Mission: {m.MissionId} | Scene={m.SceneId} | Type={m.MissionType} | Reward={m.RewardId}");
            var quests = m.Quests.Where(q =>
                m.MissionId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                q.QuestId.Contains(query, StringComparison.OrdinalIgnoreCase));

            foreach (var q in quests)
            {
                Console.WriteLine($"  Quest {q.QuestId} (ord={q.OrdinalKey}, hidden={q.Hidden}, auto={q.AutoSucceed}, nextHidden={q.NextHiddenQuestNum}, area={q.EnterMissionAreaId}, reward={q.RewardId})");
                foreach (var obj in q.Objectives)
                    PrintCondition(obj.Condition, "    ");
            }
        }
        return 0;
    }

    private static void PrintCondition(ConditionDefinition? c, string indent)
    {
        if (c == null) return;
        var parts = new List<string> { $"[{c.ConditionId}] {c.Type}" };
        if (!string.IsNullOrEmpty(c.SceneId)) parts.Add($"scene={c.SceneId}");
        if (c.ScriptId is int sid) parts.Add($"script={sid}");
        if (c.TargetId is int tid) parts.Add($"target={tid}");
        if (c.TargetIds.Count > 0) parts.Add($"targets=[{string.Join(',', c.TargetIds)}]");
        if (!string.IsNullOrEmpty(c.PropertyKey)) parts.Add($"prop={c.PropertyKey}");
        if (c.TargetBool is bool tb) parts.Add($"bool={tb}");
        if (c.TargetInt is int ti) parts.Add($"int={ti}(op={c.CompareOp})");
        if (!string.IsNullOrEmpty(c.DialogId)) parts.Add($"dlg={c.DialogId}");
        if (!string.IsNullOrEmpty(c.ItemId)) parts.Add($"item={c.ItemId}");
        if (!string.IsNullOrEmpty(c.SubmitId)) parts.Add($"submit={c.SubmitId}");
        if (!string.IsNullOrEmpty(c.AreaId)) parts.Add($"area={c.AreaId}");
        if (!string.IsNullOrEmpty(c.GuideGroupId)) parts.Add($"guide={c.GuideGroupId}");
        if (!string.IsNullOrEmpty(c.TargetQuestId)) parts.Add($"quest={c.TargetQuestId}");
        Console.WriteLine(indent + string.Join(" | ", parts));
        foreach (var sub in c.SubConditions)
            PrintCondition(sub, indent + "  ");
    }

    public static int QueryScene(string sceneName, ulong? objId, int? scriptId, (float X, float Y, float Z, float Radius)? near)
    {
        var loader = new LevelDataLoader();
        loader.LoadFromAssets(ResolveAssetsRoot());
        var scene = loader.GetScene(sceneName);
        if (scene == null)
        {
            Console.WriteLine($"Scene '{sceneName}' not found. Available: {string.Join(", ", loader.Scenes.Keys.OrderBy(k => k))}");
            return 1;
        }

        if (objId is ulong targetId)
        {
            if (scene.InteractivesById.TryGetValue(targetId, out var inter))
            {
                Console.WriteLine($"Interactive {inter.LevelLogicId} ({inter.EntityDataIdKey}) pos=({inter.Position.X:F2},{inter.Position.Y:F2},{inter.Position.Z:F2}) defaultHide={inter.DefaultHide} belongScript={inter.BelongLevelScriptId}");
                foreach (var p in inter.Properties)
                {
                    string vals = string.Join(",", p.Value?.ValueArray.Select(v => v.ValueString ?? v.ValueBit64.ToString(CultureInfo.InvariantCulture)) ?? []);
                    Console.WriteLine($"  prop {p.Key} (type={p.Value?.Type}) = [{vals}]");
                }
            }
            if (scene.EnemiesById.TryGetValue(targetId, out var enemy))
                Console.WriteLine($"Enemy {enemy.LevelLogicId} ({enemy.EntityDataIdKey}) lv={enemy.Level} pos=({enemy.Position.X:F2},{enemy.Position.Y:F2},{enemy.Position.Z:F2}) belongScript={enemy.BelongLevelScriptId}");
            if (scene.NpcsById.TryGetValue(targetId, out var npc))
                Console.WriteLine($"Npc {npc.LevelLogicId} ({npc.EntityDataIdKey}) pos=({npc.Position.X:F2},{npc.Position.Y:F2},{npc.Position.Z:F2}) belongScript={npc.BelongLevelScriptId}");
        }

        if (scriptId is int sid)
        {
            if (!scene.ScriptsById.TryGetValue(sid, out var s))
            {
                Console.WriteLine($"Script {sid} not found in '{sceneName}'.");
                return 1;
            }
            Console.WriteLine($"Script {s.ScriptId} defaultDisabled={s.DefaultDisabled} allowTick={s.AllowTick} startShapes={s.StartShapeList.Count} activeShapes={s.ActiveShapeList.Count}");
            foreach (var p in s.Properties)
                Console.WriteLine($"  prop {p.Key} = [{string.Join(",", p.Value?.ValueArray.Select(v => v.ValueString ?? v.ValueBit64.ToString(CultureInfo.InvariantCulture)) ?? [])}]");
            if (!string.IsNullOrEmpty(s.EmbeddedActionMap))
                PrintScriptActionSummary(s.EmbeddedActionMap);
        }

        if (near is { } n)
        {
            float rSq = n.Radius * n.Radius;
            var hits = new List<(float Dist, string Line)>();
            void Check(LvEntityBase e, string kind)
            {
                float dx = e.Position.X - n.X, dy = e.Position.Y - n.Y, dz = e.Position.Z - n.Z;
                float dSq = dx * dx + dy * dy + dz * dz;
                if (dSq <= rSq)
                    hits.Add((MathF.Sqrt(dSq), $"  [{MathF.Sqrt(dSq),5:F1}m] {kind,-11} {e.LevelLogicId,8} {e.EntityDataIdKey,-34} hide={e.DefaultHide} script={e.BelongLevelScriptId}"));
            }
            foreach (var i in scene.Interactives) Check(i, "Interactive");
            foreach (var e in scene.Enemies) Check(e, "Enemy");
            foreach (var npc in scene.Npcs) Check(npc, "Npc");
            Console.WriteLine($"Entities within {n.Radius}m of ({n.X},{n.Y},{n.Z}) in {sceneName}: {hits.Count}");
            foreach (var (_, line) in hits.OrderBy(h => h.Dist).Take(40))
                Console.WriteLine(line);
        }

        return 0;
    }

    private static void PrintScriptActionSummary(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("dataMap", out var dm)) return;
            foreach (string listName in new[] { "headerList", "actionList", "getterList" })
            {
                if (!dm.TryGetProperty(listName, out var arr) || arr.ValueKind != JsonValueKind.Array) continue;
                Console.WriteLine($"  {listName} ({arr.GetArrayLength()}):");
                foreach (var item in arr.EnumerateArray().Take(25))
                {
                    string t = item.TryGetProperty("$type", out var tp) ? tp.GetString() ?? "" : "";
                    int dot = t.IndexOf(',');
                    if (dot > 0) t = t[..dot];
                    Console.WriteLine($"    - {t}");
                }
            }
        }
        catch { }
    }

    public static int QueryProto(string query)
    {
        if (int.TryParse(query, out int numId))
        {
            Console.WriteLine($"CmdId {numId}: IN={CmdIdHelper.ResolveName("IN", numId)}, OUT={CmdIdHelper.ResolveName("OUT", numId)}");
        }
        else
        {
            foreach (string name in Enum.GetNames<CmdId>().Where(n => n.Contains(query, StringComparison.OrdinalIgnoreCase)).Take(20))
                Console.WriteLine($"Enum CmdId.{name} = {(int)Enum.Parse<CmdId>(name)}");
        }

        string protoPath = ResolveRepoPath("Alicia", "docs", "proto_reference.rs");
        if (!File.Exists(protoPath)) return 0;

        var lines = File.ReadAllLines(protoPath);
        bool printing = false;
        int shown = 0;
        foreach (string line in lines)
        {
            if (line.StartsWith("pub struct ", StringComparison.Ordinal))
            {
                printing = line.Contains(query, StringComparison.OrdinalIgnoreCase) && shown < 5;
                if (printing) { shown++; Console.WriteLine(); }
            }
            if (printing)
            {
                Console.WriteLine(line);
                if (line.Trim() == "}") printing = false;
            }
        }
        return 0;
    }

    public static int QueryLua(string keyword)
    {
        string luaRoot = ResolveRepoPath("extracted", "luascripts");
        if (!Directory.Exists(luaRoot))
        {
            Console.WriteLine($"Lua directory not found: {luaRoot}");
            return 1;
        }

        int hits = 0;
        foreach (string file in Directory.EnumerateFiles(luaRoot, "*.*", SearchOption.AllDirectories))
        {
            int lineNo = 0;
            foreach (string line in File.ReadLines(file))
            {
                lineNo++;
                if (!line.Contains(keyword, StringComparison.OrdinalIgnoreCase)) continue;
                Console.WriteLine($"{Path.GetRelativePath(luaRoot, file)}:{lineNo}: {line.Trim()}");
                if (++hits >= 35) return 0;
            }
        }
        Console.WriteLine($"Total matches: {hits}");
        return 0;
    }

    internal static string ResolveAssetsRoot() => ResolveRepoPath("Alicia", "assets");

    private static string ResolveRepoPath(params string[] parts)
    {
        string? dir = Directory.GetCurrentDirectory();
        for (int i = 0; i < 6 && dir != null; i++)
        {
            string candidate = Path.Combine([dir, .. parts]);
            if (Directory.Exists(candidate) || File.Exists(candidate)) return candidate;
            dir = Directory.GetParent(dir)?.FullName;
        }
        return Path.Combine([Directory.GetCurrentDirectory(), .. parts]);
    }
}

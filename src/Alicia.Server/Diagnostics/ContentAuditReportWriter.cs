using System.Globalization;
using System.Text;

namespace Alicia.Server.Diagnostics;

public static class ContentAuditReportWriter
{
    public static (string MarkdownPath, string JsonPath, ContentAuditReport FilteredReport) Write(
        ContentAuditReport report,
        string outputDirectory,
        string kind = "all",
        string? filter = null)
    {
        string normalizedKind = kind.ToLowerInvariant();
        if (normalizedKind is not ("all" or "missions" or "scenes" or "scripts" or "dialogs" or "tables"))
            throw new ArgumentException($"Unsupported --kind '{kind}'. Expected: all|missions|scenes|scripts|dialogs|tables.");

        bool Match(string? text) =>
            string.IsNullOrWhiteSpace(filter) ||
            (text != null && text.Contains(filter, StringComparison.OrdinalIgnoreCase));

        bool incMissions = normalizedKind is "all" or "missions";
        bool incScenes = normalizedKind is "all" or "scenes";
        bool incScripts = normalizedKind is "all" or "scripts";
        bool incDialogs = normalizedKind is "all" or "dialogs";
        bool incTables = normalizedKind is "all" or "tables";

        var filtered = new ContentAuditReport
        {
            AssetsRoot = report.AssetsRoot,
            HasExtractedLua = report.HasExtractedLua,
            HasExtractedGameData = report.HasExtractedGameData,
            Summary = report.Summary,
            Episodes = incMissions ? report.Episodes.Where(e => Match(e.EpisodeId) || e.MissionIds.Any(Match)).ToList() : [],
            Missions = incMissions ? report.Missions.Where(m => Match(m.MissionId) || Match(m.DisplayName) || Match(m.EpisodeId) || Match(m.SceneId)).ToList() : [],
            Scenes = incScenes ? report.Scenes.Where(s => Match(s.SceneId) || Match(s.DisplayName)).ToList() : [],
            Dungeons = incScenes ? report.Dungeons.Where(d => Match(d.DungeonId) || Match(d.DisplayName) || Match(d.SceneId)).ToList() : [],
            Scripts = incScripts ? report.Scripts.Where(s => Match($"{s.SceneId}/{s.ScriptId}") || s.DialogIds.Any(Match) || s.BoundMissions.Any(b => Match(b.TargetId))).ToList() : [],
            OrphanedHiddenEntities = incScripts ? report.OrphanedHiddenEntities.Where(h => Match($"{h.SceneId}/{h.LevelLogicId}") || Match(h.EntityDataIdKey) || Match(h.DisplayName)).ToList() : [],
            Dialogs = incDialogs ? report.Dialogs.Where(d => Match(d.DialogId) || d.NpcIds.Any(Match)).ToList() : [],
            UnreferencedTableEntries = incTables ? report.UnreferencedTableEntries.Where(t => Match(t.Id) || Match(t.DisplayName) || Match(t.Category)).ToList() : []
        };

        string fullOut = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(fullOut);

        string jsonPath = Path.Combine(fullOut, "content-audit.json");
        string mdPath = Path.Combine(fullOut, "CUT_CONTENT_REPORT.md");
        WriteAtomic(jsonPath, DiagnosticJson.Serialize(filtered));
        WriteAtomic(mdPath, BuildMarkdown(report, filtered, normalizedKind, filter));
        return (mdPath, jsonPath, filtered);
    }

    private static string BuildMarkdown(ContentAuditReport full, ContentAuditReport view, string kind, string? filter)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Отчёт археологии контента Alicia (`content-audit`)");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"Фильтр: `kind={kind}`, `filter={filter ?? "(none)"}`.");
        sb.AppendLine(CultureInfo.InvariantCulture, $"Опциональные дампы: `extracted/luascripts={full.HasExtractedLua}`, `extracted/gamedata={full.HasExtractedGameData}`.");
        sb.AppendLine();
        sb.AppendLine("> **Правила происхождения данных:** порядок ключей словаря и числовые суффиксы ID никогда не выдаются за доказанный граф переходов. " +
                      "Каждая связь помечена источником (`[catalog]`, `[level_data]`, `[acceptance-evidence]`, `[route-reconstruction]`, `[table]`, `[dialog-file]`, `[lua]`, `[gamedata]`). " +
                      "Элементы без входящих триггеров честно помечены `orphaned / no-incoming-trigger`.");
        sb.AppendLine();
        sb.AppendLine("## Общая сводка");
        sb.AppendLine();
        sb.AppendLine("| Категория | Всего | В основной ветке (`MainStoryChain`) | Побочное/ветки (`LinkedSideOrBranch`) | Сироты/вырезанное (`OrphanedOrCut`) |");
        sb.AppendLine("|---|---:|---:|---:|---:|");
        AppendRow(sb, "Эпизоды", full.Summary.Episodes);
        AppendRow(sb, "Миссии", full.Summary.Missions);
        AppendRow(sb, "Сцены", full.Summary.Scenes);
        AppendRow(sb, "Данжи", full.Summary.Dungeons);
        AppendRow(sb, "LevelScript", full.Summary.Scripts);
        AppendRow(sb, "Диалоги", full.Summary.Dialogs);
        foreach (var (cat, counts) in full.Summary.TableCategories)
            AppendRow(sb, $"Таблица: {cat}", counts);
        sb.AppendLine(CultureInfo.InvariantCulture, $"| `DefaultHide` без Show/Reset/Dialog/Mission | {full.Summary.OrphanedDefaultHideEntities} | 0 | 0 | {full.Summary.OrphanedDefaultHideEntities} |");

        if (view.Episodes.Count > 0 || view.Missions.Count > 0)
        {
            sb.AppendLine().AppendLine("## Эпизоды и миссии (`OrphanedOrCut` и `LinkedSideOrBranch`)").AppendLine();
            foreach (var ep in view.Episodes.Where(e => e.Reachability == ContentReachability.OrphanedOrCut))
                sb.AppendLine(CultureInfo.InvariantCulture, $"- **{ep.EpisodeId}** (`{ep.Reachability}`, type={ep.Type}, missions={ep.MissionIds.Count}): {ep.StatusNote ?? ProvenanceTags.Orphaned} — [{string.Join(", ", ep.MissionIds.Take(8))}]");

            sb.AppendLine().AppendLine("### Непривязанные / вырезанные / альтернативные миссии").AppendLine();
            foreach (var m in view.Missions.Where(x => x.Reachability == ContentReachability.OrphanedOrCut).Take(80))
                AppendMissionLine(sb, m);

            sb.AppendLine().AppendLine("### Побочные и ветвящиеся миссии (`LinkedSideOrBranch`)").AppendLine();
            foreach (var m in view.Missions.Where(x => x.Reachability == ContentReachability.LinkedSideOrBranch).Take(60))
                AppendMissionLine(sb, m);
        }

        if (view.Scenes.Count > 0 || view.Dungeons.Count > 0)
        {
            sb.AppendLine().AppendLine("## Сцены и данжи").AppendLine();
            sb.AppendLine("| Сцена | Название | level_data | Достижимость | Скрипты / NPC / Враги / Интерактивы | Входы (`EntryPaths`) |");
            sb.AppendLine("|---|---|---:|---|---|---|");
            foreach (var s in view.Scenes)
            {
                string entryStr = s.EntryPaths.Count == 0
                    ? ProvenanceTags.Orphaned
                    : string.Join("; ", s.EntryPaths.Take(4).Select(p => $"{p.SourceTag} {p.Relation}:{p.TargetId} {p.Detail}".Trim()));
                sb.AppendLine(CultureInfo.InvariantCulture,
                    $"| `{s.SceneId}` | {Escape(s.DisplayName)} | {(s.HasLevelData ? "да" : "нет")} | `{s.Reachability}` | {s.ScriptsCount} / {s.NpcsCount} / {s.EnemiesCount} / {s.InteractivesCount} | {Escape(entryStr)} |");
            }

            sb.AppendLine().AppendLine("### Данжи (`DungeonTable`)").AppendLine();
            foreach (var d in view.Dungeons)
            {
                string trig = d.TriggeredBy.Count == 0
                    ? ProvenanceTags.Orphaned
                    : string.Join("; ", d.TriggeredBy.Select(t => $"{t.SourceTag} {t.Relation}:{t.TargetId} {t.Detail}".Trim()));
                sb.AppendLine(CultureInfo.InvariantCulture,
                    $"- **{d.DungeonId}** ({Escape(d.DisplayName)}, scene=`{d.SceneId}`, type=`{d.DungeonType}`, `{d.Reachability}`): {trig}");
            }
        }

        if (view.Scripts.Count > 0)
        {
            sb.AppendLine().AppendLine("## LevelScript вне основной цепи и `DefaultHide`-сироты").AppendLine();
            var nonMainScripts = view.Scripts.Where(s => s.Reachability != ContentReachability.MainStoryChain).ToList();
            sb.AppendLine(CultureInfo.InvariantCulture, $"Скриптов вне `MainStoryChain`: {nonMainScripts.Count} (из {view.Scripts.Count} в выборке). Показаны первые 100 с триггерами и поддержкой сервера:");
            sb.AppendLine();
            foreach (var sc in nonMainScripts.Take(100))
            {
                string shapes = string.Join(", ", sc.StartShapes.Concat(sc.ActiveShapes).Take(4)
                    .Select(sh => string.Create(CultureInfo.InvariantCulture, $"{sh.Kind}({sh.X:F1},{sh.Y:F1},{sh.Z:F1} r={sh.Radius:F1})")));
                string hdrs = string.Join(", ", sc.Headers.Select(h => string.IsNullOrEmpty(h.FilterDetail) ? h.Type : $"{h.Type}({h.FilterDetail})"));
                string sup = $"impl={sc.ServerSupport.Implemented}, partial={sc.ServerSupport.Partial}, boundary={sc.ServerSupport.ClientBoundary}, notDispatched={sc.ServerSupport.NotDispatched}, unsupported={sc.ServerSupport.Unsupported}";
                sb.AppendLine(CultureInfo.InvariantCulture,
                    $"- **`{sc.SceneId}/{sc.ScriptId}`** (`{sc.Reachability}`, disabled={sc.DefaultDisabled}, tick={sc.AllowTick}): headers=[{hdrs}]; shapes=[{shapes}]; show={sc.ShowEntities.Count}; dlg=[{string.Join(',', sc.DialogIds)}]; radio=[{string.Join(',', sc.RadioIds)}]; server=[{sup}]");
            }

            if (view.OrphanedHiddenEntities.Count > 0)
            {
                sb.AppendLine().AppendLine(CultureInfo.InvariantCulture, $"### `DefaultHide` без Show/Reset/Dialog/Mission ({view.OrphanedHiddenEntities.Count}, показаны первые 80)").AppendLine();
                foreach (var h in view.OrphanedHiddenEntities.Take(80))
                    sb.AppendLine(CultureInfo.InvariantCulture,
                        $"- `{h.SceneId}/{h.LevelLogicId}` [{h.EntityKind}] `{h.EntityDataIdKey}` ({Escape(h.DisplayName)}) at ({h.X:F1},{h.Y:F1},{h.Z:F1}), script={h.BelongLevelScriptId} — {h.StatusNote}");
            }
        }

        if (view.Dialogs.Count > 0)
        {
            sb.AppendLine().AppendLine("## Непривязанные / тестовые / вырезанные диалоги (`OrphanedOrCut`)").AppendLine();
            foreach (var d in view.Dialogs.Where(x => x.Reachability == ContentReachability.OrphanedOrCut).Take(120))
            {
                string npcs = d.NpcIds.Count > 0 ? string.Join(", ", d.NpcIds.Zip(d.NpcDisplayNames, (id, n) => n == id ? id : $"{id} ({n})")) : "none";
                string lua = d.LuaMentions.Count > 0 ? $" | `[lua]` {string.Join(", ", d.LuaMentions.Take(3))}" : "";
                sb.AppendLine(CultureInfo.InvariantCulture, $"- **`{d.DialogId}`** (type={d.DialogType}): NPC=[{npcs}]; {d.StatusNote}{lua}");
            }
        }

        if (view.UnreferencedTableEntries.Count > 0)
        {
            sb.AppendLine().AppendLine("## Табличный контент без известных источников/применения (`OrphanedOrCut`)").AppendLine();
            foreach (var grp in view.UnreferencedTableEntries.GroupBy(t => t.Category).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                sb.AppendLine(CultureInfo.InvariantCulture, $"### {grp.Key} ({grp.Count()} без привязки, показаны первые 40)").AppendLine();
                foreach (var t in grp.Take(40))
                {
                    string lua = t.LuaMentions.Count > 0 ? $" | `[lua]` {string.Join(", ", t.LuaMentions.Take(2))}" : "";
                    sb.AppendLine(CultureInfo.InvariantCulture, $"- `{t.Id}` ({Escape(t.DisplayName)}) — {t.StatusNote}{lua}");
                }
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    private static void AppendRow(StringBuilder sb, string label, CategoryCounts c) =>
        sb.AppendLine(CultureInfo.InvariantCulture, $"| {label} | {c.Total} | {c.MainStoryChain} | {c.LinkedSideOrBranch} | {c.OrphanedOrCut} |");

    private static void AppendMissionLine(StringBuilder sb, AuditMissionEntry m)
    {
        string trig = m.TriggeredBy.Count == 0
            ? ProvenanceTags.Orphaned
            : string.Join("; ", m.TriggeredBy.Select(l => $"{l.SourceTag} {l.Relation}:{l.TargetId}").Distinct(StringComparer.Ordinal).Take(4));
        string scenes = string.Join(",", m.TriggersOrContains.Where(l => l.TargetKind == "scene").Select(l => l.TargetId).Distinct());
        sb.AppendLine(CultureInfo.InvariantCulture,
            $"- **{m.MissionId}** ({Escape(m.DisplayName)}, ep=`{m.EpisodeId ?? "none"}`, scene=`{m.SceneId ?? scenes}`): in=[{trig}]; quests={m.Quests.Count}");
    }

    private static string Escape(string s) => s.Replace("|", "\\|", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal).Replace("\r", "", StringComparison.Ordinal);

    private static void WriteAtomic(string path, string content)
    {
        string tmp = path + ".tmp";
        File.WriteAllText(tmp, content, Encoding.UTF8);
        File.Move(tmp, path, overwrite: true);
    }
}

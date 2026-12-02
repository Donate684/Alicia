using System.Globalization;
using System.Text;

namespace Alicia.Server.Diagnostics;

public static class StoryIntegrityReportWriter
{
    public static (string MarkdownPath, string JsonPath) Write(StoryIntegrityReport report, string outputDirectory)
    {
        string fullOut = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(fullOut);

        string mdPath = Path.Combine(fullOut, "STORY_INTEGRITY_REPORT.md");
        string jsonPath = Path.Combine(fullOut, "story-integrity.json");

        WriteAtomic(jsonPath, DiagnosticJson.Serialize(report));
        WriteAtomic(mdPath, BuildMarkdown(report));
        return (mdPath, jsonPath);
    }

    private static string BuildMarkdown(StoryIntegrityReport report)
    {
        var sb = new StringBuilder();
        var s = report.Summary;
        sb.AppendLine("# Отчёт целостности основной сюжетной линии (`story-audit`)");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"- Стартовая миссия: `{report.StartMissionId}`");
        sb.AppendLine(CultureInfo.InvariantCulture, $"- Catalog SHA-256: `{report.CatalogSha256}`");
        sb.AppendLine(CultureInfo.InvariantCulture, $"- Локальные исходники: `OriginalIndex={report.HasOriginalIndex}`, `OriginalMissionExports={report.HasOriginalMissionExports}`");
        sb.AppendLine();
        sb.AppendLine("> **Provenance:** `[catalog]`, `[route-reconstruction]`, `[entry-evidence]`, `[missing-edge]`. Алфавитная сортировка и числовые суффиксы ID никогда не используются как переходы.");
        sb.AppendLine();
        sb.AppendLine("## Сводка");
        sb.AppendLine();
        sb.AppendLine("| Метрика | Значение |");
        sb.AppendLine("|---|---:|");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Достижимых миссий в цепочке | {s.ReachableMissionsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Миссий разрыва в эпизоде (`GapUnlinked`) | {s.GapMissionsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Проанализировано квестов | {s.TotalQuestsAnalyzed} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Миссий с `MissionRouteDefinition` (`mission-routes.json`) | {s.ReviewedRouteMissionsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Миссий с противоречием порядка (`catalog` vs `Index`/dict) | {s.OrderContradictionMissionsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Квестов с риском авто-скипа (`AutoSkipRisk`) | {s.AutoSkipRiskQuestsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Квестов с авто-закрытием при accept/reconcile | {s.AutoCloseOnReconcileQuestsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Квестов с риском софтлока (`SoftlockRisk`) | {s.SoftlockRiskQuestsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Шагов с reconstruction-маркерами | {s.ReconstructedStepsCount} |");
        sb.AppendLine(CultureInfo.InvariantCulture, $"| Всего находок (`CriticalFindings`) | {s.CriticalFindingsCount} |");
        sb.AppendLine();

        sb.AppendLine("## Маршрут основной сюжетной ветки");
        sb.AppendLine();
        sb.AppendLine("| # | Миссия | Эпизод | Сцена | Маршрутизация | Следующая миссия (Provenance) | Порядок | Квесты | AutoSkip | Softlock | Реконструкции |");
        sb.AppendLine("|---:|---|---|---|---|---|---|---:|---:|---:|---|");
        foreach (var m in report.Missions.Concat(report.GapMissions))
        {
            string nextStr = m.OutgoingEdge == null
                ? "-"
                : m.OutgoingEdge.ToMissionId == null
                    ? $"{m.OutgoingEdge.Provenance} `{m.OutgoingEdge.Mechanism}`"
                    : $"{m.OutgoingEdge.Provenance} `{m.OutgoingEdge.ToMissionId}` ({m.OutgoingEdge.Mechanism})";
            string orderStr = m.Sequence.HasOrderDisagreement ? "CONTRADICTION" : "ok";
            string recStr = m.ReconstructionMarkers.Count == 0 ? "-" : string.Join(", ", m.ReconstructionMarkers);
            string idxStr = m.ChainIndex >= 0 ? (m.ChainIndex + 1).ToString(CultureInfo.InvariantCulture) : "GAP";
            sb.AppendLine(CultureInfo.InvariantCulture,
                $"| {idxStr} | `{m.MissionId}` | `{m.EpisodeId ?? ""}` | `{m.SceneId ?? "-"}` | `{m.RoutingMode}` | {Escape(nextStr)} | `{orderStr}` | {m.Quests.Count} | {m.AutoSkipRiskCount} | {m.SoftlockRiskCount} | {Escape(recStr)} |");
        }

        sb.AppendLine().AppendLine("## Критические риски скипа, софтлоков, порядка и разрывов").AppendLine();
        if (report.CriticalFindings.Count == 0)
        {
            sb.AppendLine("Критических рисков не обнаружено.");
        }
        else
        {
            sb.AppendLine("| Severity | Категория | Миссия | Квест | Суть | Детали |");
            sb.AppendLine("|---|---|---|---|---|---|");
            foreach (var f in report.CriticalFindings)
            {
                sb.AppendLine(CultureInfo.InvariantCulture,
                    $"| `{f.Severity}` | `{f.Category}` | `{f.MissionId}` | `{f.QuestId ?? "-"}` | {Escape(f.Summary)} | {Escape(f.Detail)} |");
            }
        }

        sb.AppendLine().AppendLine("## Детализация квестов по миссиям").AppendLine();
        foreach (var m in report.Missions.Concat(report.GapMissions))
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"### `{m.MissionId}` — {Escape(m.DisplayName)} (`{m.ChainStatus}`, `{m.RoutingMode}`)");
            sb.AppendLine();
            if (m.Sequence.HasOrderDisagreement)
                sb.AppendLine(CultureInfo.InvariantCulture, $"- **Противоречие порядка:** {Escape(m.Sequence.Note ?? "")}");
            if (m.Quests.Count == 0)
            {
                sb.AppendLine("- Квесты отсутствуют.");
                sb.AppendLine();
                continue;
            }
            sb.AppendLine("| QuestId | Placement | Hidden | Auto | Trig | Obj | Условия | AutoSkip | Softlock | Реконструкция |");
            sb.AppendLine("|---|---|---:|---:|---:|---:|---|---|---|---|");
            foreach (var q in m.Quests)
            {
                string conds = q.ConditionTypes.Count == 0 ? "-" : string.Join(", ", q.ConditionTypes);
                string autoStr = q.AutoSkip.RiskLevel == StoryRiskSeverity.None
                    ? "None"
                    : $"{q.AutoSkip.RiskLevel}: {q.AutoSkip.AutoCloseMechanism ?? string.Join("; ", q.AutoSkip.Reasons)}";
                string softStr = q.Softlock.RiskLevel == StoryRiskSeverity.None
                    ? "None"
                    : $"{q.Softlock.RiskLevel}: {string.Join("; ", q.Softlock.Reasons)}";
                string recStr = q.ReconstructionMarkers.Count == 0 ? "-" : string.Join(", ", q.ReconstructionMarkers);
                sb.AppendLine(CultureInfo.InvariantCulture,
                    $"| `{q.QuestId}` | `{q.PlacementKind}` | {(q.Hidden ? "да" : "нет")} | {(q.AutoSucceed ? "да" : "нет")} | {q.TriggerReason} | {q.ObjectivesCount} | {Escape(conds)} | {Escape(autoStr)} | {Escape(softStr)} | {Escape(recStr)} |");
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private static string Escape(string value) =>
        string.IsNullOrEmpty(value) ? "" : value.Replace("|", "\\|", StringComparison.Ordinal).Replace("\r", "", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);

    private static void WriteAtomic(string path, string content)
    {
        string tmp = path + ".tmp";
        File.WriteAllText(tmp, content, Encoding.UTF8);
        File.Move(tmp, path, overwrite: true);
    }
}

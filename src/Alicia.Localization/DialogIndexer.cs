using System.Text.Json;
using System.Text.RegularExpressions;

namespace Alicia.Localization;

internal sealed partial class DialogIndexer(TextCatalog catalog, Dictionary<string, JsonElement> tables,
    Dictionary<string, List<ContextEvidence>> uses)
{
    private JsonElement Texts => tables.GetValueOrDefault("Dialog").Child("DialogTextTable");
    private JsonElement Options => tables.GetValueOrDefault("Dialog").Child("DialogOptionTable");

    public void Build(IEnumerable<(string File, JsonDocument Document)> documents)
    {
        var seenTrunks = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (file, document) in documents.Where(d => d.File.StartsWith("extracted/gameplay/dialog/", StringComparison.Ordinal) &&
                     !d.File.Contains("/selectors/", StringComparison.Ordinal)))
        {
            string dialog = Path.GetFileNameWithoutExtension(file);
            var root = document.RootElement;
            var group = catalog.Group("Сюжетные диалоги", dialog, dialog);
            group.OrderBasis = "Graph traversal. Branches are alternatives; camera/action edges are retained. Node IDs and outgoing edges are authoritative.";
            var definitions = root.Child("nodes").Items().ToList();
            foreach (var connection in root.Child("connections").Items())
            {
                var source = connection.Child("_sourceNode");
                var target = connection.Child("_targetNode");
                group.Edges.Add(new DialogEdge(NodeKey(source), NodeKey(target), connection.GetRawText()));
                definitions.Add(source);
                definitions.Add(target);
            }
            var nodes = definitions.Where(n => n.ValueKind == JsonValueKind.Object && n.TextValue("$ref").Length == 0)
                .GroupBy(NodeKey, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            foreach (var node in OrderedNodes(nodes, group.Edges))
            {
                string nodeId = NodeKey(node);
                string trunk = node.Child("_actorNodeData").TextValue("_trunkId");
                if (trunk.Length > 0)
                {
                    AddTrunk(group, trunk, file, nodeId, node.GetRawText());
                    seenTrunks.Add(trunk);
                }
                // Options can be nested in different node variants; resolve exact IDs rather than guessing from suffixes.
                foreach (var option in CatalogScanner.Strings(node).Where(s => Options.Child(s.Value).ValueKind == JsonValueKind.Object).DistinctBy(s => s.Value))
                    AddOption(group, option.Value, file, nodeId, option.Path);
                // Blackboard and condition/action data are retained, including nodes with no spoken line.
                if (trunk.Length == 0)
                    group.Context.Add(new ContextEvidence("graph-node", node.GetRawText(), file, "/nodes/" + nodeId));
            }
            AddContext(group, dialog);
            group.Context.Add(new ContextEvidence("actors", root.Child("derivedData").GetRawTextSafe(), file, "/derivedData"));
            if (group.Lines.Count == 0)
                catalog.Issues.Add(new ScanIssue(file, "Dialog has no resolved trunk/option lines; inspect its graph variant."));
        }
        // Table trunk lists cover talks without an extracted tree. Their ordering is explicitly a fallback.
        foreach (var dialog in tables.GetValueOrDefault("Dialog").Child("DialogTrunkCfgs").Properties())
        {
            var group = catalog.Group("Сюжетные диалоги", dialog.Name, dialog.Name);
            bool hasGraph = group.Edges.Count > 0;
            foreach (var trunk in dialog.Value.Child("trunks").Items())
            {
                string id = trunk.TextValue("trunkId");
                if (!seenTrunks.Contains(id))
                {
                    AddTrunk(group, id, "extracted/TableCfg_Json/Dialog.json", id, "Table fallback; graph order unavailable");
                    seenTrunks.Add(id);
                }
                foreach (var option in CatalogScanner.Strings(trunk.Child("options")))
                    if (Options.Child(option.Value).ValueKind == JsonValueKind.Object && !group.Lines.Any(l => l.Node == option.Value))
                        AddOption(group, option.Value, "extracted/TableCfg_Json/Dialog.json", option.Value, option.Path);
            }
            if (!hasGraph) group.OrderBasis = "DialogTrunkCfgs table order; branching graph unavailable";
            AddContext(group, dialog.Name);
        }
        foreach (var text in Texts.Properties().Where(t => !seenTrunks.Contains(t.Name)))
        {
            var group = catalog.Group("Реплики без дерева", "unbound-dialogs", "Реплики, для которых дерево не найдено");
            AddTrunk(group, text.Name, "extracted/TableCfg_Json/Dialog.json", text.Name, "No containing tree found");
        }
        AddRelatedContext();
    }

    private void AddTrunk(TextGroup group, string trunk, string file, string node, string data)
    {
        var entry = Texts.Child(trunk);
        string nameId = entry.Child("actorName").TextValue("id");
        string speaker = nameId.Length > 0 ? CatalogJson.Clean(catalog.Text(nameId)) : "Не указан";
        string textId = entry.Child("dialogText").TextValue("id");
        if (catalog.Resolve(textId) != null) group.Add(textId, "Реплика", file + "#" + trunk, node, speaker, data);
        if (catalog.Resolve(nameId) != null) group.Add(nameId, "Имя говорящего", file + "#" + trunk, node, speaker);
        string hintId = entry.Child("hint").TextValue("id");
        if (catalog.Resolve(hintId) != null) group.Add(hintId, "Подпись / канал", file + "#" + trunk, node, speaker);
        string audioId = entry.TextValue("voiceOverrideId");
        if (audioId.Length == 0) audioId = "au_" + trunk;
        var audio = tables.GetValueOrDefault("AudioDialog").Child(audioId);
        if (audio.ValueKind == JsonValueKind.Object)
            group.Context.Add(new ContextEvidence("audio:" + node, audio.GetRawText(), "extracted/TableCfg_Json/AudioDialog.json", "/" + audioId));
    }

    private void AddOption(TextGroup group, string option, string file, string node, string detail)
    {
        string id = Options.Child(option).Child("optionText").TextValue("id");
        if (catalog.Resolve(id) != null) group.Add(id, "Вариант ответа", file + "#" + option, node, "Игрок / выбор", detail);
    }

    private void AddContext(TextGroup group, string dialog)
    {
        if (uses.TryGetValue(dialog, out var references))
            foreach (var reference in references.Distinct())
            {
                if (!group.Context.Contains(reference)) group.Context.Add(reference);
                if (reference.Kind == "quest-in-script") continue;
                foreach (Match match in ContextValue().Matches(reference.Value))
                {
                    string kind = match.Groups[1].Value.Contains("Quest", StringComparison.Ordinal) ? "quest" :
                        match.Groups[1].Value.Contains("MissionId", StringComparison.Ordinal) ? "mission" : "scene";
                    var evidence = new ContextEvidence(kind, match.Groups[2].Value, reference.File, reference.JsonPath);
                    if (!group.Context.Contains(evidence)) group.Context.Add(evidence);
                }
            }
        // Naming is useful for navigation, but is not proof of the exact quest or location.
        var episode = EpisodeHint().Match(dialog);
        if (episode.Success && !group.Context.Any(c => c.Kind == "mission" || c.Kind == "chapter-hint"))
            group.Context.Add(new ContextEvidence("chapter-hint", episode.Value, "", "", "name-inference"));
    }

    private void AddRelatedContext()
    {
        foreach (var group in catalog.Groups.Where(g => g.Category == "Сюжетные диалоги"))
        {
            var questIds = group.Context.Where(c => c.Kind == "quest").Select(c => c.Value).ToHashSet(StringComparer.Ordinal);
            foreach (var quest in catalog.Groups.Where(g => g.Category == "Задания" && questIds.Contains(g.Key)))
                foreach (var context in quest.Context)
                    if (!group.Context.Contains(context)) group.Context.Add(context);
            string mission = string.Join(", ", group.Context.Where(c => c.Kind == "mission").Select(c => c.Value).Distinct());
            string scene = string.Join(", ", group.Context.Where(c => c.Kind == "scene").Select(c => c.Value).Distinct());
            if (mission.Length > 0 || scene.Length > 0) group.Title = $"{mission} / {scene} / {group.Key}";
        }
    }

    private static IEnumerable<JsonElement> OrderedNodes(Dictionary<string, JsonElement> nodes, List<DialogEdge> edges)
    {
        var incoming = edges.Select(e => e.Target).ToHashSet(StringComparer.Ordinal);
        var outgoing = edges.GroupBy(e => e.Source).ToDictionary(g => g.Key, g => g.Select(e => e.Target).ToList(), StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        IEnumerable<JsonElement> Visit(string id)
        {
            if (!visited.Add(id) || !nodes.TryGetValue(id, out var node)) yield break;
            yield return node;
            if (outgoing.TryGetValue(id, out var targets))
                foreach (string target in targets)
                    foreach (var child in Visit(target)) yield return child;
        }
        foreach (string id in nodes.Keys.Where(k => !incoming.Contains(k)).Concat(nodes.Keys))
            foreach (var node in Visit(id)) yield return node;
    }

    private static string NodeKey(JsonElement node) => node.TextValue("$ref") is { Length: > 0 } reference ? reference :
        node.TextValue("$id") is { Length: > 0 } id ? id : "inline:" + CatalogJson.Hash(node.GetRawTextSafe());

    [GeneratedRegex("(?:^|; )(QuestId|MissionId|SceneId|MissionAreaLevelId|sceneFromFile)=([^;]+)")]
    private static partial Regex ContextValue();
    [GeneratedRegex("e[0-9]+m[0-9]+")]
    private static partial Regex EpisodeHint();
}

internal static class JsonElementExtensions
{
    public static string GetRawTextSafe(this JsonElement value) => value.ValueKind == JsonValueKind.Undefined ? "{}" : value.GetRawText();
}

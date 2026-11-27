using Alicia.Localization;

if (args.Length == 0)
{
    Console.WriteLine("Alicia.TextCatalog scan|regroup|export|import|dictionary|install|disable|status [--root PATH] [--database PATH] [--translated PATH] [--client PATH] [--patch PATH] [--category NAME] [--group KEY] [--pending]");
    return 0;
}
try
{
    string? Option(string name)
    {
        int i = Array.IndexOf(args, name);
        if (i < 0) return null;
        if (i + 1 >= args.Length) throw new ArgumentException("Missing value: " + name);
        return args[i + 1];
    }
    var workspace = new LocalizationWorkspace(Option("--database"));
    if (Option("--translated") is { } translated)
    {
        workspace.Settings.TranslatedDirectory = Path.GetFullPath(translated);
        workspace.SaveSettings();
    }
    switch (args[0])
    {
        case "regroup":
            Console.WriteLine(workspace.Update(workspace.Catalog ?? throw new InvalidOperationException("Нет каталога.")).Summary);
            Console.WriteLine($"Sections={workspace.Catalog.Groups.Count}; originals={workspace.OriginalsDirectory}");
            break;
        case "scan":
            string root = Option("--root") ?? CatalogJson.FindRoot();
            var catalog = new CatalogScanner().Scan(root, new Progress<string>(Console.WriteLine));
            Console.WriteLine(workspace.Update(catalog).Summary);
            Console.WriteLine($"Files={catalog.FilesScanned}; EN={catalog.EnglishEntries}; entries={catalog.Entries.Count}; groups={catalog.Groups.Count}; candidates={catalog.CandidateEntries}; issues={catalog.Issues.Count}");
            Console.WriteLine("Scope: " + catalog.Scope);
            break;
        case "export":
            if (workspace.Catalog != null && workspace.Settings.OriginalsLayoutVersion != AssExchange.ExportLayoutVersion)
                workspace.Update(workspace.Catalog);
            var selected = workspace.Catalog?.Groups.Where(g =>
                (Option("--category") is not { } category || g.Category == category) &&
                (Option("--group") is not { } group || g.Key == group)).ToList();
            if (selected == null || selected.Count == 0) throw new InvalidOperationException("Нет разделов для экспорта.");
            var result = AssExchange.Export(workspace, selected, pendingOnly: args.Contains("--pending", StringComparer.Ordinal));
            Console.WriteLine($"{result.Files} ASS; {result.Lines} occurrences; {result.Directory}");
            break;
        case "import":
            var report = AssExchange.Import(workspace);
            Console.WriteLine(report.Summary);
            foreach (string error in report.Errors.Concat(report.Conflicts)) Console.WriteLine(error);
            if (report.Errors.Count + report.Conflicts.Count > 0) return 2;
            break;
        case "dictionary":
            string destination = Option("--output") ?? Path.Combine(workspace.DirectoryPath, "ru_RU.json");
            CatalogJson.WriteAtomic(destination, workspace.BuildReadyDictionary());
            Console.WriteLine(destination);
            break;
        case "install":
            var imported = AssExchange.Import(workspace);
            if (imported.Errors.Count + imported.Conflicts.Count > 0)
                throw new InvalidDataException(string.Join(Environment.NewLine, imported.Errors.Concat(imported.Conflicts)));
            string client = Option("--client") ?? (workspace.Settings.ClientDirectory.Length > 0 ? workspace.Settings.ClientDirectory :
                ClientTranslationInstaller.InferClientDirectory(workspace.Settings.GameRoot));
            Console.WriteLine(new ClientTranslationInstaller().Install(workspace, client, Option("--patch")).Summary);
            break;
        case "disable":
            ClientTranslationInstaller.Disable(workspace, Option("--client") ?? workspace.Settings.ClientDirectory);
            Console.WriteLine("Перевод отключён. База переводов сохранена.");
            break;
        case "status":
            Console.WriteLine($"Database: {workspace.DirectoryPath}\nTranslated: {workspace.Settings.TranslatedDirectory}\nEntries: {workspace.Catalog?.Entries.Count ?? 0}; translations: {workspace.Translations.Count}");
            break;
        default: throw new ArgumentException("Unknown command: " + args[0]);
    }
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

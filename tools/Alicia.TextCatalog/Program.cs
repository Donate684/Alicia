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
            var indexed = workspace.Catalog!;
            Console.WriteLine($"Files={indexed.FilesScanned}; CN={indexed.Entries.Count}; groups={indexed.Groups.Count}; issues={indexed.Issues.Count}");
            Console.WriteLine("Scope: " + indexed.Scope);
            break;
        case "export":
            if (workspace.Catalog != null && workspace.Settings.OriginalsLayoutVersion != TxtExchange.LayoutVersion)
                workspace.Update(workspace.Catalog);
            var selected = workspace.Catalog?.Groups.Where(g =>
                (Option("--category") is not { } category || g.Category == category) &&
                (Option("--group") is not { } group || g.Key == group)).ToList();
            if (selected == null || selected.Count == 0) throw new InvalidOperationException("Нет разделов для экспорта.");
            var result = TxtExchange.Export(workspace, selected, pendingOnly: args.Contains("--pending", StringComparer.Ordinal));
            Console.WriteLine($"{result.Files} TXT; {result.Lines} occurrences; {result.Directory}");
            break;
        case "import":
            var report = TxtExchange.Import(workspace);
            Console.WriteLine(report.Summary);
            foreach (string error in report.Errors.Concat(report.Conflicts)) Console.WriteLine(error);
            if (report.Errors.Count + report.Conflicts.Count > 0) return 2;
            break;
        case "dictionary":
            string destination = Option("--output") ?? Path.Combine(workspace.DirectoryPath, "ru_RU.json");
            CatalogJson.WriteAtomic(destination, workspace.BuildReadyDictionary());
            Console.WriteLine(destination);
            break;
        case "install-en-test":
            var bridge = EnglishTranslationBridge.Build(workspace);
            string englishClient = Option("--client") ?? workspace.Settings.ClientDirectory;
            Console.WriteLine(new ClientTranslationInstaller().Install(workspace, englishClient, Option("--patch"), bridge.Snapshot).Summary);
            ClientLanguagePreferences.Save(englishClient, ClientLanguageMode.Russian);
            Console.WriteLine($"EN → RU: {bridge.Snapshot.ById.Count} ID / {bridge.Snapshot.ByText.Count} exact texts; missing EN={bridge.MissingEnglish}; unsafe formatting={bridge.UnsafeFormatting}; ambiguous text groups={bridge.AmbiguousTexts}");
            break;
        case "install":
            var imported = TxtExchange.Import(workspace);
            if (imported.Errors.Count + imported.Conflicts.Count > 0)
                throw new InvalidDataException(string.Join(Environment.NewLine, imported.Errors.Concat(imported.Conflicts)));
            string client = Option("--client") ?? (workspace.Settings.ClientDirectory.Length > 0 ? workspace.Settings.ClientDirectory :
                ClientTranslationInstaller.InferClientDirectory(workspace.Settings.GameRoot));
            var runtimeDictionary = workspace.Catalog?.SourceLanguage == "CN" ? EnglishTranslationBridge.Build(workspace).Snapshot : null;
            Console.WriteLine(new ClientTranslationInstaller().Install(workspace, client, Option("--patch"), runtimeDictionary).Summary);
            if (!File.Exists(Path.Combine(client, ClientTranslationInstaller.LanguageSettingsName)))
                ClientLanguagePreferences.Save(client, ClientLanguageMode.Russian);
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

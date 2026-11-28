using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace Alicia.Localization;

public sealed class ClientTranslationSnapshot
{
    public int Version { get; set; } = 1;
    public Dictionary<string, string> ById { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> ByText { get; set; } = new(StringComparer.Ordinal);
}

// Chinese originals are language resources, separate from Russian replacements.
public sealed class ClientChineseSources
{
    public int Version { get; set; } = 1;
    public Dictionary<string, string> ById { get; set; } = new(StringComparer.Ordinal);
}

public sealed class ClientTranslationRuntimeStatus
{
    public int ProcessId { get; set; }
    public string PatchVersion { get; set; } = "";
    public bool Loaded { get; set; }
    public int Entries { get; set; }
    public int Hits { get; set; }
    public string Error { get; set; } = "";
}

public sealed record ClientTranslationInstallResult(string ClientDirectory, int Entries, bool PatchUpdated, bool GameRunning)
{
    public string Summary => $"Применено: {Entries} записей перевода. " + (GameRunning
        ? "Игра подхватит словарь в течение нескольких секунд. Уже открытые экраны обновятся при повторном открытии."
        : "Перевод включится при следующем запуске игры.");
}

/// <summary>Creates one atomic runtime snapshot and installs the bundled client patch with backups.</summary>
public sealed class ClientTranslationInstaller(Func<string, bool>? gameIsRunning = null)
{
    public const string SnapshotName = "alicia_ru.json";
    public const string ChineseSourcesName = "alicia_cn.json";
    public const string LanguageSettingsName = "alicia_language.json";
    public const string ExecutableName = "Endfield_TAlpha.exe";
    private readonly Func<string, bool> _gameIsRunning = gameIsRunning ?? IsGameRunning;

    public static ClientChineseSources BuildChineseSources(LocalizationWorkspace workspace) => new()
    {
        ById = workspace.Catalog?.SourceLanguage == "CN" ? workspace.Catalog.Entries.Values
            .Where(entry => entry.Kind == "localized" && entry.SourceLanguage == "CN" && entry.Original.Length > 0)
            .OrderBy(entry => entry.Id, StringComparer.Ordinal)
            .ToDictionary(entry => entry.Id, entry => entry.Original, StringComparer.Ordinal) : new(StringComparer.Ordinal)
    };

    public static string InferClientDirectory(string gameRoot) => File.Exists(Path.Combine(gameRoot, ExecutableName))
        ? Path.GetFullPath(gameRoot) : Path.GetFullPath(Path.Combine(gameRoot, "Client"));

    public static ClientTranslationSnapshot BuildSnapshot(LocalizationWorkspace workspace)
    {
        if (workspace.Catalog?.SourceLanguage == "CN")
        {
            var ready = workspace.BuildReadyDictionary();
            // No ID overrides: English output with the same game ID must remain untouched.
            var chinese = new ClientTranslationSnapshot();
            foreach (var group in workspace.Catalog.Entries.Values.GroupBy(entry => entry.Original, StringComparer.Ordinal))
            {
                var values = group.Where(entry => ready.ContainsKey(entry.Id)).Select(entry => ready[entry.Id])
                    .Distinct(StringComparer.Ordinal).ToList();
                if (values.Count == 1 && group.Key != values[0]) chinese.ByText[group.Key] = values[0];
            }
            return chinese;
        }
        var snapshot = new ClientTranslationSnapshot { ById = workspace.BuildReadyDictionary() };
        var catalog = workspace.Catalog!;
        // One exact source may have many IDs (including speaker labels outside the
        // translated partition). Share an unambiguous translation across those IDs.
        foreach (var group in catalog.Entries.Values.Where(entry => entry.Kind == "localized").GroupBy(entry => entry.Original, StringComparer.Ordinal))
        {
            var translations = group.Where(entry => snapshot.ById.ContainsKey(entry.Id))
                .Select(entry => snapshot.ById[entry.Id]).Distinct(StringComparer.Ordinal).ToList();
            if (translations.Count != 1) continue;
            foreach (var entry in group) snapshot.ById.TryAdd(entry.Id, translations[0]);
        }
        var sources = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var entry in catalog.Entries.Values.Where(entry => entry.Kind == "localized"))
        {
            snapshot.ById.TryGetValue(entry.Id, out string? translation);
            foreach (string source in new[] { entry.Original, entry.ChineseOriginal }.Distinct(StringComparer.Ordinal))
            {
                if (source.Length == 0) continue;
                if (!sources.TryAdd(source, translation) && sources[source] != translation) sources[source] = null;
            }
        }
        // The ID hook is exact. Text/getter fallback is allowed only when every ID
        // sharing this exact source has the same current translation (no ambiguous reuse).
        snapshot.ByText = sources.Where(pair => pair.Value != null && pair.Key != pair.Value)
            .ToDictionary(pair => pair.Key, pair => pair.Value!, StringComparer.Ordinal);
        return snapshot;
    }

    public ClientTranslationInstallResult Install(LocalizationWorkspace workspace, string clientDirectory, string? patchPath = null,
        ClientTranslationSnapshot? runtimeSnapshot = null)
    {
        string client = ValidateClient(clientDirectory);
        var snapshot = runtimeSnapshot ?? BuildSnapshot(workspace);
        int entries = runtimeSnapshot != null ? snapshot.ById.Count : workspace.Catalog?.SourceLanguage == "CN" ? snapshot.ByText.Count : snapshot.ById.Count;
        if (entries == 0) throw new InvalidOperationException("Нет актуальных переводов для установки. Сначала импортируйте TXT.");
        string patch = Path.GetFullPath(patchPath ?? Path.Combine(AppContext.BaseDirectory, "ClientPatch", "ext.dll"));
        if (!File.Exists(patch)) throw new FileNotFoundException("В сборке Alicia отсутствует клиентский патч ClientPatch/ext.dll.", patch);
        if (!File.Exists(Path.Combine(client, "version.dll")))
            throw new FileNotFoundException("В папке игры отсутствует загрузчик version.dll. Укажите папку настроенного клиента Alicia.");
        string target = Path.Combine(client, "ext.dll");
        bool updatePatch = !File.Exists(target) || !SameFile(patch, target);
        bool running = _gameIsRunning(client);
        if (updatePatch && running)
            throw new InvalidOperationException("Закройте Endfield перед первой установкой или обновлением патча. После установки переводы можно обновлять при запущенной игре.");

        Backup(workspace, client, updatePatch);
        if (updatePatch) CopyAtomic(patch, target);
        if (workspace.Catalog?.SourceLanguage == "CN" && runtimeSnapshot == null)
        {
            CatalogJson.WriteAtomic(Path.Combine(client, ChineseSourcesName), BuildChineseSources(workspace));
            string languageSettings = Path.Combine(client, LanguageSettingsName);
            if (!File.Exists(languageSettings))
                CatalogJson.WriteAtomic(languageSettings, new { TextLanguage = "ChineseSimplified", TranslationEnabled = true });
        }
        CatalogJson.WriteAtomic(Path.Combine(client, SnapshotName), snapshot);
        workspace.Settings.ClientDirectory = client;
        workspace.SaveSettings();
        return new ClientTranslationInstallResult(client, entries, updatePatch, running);
    }

    public static void Disable(LocalizationWorkspace workspace, string clientDirectory)
    {
        string client = ValidateClient(clientDirectory);
        Backup(workspace, client, includePatch: false);
        CatalogJson.WriteAtomic(Path.Combine(client, SnapshotName), new ClientTranslationSnapshot());
    }

    private static string ValidateClient(string directory)
    {
        if (!Path.IsPathFullyQualified(directory)) throw new InvalidDataException("Укажите полный путь к папке игры.");
        string client = Path.GetFullPath(directory);
        if (!File.Exists(Path.Combine(client, ExecutableName)))
            throw new FileNotFoundException($"В папке игры не найден {ExecutableName}.");
        return client;
    }

    private static bool SameFile(string first, string second)
    {
        using var a = File.OpenRead(first);
        using var b = File.OpenRead(second);
        return a.Length == b.Length && System.Security.Cryptography.SHA256.HashData(a)
            .AsSpan().SequenceEqual(System.Security.Cryptography.SHA256.HashData(b));
    }

    private static void CopyAtomic(string source, string target)
    {
        string temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.Copy(source, temporary);
            File.Move(temporary, target, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    private static void Backup(LocalizationWorkspace workspace, string client, bool includePatch)
    {
        string backup = Path.Combine(workspace.DirectoryPath, "backups", "client-install-" +
            DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture));
        foreach (string name in includePatch ? new[] { "ext.dll", SnapshotName, ChineseSourcesName, LanguageSettingsName } : new[] { SnapshotName, ChineseSourcesName, LanguageSettingsName })
        {
            string source = Path.Combine(client, name);
            if (!File.Exists(source)) continue;
            Directory.CreateDirectory(backup);
            File.Copy(source, Path.Combine(backup, name));
        }
    }

    public static bool IsGameRunning(string clientDirectory)
    {
        foreach (var process in Process.GetProcessesByName("Endfield_TAlpha"))
        {
            using (process)
            {
                try
                {
                    if (string.Equals(process.MainModule?.FileName, Path.Combine(clientDirectory, ExecutableName), StringComparison.OrdinalIgnoreCase)) return true;
                }
                catch (System.ComponentModel.Win32Exception) { return true; }
                catch (InvalidOperationException) { /* Process exited during the check. */ }
            }
        }
        return false;
    }

    public static string DescribeStatus(string clientDirectory)
    {
        if (!Directory.Exists(clientDirectory)) return "Укажите папку игры в настройках.";
        string snapshotPath = Path.Combine(clientDirectory, SnapshotName);
        if (!IsGameRunning(clientDirectory))
            return File.Exists(snapshotPath) ? "Словарь установлен. Игра не запущена." : "Перевод ещё не установлен в игру.";
        string statusPath = Path.Combine(clientDirectory, "alicia_localization_status.json");
        if (!File.Exists(statusPath)) return "Игра запущена. Патч ещё не подтвердил загрузку перевода.";
        try
        {
            var status = CatalogJson.Read<ClientTranslationRuntimeStatus>(statusPath);
            using var process = Process.GetProcessById(status.ProcessId);
            if (process.ProcessName != "Endfield_TAlpha" || File.GetLastWriteTimeUtc(statusPath) < process.StartTime.ToUniversalTime())
                return "Ожидается подтверждение перевода от запущенной игры.";
            if (status.PatchVersion != "alicia-localization-v2")
                return "Игра использует старый патч перевода. Закройте игру и нажмите «Применить в игре».";
            if (status.Error.Length > 0) return "Игра не смогла обновить словарь: " + status.Error;
            if (status.Loaded && status.Entries == 0 && File.Exists(snapshotPath))
            {
                var snapshot = CatalogJson.Read<ClientTranslationSnapshot>(snapshotPath);
                if (snapshot.ByText.Count > 0)
                    return $"Китайский → русский: {snapshot.ByText.Count} точных текстов; подстановок: {status.Hits}.";
            }
            return !status.Loaded ? "Ожидается загрузка словаря в игре." : status.Entries == 0 ? "Перевод отключён." :
                $"В игре загружено {status.Entries} ID; подстановок текста: {status.Hits}.";
        }
        catch (Exception ex) when (ex is IOException or JsonException or ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return "Ожидается подтверждение перевода от запущенной игры.";
        }
    }
}

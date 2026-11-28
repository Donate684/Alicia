using System.Text.Json;

namespace Alicia.Localization;

public enum ClientLanguageMode { Russian, English }

/// <summary>Language selection is client configuration, independent of translation data and dictionaries.</summary>
public static class ClientLanguagePreferences
{
    public static string FindClientDirectory()
    {
        string server = LocalizationStorage.ServerDirectory();
        string settings = Path.Combine(LocalizationStorage.DefaultDirectory(), "settings.json");
        if (File.Exists(settings))
        {
            var saved = CatalogJson.Read<WorkspaceSettings>(settings);
            if (Path.IsPathFullyQualified(saved.ClientDirectory) &&
                File.Exists(Path.Combine(saved.ClientDirectory, ClientTranslationInstaller.ExecutableName)))
                return Path.GetFullPath(saved.ClientDirectory);
        }
        foreach (string candidate in new[] { Path.Combine(server, "Client"), Path.Combine(server, "..", "Client"), server })
            if (File.Exists(Path.Combine(candidate, ClientTranslationInstaller.ExecutableName))) return Path.GetFullPath(candidate);
        throw new DirectoryNotFoundException("Клиент игры не найден рядом с сервером.");
    }

    public static ClientLanguageMode? Read(string clientDirectory)
    {
        string file = Path.Combine(clientDirectory, ClientTranslationInstaller.LanguageSettingsName);
        if (!File.Exists(file)) return null;
        using var document = JsonDocument.Parse(File.ReadAllText(file));
        string language = document.RootElement.TextValue("TextLanguage");
        string mode = document.RootElement.TextValue("Mode");
        if (mode is "ru" or "en") return mode == "ru" ? ClientLanguageMode.Russian : ClientLanguageMode.English;
        return language switch
        {
            "ChineseSimplified" => ClientLanguageMode.Russian,
            "English" => ClientLanguageMode.English,
            _ => null
        };
    }

    public static void Save(string clientDirectory, ClientLanguageMode mode)
    {
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        if (!File.Exists(Path.Combine(clientDirectory, ClientTranslationInstaller.ExecutableName)))
            throw new DirectoryNotFoundException("Клиент игры не найден рядом с сервером.");
        string file = Path.Combine(clientDirectory, ClientTranslationInstaller.LanguageSettingsName);
        if (File.Exists(file))
        {
            // Preserve previous preferences, including malformed input, before explicit user changes.
            string backup = Path.Combine(clientDirectory, "language-backups", Guid.NewGuid().ToString("N") + ".json");
            Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
            File.Copy(file, backup);
        }
        CatalogJson.WriteAtomic(file, new
        {
            Mode = mode == ClientLanguageMode.Russian ? "ru" : "en",
            TranslationEnabled = mode == ClientLanguageMode.Russian
        });
    }
}

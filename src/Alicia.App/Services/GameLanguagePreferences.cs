using System;
using System.IO;
using System.Text.Json;

namespace Alicia.App.Services;

public enum GameLanguageMode { Russian, English }

/// <summary>Only runtime ru/en selection remains in the server GUI; translator data belongs to Alicia.RuTrans.</summary>
public static class GameLanguagePreferences
{
    private const string Executable = "Endfield_TAlpha.exe";
    private const string SettingsName = "alicia_language.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string FindClientDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
            foreach (string candidate in new[] { directory.FullName, Path.Combine(directory.FullName, "Client") })
                if (File.Exists(Path.Combine(candidate, Executable))) return Path.GetFullPath(candidate);
        throw new DirectoryNotFoundException("Клиент игры не найден рядом с сервером.");
    }

    public static GameLanguageMode? Read(string clientDirectory)
    {
        string file = Path.Combine(clientDirectory, SettingsName);
        if (!File.Exists(file)) return null;
        using var document = JsonDocument.Parse(File.ReadAllText(file));
        var root = document.RootElement;
        if (root.TryGetProperty("Mode", out var mode))
            return mode.GetString() switch { "ru" => GameLanguageMode.Russian, "en" => GameLanguageMode.English, _ => null };
        if (root.TryGetProperty("TextLanguage", out var legacy))
            return legacy.GetString() switch { "ChineseSimplified" => GameLanguageMode.Russian, "English" => GameLanguageMode.English, _ => null };
        return null;
    }

    public static void Save(string clientDirectory, GameLanguageMode mode)
    {
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        if (!File.Exists(Path.Combine(clientDirectory, Executable))) throw new DirectoryNotFoundException("Клиент игры не найден.");
        string file = Path.Combine(clientDirectory, SettingsName);
        if (File.Exists(file))
        {
            string backup = Path.Combine(clientDirectory, "language-backups", Guid.NewGuid().ToString("N") + ".json");
            Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
            File.Copy(file, backup);
        }
        string temporary = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(new
            {
                Mode = mode == GameLanguageMode.Russian ? "ru" : "en",
                TranslationEnabled = mode == GameLanguageMode.Russian
            }, JsonOptions));
            File.Move(temporary, file, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}

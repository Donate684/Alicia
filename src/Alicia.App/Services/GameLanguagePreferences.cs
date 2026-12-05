using System;
using System.IO;
using System.Text.Json;
using Alicia.Core.Server;

namespace Alicia.App.Services;

public enum GameLanguageMode { Russian, English }

/// <summary>Only runtime ru/en selection remains in the server GUI; translator data belongs to Alicia.RuTrans.</summary>
public static class GameLanguagePreferences
{
    private const string Executable = "Endfield_TAlpha.exe";
    private const string SettingsName = "alicia_language.json";
    private const string ClientConfigName = "client_settings.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private static string ClientConfigPath => Path.Combine(SaveBackupManager.GetAliciaDataDir(), ClientConfigName);

    public static string? TryResolveClientDirectory(string? selectedPath)
    {
        if (string.IsNullOrWhiteSpace(selectedPath))
            return null;

        string full = Path.GetFullPath(selectedPath.Trim());
        if (File.Exists(full) && string.Equals(Path.GetFileName(full), Executable, StringComparison.OrdinalIgnoreCase))
            return Path.GetDirectoryName(full);

        if (!Directory.Exists(full))
            return null;

        if (File.Exists(Path.Combine(full, Executable)))
            return full;

        string nested = Path.Combine(full, "Client");
        if (File.Exists(Path.Combine(nested, Executable)))
            return Path.GetFullPath(nested);

        return null;
    }

    public static string? ReadSavedClientDirectory()
    {
        try
        {
            if (!File.Exists(ClientConfigPath))
                return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(ClientConfigPath));
            if (doc.RootElement.TryGetProperty("ClientDirectory", out var prop) &&
                prop.ValueKind == JsonValueKind.String)
            {
                return TryResolveClientDirectory(prop.GetString());
            }
        }
        catch
        {
            // Ignore corrupt client path config and fall back to discovery.
        }
        return null;
    }

    public static string SaveClientDirectory(string selectedPath)
    {
        string resolved = TryResolveClientDirectory(selectedPath)
            ?? throw new DirectoryNotFoundException("В выбранной папке не найден Endfield_TAlpha.exe.");

        string configPath = ClientConfigPath;
        Directory.CreateDirectory(Path.GetDirectoryName(configPath)!);
        string temporary = configPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(new
            {
                ClientDirectory = resolved
            }, JsonOptions));
            File.Move(temporary, configPath, true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }

        return resolved;
    }

    public static string FindClientDirectory()
    {
        if (ReadSavedClientDirectory() is { } saved)
            return saved;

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

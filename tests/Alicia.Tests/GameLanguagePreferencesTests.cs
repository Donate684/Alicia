using Alicia.App.Services;
using Xunit;

namespace Alicia.Tests;

public sealed class GameLanguagePreferencesTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Alicia.Languages", Guid.NewGuid().ToString("N"));

    public GameLanguagePreferencesTests()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(Path.Combine(_directory, "Endfield_TAlpha.exe"), "test client");
    }

    [Fact]
    public void LanguageChoice_PersistsAcrossReads_WithoutTouchingRuntimeDictionaries()
    {
        string dictionary = Path.Combine(_directory, "alicia_ru.json");
        string sources = Path.Combine(_directory, "alicia_cn.json");
        File.WriteAllText(dictionary, "existing Russian dictionary");
        File.WriteAllText(sources, "existing Chinese sources");
        Assert.Null(GameLanguagePreferences.Read(_directory));
        GameLanguagePreferences.Save(_directory, GameLanguageMode.Russian);
        Assert.Equal(GameLanguageMode.Russian, GameLanguagePreferences.Read(_directory));
        var russian = File.ReadAllText(SettingsPath);
        Assert.Contains("\"Mode\": \"ru\"", russian, StringComparison.Ordinal);
        Assert.Contains("\"TranslationEnabled\": true", russian, StringComparison.Ordinal);
        GameLanguagePreferences.Save(_directory, GameLanguageMode.English);
        Assert.Equal(GameLanguageMode.English, GameLanguagePreferences.Read(_directory));
        Assert.Contains("\"TranslationEnabled\": false", File.ReadAllText(SettingsPath), StringComparison.Ordinal);
        Assert.Equal(russian, File.ReadAllText(Assert.Single(Directory.GetFiles(Path.Combine(_directory, "language-backups")))));
        GameLanguagePreferences.Save(_directory, GameLanguageMode.Russian);
        Assert.Equal(GameLanguageMode.Russian, GameLanguagePreferences.Read(_directory));
        Assert.Equal("existing Russian dictionary", File.ReadAllText(dictionary));
        Assert.Equal("existing Chinese sources", File.ReadAllText(sources));
    }

    [Fact]
    public void LegacyLanguageSettings_AreReadWithoutChangingAnything()
    {
        File.WriteAllText(SettingsPath, "{\"TextLanguage\":\"ChineseSimplified\"}");
        Assert.Equal(GameLanguageMode.Russian, GameLanguagePreferences.Read(_directory));
        Assert.Equal("{\"TextLanguage\":\"ChineseSimplified\"}", File.ReadAllText(SettingsPath));
        File.WriteAllText(SettingsPath, "{\"TextLanguage\":\"Default\"}");
        Assert.Null(GameLanguagePreferences.Read(_directory));
    }

    [Fact]
    public void InvalidClientOrMode_CannotWriteSettings_AndExplicitRepairBacksUpCorruptPreferences()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameLanguagePreferences.Save(_directory, (GameLanguageMode)99));
        Assert.Throws<DirectoryNotFoundException>(() => GameLanguagePreferences.Save(Path.Combine(_directory, "missing"), GameLanguageMode.English));
        Assert.False(File.Exists(SettingsPath));
        File.WriteAllText(SettingsPath, "broken configuration");
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => GameLanguagePreferences.Read(_directory));
        GameLanguagePreferences.Save(_directory, GameLanguageMode.English);
        Assert.Equal("broken configuration", File.ReadAllText(Assert.Single(Directory.GetFiles(Path.Combine(_directory, "language-backups")))));
    }

    private string SettingsPath => Path.Combine(_directory, "alicia_language.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
    }
}

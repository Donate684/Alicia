using Alicia.Localization;
using Xunit;

namespace Alicia.Tests;

public sealed class ClientLanguagePreferencesTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "Alicia.Languages", Guid.NewGuid().ToString("N"));

    public ClientLanguagePreferencesTests()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(Path.Combine(_directory, ClientTranslationInstaller.ExecutableName), "test client");
    }

    [Fact]
    public void LanguageChoice_PersistsAcrossReads_WithoutTouchingRuntimeDictionaries()
    {
        string dictionary = Path.Combine(_directory, ClientTranslationInstaller.SnapshotName);
        string sources = Path.Combine(_directory, ClientTranslationInstaller.ChineseSourcesName);
        File.WriteAllText(dictionary, "existing Russian dictionary");
        File.WriteAllText(sources, "existing Chinese sources");
        Assert.Null(ClientLanguagePreferences.Read(_directory));
        ClientLanguagePreferences.Save(_directory, ClientLanguageMode.Russian);
        Assert.Equal(ClientLanguageMode.Russian, ClientLanguagePreferences.Read(_directory));
        var russian = File.ReadAllText(SettingsPath);
        Assert.Contains("\"Mode\": \"ru\"", russian, StringComparison.Ordinal);
        Assert.Contains("\"TranslationEnabled\": true", russian, StringComparison.Ordinal);
        ClientLanguagePreferences.Save(_directory, ClientLanguageMode.English);
        Assert.Equal(ClientLanguageMode.English, ClientLanguagePreferences.Read(_directory));
        Assert.Contains("\"TranslationEnabled\": false", File.ReadAllText(SettingsPath), StringComparison.Ordinal);
        Assert.Equal(russian, File.ReadAllText(Assert.Single(Directory.GetFiles(Path.Combine(_directory, "language-backups")))));
        ClientLanguagePreferences.Save(_directory, ClientLanguageMode.Russian);
        Assert.Equal(ClientLanguageMode.Russian, ClientLanguagePreferences.Read(_directory));
        Assert.Equal("existing Russian dictionary", File.ReadAllText(dictionary));
        Assert.Equal("existing Chinese sources", File.ReadAllText(sources));
    }

    [Fact]
    public void LegacyLanguageSettings_AreReadWithoutChangingAnything()
    {
        File.WriteAllText(SettingsPath, "{\"TextLanguage\":\"ChineseSimplified\"}");
        Assert.Equal(ClientLanguageMode.Russian, ClientLanguagePreferences.Read(_directory));
        Assert.Equal("{\"TextLanguage\":\"ChineseSimplified\"}", File.ReadAllText(SettingsPath));
        File.WriteAllText(SettingsPath, "{\"TextLanguage\":\"Default\"}");
        Assert.Null(ClientLanguagePreferences.Read(_directory));
    }

    [Fact]
    public void InvalidClientOrMode_CannotWriteSettings_AndExplicitRepairBacksUpCorruptPreferences()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ClientLanguagePreferences.Save(_directory, (ClientLanguageMode)99));
        Assert.Throws<DirectoryNotFoundException>(() => ClientLanguagePreferences.Save(Path.Combine(_directory, "missing"), ClientLanguageMode.English));
        Assert.False(File.Exists(SettingsPath));
        File.WriteAllText(SettingsPath, "broken configuration");
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => ClientLanguagePreferences.Read(_directory));
        ClientLanguagePreferences.Save(_directory, ClientLanguageMode.English);
        Assert.Equal("broken configuration", File.ReadAllText(Assert.Single(Directory.GetFiles(Path.Combine(_directory, "language-backups")))));
    }

    private string SettingsPath => Path.Combine(_directory, ClientTranslationInstaller.LanguageSettingsName);

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
    }
}

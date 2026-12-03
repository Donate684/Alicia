using Alicia.Core.Server;
using Xunit;

namespace Alicia.Tests;

public sealed class DungeonBackupTests
{
    [Fact]
    public void RestoringPreRiftSnapshot_RemovesNewerDungeonFile_AndRoundTripsPresentState()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-dungeon-backup-" + Guid.NewGuid().ToString("N"));
        using var isolated = SaveBackupManager.UseIsolatedRoot(root);
        try
        {
            string save = SaveBackupManager.GetSaveDir("test"); Directory.CreateDirectory(save);
            File.WriteAllText(Path.Combine(save, "world.json"), "{\"SceneName\":\"map01_lv001\"}");
            Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup("test", "before"));
            string dungeon = Path.Combine(save, "dungeons.json");
            const string content = "{\"ActiveRun\":{\"DungeonId\":\"dung01_exp01\"},\"PassedDungeonIds\":[]}";
            File.WriteAllText(dungeon, content);
            Assert.DoesNotContain("ERROR", SaveBackupManager.CreateBackup("test", "inside"));
            Assert.DoesNotContain("ERROR", SaveBackupManager.RestoreBackup("test", "before"));
            Assert.DoesNotContain("dungeons.json", SaveArchive.ReadDirectory(save)!.Domains.Keys);
            Assert.DoesNotContain("ERROR", SaveBackupManager.RestoreBackup("test", "inside"));
            Assert.Equal("dung01_exp01", SaveArchive.ReadDirectory(save)!.Domains["dungeons.json"].GetProperty("ActiveRun").GetProperty("DungeonId").GetString());
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void OverwritingSlotWithoutDungeonState_DoesNotKeepOldOptionalFile()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-dungeon-slot-" + Guid.NewGuid().ToString("N"));
        using var isolated = SaveBackupManager.UseIsolatedRoot(root);
        try
        {
            string save = SaveBackupManager.GetSaveDir("test"); Directory.CreateDirectory(save);
            File.WriteAllText(Path.Combine(save, "world.json"), "{\"SceneName\":\"map01_lv001\"}");
            string dungeon = Path.Combine(save, "dungeons.json"); File.WriteAllText(dungeon, "{}");
            SaveBackupManager.CreateBackup("test", "same");
            File.Delete(dungeon); SaveBackupManager.CreateBackup("test", "same");
            File.WriteAllText(dungeon, "{\"ActiveRun\":{}}");
            SaveBackupManager.RestoreBackup("test", "same");
            Assert.DoesNotContain("dungeons.json", SaveArchive.ReadDirectory(save)!.Domains.Keys);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}

using System.Reflection;
using Alicia.Core.Network;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using Xunit;

namespace Alicia.Tests;

public sealed class WorldDayTests
{
    [Fact]
    public async Task AdvanceCommitsWorldAndBoardTogetherAndKeepsProtectedEntities()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        using var server = new GameServer();
        var tables = (TableAssetsLoader)typeof(GameServer).GetField("_tables", flags)!.GetValue(server)!;
        var levels = (LevelDataLoader)typeof(GameServer).GetField("_levelData", flags)!.GetValue(server)!;
        tables.LoadFromAssets();
        levels.LoadFromAssets();
        const string home = "map01_lv001", side = "map01_lv002";
        const ulong enemy = 700000001, scripted = 700000002, chest = 700000003, ore = 700000004, rare = 700000005;
        AddEnemy(home, enemy, 0);
        AddEnemy(home, scripted, 10001);
        AddInteractive(home, chest, "int_chest", "");
        AddInteractive(home, ore, "int_doodad_ore_cluster_originium", "picks_originium_ore_cluster_1");
        AddInteractive(side, rare, "int_doodad_orgplant_1", "picks_orgplant_1");
        using var clock = new DiagnosticExecution(new() { UtcTime = DateTimeOffset.UnixEpoch.AddDays(20000).AddHours(12) });
        var player = new SceneInterestManager { IsAuthenticated = true };
        player.LoadSaves("world-day-test", new()
        {
            SceneName = home, DeadEntities = [enemy, scripted, chest, ore],
            InactiveSceneEntityStates = new() { [side] = new() { Dead = [rare] } }
        }, new(), new() { Missions = [new() { MissionId = RemainingSideMissions.Trust, MissionState = 3 }] }, new(), tables);
        long day = (DiagnosticExecution.UtcNow.ToUnixTimeSeconds() - tables.BlocRefreshHourUtc * 3600) / 86400;
        player.Missions.BlocBoard = new(day, 0, 0, [], [], []);
        string root = Path.Combine(Path.GetTempPath(), "alicia-world-day-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        using var saves = PlayerSaveManager.UseIsolatedRoot(root);
        try
        {
            string command = $"newday {Guid.NewGuid():D}";
            string blocked = Path.Combine(root, "blocked");
            File.WriteAllText(blocked, "occupied");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.Contains("не применены", await Run(command));
            Assert.True(player.IsEntityDead(ore));
            Assert.Equal(day, player.Missions.BlocBoard!.Day);
            Assert.Equal(0, player.ManualWorldDays);

            string result = await Run(command);
            Assert.Contains("противников — 1, точек сбора — 2", result);
            Assert.Contains("Доска заданий обновлена", result);
            var saved = PlayerSaveManager.LoadWorld(player.Uid, out _);
            Assert.Equal(1, saved.ManualWorldDays);
            Assert.True(saved.DeadEntities.ToHashSet().SetEquals([scripted, chest]));
            Assert.Empty(saved.InactiveSceneEntityStates![side].Dead);
            Assert.Equal(day + 1, player.Missions.BlocBoard!.Day);
            Assert.False(player.IsEntityDead(ore));
            Assert.False(player.IsEntityDead(enemy));
            Assert.Contains("уже выполнен", await Run(command));
            Assert.Equal(1, player.ManualWorldDays);
        }
        finally { Directory.Delete(root, true); }

        async Task<string> Run(string command)
        {
            using var stream = new MemoryStream();
            return await (Task<string>)typeof(GameServer).GetMethod("ExecuteSessionGmCoreAsync", flags)!.Invoke(server,
                [stream, player, "world-day-test", command, CancellationToken.None])!;
        }

        void AddEnemy(string scene, ulong id, int script)
        {
            var data = levels.GetScene(scene)!;
            data.Enemies.Add(new() { LevelLogicId = id, EntityType = 16, Respawnable = true, BelongLevelScriptId = script });
            data.RebuildIndexes();
        }

        void AddInteractive(string scene, ulong id, string template, string doodad)
        {
            var data = levels.GetScene(scene)!;
            data.Interactives.Add(new()
            {
                LevelLogicId = id, EntityType = 4, EntityDataIdKey = template,
                Properties = [new() { Key = "doodad_id", Value = new() { ValueArray = [new() { ValueString = doodad }] } }]
            });
            data.RebuildIndexes();
        }
    }
}

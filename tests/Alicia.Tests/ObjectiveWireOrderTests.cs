using System.Text.Json;
using Alicia.Core.Network.Packets;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ObjectiveWireOrderTests
{
    private static readonly string[] ResourceOrder = ["d91fc306", "d7e0b683"];
    [Fact]
    public void RealResourcePair_PairsCorrectHudLabelsWithCounts_InDeltaLoginAndSuccessor()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        const string quest = "mission_mai_e1m9_q#d0d86g";
        var manager = new MissionManager();
        manager.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", quest), tables.Missions);
        var inventory = new InventoryManager();
        inventory.FactoryItems["item_originium_ore"] = 1;
        inventory.FactoryItems["item_quartz_sand"] = 50;
        var update = manager.EvaluateItemConditions(inventory, tables.Missions, null);
        var delta = Assert.Single(update.NotifyObjectiveUpdates);
        AssertOrder(delta.QuestObjectives);
        Assert.True(manager.IsQuestProcessing(quest));
        var saved = manager.ExportSave();
        var restored = new MissionManager(); restored.LoadFromSave(saved, tables.Missions);
        string before = JsonSerializer.Serialize(restored.ExportSave());
        var login = restored.BuildSyncMissionPacket(tables.Missions);
        AssertOrder(login.CurQuests[quest].QuestObjectives);
        Assert.Equal(before, JsonSerializer.Serialize(restored.ExportSave()));

        // The real prior guide accepts this two-objective stage through the successor path.
        var entry = new MissionManager();
        entry.LoadFromSave(StoryNpcTrackingTests.At("mission_mai_e1m9", "mission_mai_e1m9_q#d0d86h"), tables.Missions);
        var transition = entry.EvaluateGuideConditions("guide_group_open_procsta", tables.Missions, null);
        var started = Assert.Single(transition.NotifyObjectiveUpdates, p => p.QuestId == quest);
        Assert.Equal(ResourceOrder, started.QuestObjectives.Select(o => o.ConditionId));

        // Completing only quartz must not complete the mission or grant the missing ore.
        inventory.FactoryItems["item_originium_ore"] = 10;
        Assert.True(restored.EvaluateItemConditions(inventory, tables.Missions, null).HasAnyChange);
        Assert.False(restored.IsQuestProcessing(quest));

        static void AssertOrder(List<QuestObjective> objectives)
        {
            // Mirror the actual MissionHudCtrl positional pairing after protobuf serialization.
            using var bytes = new MemoryStream();
            Serializer.Serialize(bytes, new ScQuestObjectivesUpdate { QuestObjectives = objectives });
            bytes.Position = 0;
            // Match native protobuf defaults. Core's older QuestObjective constructor
            // initializes IsComplete=true, which is not the client wire default.
            var wire = Serializer.Deserialize<ClientObjectivePacket>(bytes).QuestObjectives;
            Assert.Equal("d91fc306", wire[0].ConditionId); // Original obj0 description: Originium Ore.
            Assert.False(wire[0].IsComplete);
            Assert.Equal(1, wire[0].Values[wire[0].ConditionId]);
            Assert.Equal("d7e0b683", wire[1].ConditionId); // Original obj1 description: Krystallite.
            Assert.True(wire[1].IsComplete);
            Assert.Equal(50, wire[1].Values[wire[1].ConditionId]);
        }
    }

    [Fact]
    public void AllKnownMultiObjectiveQuests_UseAuthoredOrder_WithoutRewritingSaveState()
    {
        var (tables, _) = WorldProgressionTests.LoadAssets();
        int checkedQuests = 0;
        foreach (var mission in tables.Missions.All)
        foreach (var quest in mission.Quests.Where(q => !q.Hidden && !q.Optional && q.Objectives.Count > 1))
        {
            var manager = new MissionManager();
            manager.LoadFromSave(StoryNpcTrackingTests.At(mission.MissionId, quest.QuestId), tables.Missions);
            var state = manager.BuildSyncMissionPacket(tables.Missions).CurQuests;
            if (!state.TryGetValue(quest.QuestId, out var projected)) continue;
            var expected = quest.Objectives.Where(o => !string.IsNullOrEmpty(o.Condition?.ConditionId))
                .Select(o => o.Condition!.ConditionId).ToArray();
            string before = JsonSerializer.Serialize(manager.ExportSave());
            Assert.Equal(expected, projected.QuestObjectives.Select(o => o.ConditionId));
            Assert.Equal(before, JsonSerializer.Serialize(manager.ExportSave()));
            checkedQuests++;
        }
        Assert.True(checkedQuests > 10);
    }

    [ProtoContract]
    private sealed class ClientObjectivePacket
    {
        [ProtoMember(4)] public List<ClientObjective> QuestObjectives { get; set; } = [];
    }

    [ProtoContract]
    private sealed class ClientObjective
    {
        [ProtoMember(1)] public string ConditionId { get; set; } = string.Empty;
        [ProtoMember(3)] public bool IsComplete { get; set; }
        [ProtoMember(4)] public Dictionary<string, int> Values { get; set; } = [];
    }
}

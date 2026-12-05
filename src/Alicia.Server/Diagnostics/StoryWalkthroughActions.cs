using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;

namespace Alicia.Server.Diagnostics;

internal static class StoryWalkthroughActions
{
    public static void ExecuteAction(
        SceneInterestManager interest, TableAssetsLoader tables, LevelDataLoader levels, StoryStepAction action)
    {
        var catalog = tables.Missions;
        var roleInfo = SessionContext.BuildRoleBaseInfo(interest);
        switch (action.Kind)
        {
            case StoryActionKind.ScriptPropBool:
                interest.Missions.EvaluatePropertyConditions(action.SceneId, action.IntArg,
                    new() { [action.StringArg] = new() { ValueType = 1, RealType = 1, ValueBoolList = [action.BoolArg] } }, catalog, roleInfo);
                break;
            case StoryActionKind.ScriptPropInt:
                int val = int.TryParse(action.StringArg2, out int parsed) ? parsed : 1;
                interest.Missions.EvaluatePropertyConditions(action.SceneId, action.IntArg,
                    new() { [action.StringArg] = new() { ValueType = 3, RealType = 3, ValueIntList = [val] } }, catalog, roleInfo);
                break;
            case StoryActionKind.ReachArea:
                interest.Missions.EvaluateAreaEnteredConditions(action.SceneId, action.StringArg, catalog, roleInfo);
                break;
            case StoryActionKind.AreaQuestStart:
                var scene = levels.GetScene(action.SceneId);
                var area = scene?.FindInteractiveByMissionArea(action.StringArg);
                if (scene != null && area != null)
                    interest.Missions.EvaluateAreaQuestStarts(action.SceneId, new(area.Position.X, area.Position.Y, area.Position.Z), scene, catalog, roleInfo);
                break;
            case StoryActionKind.KillEnemies:
                foreach (ulong id in action.EntityIds ?? [])
                    interest.Missions.EvaluateEnemyKilledConditions(action.SceneId, id, catalog, roleInfo);
                break;
            case StoryActionKind.FinishDialog:
                interest.Missions.EvaluateDialogConditions(action.StringArg, catalog, roleInfo);
                break;
            case StoryActionKind.CompleteGuide:
                interest.Missions.MarkGuideGroupCompleted(action.StringArg);
                interest.Missions.EvaluateGuideConditions(action.StringArg, catalog, roleInfo);
                break;
            case StoryActionKind.InteractiveBool:
                foreach (ulong id in action.EntityIds ?? [])
                {
                    interest.UpdateInteractiveProperties(id, new Dictionary<string, DynamicParameter> { [action.StringArg] = new() { ValueType = 1, RealType = 1, ValueBoolList = [action.BoolArg] } });
                    interest.Missions.EvaluateInteractiveConditions(action.SceneId, id, interest.GetInteractiveProperties, catalog, roleInfo);
                }
                break;
            case StoryActionKind.InteractiveDestroyed:
                var dScene = levels.GetScene(action.SceneId);
                foreach (ulong id in action.EntityIds ?? [])
                    interest.MarkEntityKilled(id);
                interest.Missions.EvaluateDestroyedInteractives(action.SceneId, dScene, interest.IsEntityDead, catalog, roleInfo);
                break;
            case StoryActionKind.GrantItems:
                GrantItems(interest, tables, roleInfo, catalog, action);
                break;
            case StoryActionKind.PlaceBuilding:
                PlaceBuildingNodes(interest, tables, levels, action);
                interest.Missions.EvaluateBuildingConditions(interest.Inventory, catalog, levels, roleInfo, tables);
                break;
            case StoryActionKind.RepairBuilding:
                interest.Inventory.FactoryRepairedBuildings[action.StringArg] = 1U;
                interest.Missions.EvaluateRepairConditions(interest.Inventory, catalog, roleInfo);
                break;
            case StoryActionKind.UnlockTech:
                interest.Inventory.UnlockedTechnologies.Add(action.StringArg);
                interest.Missions.EvaluateItemConditions(interest.Inventory, catalog, roleInfo);
                break;
            case StoryActionKind.UnlockSceneArea:
                interest.UnlockedSceneAreas.Add(action.StringArg);
                interest.Missions.EvaluateSceneAreaConditions([new AreaUnlockInfo { SceneId = action.SceneId, UnlockAreaId = [action.StringArg] }], catalog, roleInfo);
                break;
            case StoryActionKind.TravelToScene:
                ulong sid = tables.GetSceneId(action.StringArg);
                interest.TransitionToScene(action.StringArg, sid != 0 ? sid : 21, new(), new());
                interest.Missions.EvaluateMapEnteredConditions(action.StringArg, catalog, SessionContext.BuildRoleBaseInfo(interest));
                break;
            case StoryActionKind.ReconcilePresentation:
                interest.Missions.ReconcilePresentationStages(action.SceneId, catalog, roleInfo);
                break;
            case StoryActionKind.ReconcileTerminal:
                interest.Missions.ReconcileTerminalQuests(catalog, roleInfo);
                break;
            case StoryActionKind.ReconcileTransition:
                interest.Missions.ReconcileSceneTransition(action.SceneId, catalog, roleInfo);
                break;
            case StoryActionKind.CompleteZeroObjective:
                interest.Missions.CompleteZeroObjectiveQuest(action.StringArg, catalog, roleInfo);
                break;
            case StoryActionKind.ClientObjective:
                interest.Missions.ApplyObjectiveOps(action.StringArg, [new ObjectiveValueOp { ConditionId = action.StringArg2, Value = action.IntArg }], catalog, roleInfo);
                break;
            case StoryActionKind.EnemyDeathProperties:
                var props = new Dictionary<string, DynamicParameter>();
                foreach (string key in action.StringList ?? [])
                    props[key] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] };
                interest.Missions.EvaluatePropertyConditions(action.SceneId, action.IntArg, props, catalog, roleInfo);
                break;
            case StoryActionKind.SideMissionPrerequisite:
                interest.Missions.ReconcileAutomaticSideMissions(catalog, roleInfo, interest.Inventory);
                interest.Missions.MarkGuideGroupCompleted(action.StringArg2);
                interest.Missions.EvaluateGuideConditions(action.StringArg2, catalog, roleInfo);
                interest.Missions.EvaluateStoryStateConditions(catalog, roleInfo);
                break;
            case StoryActionKind.Composite:
                foreach (var sub in action.SubActions ?? [])
                    ExecuteAction(interest, tables, levels, sub);
                break;
        }
    }

    private static void GrantItems(
        SceneInterestManager interest, TableAssetsLoader tables, RoleBaseInfo roleInfo, MissionConfigLoader catalog, StoryStepAction action)
    {
        var modStack = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInst = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBag = new List<ScdItemGrid>();
        foreach (var (itemId, count) in action.Items ?? [])
        {
            if (action.BoolArg && InventoryManager.ResolveDepotType(itemId, tables) == ItemDepotType.Equip)
            {
                GrantEquipIntoBag(interest, tables, itemId, (int)count);
                continue;
            }
            interest.Inventory.GrantToBagOrDepot(itemId, count, tables, modStack, addedInst, modBag);
        }
        interest.Missions.EvaluateItemConditions(interest.Inventory, catalog, roleInfo);
    }

    private static void GrantEquipIntoBag(SceneInterestManager interest, TableAssetsLoader tables, string itemId, int count)
    {
        var save = interest.Inventory.ExportSave();
        var occupied = save.BagGrids.Select(g => g.GridIndex).ToHashSet();
        int slot = tables.Equips.TryGetValue(itemId, out var eq) ? eq.PartType : 0;
        for (int n = 0; n < count; n++)
        {
            int freeIdx = Enumerable.Range(0, 30).FirstOrDefault(i => !occupied.Contains(i), -1);
            if (freeIdx < 0) break;
            occupied.Add(freeIdx);
            ulong instId = save.NextEquipInstId++;
            save.Equips.Add(new SavedEquipInstance
            {
                InstId = instId,
                TemplateId = itemId,
                Slot = slot,
                BagGridIndex = freeIdx
            });
            save.BagGrids.Add(new SavedBagGrid { GridIndex = freeIdx, Id = itemId, Count = 1 });
        }
        interest.Inventory.LoadFromSave(save, tables);
    }

    private static void PlaceBuildingNodes(SceneInterestManager interest, TableAssetsLoader tables, LevelDataLoader levels, StoryStepAction action)
    {
        var scene = levels.GetScene(action.SceneId);
        if (scene == null) return;
        var area = scene.FindInteractiveByMissionArea(action.StringArg2) ?? scene.Interactives.FirstOrDefault(i =>
            i.EntityDataIdKey == "int_building_area" &&
            i.Properties.Any(p => p.Key == "area_id" && p.Value?.ValueArray.Any(v => v.ValueString == action.StringArg2) == true));
        if (area == null) return;

        if (action.BoolArg)
            FactoryBootstrap.Ensure(interest.Inventory, tables, levels, action.SceneId);
        var terminal = interest.Inventory.FactoryNodes.FirstOrDefault(n => n.TemplateId == "power_terminal_1" && n.SceneName == action.SceneId);
        int count = Math.Max(1, action.IntArg);
        for (int i = 0; i < count; i++)
        {
            var node = new SavedFactoryNode
            {
                NodeId = interest.Inventory.AllocateFactoryNodeId(),
                NodeType = 2,
                TemplateId = action.StringArg,
                SceneName = action.SceneId,
                WorldPosition = new() { X = area.Position.X, Y = area.Position.Y, Z = area.Position.Z }
            };
            interest.Inventory.FactoryNodes.Add(node);
            if (action.BoolArg && terminal != null)
            {
                interest.Inventory.FactoryConnections.Add(new SavedFactoryConnection
                {
                    Index = (ulong)(interest.Inventory.FactoryConnections.Count + 1),
                    SceneName = action.SceneId,
                    Type = 0,
                    Ports = [new() { Type = 1, Id = (ulong)terminal.NodeId * 100UL + 1 }, new() { Type = 1, Id = (ulong)node.NodeId * 100UL + 1 }]
                });
            }
        }
    }
}

using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

/// <summary>
/// Handles world interactive events, chests, property updates, campfires/safezones,
/// doodads/trees, and item submission repairs.
/// </summary>
public sealed class WorldInteractionHandler(
    IServerTransport transport,
    ProgressionArchiveService progression,
    WorldMechanicsService mechanics,
    ISessionEventDispatcher events)
{
    private const float CampfirePosMaxDelta = 5.0f;

    private readonly IServerTransport _transport = transport;
    private readonly ProgressionArchiveService _progression = progression;
    private readonly WorldMechanicsService _mechanics = mechanics;
    private readonly ISessionEventDispatcher _events = events;

    public async Task HandleInteractiveTriggerAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsSceneInteractiveEventTrigger>(new MemoryStream(bodyBuf));
        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;

        if (!string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await ctx.SendErrorAsync(ErrCode.ErrSceneNameNotExist, $"scene '{scene}' != current '{interest.CurrentScene}'");
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        if (interest.GroundLoot.TryGetVisibleDrop(req.Id, out var drop))
        {
            if (req.EventName is "pick_normal" or "pick_inst" &&
                await interest.GroundLoot.TryPickUpAsync(ctx, head, drop, req.Id))
                await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
            else
                await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        var sceneData = _transport.LevelData.GetScene(scene);
        LvInteractive? inter = null;
        sceneData?.InteractivesById.TryGetValue(req.Id, out inter);
        string tpl = inter?.EntityDataIdKey ?? string.Empty;
        string tplLower = tpl.ToLowerInvariant();
        bool isChest = tplLower.Contains("trchest")
            || tplLower.Contains("focus_chest")
            || tplLower.Contains("collection_essential");
        bool isCampfire = tpl == "int_campfire";
        var riftMark = inter == null ? null : _mechanics.FindRiftEntranceMark(scene, inter);

        ctx.Log("INFO", "Interactive", $"Triggered id={req.Id} ({tpl}), event='{req.EventName}' in '{scene}'.");

        if (sceneData != null && inter != null && SceneCollectibles.ItemFor(tpl) is { } collectible)
        {
            if (await SceneCollectibleHandler.PickUpAsync(ctx, head, sceneData, inter, collectible, req.EventName, _mechanics))
                await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
            return;
        }

        if (inter != null && tpl.StartsWith("int_destructible_", StringComparison.Ordinal))
        {
            await _mechanics.HandleDestructibleWallAsync(ctx, head, inter, req.EventName);
            return;
        }

        if (tpl == "int_factory_area_unlocker" && inter != null)
        {
            await _mechanics.HandleSectorScannerAsync(ctx, head, inter, req.EventName);
            return;
        }

        if (isCampfire && (req.EventName != "activate" || interest.IsEntityDead(req.Id) || !interest.IsEntityVisible(req.Id)))
        {
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        bool activateRift = riftMark != null && req.EventName == "activate";
        if (activateRift && (interest.PendingTeleportOnSceneLoad || interest.IsEntityDead(req.Id) || !interest.IsEntityVisible(req.Id)))
        {
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        if (tpl == "int_eswitch_lock" && req.EventName == "Unlock" && inter != null)
        {
            await _mechanics.HandleItemLockUnlockAsync(ctx, head, inter);
            return;
        }

        if (OldMinesGateRepair.Matches(scene, inter) && req.EventName == "consume_battery")
        {
            await OldMinesGateRepair.SyncAsync(ctx, sceneData, consumeBatteries: true);
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
            return;
        }

        if (isChest)
        {
            if (IsDutyContainer(scene, inter))
            {
                if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad || !interest.IsEntityVisible(req.Id) ||
                    interest.IsEntityDead(req.Id) ||
                    interest.TryGetInteractiveBool(req.Id, "is_collected", out bool collected) && collected)
                {
                    await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
                    return;
                }
                req.Properties.Clear();
            }
            if (ChipTreasureMission.ChipForChest(scene, inter) is > 0 and var chip)
            {
                if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad || !interest.IsEntityVisible(req.Id) ||
                    interest.IsEntityDead(req.Id) || !ChipTreasureMission.IsCollected(interest, chip) ||
                    ChipTreasureMission.IsCollected(interest, req.Id) || req.EventName is not ("default" or "default_key"))
                {
                    await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
                    return;
                }
                req.Properties.Clear();
            }
            await HandleChestOpenAsync(ctx, head, scene, inter, req);
            return;
        }

        if (inter != null && TryResolveKeyedNarrativeReward(ctx, scene, inter, out var narrativeReward))
        {
            await HandleKeyedNarrativeAsync(ctx, head, inter, req.EventName, narrativeReward);
            return;
        }

        if (RareGatherables.GetDoodadId(inter) is { } rareGatherable)
        {
            if (req.EventName is "gain_pickable" or "pick")
                await CollectDoodadNodeAsync(ctx, scene, req.Id, rareGatherable, isBreak: false, rareGatherable: true);
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        if (IsOreCluster(inter))
        {
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            if (req.EventName == "spawn_breakable" &&
                req.Properties.GetValueOrDefault("value") is { ValueType: 3, ValueIntList: [0] })
                await BreakOreClusterAsync(ctx, scene, inter!);
            return;
        }

        string? doodadId = ResolveDoodadId(inter, req.Properties);
        if (!string.IsNullOrEmpty(doodadId) &&
            (tplLower.Contains("doodad") || string.Equals(req.EventName, "pick", StringComparison.OrdinalIgnoreCase) || string.Equals(req.EventName, "break", StringComparison.OrdinalIgnoreCase)))
        {
            await CollectDoodadNodeAsync(ctx, scene, req.Id, doodadId, isBreak: tplLower.Contains("break"));
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        // The original mark_id comes from the authored actor, never a request override.
        var mergedProps = isCampfire || activateRift ? new Dictionary<string, DynamicParameter>() : new Dictionary<string, DynamicParameter>(req.Properties);
        if (riftMark != null) mergedProps.Remove("is_enabled");
        if (ReadingSideMission.IsBook(scene, inter)) mergedProps.Clear();
        bool narrativeCollected = WorldMechanicsService.TryCollectNarrative(ctx, inter, req.EventName, mergedProps);
        if (isCampfire || activateRift || (riftMark == null && string.Equals(req.EventName, "activate", StringComparison.OrdinalIgnoreCase)))
        {
            mergedProps["is_enabled"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        }

        ulong welcomeMailId = 0;
        if (mergedProps.Count > 0 || (isCampfire && inter != null))
        {
            var beforeProps = interest.SnapshotInteractiveProperties(req.Id);
            int prevCampId = interest.LastCampId;
            string prevCheckpointScene = interest.CheckpointScene;
            Vector prevCheckpointPos = interest.CheckpointPos;
            int prevRevivalMode = interest.RevivalMode;

            if (mergedProps.Count > 0)
                interest.UpdateInteractiveProperties(req.Id, mergedProps);

            if (isCampfire && inter != null)
            {
                interest.LastCampId = (int)req.Id;
                interest.CheckpointScene = scene;
                interest.CheckpointPos = new Vector(inter.Position.X, inter.Position.Y, inter.Position.Z);
                interest.RevivalMode = 2; // CheckPoint
            }

            var welcomeMail = isCampfire && string.Equals(scene, MailManager.ExchangeWelcomeScene, StringComparison.OrdinalIgnoreCase) &&
                MailManager.IsExchangeWelcomeCamp(req.Id) ? interest.Mail.PrepareExchangeWelcome() : null;
            if ((narrativeCollected || activateRift || (isCampfire && inter != null)) &&
                !PlayerSaveManager.TrySaveBatch(interest.Uid, new()
                {
                    World = interest.ExportWorldSave(),
                    Mail = welcomeMail?.Save
                }))
            {
                interest.RestoreInteractiveProperties(req.Id, beforeProps);
                interest.LastCampId = prevCampId;
                interest.CheckpointScene = prevCheckpointScene;
                interest.CheckpointPos = prevCheckpointPos;
                interest.RevivalMode = prevRevivalMode;
                await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
                return;
            }
            if (welcomeMail is { } mail)
            {
                interest.Mail.LoadFromSave(mail.Save);
                welcomeMailId = mail.Id;
            }
        }

        if (mergedProps.Count > 0)
        {
            await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
            {
                SceneName = scene,
                Id = req.Id,
                Properties = mergedProps,
                ClientOperate = !isCampfire && !activateRift && !narrativeCollected
            });
        }

        if (isCampfire && inter != null)
            await _mechanics.SyncActivatedTeleportPointAsync(ctx, inter);
        if (activateRift)
            await ctx.NotifyAsync(CmdId.ScSceneMapMarkModify, new ScSceneMapMarkModify
            {
                ChangedList = [WorldMechanicsService.BuildAuthoredActivationMark(riftMark!, enabled: true)]
            });

        await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
        if (welcomeMailId != 0)
            await ctx.NotifyAsync(CmdId.ScNewMailNotify, new ScNewMailNotify { MailIdList = [welcomeMailId] });

        if (narrativeCollected) await _progression.SyncPrtsAsync(ctx);

        if (mergedProps.Count > 0)
            await _events.ProcessInteractivePropertyChangedAsync(ctx, scene, req.Id, mergedProps);
    }

    private async Task HandleChestOpenAsync(
        SessionContext ctx,
        CsHead head,
        string scene,
        LvInteractive? inter,
        CsSceneInteractiveEventTrigger req)
    {
        var interest = ctx.Interest;
        if (GroundLoot.GetChestReward(ctx, inter) is { } groundReward)
        {
            var collected = req.EventName is "default" or "default_key" or "open"
                ? await interest.GroundLoot.OpenChestAsync(ctx, inter!, groundReward) : null;
            if (collected != null)
                await SendChestCollectionAsync(ctx, scene, inter);
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            if (collected != null)
            {
                await _events.ProcessInteractivePropertyChangedAsync(ctx, interest.CurrentScene, req.Id, collected);
                if (interest.Missions.IsQuestProcessing("mission_gpl_e2m3_q#0"))
                    await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
            }
            return;
        }

        var beforeProps = interest.SnapshotInteractiveProperties(req.Id);
        var props = new Dictionary<string, DynamicParameter>(req.Properties)
        {
            ["is_collected"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        interest.UpdateInteractiveProperties(req.Id, props);

        string? rewardId = req.Properties.TryGetValue("key", out var reqKey) ? reqKey.ValueStringList.FirstOrDefault() : null;
        if (string.IsNullOrEmpty(rewardId) && inter != null)
        {
            var keyProp = inter.Properties.FirstOrDefault(p => string.Equals(p.Key, "key", StringComparison.Ordinal));
            rewardId = keyProp?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        }

        RewardDef? rewardDef = null;
        if (!string.IsNullOrEmpty(rewardId))
            _transport.Tables.Rewards.TryGetValue(rewardId, out rewardDef);

        InventorySaveState? beforeInv = null;
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        bool invChanged = false;

        if (rewardDef != null)
        {
            beforeInv = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
            foreach (var b in rewardDef.ItemBundles)
                interest.Inventory.GrantToBagOrDepot(b.Id, b.Count, _transport.Tables, modStackables, addedInsts, modBagGrids);
            invChanged = modStackables.Count > 0 || addedInsts.Count > 0 || modBagGrids.Count > 0;
        }

        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
        {
            World = interest.ExportWorldSave(),
            Inventory = invChanged ? interest.ExportInventorySave() : null
        }))
        {
            interest.RestoreInteractiveProperties(req.Id, beforeProps);
            if (beforeInv != null && invChanged)
                interest.Inventory.LoadFromSave(beforeInv, _transport.Tables);
            await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
            return;
        }

        await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = req.Id,
            Properties = props,
            ClientOperate = false
        });

        if (rewardDef != null)
        {
            string tpl = inter?.EntityDataIdKey ?? "int_trchest_common_normal";
            await ctx.NotifyAsync(CmdId.ScRewardToSceneBegin, new ScRewardToSceneBegin
            {
                RewardSourceType = 1,
                SourceTemplateId = tpl
            });

            if (invChanged)
            {
                await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                    ctx.Interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids));
            }

            await ctx.NotifyAsync(CmdId.ScRewardToSceneEnd, new ScRewardToSceneEnd());
        }

        await SendChestCollectionAsync(ctx, scene, inter);

        await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
        await _events.ProcessInteractivePropertyChangedAsync(ctx, scene, req.Id, props);
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private static Task SendChestCollectionAsync(SessionContext ctx, string scene, LvInteractive? inter)
    {
        if (inter == null || !SceneCollectibles.IsChest(inter.EntityDataIdKey) ||
            !ctx.Tables.CollectionMapIds.Contains(scene) ||
            ctx.LevelData.GetScene(scene) is not { } sceneData)
            return Task.CompletedTask;

        return ctx.NotifyAsync(CmdId.ScSceneCollectionModify, new ScSceneCollectionModify
        {
            SceneName = sceneData.SceneId,
            PrefabId = inter.EntityDataIdKey,
            Count = SceneCollectibles.CountChestPrefab(ctx.Interest, sceneData, inter.EntityDataIdKey)
        });
    }

    private bool TryResolveKeyedNarrativeReward(SessionContext ctx, string scene, LvInteractive actor, out RewardDef? reward)
    {
        // A recognized find belongs to this handler even when its reward is unavailable.
        if (FungusSideMission.IsDatabase(scene, actor))
            reward = FungusSideMission.ResolveDatabaseReward(_transport.Tables, actor);
        else if (RemainingSideMissionWorld.FindReward(scene, actor) is { } rewardId)
            reward = RemainingSideMissionWorld.ResolveFind(ctx, actor, rewardId);
        else if (ScottSideMission.IsFind(scene, actor))
            reward = ScottSideMission.ResolveFindReward(_transport.Tables, actor);
        else
        {
            reward = null;
            return false;
        }
        return true;
    }

    private async Task HandleKeyedNarrativeAsync(SessionContext ctx, CsHead head, LvInteractive actor, string eventName, RewardDef? reward)
    {
        var player = ctx.Interest;
        ulong id = actor.LevelLogicId;
        Dictionary<string, DynamicParameter>? collected = null;
        if (eventName == "default_key" && !player.PendingTeleportOnSceneLoad && player.IsEntityVisible(id) && !player.IsEntityDead(id) &&
            !(player.TryGetInteractiveBool(id, "is_collected", out bool alreadyCollected) && alreadyCollected) &&
            player.TryGetInteractiveBool(id, "is_collectable", out bool enabled) && enabled &&
            reward != null)
        {
            var beforeInv = Diagnostics.DiagnosticJson.Clone(player.ExportInventorySave());
            var beforeProps = player.SnapshotInteractiveProperties(id);
            collected = new() { ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } };
            player.UpdateInteractiveProperties(id, collected);
            var (stacks, instances, grids) = GrantDropsInMemory(player, reward.ItemBundles);
            if (PlayerSaveManager.TrySaveBatch(player.Uid, new() { World = player.ExportWorldSave(), Inventory = player.ExportInventorySave() }))
            {
                await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                    ctx.Interest.Inventory.BuildSyncModifyPacket(stackables: stacks, addedInsts: instances, bagGrids: grids, isNew: true));
                await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                {
                    SceneName = player.CurrentScene, Id = id, Properties = collected, ClientOperate = false
                });
            }
            else
            {
                player.RestoreInteractiveProperties(id, beforeProps);
                player.Inventory.LoadFromSave(beforeInv, _transport.Tables);
                collected = null;
            }
        }
        await ctx.SendAsync(CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger());
        if (collected == null) return;
        await _events.ProcessInteractivePropertyChangedAsync(ctx, player.CurrentScene, id, collected);
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private static bool IsDutyContainer(string scene, LvInteractive? actor) => scene == RemainingSideMissions.Hub &&
        actor is { EntityDataIdKey: "int_collection_essential", LevelLogicId: 30058 or 30169 or 30170 or 30278 };

    public async Task HandleQueryInteractivePropertyAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var request = Serializer.Deserialize<CsSceneQueryInteractiveProperty>(bodyBuf.AsSpan());
        var player = ctx.Interest;
        string scene = string.IsNullOrEmpty(request.SceneName) ? player.CurrentScene : request.SceneName;
        DynamicParameter? value = null;
        if (player.IsAuthenticated && !player.PendingTeleportOnSceneLoad &&
            string.Equals(scene, player.CurrentScene, StringComparison.OrdinalIgnoreCase) &&
            _transport.LevelData.GetScene(scene)?.InteractivesById.GetValueOrDefault(request.Id) is { } actor &&
            !player.IsRetiredStoryEntity(actor))
        {
            value = player.GetInteractiveProperties(request.Id)?.GetValueOrDefault(request.Key);
            value ??= LevelScriptManager.ConvertProperties(actor.Properties).GetValueOrDefault(request.Key);
            if (value == null && actor.EntityDataIdKey == "int_collection_essential" && request.Key == "is_collected")
                value = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] };
        }

        await ctx.SendAsync(CmdId.ScSceneQueryInteractiveProperty, head.UpSeqId, new ScSceneQueryInteractiveProperty
        {
            SceneName = scene, Id = request.Id, Key = request.Key, Value = value
        });
    }

    [ProtoContract]
    private sealed class CsSceneQueryEntityExistPacket
    {
        [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
        [ProtoMember(2)] public ulong Id { get; set; }
    }

    [ProtoContract]
    private sealed class ScSceneQueryEntityExistPacket
    {
        [ProtoMember(1)] public string SceneName { get; set; } = string.Empty;
        [ProtoMember(2)] public ulong Id { get; set; }
        [ProtoMember(3)] public bool Exist { get; set; }
    }

    public static async Task HandleQueryEntityExistAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var request = Serializer.Deserialize<CsSceneQueryEntityExistPacket>(bodyBuf.AsSpan());
        var player = ctx.Interest;
        string scene = string.IsNullOrEmpty(request.SceneName) ? player.CurrentScene : request.SceneName;
        bool exist = player.IsAuthenticated && !player.PendingTeleportOnSceneLoad &&
            string.Equals(scene, player.CurrentScene, StringComparison.OrdinalIgnoreCase) &&
            player.IsEntityVisible(request.Id) && !player.IsEntityDead(request.Id);

        await ctx.SendAsync(CmdId.ScSceneQueryEntityExist, head.UpSeqId, new ScSceneQueryEntityExistPacket
        {
            SceneName = scene,
            Id = request.Id,
            Exist = exist
        });
    }

    public async Task HandleUpdateInteractivePropertyAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsSceneUpdateInteractiveProperty>(new MemoryStream(bodyBuf));

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        if (!string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await ctx.SendAsync(CmdId.ScSceneUpdateInteractiveProperty, head.UpSeqId,
                new ScSceneUpdateInteractiveProperty { SceneName = scene, Id = req.Id, ClientOperate = true });
            return;
        }

        var sceneData = _transport.LevelData.GetScene(scene);
        var actor = sceneData?.InteractivesById.GetValueOrDefault(req.Id);
        Dictionary<string, DynamicParameter>? localSwitchState = null;
        if (actor != null)
        {
            foreach (string key in req.Properties.Keys.Where(key => PuzzleRiftStartup.IsLocalSwitchState(scene, req.Id, key)).ToArray())
            {
                var switchInput = req.Properties[key];
                req.Properties.Remove(key);
                if (switchInput.ValueType == 1 && switchInput.ValueBoolList.Count == 1)
                    (localSwitchState ??= [])[key] = switchInput;
            }
        }
        bool staleWarehousePower = false;
        if (req.Id == WarehouseTutorialCircuit.SwitchId &&
            WarehouseTutorialCircuit.SwitchPower(ctx, sceneData) is bool supplied)
        {
            // The switch can be operated by the client, but its supply comes from the factory circuit.
            staleWarehousePower = req.Properties.Remove("is_enabled");
            if (!supplied) req.Properties.Remove("is_on");
        }
        bool staleLogisticsPower = false;
        if (req.Id == FactoryReceiverCircuit.LogisticsSwitch &&
            FactoryReceiverCircuit.LogisticsPower(ctx, sceneData) is bool logisticsSupplied)
        {
            staleLogisticsPower = req.Properties.Remove("is_enabled");
            if (!logisticsSupplied || req.Properties.GetValueOrDefault("is_on") is not
                { ValueType: 1, ValueBoolList: [true] })
                req.Properties.Remove("is_on");
        }
        bool staleQuarryPower = false;
        if (req.Id == FactoryReceiverCircuit.QuarrySwitch &&
            FactoryReceiverCircuit.QuarryPower(ctx, sceneData) is bool quarrySupplied)
        {
            staleQuarryPower = req.Properties.Remove("is_enabled");
            if (!quarrySupplied) staleQuarryPower |= req.Properties.Remove("is_on");
        }

        bool staleDoorState = req.Properties.TryGetValue("is_opened", out var reportedDoor) &&
            DoorStateSync.DesiredState(ctx, sceneData, req.Id) is bool open &&
            (reportedDoor.ValueType != 1 || reportedDoor.ValueBoolList.Count != 1 || reportedDoor.ValueBoolList[0] != open);
        if (staleDoorState) req.Properties.Remove("is_opened");
        bool chip = ChipTreasureMission.IsChip(scene, actor);
        if (actor != null)
        {
            if (IsDutyContainer(scene, actor)) req.Properties.Remove("is_collected");
            if (req.Properties.ContainsKey("is_collected") && GroundLoot.GetChestReward(ctx, actor) != null)
                req.Properties.Remove("is_collected");
            if (_mechanics.FindRiftEntranceMark(scene, actor) != null) req.Properties.Remove("is_enabled");
            if (actor.EntityDataIdKey == "int_factory_area_unlocker") req.Properties.Remove("is_available");
            if (FieldCultivationMission.IsPlotPlant(scene, actor)) req.Properties.Remove("is_collected");
            if (ReadingSideMission.IsBook(scene, actor)) req.Properties.Remove("is_collected");
            if (ChipTreasureMission.ChipForChest(scene, actor) != 0 ||
                chip && req.Properties.TryGetValue("is_collected", out var value) &&
                !ChipTreasureMission.MayReportChip(interest, req.Id, value)) req.Properties.Remove("is_collected");
            if (FungusSideMission.IsDatabase(scene, actor) || ScottSideMission.IsFind(scene, actor) ||
                RemainingSideMissionWorld.FindReward(scene, actor) != null)
            {
                req.Properties.Remove("is_collected");
                req.Properties.Remove("is_collectable");
                req.Properties.Remove("key");
            }
        }

        var changed = req.Properties.Where(p => !DynamicParameterValues.Same(
            interest.GetInteractiveProperties(req.Id)?.GetValueOrDefault(p.Key), p.Value))
            .ToDictionary(p => p.Key, p => p.Value);
        if (changed.Count > 0)
        {
            var beforeProps = interest.SnapshotInteractiveProperties(req.Id);
            interest.UpdateInteractiveProperties(req.Id, req.Properties);
            if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
            {
                interest.RestoreInteractiveProperties(req.Id, beforeProps);
                changed.Clear();
            }
        }

        var reply = changed.Count > 0 ? req.Properties : new Dictionary<string, DynamicParameter>();
        if (localSwitchState != null)
            foreach (var (key, value) in localSwitchState)
                reply[key] = value;
        await ctx.SendAsync(CmdId.ScSceneUpdateInteractiveProperty, head.UpSeqId, new ScSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = req.Id,
            Properties = reply,
            ClientOperate = true
        });

        if (staleWarehousePower)
            await WarehouseTutorialCircuit.SyncAsync(ctx, sceneData, _events, correctClient: true);
        if (staleLogisticsPower)
            await FactoryReceiverCircuit.SyncLogisticsAsync(ctx, sceneData, correctClient: true);
        if (staleQuarryPower)
            await FactoryReceiverCircuit.SyncQuarryAsync(ctx, sceneData, correctClient: true);
        if (staleDoorState)
            await DoorStateSync.SyncAsync(ctx, sceneData, _events, req.Id, correctClient: true);
        await _events.ProcessInteractivePropertyChangedAsync(ctx, scene, req.Id, changed);
        // The native script can send its acceptance before packet 94 carries the pickup.
        if (chip && changed.ContainsKey("is_collected"))
            await ChipTreasureMission.TryAcceptAsync(ctx, sceneData, _events);
    }

    public async Task HandleSetLastRecordCampidAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsSceneSetLastRecordCampid>(new MemoryStream(bodyBuf));

        int prevCampId = interest.LastCampId;
        int prevRevivalMode = interest.RevivalMode;
        string prevCheckpointScene = interest.CheckpointScene;
        Vector prevCheckpointPos = interest.CheckpointPos;

        interest.LastCampId = req.LastCampId;
        interest.RevivalMode = 2; // CheckPoint

        if (req.Position != null)
        {
            var sceneData = _transport.LevelData.GetScene(interest.CurrentScene);
            Vector chosen = req.Position;
            if (sceneData != null && sceneData.InteractivesById.TryGetValue((ulong)req.LastCampId, out var camp))
            {
                float dx = req.Position.X - camp.Position.X;
                float dy = req.Position.Y - camp.Position.Y;
                float dz = req.Position.Z - camp.Position.Z;
                if (dx * dx + dy * dy + dz * dz > CampfirePosMaxDelta * CampfirePosMaxDelta)
                    chosen = new Vector(camp.Position.X, camp.Position.Y, camp.Position.Z);
            }
            interest.CheckpointScene = interest.CurrentScene;
            interest.CheckpointPos = chosen;
        }

        int replyCampId = req.LastCampId;
        if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            interest.LastCampId = prevCampId;
            interest.RevivalMode = prevRevivalMode;
            interest.CheckpointScene = prevCheckpointScene;
            interest.CheckpointPos = prevCheckpointPos;
            replyCampId = prevCampId;
        }

        await ctx.SendAsync(CmdId.ScSceneSetLastRecordCampid, head.UpSeqId, new ScSceneSetLastRecordCampid
        {
            LastCampId = replyCampId
        });
    }

    public static Task HandleSetSafeZoneAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var req = Serializer.Deserialize<CsSceneSetSafeZone>(new MemoryStream(bodyBuf));
        return ctx.SendAsync(CmdId.ScSceneSetSafeZone, head.UpSeqId, new ScSceneSetSafeZone
        {
            InZone = req.InZone,
            Id = req.Id
        });
    }

    public async Task HandleInteractSpInteractiveAsync(SessionContext ctx, byte[] bodyBuf)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsSceneInteractSpInteractive>(new MemoryStream(bodyBuf));

        string scene = interest.CurrentScene;
        var sceneData = _transport.LevelData.GetScene(scene);

        LvInteractive? inter = null;
        sceneData?.InteractivesById.TryGetValue(req.ObjId, out inter);
        string? doodadId = ResolveDoodadId(inter, null);

        if (RareGatherables.GetDoodadId(inter) is { } rareGatherable)
        {
            if (req.OpType == (int)SpInteractiveOpType.DoodadCommonPick)
                await CollectDoodadNodeAsync(ctx, scene, req.ObjId, rareGatherable, isBreak: false, rareGatherable: true);
            return;
        }

        if (IsOreCluster(inter))
        {
            if (req.OpType == (int)SpInteractiveOpType.DoodadCommonBreak && req.DoodadCommonBreak is { NewHpRatio: 0 })
                await BreakOreClusterAsync(ctx, scene, inter!);
            return;
        }

        ctx.Log("INFO", "Interactive",
            $"SpInteractive objId={req.ObjId}, opType={req.OpType}, doodad='{doodadId ?? "<none>"}' in '{scene}'.");

        if (string.IsNullOrEmpty(doodadId))
        {
            await ctx.SendErrorAsync(ErrCode.ErrSceneSpInteractiveOpErr, $"doodad not found for obj {req.ObjId}");
            return;
        }

        bool isBreak = req.OpType == (int)SpInteractiveOpType.DoodadCommonBreak;
        if (isBreak && req.DoodadCommonBreak is { NewHpRatio: > 0 })
        {
            // Partial hit before node breaks — wait for break ratio <= 0
            return;
        }

        await CollectDoodadNodeAsync(ctx, scene, req.ObjId, doodadId, isBreak);
    }

    public async Task HandleInteractTreeAsync(SessionContext ctx, byte[] bodyBuf)
    {
        var req = Serializer.Deserialize<CsSceneInteractTree>(new MemoryStream(bodyBuf));
        var interest = ctx.Interest;
        string scene = interest.CurrentScene;
        ctx.Log("INFO", "Interactive", $"InteractTree type='{req.TreeTypeId}', isBreaked={req.IsBreaked} in '{scene}'.");
        if (!req.IsBreaked || !interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad ||
            !req.TreeTypeId.StartsWith("picks_tundra_tree_", StringComparison.Ordinal) ||
            req.Position is not { } position ||
            !float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            interest.GroundLoot.HasTreeDrop(scene, req.TreeTypeId, position))
            return;

        var bundles = _transport.Tables.ResolveDoodadBundles(req.TreeTypeId);
        if (bundles.Count == 0) return;
        var drop = CreateDoodadDrop(scene, GroundLoot.Tree, req.TreeTypeId, position, bundles);
        interest.GroundLoot.Add(drop);
        if (!PlayerSaveManager.TrySaveWorld(interest.Uid, interest.ExportWorldSave()))
        {
            interest.GroundLoot.Remove(drop);
            return;
        }

        await interest.GroundLoot.SyncViewsAsync(ctx);
    }

    public async Task HandleSubmitItemAsync(SessionContext ctx, byte[] bodyBuf, CsHead head)
    {
        var interest = ctx.Interest;
        var req = Serializer.Deserialize<CsSceneSubmitItem>(new MemoryStream(bodyBuf));
        var required = req.SubmitItemList
            .Where(s => !string.IsNullOrEmpty(s.ItemId) && s.Count > 0)
            .Select(s => (s.ItemId, s.Count))
            .ToList();

        bool isMissionSubmit = req.SourceType == (int)SubmitSourceType.Mission;
        string? missionQuestId = req.Mission?.QuestId;
        bool ok = (!isMissionSubmit || ValidateMissionSubmitRequest(interest, req.SubmitId, missionQuestId, required)) &&
                  interest.Inventory.ValidateAcrossBagAndDepots(required);

        bool isRepairable = false;
        bool oldMinesGate = false;
        ulong repairObjId = 0;
        if (req.SourceType == (int)SubmitSourceType.Interactive && req.Interactive is { ObjId: > 0 } ip)
        {
            var scene = _transport.LevelData.GetScene(interest.CurrentScene);
            LvInteractive? inter = null;
            scene?.InteractivesById.TryGetValue(ip.ObjId, out inter);

            isRepairable = (inter != null &&
                            (string.Equals(inter.EntityDataIdKey, "int_fixable_battary", StringComparison.OrdinalIgnoreCase) ||
                             inter.Properties.Any(p => string.Equals(p.Key, "submit_id", StringComparison.OrdinalIgnoreCase)))) ||
                           (interest.GetInteractiveProperties(ip.ObjId)?.ContainsKey("is_broken") == true);
            repairObjId = ip.ObjId;
            oldMinesGate = OldMinesGateRepair.Matches(interest.CurrentScene, inter);
            if (oldMinesGate)
            {
                ok = OldMinesGateRepair.CanSubmit(interest) && req.SubmitId == OldMinesGateRepair.SubmitId &&
                    req.SubmitItemList.Count == 1 && required.Count == 1 &&
                    required[0] == (OldMinesGateRepair.Board, 1u);
                if (ok && interest.TryGetInteractiveBool(repairObjId, OldMinesGateRepair.SubmitSuccess, out bool paid) && paid)
                {
                    required.Clear();
                    isRepairable = false;
                }
                else
                {
                    ok &= interest.Inventory.ValidateAcrossBagAndDepots(required);
                }
            }
        }

        InventorySaveState? beforeInv = null;
        MissionsSaveState? beforeMissions = null;
        Dictionary<string, DynamicParameter>? beforeProps = null;
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var modBagGrids = new List<ScdItemGrid>();
        var delBagGrids = new List<int>();
        Dictionary<string, DynamicParameter>? delta = null;
        IReadOnlyDictionary<string, DynamicParameter>? merged = null;
        var submitUpdate = new MissionUpdateResult();

        if (ok && (required.Count > 0 || isRepairable || isMissionSubmit))
        {
            if (required.Count > 0)
            {
                beforeInv = Diagnostics.DiagnosticJson.Clone(interest.ExportInventorySave());
                interest.Inventory.ConsumeAcrossBagAndDepots(required, modStackables, modBagGrids, delBagGrids);
            }
            if (isRepairable)
            {
                beforeProps = interest.SnapshotInteractiveProperties(repairObjId);
                delta = oldMinesGate
                    ? new() { [OldMinesGateRepair.SubmitSuccess] = OldMinesGateRepair.SuccessValue() }
                    : new() { ["is_broken"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] } };
                merged = interest.UpdateInteractiveProperties(repairObjId, delta);
            }
            if (isMissionSubmit)
            {
                beforeMissions = interest.Missions.ExportSave();
                submitUpdate = interest.Missions.EvaluateQuestSubmitItemConditions(
                    missionQuestId!, req.SubmitId, _transport.Tables.Missions, SessionContext.BuildRoleBaseInfo(interest));
            }

            if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
            {
                Inventory = required.Count > 0 ? interest.ExportInventorySave() : null,
                World = isRepairable ? interest.ExportWorldSave() : null,
                Missions = submitUpdate.HasAnyChange ? interest.Missions.ExportSave() : null
            }))
            {
                if (beforeInv != null)
                    interest.Inventory.LoadFromSave(beforeInv, _transport.Tables);
                if (isRepairable)
                    interest.RestoreInteractiveProperties(repairObjId, beforeProps);
                if (beforeMissions != null && submitUpdate.HasAnyChange)
                    interest.Missions.LoadFromSave(beforeMissions, _transport.Tables.Missions);
                submitUpdate = new MissionUpdateResult();
                ok = false;
            }
        }

        ctx.Log("INFO", "Interactive",
            $"SubmitItem submitId='{req.SubmitId}', src={req.SourceType}, objId={req.Interactive?.ObjId ?? 0}, quest='{missionQuestId ?? ""}', items={required.Count}, ok={ok}.");

        if (ok && required.Count > 0)
        {
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                ctx.Interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids, delBagGrids: delBagGrids));
        }

        await ctx.SendAsync(CmdId.ScSceneSubmitItem, head.UpSeqId, new ScSceneSubmitItem
        {
            SubmitId = req.SubmitId,
            Ret = ok
        });

        if (ok)
        {
            if (isRepairable && merged != null && delta != null)
            {
                await ctx.NotifyAsync(CmdId.ScSceneUpdateInteractiveProperty, new ScSceneUpdateInteractiveProperty
                {
                    SceneName = interest.CurrentScene,
                    Id = repairObjId,
                    Properties = oldMinesGate ? delta : new Dictionary<string, DynamicParameter>(merged),
                    ClientOperate = false
                });

                await _events.ProcessInteractivePropertyChangedAsync(ctx, interest.CurrentScene, repairObjId, delta);
            }

            if (submitUpdate.HasAnyChange)
            {
                await _events.DispatchMissionUpdateNotificationsAsync(ctx, submitUpdate, sendReplyAsNotify: true);
                PlayerSaveManager.SaveMissions(interest.Uid, interest.Missions.ExportSave());
            }

            await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
        }
    }

    private bool ValidateMissionSubmitRequest(
        SceneInterestManager interest,
        string submitId,
        string? questId,
        IReadOnlyList<(string ItemId, uint Count)> submitted)
    {
        if (string.IsNullOrEmpty(questId) || string.IsNullOrEmpty(submitId) ||
            !interest.Missions.HasPendingQuestSubmitItem(questId, submitId, _transport.Tables.Missions))
            return false;

        bool scopedSubmit = ScottSideMission.IsSubmit(questId) || questId == RemainingSideMissions.Memento + "_q#1";
        if (!_transport.Tables.SubmitItems.TryGetValue(submitId, out var authored) || authored.Count == 0)
            return !scopedSubmit;

        var totals = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        foreach (var (id, count) in submitted)
            totals[id] = totals.GetValueOrDefault(id) + count;
        if (scopedSubmit)
            return interest.CurrentScene == (ScottSideMission.IsSubmit(questId) ? ScottSideMission.Map : RemainingSideMissions.Chasm) &&
                !interest.PendingTeleportOnSceneLoad &&
                totals.Count == authored.Count && authored.All(req => totals.GetValueOrDefault(req.ItemId) == req.Count);
        return authored.All(req => totals.GetValueOrDefault(req.ItemId) >= req.Count);
    }

    private static bool IsOreCluster(LvInteractive? actor) =>
        actor?.EntityDataIdKey.StartsWith("int_doodad_ore_cluster_", StringComparison.Ordinal) == true;

    private Task BreakOreClusterAsync(SessionContext ctx, string scene, LvInteractive actor)
    {
        var interest = ctx.Interest;
        ulong id = actor.LevelLogicId;
        if (!interest.IsAuthenticated || interest.PendingTeleportOnSceneLoad ||
            !interest.IsEntityVisible(id) || interest.IsEntityDead(id) ||
            ResolveDoodadId(actor, null) is not { } doodadId)
            return Task.CompletedTask;

        var position = actor.Position;
        return CollectDoodadNodeAsync(ctx, scene, id, doodadId, isBreak: true,
            groundPosition: new Vector(position.X, position.Y, position.Z));
    }

    private SavedGroundLoot CreateDoodadDrop(string scene, int sourceType, string doodadId, Vector position, List<RewardBundle> bundles) =>
        GroundLoot.Create(scene, sourceType, doodadId, position,
            bundles.Select(item => GroundLoot.Item(_transport.Tables, item.Id, item.Count)).ToList());

    private async Task CollectDoodadNodeAsync(
        SessionContext ctx,
        string scene,
        ulong objId,
        string doodadId,
        bool isBreak,
        bool rareGatherable = false,
        Vector? groundPosition = null)
    {
        var interest = ctx.Interest;
        if (RareGatherables.IsDoodad(doodadId) && (!rareGatherable || interest.PendingTeleportOnSceneLoad ||
            interest.IsEntityDead(objId) || !interest.IsEntityVisible(objId))) return;

        var bundles = _transport.Tables.ResolveDoodadBundles(doodadId);
        if (rareGatherable && bundles.Count == 0) return;
        if (!isBreak && !interest.IsEntityDead(objId) && interest.IsEntityVisible(objId) &&
            ResolveDoodadId(_transport.LevelData.GetScene(scene)?.InteractivesById.GetValueOrDefault(objId), null) == doodadId &&
            FactorySoil.RollWildSeed(_transport.Tables, doodadId) is { } seed)
            bundles = [.. bundles, new RewardBundle { Id = seed, Count = 1 }];
        var before = interest.CaptureDiagnosticCheckpoint();
        long? prevFactoryFrame = interest.FactoryFrame;

        var (modStackables, addedInsts, modBagGrids) = GrantDropsInMemory(interest, groundPosition == null ? bundles : []);
        if (groundPosition != null && bundles.Count > 0)
            interest.GroundLoot.Add(CreateDoodadDrop(scene, GroundLoot.Interactive, doodadId, groundPosition, bundles));
        bool invChanged = modStackables.Count > 0 || addedInsts.Count > 0 || modBagGrids.Count > 0;
        interest.MarkEntityKilled(objId);
        var collected = FieldCultivationMission.IsPlotPlant(scene,
            _transport.LevelData.GetScene(scene)?.InteractivesById.GetValueOrDefault(objId)) &&
            !(interest.TryGetInteractiveBool(objId, "is_collected", out bool alreadyCollected) && alreadyCollected)
            ? new Dictionary<string, DynamicParameter>
                { ["is_collected"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [true] } }
            : null;
        if (collected != null) interest.UpdateInteractiveProperties(objId, collected);

        if (!PlayerSaveManager.TrySaveBatch(interest.Uid, new PlayerSaveBatch
        {
            World = interest.ExportWorldSave(),
            Inventory = invChanged ? interest.ExportInventorySave() : null
        }))
        {
            interest.RestoreDiagnosticCheckpoint(interest.Uid, before, _transport.Tables);
            interest.FactoryFrame = prevFactoryFrame;
            return;
        }

        if (groundPosition == null && bundles.Count > 0)
            await PublishWorldDropsAsync(ctx, doodadId, modStackables, addedInsts, modBagGrids);

        await ctx.NotifyAsync(CmdId.ScSceneDestroyEntity, new ScSceneDestroyEntity
        {
            SceneName = scene,
            Id = objId,
            Reason = isBreak ? 1 : 0
        });
        if (collected != null)
            await _events.ProcessInteractivePropertyChangedAsync(ctx, scene, objId, collected);
        if (groundPosition != null)
            await interest.GroundLoot.SyncViewsAsync(ctx);
    }

    private (Dictionary<ItemDepotType, Dictionary<string, long>> Stackables,
        List<(ItemDepotType Depot, ScdItemGrid Grid)> AddedInsts,
        List<ScdItemGrid> BagGrids) GrantDropsInMemory(SceneInterestManager interest, List<RewardBundle> bundles)
    {
        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        foreach (var b in bundles)
            interest.Inventory.GrantToBagOrDepot(b.Id, b.Count, _transport.Tables, modStackables, addedInsts, modBagGrids);
        return (modStackables, addedInsts, modBagGrids);
    }

    private async Task PublishWorldDropsAsync(
        SessionContext ctx,
        string sourceTemplateId,
        Dictionary<ItemDepotType, Dictionary<string, long>> modStackables,
        List<(ItemDepotType Depot, ScdItemGrid Grid)> addedInsts,
        List<ScdItemGrid> modBagGrids)
    {
        await ctx.NotifyAsync(CmdId.ScRewardToSceneBegin, new ScRewardToSceneBegin
        {
            RewardSourceType = 2,
            SourceTemplateId = sourceTemplateId
        });

        if (modStackables.Count > 0 || addedInsts.Count > 0 || modBagGrids.Count > 0)
        {
            await ctx.NotifyAsync(CmdId.ScItemBagSyncModify,
                ctx.Interest.Inventory.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids));
        }

        await ctx.NotifyAsync(CmdId.ScRewardToSceneEnd, new ScRewardToSceneEnd());
        await _events.EvaluateAndNotifyItemConditionsAsync(ctx);
    }

    private string? ResolveDoodadId(LvInteractive? inter, Dictionary<string, DynamicParameter>? extraProps)
    {
        if (extraProps != null && extraProps.TryGetValue("doodad_id", out var p))
        {
            string? val = p.ValueStringList.FirstOrDefault();
            if (!string.IsNullOrEmpty(val)) return val;
        }
        if (inter != null)
        {
            var prop = inter.Properties.FirstOrDefault(x => string.Equals(x.Key, "doodad_id", StringComparison.OrdinalIgnoreCase));
            string? v = prop?.Value?.ValueArray.FirstOrDefault()?.ValueString;
            if (!string.IsNullOrEmpty(v)) return v;
            if (_transport.Tables.Doodads.ContainsKey(inter.EntityDataIdKey)) return inter.EntityDataIdKey;
        }
        return null;
    }
}

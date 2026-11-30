using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private const float CampfirePosMaxDelta = 5.0f;

    private async Task HandleInteractiveTriggerAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneInteractiveEventTrigger>(bodyMs);
        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;

        if (!string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrSceneNameNotExist, $"scene '{scene}' != current '{interest.CurrentScene}'", ct);
            await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);
            return;
        }

        var sceneData = _levelData.GetScene(scene);
        LvInteractive? inter = null;
        sceneData?.InteractivesById.TryGetValue(req.Id, out inter);
        string tpl = inter?.EntityDataIdKey ?? string.Empty;
        string tplLower = tpl.ToLowerInvariant();
        bool isChest = tplLower.Contains("trchest")
            || tplLower.Contains("focus_chest")
            || tplLower.Contains("collection_essential");
        bool isCampfire = tpl == "int_campfire";

        OnLog?.Invoke("INFO", "Interactive", $"Triggered id={req.Id} ({tpl}), event='{req.EventName}' in '{scene}'.");

        if (tpl == "int_destructible_union" && inter != null)
        {
            await HandleDestructibleWallAsync(stream, head, interest, inter, req.EventName, ct);
            return;
        }

        if (tpl == "int_factory_area_unlocker" && inter != null)
        {
            await HandleSectorScannerAsync(stream, head, interest, inter, req.EventName, ct);
            return;
        }

        if (isCampfire && (req.EventName != "activate" || interest.IsEntityDead(req.Id) || !interest.IsEntityVisible(req.Id)))
        {
            await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);
            return;
        }

        if (tpl == "int_eswitch_lock" && req.EventName == "Unlock" && inter != null)
        {
            await HandleItemLockUnlockAsync(stream, head, interest, inter, ct);
            return;
        }

        if (isChest)
        {
            await HandleChestOpenAsync(stream, head, interest, scene, inter, req, ct);
            return;
        }

        string? doodadId = ResolveDoodadId(inter, req.Properties);
        if (!string.IsNullOrEmpty(doodadId) &&
            (tplLower.Contains("doodad") || string.Equals(req.EventName, "pick", StringComparison.OrdinalIgnoreCase) || string.Equals(req.EventName, "break", StringComparison.OrdinalIgnoreCase)))
        {
            await CollectDoodadNodeAsync(stream, interest, scene, req.Id, doodadId, isBreak: tplLower.Contains("break"), ct);
            await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);
            return;
        }

        // The original mark_id comes from the authored actor, never a request override.
        var mergedProps = isCampfire ? new Dictionary<string, DynamicParameter>() : new Dictionary<string, DynamicParameter>(req.Properties);
        bool narrativeCollected = TryCollectNarrative(interest, inter, req.EventName, mergedProps);
        if (isCampfire || string.Equals(req.EventName, "activate", StringComparison.OrdinalIgnoreCase))
        {
            mergedProps["is_enabled"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        }

        if (mergedProps.Count > 0)
        {
            interest.UpdateInteractiveProperties(req.Id, mergedProps);
            if (narrativeCollected)
                PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneUpdateInteractiveProperty
            {
                SceneName = scene,
                Id = req.Id,
                Properties = mergedProps,
                ClientOperate = !isCampfire && !narrativeCollected
            }, ct);
        }

        if (isCampfire && inter != null)
        {
            interest.LastCampId = (int)req.Id;
            interest.CheckpointScene = scene;
            interest.CheckpointPos = new Vector(inter.Position.X, inter.Position.Y, inter.Position.Z);
            interest.RevivalMode = 2; // CheckPoint
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
            await SyncActivatedTeleportPointAsync(stream, interest, inter, ct);
        }

        await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);

        if (narrativeCollected) await SyncPrtsAsync(stream, interest, ct);

        if (mergedProps.Count > 0)
            await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, mergedProps, ct);
    }

    private async Task HandleChestOpenAsync(
        Stream stream,
        CsHead head,
        SceneInterestManager interest,
        string scene,
        LvInteractive? inter,
        CsSceneInteractiveEventTrigger req,
        CancellationToken ct)
    {
        var props = new Dictionary<string, DynamicParameter>(req.Properties)
        {
            ["is_collected"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] }
        };
        interest.UpdateInteractiveProperties(req.Id, props);
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = req.Id,
            Properties = props,
            ClientOperate = false
        }, ct);

        string? rewardId = req.Properties.TryGetValue("key", out var reqKey) ? reqKey.ValueStringList.FirstOrDefault() : null;
        if (string.IsNullOrEmpty(rewardId) && inter != null)
        {
            var keyProp = inter.Properties.FirstOrDefault(p => string.Equals(p.Key, "key", StringComparison.Ordinal));
            rewardId = keyProp?.Value?.ValueArray.FirstOrDefault()?.ValueString;
        }

        if (!string.IsNullOrEmpty(rewardId) && _tables.Rewards.TryGetValue(rewardId, out var rewardDef))
        {
            string tpl = inter?.EntityDataIdKey ?? "int_trchest_common_normal";
            await SendPacketAsync(stream, CmdId.ScRewardToSceneBegin, Interlocked.Increment(ref _serverNotifySeqId), new ScRewardToSceneBegin
            {
                RewardSourceType = 1,
                SourceTemplateId = tpl
            }, ct);

            var collections = rewardDef.ItemBundles.Select(b => new SceneCollection
            {
                SceneName = scene,
                PrefabId = "int_trchest_common_normal",
                Count = (int)b.Count
            }).ToList();

            await SendPacketAsync(stream, CmdId.ScSceneCollectionSync, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneCollectionSync
            {
                CollectionList = collections
            }, ct);

            var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
            var modBagGrids = new List<ScdItemGrid>();
            foreach (var b in rewardDef.ItemBundles)
                interest.Inventory.GrantToBagOrDepot(b.Id, b.Count, _tables, modStackables, addedInsts, modBagGrids);

            if (modStackables.Count > 0 || addedInsts.Count > 0 || modBagGrids.Count > 0)
            {
                await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                    InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids), ct);
                PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            }

            await SendPacketAsync(stream, CmdId.ScRewardToSceneEnd, Interlocked.Increment(ref _serverNotifySeqId),
                new ScRewardToSceneEnd(), ct);
        }

        await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);
        await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, props, ct);
        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
    }

    private async Task HandleUpdateInteractivePropertyAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneUpdateInteractiveProperty>(bodyMs);

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        if (!string.Equals(scene, interest.CurrentScene, StringComparison.OrdinalIgnoreCase))
        {
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, head.UpSeqId,
                new ScSceneUpdateInteractiveProperty { SceneName = scene, Id = req.Id, ClientOperate = true }, ct);
            return;
        }
        var changed = req.Properties.Where(p => !DynamicParameterValues.Same(
            interest.GetInteractiveProperties(req.Id)?.GetValueOrDefault(p.Key), p.Value))
            .ToDictionary(p => p.Key, p => p.Value);
        interest.UpdateInteractiveProperties(req.Id, req.Properties);

        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, head.UpSeqId, new ScSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = req.Id,
            Properties = req.Properties,
            ClientOperate = true
        }, ct);

        if (changed.Count > 0) PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, changed, ct);
    }

    private async Task HandleSetLastRecordCampidAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetLastRecordCampid>(ms);

        interest.LastCampId = req.LastCampId;
        interest.RevivalMode = 2; // CheckPoint

        if (req.Position != null)
        {
            var sceneData = _levelData.GetScene(interest.CurrentScene);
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

        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        await SendPacketAsync(stream, CmdId.ScSceneSetLastRecordCampid, head.UpSeqId, new ScSceneSetLastRecordCampid
        {
            LastCampId = req.LastCampId
        }, ct);
    }

    private async Task HandleSetSafeZoneAsync(Stream stream, byte[] bodyBuf, CsHead head, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetSafeZone>(ms);
        await SendPacketAsync(stream, CmdId.ScSceneSetSafeZone, head.UpSeqId, new ScSceneSetSafeZone
        {
            InZone = req.InZone,
            Id = req.Id
        }, ct);
    }

    private async Task HandleInteractSpInteractiveAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneInteractSpInteractive>(ms);
        string scene = interest.CurrentScene;
        var sceneData = _levelData.GetScene(scene);

        LvInteractive? inter = null;
        sceneData?.InteractivesById.TryGetValue(req.ObjId, out inter);
        string? doodadId = ResolveDoodadId(inter, null);

        OnLog?.Invoke("INFO", "Interactive",
            $"SpInteractive objId={req.ObjId}, opType={req.OpType}, doodad='{doodadId ?? "<none>"}' in '{scene}'.");

        if (string.IsNullOrEmpty(doodadId))
        {
            await SendErrorCodeAsync(stream, ErrCode.ErrSceneSpInteractiveOpErr, $"doodad not found for obj {req.ObjId}", ct);
            return;
        }

        bool isBreak = req.OpType == (int)SpInteractiveOpType.DoodadCommonBreak;
        if (isBreak && req.DoodadCommonBreak is { NewHpRatio: > 0 })
        {
            // Partial hit before node breaks — wait for break ratio <= 0
            return;
        }

        await CollectDoodadNodeAsync(stream, interest, scene, req.ObjId, doodadId, isBreak, ct);
    }

    private async Task HandleInteractTreeAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneInteractTree>(ms);
        OnLog?.Invoke("INFO", "Interactive", $"InteractTree type='{req.TreeTypeId}', isBreaked={req.IsBreaked} in '{interest.CurrentScene}'.");

        if (req.IsBreaked && !string.IsNullOrEmpty(req.TreeTypeId))
        {
            var bundles = _tables.ResolveDoodadBundles(req.TreeTypeId);
            if (bundles.Count == 0 && _tables.Rewards.TryGetValue($"reward_{req.TreeTypeId}", out var r))
                bundles = r.ItemBundles;
            await GrantWorldDropsAsync(stream, interest, req.TreeTypeId, bundles, ct);
        }
    }

    private async Task HandleSubmitItemAsync(
        Stream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSubmitItem>(ms);
        var required = req.SubmitItemList
            .Where(s => !string.IsNullOrEmpty(s.ItemId) && s.Count > 0)
            .Select(s => (s.ItemId, s.Count))
            .ToList();

        bool ok = interest.Inventory.ValidateAcrossBagAndDepots(required);
        if (ok && required.Count > 0)
        {
            var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
            var modBagGrids = new List<ScdItemGrid>();
            var delBagGrids = new List<int>();
            interest.Inventory.ConsumeAcrossBagAndDepots(required, modStackables, modBagGrids, delBagGrids);

            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: modStackables, bagGrids: modBagGrids, delBagGrids: delBagGrids), ct);
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        }

        OnLog?.Invoke("INFO", "Interactive",
            $"SubmitItem submitId='{req.SubmitId}', src={req.SourceType}, objId={req.Interactive?.ObjId ?? 0}, quest='{req.Mission?.QuestId ?? ""}', items={required.Count}, ok={ok}.");

        await SendPacketAsync(stream, CmdId.ScSceneSubmitItem, head.UpSeqId, new ScSceneSubmitItem
        {
            SubmitId = req.SubmitId,
            Ret = ok
        }, ct);

        if (ok)
        {
            if (req.SourceType == 2 && req.Interactive is { ObjId: > 0 } ip)
            {
                var scene = _levelData.GetScene(interest.CurrentScene);
                Data.LvInteractive? inter = null;
                scene?.InteractivesById.TryGetValue(ip.ObjId, out inter);

                bool isRepairable = (inter != null &&
                                     (string.Equals(inter.EntityDataIdKey, "int_fixable_battary", StringComparison.OrdinalIgnoreCase) ||
                                      inter.Properties.Any(p => string.Equals(p.Key, "submit_id", StringComparison.OrdinalIgnoreCase)))) ||
                                    (interest.GetInteractiveProperties(ip.ObjId)?.ContainsKey("is_broken") == true);

                if (isRepairable)
                {
                    var delta = new Dictionary<string, DynamicParameter>
                    {
                        ["is_broken"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
                    };
                    var merged = interest.UpdateInteractiveProperties(ip.ObjId, delta);
                    PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

                    await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId),
                        new ScSceneUpdateInteractiveProperty
                        {
                            SceneName = interest.CurrentScene,
                            Id = ip.ObjId,
                            Properties = new Dictionary<string, DynamicParameter>(merged),
                            ClientOperate = false
                        }, ct);

                    await ProcessInteractivePropertyChangedAsync(stream, interest, interest.CurrentScene, ip.ObjId, delta, ct);
                }
            }

            await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
        }
    }

    private async Task CollectDoodadNodeAsync(
        Stream stream,
        SceneInterestManager interest,
        string scene,
        ulong objId,
        string doodadId,
        bool isBreak,
        CancellationToken ct)
    {
        var bundles = _tables.ResolveDoodadBundles(doodadId);
        await GrantWorldDropsAsync(stream, interest, doodadId, bundles, ct);

        interest.MarkEntityKilled(objId);
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());

        await SendPacketAsync(stream, CmdId.ScSceneDestroyEntity, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneDestroyEntity
        {
            SceneName = scene,
            Id = objId,
            Reason = isBreak ? 1 : 0
        }, ct);
    }

    private async Task GrantWorldDropsAsync(
        Stream stream,
        SceneInterestManager interest,
        string sourceTemplateId,
        List<RewardBundle> bundles,
        CancellationToken ct)
    {
        if (bundles.Count == 0)
            return;

        await SendPacketAsync(stream, CmdId.ScRewardToSceneBegin, Interlocked.Increment(ref _serverNotifySeqId), new ScRewardToSceneBegin
        {
            RewardSourceType = 2,
            SourceTemplateId = sourceTemplateId
        }, ct);

        var modStackables = new Dictionary<ItemDepotType, Dictionary<string, long>>();
        var addedInsts = new List<(ItemDepotType Depot, ScdItemGrid Grid)>();
        var modBagGrids = new List<ScdItemGrid>();
        foreach (var b in bundles)
            interest.Inventory.GrantToBagOrDepot(b.Id, b.Count, _tables, modStackables, addedInsts, modBagGrids);

        if (modStackables.Count > 0 || addedInsts.Count > 0 || modBagGrids.Count > 0)
        {
            await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true, bagGrids: modBagGrids), ct);
            PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
        }

        await SendPacketAsync(stream, CmdId.ScRewardToSceneEnd, Interlocked.Increment(ref _serverNotifySeqId),
            new ScRewardToSceneEnd(), ct);

        await EvaluateAndNotifyItemConditionsAsync(stream, interest, ct);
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
            if (_tables.Doodads.ContainsKey(inter.EntityDataIdKey)) return inter.EntityDataIdKey;
        }
        return null;
    }
}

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
        NetworkStream stream,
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
        bool isChest = tplLower.Contains("trchest") || tplLower.Contains("focus_chest");
        bool isCampfire = tplLower.Contains("campfire");

        OnLog?.Invoke("INFO", "Interactive", $"Triggered id={req.Id} ({tpl}), event='{req.EventName}' in '{scene}'.");

        if (isChest)
        {
            await HandleChestOpenAsync(stream, head, interest, scene, inter, req, ct);
            return;
        }

        var mergedProps = new Dictionary<string, DynamicParameter>(req.Properties);
        if (isCampfire || string.Equals(req.EventName, "activate", StringComparison.OrdinalIgnoreCase))
        {
            mergedProps["is_enabled"] = new DynamicParameter { ValueType = 1, RealType = 1, ValueBoolList = [true] };
        }

        if (mergedProps.Count > 0)
        {
            interest.UpdateInteractiveProperties(req.Id, mergedProps);
            await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, Interlocked.Increment(ref _serverNotifySeqId), new ScSceneUpdateInteractiveProperty
            {
                SceneName = scene,
                Id = req.Id,
                Properties = mergedProps,
                ClientOperate = !isCampfire
            }, ct);
        }

        if (isCampfire && inter != null)
        {
            interest.LastCampId = (int)req.Id;
            interest.CheckpointScene = scene;
            interest.CheckpointPos = new Vector(inter.Position.X, inter.Position.Y, inter.Position.Z);
            interest.RevivalMode = 2; // CheckPoint
            PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        }

        await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);

        if (mergedProps.Count > 0)
            await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, mergedProps, ct);
    }

    private async Task HandleChestOpenAsync(
        NetworkStream stream,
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
            foreach (var b in rewardDef.ItemBundles)
                interest.Inventory.GrantItem(b.Id, b.Count, _tables, modStackables, addedInsts);

            if (modStackables.Count > 0 || addedInsts.Count > 0)
            {
                await SendPacketAsync(stream, CmdId.ScItemBagSyncModify, Interlocked.Increment(ref _serverNotifySeqId),
                    InventoryManager.BuildSyncModifyPacket(stackables: modStackables, addedInsts: addedInsts, isNew: true), ct);
                PlayerSaveManager.SaveInventory(interest.Uid, interest.ExportInventorySave());
            }
        }

        await SendPacketAsync(stream, CmdId.ScSceneInteractiveEventTrigger, head.UpSeqId, new ScSceneInteractiveEventTrigger(), ct);
        await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, props, ct);
    }

    private async Task HandleUpdateInteractivePropertyAsync(
        NetworkStream stream,
        byte[] bodyBuf,
        CsHead head,
        SceneInterestManager interest,
        CancellationToken ct)
    {
        using var bodyMs = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneUpdateInteractiveProperty>(bodyMs);

        string scene = string.IsNullOrEmpty(req.SceneName) ? interest.CurrentScene : req.SceneName;
        interest.UpdateInteractiveProperties(req.Id, req.Properties);

        await SendPacketAsync(stream, CmdId.ScSceneUpdateInteractiveProperty, head.UpSeqId, new ScSceneUpdateInteractiveProperty
        {
            SceneName = scene,
            Id = req.Id,
            Properties = req.Properties,
            ClientOperate = true
        }, ct);

        await ProcessInteractivePropertyChangedAsync(stream, interest, scene, req.Id, req.Properties, ct);
    }

    private async Task HandleSetLastRecordCampidAsync(
        NetworkStream stream,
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

    private async Task HandleSetSafeZoneAsync(NetworkStream stream, byte[] bodyBuf, CsHead head, CancellationToken ct)
    {
        using var ms = new MemoryStream(bodyBuf);
        var req = Serializer.Deserialize<CsSceneSetSafeZone>(ms);
        await SendPacketAsync(stream, CmdId.ScSceneSetSafeZone, head.UpSeqId, new ScSceneSetSafeZone
        {
            InZone = req.InZone,
            Id = req.Id
        }, ct);
    }
}

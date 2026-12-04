using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using ProtoBuf;

namespace Alicia.Server.Game;

internal static class WikiPinHandler
{
    private const int Formula = 1;
    private const int Building = 2;

    internal static async Task HandleAsync(SessionContext ctx, CsHead head, byte[] body)
    {
        var player = ctx.Interest;
        if (!player.IsAuthenticated) return;

        var request = Serializer.Deserialize<CsWikiPin>(body.AsSpan());
        if (request.PinType is Formula or Building &&
            (request.PinId.Length == 0 || IsKnown(ctx.Tables, request.PinType, request.PinId)) &&
            player.WikiPins.GetValueOrDefault(request.PinType, string.Empty) != request.PinId)
        {
            var updated = new Dictionary<int, string>(player.WikiPins);
            if (request.PinId.Length == 0)
                updated.Remove(request.PinType);
            else
                updated[request.PinType] = request.PinId;

            var saved = player.ExportWorldSave();
            saved.WikiPins = updated.Count == 0 ? null : updated;
            if (PlayerSaveManager.TrySaveWorld(player.Uid, saved))
                player.WikiPins = updated;
            else
                ctx.Log("WARN", "WikiPin", "Could not persist the pin change.");
        }

        await ctx.SendAsync(CmdId.ScSyncWikiPin, head.UpSeqId, BuildSync(player));
    }

    internal static ScSyncWikiPin BuildSync(SceneInterestManager player) => new()
    {
        // TAlpha ignores empty values. A missing key in the snapshot clears that slot.
        PinMap = player.WikiPins.Where(pin => pin.Key is Formula or Building && pin.Value.Length > 0)
            .ToDictionary(pin => pin.Key, pin => pin.Value)
    };

    private static bool IsKnown(TableAssetsLoader tables, int type, string id) => type == Building
        ? tables.FactoryBuildings.ContainsKey(id)
        : tables.FactoryRecipes.ContainsKey(id) || tables.WorkshopCrafts.ContainsKey(id) ||
          tables.ManualCrafts.ContainsKey(id) || tables.FactoryManufactFormulaIds.Contains(id);
}

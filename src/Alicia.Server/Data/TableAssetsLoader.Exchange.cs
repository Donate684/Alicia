using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    internal const string TechnicalTestExchangeId = "temp_shop";
    internal const string ExchangeCurrency = "item_diamond";
    internal IReadOnlyDictionary<int, ExchangeOffer> ExchangeOffers { get; private set; } = new Dictionary<int, ExchangeOffer>();
    internal Dictionary<string, FactionShop> FactionShops { get; } = new(StringComparer.Ordinal);
    internal BlocBoardRules BlocRules { get; private set; } = new();
    internal HashSet<string> BlocMissionIds { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, SortedDictionary<int, int>> BlocLevels { get; } = new(StringComparer.Ordinal);
    internal int BlocRefreshHourUtc { get; private set; } = 7;

    private void LoadExchange(string tablesDir, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        ExchangeOffers = new Dictionary<int, ExchangeOffer>();
        FactionShops.Clear();
        string path = Path.Combine(tablesDir, "Bloc.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return;
        try
        {
            using var document = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllBytes(path));
            BlocRules = LoadSingleton<BlocBoardRules>(Path.Combine(tablesDir, "BlocMissionConst.json"), options, log) ?? new();
            BlocMissionIds.Clear();
            BlocLevels.Clear();
            if (document.RootElement.TryGetProperty("blocMissionTable", out var missions))
                BlocMissionIds.UnionWith(missions.EnumerateObject().Select(row => row.Name));
            var shops = document.RootElement.GetProperty("blocShopItemTable");
            if (document.RootElement.TryGetProperty("blocTable", out var blocs))
                foreach (var bloc in blocs.EnumerateObject())
                {
                    if (bloc.Value.TryGetProperty("levelData", out var levels))
                        BlocLevels[bloc.Name] = new(levels.EnumerateObject()
                            .ToDictionary(level => level.Value.GetProperty("level").GetInt32(), level => level.Value.GetProperty("exp").GetInt32()));
                    if (!bloc.Value.TryGetProperty("shopID", out var shopIdValue) ||
                        shopIdValue.GetString() is not { Length: > 0 } shopId || !shops.TryGetProperty(shopId, out var shop))
                        continue;
                    var offers = shop.GetProperty("map").EnumerateObject()
                        .SelectMany(level => (level.Value.GetProperty("list").Deserialize<List<ExchangeOffer>>(options) ?? [])
                            .Select(row => row with { RequiredLevel = int.Parse(level.Name, System.Globalization.CultureInfo.InvariantCulture) }))
                        .Where(row => row.ShopId == shopId && row.MoneyId == Game.RewardWallet.FactionToken &&
                            row.Id > 0 && row.Price > 0 && row.ItemCount > 0 && row.AvailCount > 0 && row.RequiredLevel > 0 &&
                            Items.ContainsKey(row.ItemId))
                        .ToDictionary(row => row.Id);
                    if (offers.Count > 0) FactionShops.Add(shopId, new(bloc.Name, offers));
                }
            var global = LoadSingleton<Dictionary<string, JsonElement>>(Path.Combine(tablesDir, "GlobalConst.json"), options, log);
            if (global != null && global.TryGetValue("serverRefreshDataTime", out var time) && time.TryGetInt64(out long ticks) && ticks >= 0)
                BlocRefreshHourUtc = (int)((ticks / TimeSpan.TicksPerHour) % 24);
            var rows = shops.GetProperty(TechnicalTestExchangeId)
                .GetProperty("map").EnumerateObject().SelectMany(level =>
                    level.Value.GetProperty("list").Deserialize<List<ExchangeOffer>>(options) ?? []);
            ExchangeOffers = rows.Where(row => row.ShopId == TechnicalTestExchangeId && row.MoneyId == ExchangeCurrency &&
                row.ItemId != "chr_0008_kholec" &&
                row.Id > 0 && row.Price > 0 && row.AvailCount > 0 && row.ItemCount > 0 && Items.ContainsKey(row.ItemId) &&
                (Weapons.ContainsKey(row.ItemId) || (Characters.ContainsKey(row.ItemId) && row.ItemCount == 1 && row.AvailCount == 1)))
                .ToDictionary(row => row.Id);
        }
        catch (Exception error) when (error is JsonException or IOException or KeyNotFoundException or InvalidOperationException or ArgumentException or FormatException or OverflowException)
        {
            log?.Invoke("WARN", "Exchange", $"Could not load shop tables: {error.Message}");
        }
    }
}

internal sealed record ExchangeOffer(int Id, string ShopId, string ItemId, int ItemCount, string MoneyId, int Price, int AvailCount)
{
    internal int RequiredLevel { get; init; } = 1;
}
internal sealed record FactionShop(string BlocId, IReadOnlyDictionary<int, ExchangeOffer> Offers);
internal sealed record BlocKillCondition(int Count, HashSet<string> Templates);

internal sealed class BlocBoardRules
{
    public int AddRefreshNumDuration { get; set; }
    public string LivenessMissionId { get; set; } = "";
    public int MaxBlocMissionCompletedNum { get; set; }
    public int MaxRefreshNum { get; set; }
}

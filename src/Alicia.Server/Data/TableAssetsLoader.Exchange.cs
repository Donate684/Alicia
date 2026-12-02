using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    internal const string TechnicalTestExchangeId = "temp_shop";
    internal const string ExchangeCurrency = "item_diamond";
    internal IReadOnlyDictionary<int, ExchangeOffer> ExchangeOffers { get; private set; } = new Dictionary<int, ExchangeOffer>();

    private void LoadExchange(string tablesDir, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        ExchangeOffers = new Dictionary<int, ExchangeOffer>();
        string path = Path.Combine(tablesDir, "Bloc.json");
        if (!File.Exists(path)) return;
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(path));
            var rows = document.RootElement.GetProperty("blocShopItemTable").GetProperty(TechnicalTestExchangeId)
                .GetProperty("map").EnumerateObject().SelectMany(level =>
                    level.Value.GetProperty("list").Deserialize<List<ExchangeOffer>>(options) ?? []);
            ExchangeOffers = rows.Where(row => row.ShopId == TechnicalTestExchangeId && row.MoneyId == ExchangeCurrency &&
                row.Id > 0 && row.Price > 0 && row.AvailCount > 0 && row.ItemCount > 0 && Items.ContainsKey(row.ItemId) &&
                (Weapons.ContainsKey(row.ItemId) || (Characters.ContainsKey(row.ItemId) && row.ItemCount == 1 && row.AvailCount == 1)))
                .ToDictionary(row => row.Id);
        }
        catch (Exception error) when (error is JsonException or IOException or KeyNotFoundException or InvalidOperationException or ArgumentException)
        {
            log?.Invoke("WARN", "Exchange", $"Could not load {TechnicalTestExchangeId}: {error.Message}");
        }
    }
}

internal sealed record ExchangeOffer(int Id, string ShopId, string ItemId, int ItemCount, string MoneyId, int Price, int AvailCount);

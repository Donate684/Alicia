using System.Text.Json;

namespace Alicia.Server.Data;

public sealed partial class TableAssetsLoader
{
    private readonly Dictionary<string, EnemyDropRange[]> _enemyDropRanges = new(StringComparer.Ordinal);
    private readonly Dictionary<string, EnemyDropReward> _enemyDropRewards = new(StringComparer.Ordinal);

    private void LoadEnemyDrops(string tablesDir, JsonSerializerOptions options, Action<string, string, string>? log)
    {
        _enemyDropRanges.Clear();
        _enemyDropRewards.Clear();
        LoadDirect(Path.Combine(tablesDir, "RewardDropTable.json"), _enemyDropRewards, options, log);
        string path = Path.Combine(tablesDir, "Enemy.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return;
        try
        {
            using var doc = JsonDocument.Parse(Alicia.Core.Server.AssetFs.ReadAllText(path));
            foreach (var entry in doc.RootElement.GetProperty("enemyTable").EnumerateObject())
            {
                if (!entry.Value.TryGetProperty("dropItems", out var ranges)) continue;
                var levels = ranges.Deserialize<EnemyDropRange[]>(options);
                if (levels is { Length: > 0 }) _enemyDropRanges[entry.Name] = levels;
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            _enemyDropRanges.Clear();
            log?.Invoke("WARN", "Assets", $"Could not load enemy drop ranges: {ex.Message}");
        }
    }

    internal IReadOnlyList<string> GetEnemyDropItems(string templateId, int level)
    {
        if (!_enemyDropRanges.TryGetValue(templateId, out var ranges) || templateId.Split('_') is not ["eny", var family, _, ..])
            return [];
        var range = ranges.FirstOrDefault(r => level >= r.StartLevel && level <= r.EndLevel);
        if (range == null) return [];
        string key = FormattableString.Invariant($"reward_mon_{family}_level{range.StartLevel}_{range.EndLevel}");
        return _enemyDropRewards.TryGetValue(key, out var reward) ? reward.ItemIds : [];
    }

    private sealed record EnemyDropRange(int StartLevel, int EndLevel);

    private sealed class EnemyDropReward
    {
        public List<string> ItemIds { get; set; } = [];
    }
}

using System.Text.Json;

namespace Alicia.Server.Data;

public sealed class DungeonConstDef
{
    public uint InitStaminaLimit { get; set; } = 160;
    public uint MaxStaminaLimit { get; set; } = 300;
    public uint ApRecoverValue { get; set; } = 40;
    public string RecoverApItemId { get; set; } = "item_ap_supply_nlt";
}

public sealed partial class TableAssetsLoader
{
    public DungeonConstDef DungeonConst { get; private set; } = new();
    public Dictionary<string, DungeonDefinition> Dungeons { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, DungeonTypeDefinition> DungeonTypes { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> EnemyTemplateIds { get; } = new(StringComparer.Ordinal);

    private void LoadDungeonConst(string tablesDir, JsonSerializerOptions options,
        Action<string, string, string>? log)
    {
        DungeonConst = new();
        Dungeons.Clear();
        DungeonTypes.Clear();
        LoadDirect(Path.Combine(tablesDir, "DungeonTypeTable.json"), DungeonTypes, options, log);
        LoadDirect(Path.Combine(tablesDir, "DungeonTable.json"), Dungeons, options, log);
        EnemyTemplateIds.Clear();
        var enemies = LoadSingleton<EnemyIdentityTable>(Path.Combine(tablesDir, "Enemy.json"), options, log);
        if (enemies != null)
            foreach (var (id, enemy) in enemies.EnemyTable)
                if (enemy.EnemyId == id && !string.IsNullOrEmpty(enemy.TemplateId)) EnemyTemplateIds[id] = enemy.TemplateId;
        string path = Path.Combine(tablesDir, "DungeonConst.json");
        if (!Alicia.Core.Server.AssetFs.FileExists(path)) return;
        try
        {
            var data = JsonSerializer.Deserialize<DungeonConstDef>(Alicia.Core.Server.AssetFs.ReadAllText(path), options);
            if (data is not { InitStaminaLimit: > 0 } || data.MaxStaminaLimit < data.InitStaminaLimit)
                throw new InvalidDataException("Invalid dungeon stamina limits");
            DungeonConst = data;
        }
        catch (Exception ex)
        {
            log?.Invoke("WARN", "Assets", $"DungeonConst defaults used: {ex.Message}");
        }
    }
}

public sealed class EnemyIdentityTable
{
    public Dictionary<string, EnemyIdentity> EnemyTable { get; set; } = [];
}
public sealed class EnemyIdentity
{
    public string EnemyId { get; set; } = "";
    public string TemplateId { get; set; } = "";
}

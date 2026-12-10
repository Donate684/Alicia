using System.Security.Cryptography;
using System.Text;

namespace Alicia.Server.Data;

internal static class HubStoryPlacements
{
    internal const string RebuildMission = "mission_mai_e1m8";
    internal const string RestoredQuest = "mission_mai_e1m8_q#9058d4";
    internal const string EarlyPopulationMission = "mission_mai_e1m2";
    private const string EarlyPlacementFile = "map01_lv001_lv_data_sub_mission_e1m2.json";
    private const string ClearanceGraphHash = "7E28C42D3601884E43683F09598EF033C90B3B685A5F473F4072784FFAE9FA1B";

    internal static bool IsEarlyPopulation(string scene, LvEntityBase entity) =>
        scene == "map01_lv001" && entity is LvNpc { SourceFile: EarlyPlacementFile };

    internal static void MarkRetiredPlacements(SceneData scene)
    {
        if (scene.SceneId != "map01_lv001") return;

        // Script 20002 starts by hiding its targetList once e1m8 is complete.
        if (scene.ScriptsById.GetValueOrDefault(20002) is { EmbeddedActionMap: { Length: > 0 } graph } script &&
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(graph))) == ClearanceGraphHash &&
            script.Properties.Where(p => p.Key == "targetList").ToList() is [{ Value: { Type: 14 } targets }])
        {
            var barriers = targets.ValueArray.Select(entry =>
                scene.InteractivesById.GetValueOrDefault((ulong)entry.ValueBit64)).ToList();
            if (barriers.Count == 12 && barriers.Distinct().Count() == barriers.Count && barriers.All(actor => actor is
                { SourceFile: EarlyPlacementFile, EntityDataIdKey: "int_barrierwall_lv001_damaged" }))
            {
                foreach (var barrier in barriers)
                    barrier!.RetireAfterHubRebuild = true;
            }
        }

        // Both original placements overlap. The later NPC uses the reading-quest
        // selector. Replace the verified pair at its invitation's story boundary.
        if (scene.NpcsById.GetValueOrDefault(20056UL) is
                { SourceFile: EarlyPlacementFile, EntityDataIdKey: "npc_3009_male01_g01_i001" } oldTassia &&
            scene.NpcsById.GetValueOrDefault(ReadingSideMission.Tassia) is
                { SourceFile: "map01_lv001_lv_data_sub_env_01.json", EntityDataIdKey: "npc_3009_male01_g01_i002" })
            oldTassia.RetireAfterHubRebuild = true;
    }
}

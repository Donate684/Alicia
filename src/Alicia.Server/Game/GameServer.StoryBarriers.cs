using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // Original map01_lv001 script 5: OnQuestStateChanged(e1m4 q#13, Succeeded)
    // -> SetTargetPropertyBool(70793, is_enabled, false). Reconcile on load as well:
    // a saved later quest does not replay the historical quest-change event.
    private Dictionary<ulong, Dictionary<string, DynamicParameter>> SyncCompletedStoryBarriers(
        string sceneName, SceneData? sceneData, SceneInterestManager interest)
    {
        var changes = new Dictionary<ulong, Dictionary<string, DynamicParameter>>();
        if (sceneName != "map01_lv001" || sceneData == null ||
            !sceneData.InteractivesById.TryGetValue(70793, out var barrier) ||
            barrier.EntityDataIdKey != "int_barrierwall_adv" ||
            !interest.Missions.IsQuestCompletedOrPassed("mission_mai_e1m4_q#13", _tables.Missions))
            return changes;

        var current = interest.GetInteractiveProperties(70793);
        if (current != null && current.TryGetValue("is_enabled", out var enabled) &&
            enabled.ValueBoolList.Count > 0 && !enabled.ValueBoolList[0])
            return changes;

        var delta = new Dictionary<string, DynamicParameter>
        {
            ["is_enabled"] = new() { ValueType = 1, RealType = 1, ValueBoolList = [false] }
        };
        interest.UpdateInteractiveProperties(70793, delta);
        changes[70793] = delta;
        PlayerSaveManager.SaveWorld(interest.Uid, interest.ExportWorldSave());
        return changes;
    }
}

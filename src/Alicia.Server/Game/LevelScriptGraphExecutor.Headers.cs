using System.Text.Json;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public static partial class LevelScriptGraphExecutor
{
    private static bool HeaderMatches(
        JsonElement h,
        string headerKind,
        int hid,
        TriggerContext ctx,
        string? propertyKey,
        DynamicParameter? newPropertyValue,
        ScriptRuntimeState rt,
        Dictionary<int, JsonElement> getters)
    {
        switch (headerKind)
        {
            case "OnQuestStateChanged":
            case "OnMissionStateChanged":
                return MatchStateHeader(h, headerKind, hid, ctx, rt, getters);
            case "OnServerDialogExit":
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_dialogId"] = ctx.EventName ?? string.Empty;
                return true;
            case "OnCustomEvent":
            {
                string expected = ReadStringParam(h, "_eventKey", rt, getters, ctx);
                return string.Equals(expected, ctx.EventName, StringComparison.Ordinal);
            }
            case "OnAnyEntityDie":
            {
                bool wantMonster = !h.TryGetProperty("_isMonster", out var mEl) || EvalBoolParam(mEl, rt, getters, ctx);
                if (wantMonster && !ctx.IsMonster) return false;
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_entity"] = ctx.EntityId;
                return true;
            }
            case "OnEntityDie":
            case "OnSpecificEntityDie":
            {
                ulong target = ReadEntityIdParam(h, "_targetEntity");
                return target == 0 || target == ctx.EntityId;
            }
            case "OnGuideGroupComplete":
            {
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_guideId"] = ctx.GuideGroupId ?? string.Empty;
                return true;
            }
            case "OnPropertyChanged":
            {
                ulong target = ReadEntityIdParam(h, "_targetEntity");
                if (target != 0 && target != ctx.EntityId) return false;
                if (target == 0 && !MatchesTargetEntityList(h, ctx.EntityId)) return false;
                string key0 = h.TryGetProperty("_propertyPath", out var pp) &&
                              pp.TryGetProperty("constValue", out var cv) &&
                              cv.TryGetProperty("key0", out var k0)
                    ? k0.GetString() ?? string.Empty
                    : string.Empty;
                if (!string.IsNullOrEmpty(key0) && !string.Equals(key0, propertyKey, StringComparison.Ordinal))
                    return false;
                if (hid >= 0)
                    ctx.HeaderLocals[$"${hid}@_value"] = newPropertyValue != null && LevelScriptManager.IsBoolTrue(newPropertyValue);
                return true;
            }
            default:
                return true;
        }
    }

}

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
        IReadOnlyDictionary<int, JsonElement> getters)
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
            {
                if (ctx.IsCharacterDeath || ctx.EntityId == 0) return false;
                if (h.TryGetProperty("_targetEntity", out _))
                {
                    ulong target = ReadEntityIdParam(h, "_targetEntity", ctx);
                    return target != 0 && target == ctx.EntityId;
                }
                if (h.TryGetProperty("_targetEntityList", out _))
                    return MatchesEntityListParam(h, "_targetEntityList", ctx.EntityId, rt);
                return false;
            }
            case "OnSpecificEntityDie":
            {
                if (ctx.IsCharacterDeath || ctx.EntityId == 0) return false;
                ulong target = h.TryGetProperty("_filterEntity", out _)
                    ? ReadEntityIdParam(h, "_filterEntity", ctx)
                    : ReadEntityIdParam(h, "_targetEntity", ctx);
                if (target == 0 || target != ctx.EntityId) return false;
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_entity"] = ctx.EntityId;
                return true;
            }
            case "OnSpecificEntityListDie":
            {
                if (ctx.IsCharacterDeath || ctx.EntityId == 0) return false;
                if (!MatchesEntityListParam(h, "_filterEntityList", ctx.EntityId, rt)) return false;
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_entity"] = ctx.EntityId;
                return true;
            }
            case "OnScriptEnd":
            {
                if (!h.TryGetProperty("_reasonFilter", out var rf) || rf.ValueKind == JsonValueKind.Null)
                    return true;
                return EvalIntParam(rf, rt, getters, ctx) == 0;
            }
            case "OnGuideGroupComplete":
            {
                if (hid >= 0) ctx.HeaderLocals[$"${hid}@_guideId"] = ctx.GuideGroupId ?? string.Empty;
                return true;
            }
            case "OnPropertyChanged":
            {
                // ScriptEvent and EntityEvent share a short type name but have
                // different owners and property schemas. Never broadcast an
                // entity's is_on change to the script's stage subscriber.
                string key0;
                if (h.TryGetProperty("_propertyKey", out var scriptKey))
                {
                    if (ctx.EntityId != 0) return false;
                    key0 = scriptKey.TryGetProperty("constValue", out var literal) && literal.ValueKind == JsonValueKind.String
                        ? literal.GetString() ?? string.Empty : string.Empty;
                }
                else
                {
                    if (ctx.EntityId == 0) return false;
                    ulong target = ReadEntityIdParam(h, "_targetEntity");
                    if (target != 0 && target != ctx.EntityId) return false;
                    if (target == 0 && !MatchesEntityListParam(h, "_targetEntityList", ctx.EntityId, rt)) return false;
                    key0 = h.TryGetProperty("_propertyPath", out var pp) &&
                              pp.TryGetProperty("constValue", out var cv) &&
                              (!cv.TryGetProperty("lengthMinusOne", out var length) || length.GetInt32() == 0) &&
                              cv.TryGetProperty("key0", out var k0)
                        ? k0.GetString() ?? string.Empty
                        : string.Empty;
                }
                if (string.IsNullOrEmpty(key0) || !string.Equals(key0, propertyKey, StringComparison.Ordinal))
                    return false;
                if (hid >= 0 && newPropertyValue != null)
                    ctx.HeaderLocals[$"${hid}@_value"] = newPropertyValue.ValueType switch
                    {
                        1 => newPropertyValue.ValueBoolList.FirstOrDefault(),
                        3 => newPropertyValue.ValueIntList.FirstOrDefault(),
                        5 => newPropertyValue.ValueFloatList.FirstOrDefault(),
                        7 => newPropertyValue.ValueStringList.FirstOrDefault(),
                        _ => throw new ScriptEvaluationException("Unsupported property header value type.")
                    };
                return true;
            }
            default:
                return true;
        }
    }

}

using System.Text.Json;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public static partial class LevelScriptGraphExecutor
{
    private static Vector ReadConstantVector(JsonElement action, string key)
    {
        if (!action.TryGetProperty(key, out var parameter) ||
            !parameter.TryGetProperty("paramSource", out var source) || source.GetInt32() != 0 ||
            !parameter.TryGetProperty("constValue", out var value) || value.ValueKind != JsonValueKind.Object)
            throw new ScriptEvaluationException($"SetNpcTransform requires a constant vector: {key}.");
        float Component(string name) => value.TryGetProperty(name, out var component) && component.TryGetSingle(out float number)
            && float.IsFinite(number) ? number : throw new ScriptEvaluationException($"Invalid {key}.{name}.");
        return new(Component("x"), Component("y"), Component("z"));
    }
}

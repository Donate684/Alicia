namespace Alicia.Server.Game;

public static partial class LevelScriptGraphExecutor
{
    // The client executes the combat effects in its local graph. The server
    // mirrors the exit and completion property for the finite encounter.
    private static int? CreditsRiftCompletionContinuation(ScriptRuntimeState runtime, TriggerContext ctx, int node, string type, int next)
    {
        if (ctx.SceneName != "map01_dg009" || ctx.ScriptId is not (50000 or 60000 or 70000 or 80000))
            return null;

        bool lowerRanks = ctx.ScriptId is 50000 or 60000;
        int finishCheck = lowerRanks ? 44 : 34;
        int waveCheck = lowerRanks ? 42 : 32;
        if (ctx.Header == "OnAnyEntityDie" && type == "CheckBoolIfTrue" && (node == waveCheck || node == finishCheck))
        {
            // The wave counters can advance in the server graph before every
            // enemy has died. Check the authored wave lists on this terminal branch.
            var isDead = ctx.State?.EntityIsDead;
            bool cleared = isDead != null &&
                Enumerable.Range(1, 4).All(wave =>
                    runtime.EntityLists.TryGetValue($"enemyListw{wave}", out var ids) &&
                    ids.Count > 0 && ids.All(isDead));
            if (node == waveCheck)
                return cleared ? finishCheck : null;

            Record(ctx, node, type, "condition", $"All authored Credits Rift enemies defeated: {cleared}");
            return cleared ? next : -1;
        }

        return null;
    }
}

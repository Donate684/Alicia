using Alicia.Core.Network.Packets;
using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryProcessor
{
    public static SavedFactoryProcessor Current(SavedFactoryNode node, ProcessorConstants constants)
    {
        long now = Diagnostics.DiagnosticExecution.UtcNow.ToUnixTimeSeconds();
        var source = node.Processor;
        var state = new SavedFactoryProcessor { Level = source?.Level ?? 1, RefinePoints = source?.RefinePoints ?? 0,
            LastRefinePointRecoverTs = source?.LastRefinePointRecoverTs ?? now };
        if (state.LastRefinePointRecoverTs <= 0) state.LastRefinePointRecoverTs = now;
        if (constants.RefinePointRecoverTime <= 0 || constants.RefinePointMax <= 0) return state;
        long elapsed = Math.Max(0, now - state.LastRefinePointRecoverTs);
        long recovered = elapsed / constants.RefinePointRecoverTime;
        state.RefinePoints = (int)Math.Min(constants.RefinePointMax, state.RefinePoints + recovered);
        state.LastRefinePointRecoverTs = state.RefinePoints >= constants.RefinePointMax ? now :
            state.LastRefinePointRecoverTs + recovered * constants.RefinePointRecoverTime;
        return state;
    }

    public static ScdFactoryProcessorMachine Project(SavedFactoryNode node, ProcessorConstants constants)
    {
        var state = Current(node, constants);
        return new() { Region = "test01", NodeId = node.NodeId, MachineId = node.TemplateId,
            BuildingLevel = state.Level, RefinePoint = state.RefinePoints, LastRefinePointRecoverTs = state.LastRefinePointRecoverTs };
    }
}

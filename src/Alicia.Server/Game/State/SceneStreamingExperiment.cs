using Alicia.Core.Network.Packets;
using Alicia.Core.Server;
using ProtoBuf;

namespace Alicia.Server.Game;

internal static class SceneStreamingExperiment
{
    internal const string SettingsFile = "scene-streaming.full";
    internal const string AllScenes = "all";

    internal static string? ReadScene()
    {
        try
        {
            string scene = File.ReadAllText(Path.Combine(SaveBackupManager.GetAliciaDataDir(), SettingsFile)).Trim();
            return scene.Length > 0 ? scene : null;
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    internal static IEnumerable<ScObjectEnterView> SplitEnterView(ScObjectEnterView packet)
    {
        using var measurement = Serializer.Measure(packet);
        if (measurement.Length <= ushort.MaxValue)
        {
            yield return packet;
            yield break;
        }

        var source = packet.Detail!;
        int remaining = (source.CharList.Count + source.MonsterList.Count + source.InteractiveList.Count +
            source.NpcList.Count + source.SummonList.Count) / 2;
        if (remaining == 0)
            throw new InvalidDataException($"A single enter-view object exceeds the frame limit in '{packet.SceneName}'.");

        var first = NewPacket();
        var second = NewPacket();
        Split(source.CharList, first.Detail!.CharList, second.Detail!.CharList);
        Split(source.MonsterList, first.Detail.MonsterList, second.Detail.MonsterList);
        Split(source.InteractiveList, first.Detail.InteractiveList, second.Detail.InteractiveList);
        Split(source.NpcList, first.Detail.NpcList, second.Detail.NpcList);
        Split(source.SummonList, first.Detail.SummonList, second.Detail.SummonList);
        foreach (var part in SplitEnterView(first)) yield return part;
        foreach (var part in SplitEnterView(second)) yield return part;

        ScObjectEnterView NewPacket() => new()
        {
            SceneName = packet.SceneName, SceneId = packet.SceneId,
            Detail = new(), HasExtraObject = packet.HasExtraObject
        };

        void Split<T>(List<T> list, List<T> left, List<T> right)
        {
            int count = Math.Min(remaining, list.Count);
            left.AddRange(list.Take(count));
            right.AddRange(list.Skip(count));
            remaining -= count;
        }
    }
}

using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using ProtoBuf;

namespace Alicia.Server.Diagnostics;

public sealed record NpcVisibilityObservation(int Segment, long Sequence, string Scene, ulong NpcId,
    string Kind, string Evidence);
public sealed record NpcVisibilityRecordedState(string Scene, ulong Id, bool Streamed, bool Dead,
    bool ExplicitlyHidden, bool Revealed, string Eligibility);
public sealed class NpcVisibilityRecordingReport
{
    public string SessionId { get; init; } = "";
    public bool Truncated { get; init; }
    public int Inputs { get; set; }
    public List<NpcVisibilityObservation> Observations { get; } = [];
    public List<NpcVisibilityRecordedState> FinalNpcs { get; } = [];
    public List<string> Issues { get; } = [];
}

public sealed partial class NpcVisibilityAudit
{
    public NpcVisibilityRecordingReport InspectRecording(DiagnosticRecording recording)
    {
        var result = new NpcVisibilityRecordingReport { SessionId = recording.Manifest.SessionId,
            Truncated = recording.Manifest.Truncated };
        var known = Npcs.ToDictionary(n => (n.Scene, n.Id));
        for (int segment = 0; segment < recording.Segments.Count; segment++)
        {
            var part = recording.Segments[segment];
            foreach (var pair in part.Initial.Visible.Where(p => known.ContainsKey((part.Initial.World.SceneName, p.Key))))
                result.Observations.Add(new(segment, 0, part.Initial.World.SceneName, pair.Key,
                    "checkpoint-visible", "Present before retained inputs; spawn packet may predate capture."));
            foreach (var step in part.Steps)
            {
                result.Inputs++;
                foreach (var trace in step.Trace)
                    foreach (var npc in Npcs.Where(n => n.Scene == trace.Scene && n.ScriptActions.Any(a =>
                        a.ScriptId == trace.Step.ScriptId && a.NodeId == trace.Step.NodeId)))
                        result.Observations.Add(new(segment, step.Sequence, trace.Scene, npc.Id,
                            "graph-" + trace.Step.Status,
                            $"script={trace.Step.ScriptId} header={trace.Step.Header} node={trace.Step.NodeId}: {trace.Step.Message}"));
                foreach (string encoded in step.OutgoingFramesBase64)
                {
                    try
                    {
                        byte[] frame = Convert.FromBase64String(encoded);
                        if (frame.Length < 3 || frame.Length != 3 + frame[0] + (frame[1] | frame[2] << 8))
                            throw new InvalidDataException("Invalid frame lengths.");
                        var head = Serializer.Deserialize<CsHead>(new MemoryStream(frame, 3, frame[0]));
                        using var body = new MemoryStream(frame, 3 + frame[0], frame.Length - 3 - frame[0]);
                        if (head.MsgId == (int)CmdId.ScObjectEnterView)
                        {
                            var packet = Serializer.Deserialize<ScObjectEnterView>(body);
                            foreach (var npc in packet.Detail?.NpcList ?? [])
                                if (npc.CommonInfo is { } common) Add(packet.SceneName, common.Id, "wire-enter", $"21 template={common.TemplateId}");
                        }
                        else if (head.MsgId == (int)CmdId.ScObjectLeaveView)
                        {
                            var packet = Serializer.Deserialize<ScObjectLeaveView>(body);
                            foreach (var obj in packet.ObjList) Add(packet.SceneName, obj.ObjId, "wire-leave", $"22 type={obj.ObjType}");
                        }
                        else if (head.MsgId == (int)CmdId.ScSceneDestroyEntity)
                        {
                            var packet = Serializer.Deserialize<ScSceneDestroyEntity>(body);
                            Add(packet.SceneName, packet.Id, "wire-destroy", $"32 reason={packet.Reason}");
                        }
                    }
                    catch (Exception ex) when (ex is FormatException or InvalidDataException or ProtoException or EndOfStreamException)
                    { result.Issues.Add($"segment={segment} step={step.Sequence}: {ex.Message}"); }
                }
                void Add(string scene, ulong id, string kind, string evidence)
                {
                    if (known.ContainsKey((scene, id))) result.Observations.Add(new(segment, step.Sequence, scene, id, kind, evidence));
                }
            }
        }
        if (recording.Final is { } final)
            foreach (var npc in Npcs.Where(n => n.Scene == final.World.SceneName))
            {
                bool dead = final.World.DeadEntities.Contains(npc.Id);
                bool hidden = final.World.HiddenEntitiesByScene?.GetValueOrDefault(npc.Scene)?.Contains(npc.Id) == true;
                bool revealed = final.World.RevealedEntities.Contains(npc.Id);
                string eligibility = dead ? "dead" : hidden ? "explicitly-hidden" :
                    npc.DefaultHide && !revealed ? "default-hidden-awaiting-show" : "eligible-by-exported-state";
                result.FinalNpcs.Add(new(npc.Scene, npc.Id, final.Visible.ContainsKey(npc.Id), dead, hidden, revealed, eligibility));
            }
        result.Issues.Add("Graph visited is not proof of an applied visibility effect. wire-enter proves a server packet, not a rendered actor. No wire-enter may mean already visible, dead, outside retained capture, or no executed Show. Private dialog actors have no server NPC enter requirement.");
        return result;
    }
}

using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Diagnostics;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class NpcVisibilityAuditTests
{
    [Fact]
    public void Audit_PreservesBranchConditionsAndClientBoundary_AndSeparatesWireFromVisits()
    {
        string root = Path.Combine(Path.GetTempPath(), "alicia-npc-audit-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "config", "level_data"));
        Directory.CreateDirectory(Path.Combine(root, "tables"));
        try
        {
            var scene = Scene();
            var file = new LvDataFile { SceneId = "test", Npcs = scene.Npcs, LevelScripts = [new()
            {
                ScriptId = 42, EmbeddedActionMap = """
                {"dataMap":{"headerList":[{"$type":"OnScriptStart","_ID":0,"_nextID":1}],"actionList":[
                {"$type":"IfElseAction","_ID":1,"_condition":{"paramSource":0,"constValue":true},"_onTrueID":2,"_onFalseID":4,"_nextID":-1},
                {"$type":"StartDialogAction","_ID":2,"_nextID":3},
                {"$type":"ShowEntity","_ID":3,"_target":{"constValue":{"logicId":99}},"_nextID":-1},
                {"$type":"HideEntityList","_ID":4,"_targetList":{"paramSource":4,"path":"self_bb.unknown"},"_nextID":-1}],"getterList":[]}}
                """
            }] };
            File.WriteAllText(Path.Combine(root, "config", "level_data", "test_lv_data.json"), DiagnosticJson.Serialize(file));
            var audit = NpcVisibilityAudit.Analyze(root);
            var npc = audit.Npcs.Single(n => n.Id == 99);
            var action = Assert.Single(npc.ScriptActions);
            var path = Assert.Single(action.Paths);
            Assert.Equal([1, 2, 3], path.Nodes);
            Assert.Contains("1._onTrueID=2", path.Edges);
            Assert.Contains("2:StartDialogAction", path.Boundaries);
            Assert.Contains("constValue", path.NodeParameters[0]);
            Assert.Equal("server-lifecycle-gated", path.DispatchCoverage);
            Assert.Single(audit.UnresolvedTargets);
            Assert.NotEmpty(audit.SourceSha256);

            var recording = new DiagnosticRecording { Final = new() { World = new() { SceneName = "test" } } };
            recording.Final.World.HiddenEntitiesByScene = new() { ["test"] = [99] };
            var segment = new DiagnosticSegment { Initial = new() { World = new() { SceneName = "test" } } };
            recording.Segments.Add(segment);
            var visit = new DiagnosticStep { Sequence = 1 };
            visit.Trace.Add(new(1, "test", new(42, "OnScriptStart", 3, "ShowEntity", "action", "visited")));
            segment.Steps.Add(visit);
            var inspected = audit.InspectRecording(recording);
            Assert.Equal("graph-action", Assert.Single(inspected.Observations).Kind);
            Assert.DoesNotContain(inspected.Observations, o => o.Kind == "wire-enter");
            Assert.Equal("explicitly-hidden", inspected.FinalNpcs.Single(n => n.Id == 99).Eligibility);
            visit.OutgoingFramesBase64.Add(Frame(CmdId.ScObjectEnterView, new ScObjectEnterView
            {
                SceneName = "test", Detail = new() { NpcList = [new() { CommonInfo = new() { Id = 99, TemplateId = "npc-test" } }] }
            }));
            visit.OutgoingFramesBase64.Add(Frame(CmdId.ScObjectLeaveView, new ScObjectLeaveView
            { SceneName = "test", ObjList = [new() { ObjId = 99, ObjType = 256 }] }));
            inspected = audit.InspectRecording(recording);
            Assert.Single(inspected.Observations, o => o.Kind == "wire-enter" && o.NpcId == 99);
            Assert.Single(inspected.Observations, o => o.Kind == "wire-leave" && o.NpcId == 99);
            visit.OutgoingFramesBase64.Add("AA==");
            Assert.Contains(audit.InspectRecording(recording).Issues, i => i.Contains("Invalid frame", StringComparison.Ordinal));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void DecisionJournal_ExplainsDuplicateAndDeadSuppression_AndIsBounded()
    {
        var scene = Scene(); var interest = new SceneInterestManager();
        interest.InitializeScene(scene, "test", 1, new(), new());
        var enter = interest.RevealEntities(scene, [99]);
        interest.RecordNpcVisibilityDecision(scene, [99], true, "script42/node3", enter: enter);
        Assert.Equal("enter-prepared", interest.NpcVisibilityDecisions[^1].Outcome);
        enter = interest.RevealEntities(scene, [99]);
        interest.RecordNpcVisibilityDecision(scene, [99], true, "repeated", enter: enter);
        Assert.Equal("already-streamed-no-duplicate", interest.NpcVisibilityDecisions[^1].Outcome);
        interest.MarkEntityKilled(99);
        enter = interest.RevealEntities(scene, [99]);
        interest.RecordNpcVisibilityDecision(scene, [99], true, "after-kill", enter: enter);
        Assert.Equal("suppressed-dead", interest.NpcVisibilityDecisions[^1].Outcome);
        for (int i = 0; i < 300; i++) interest.RecordNpcVisibilityDecision(scene, [99], false, "bounded");
        Assert.Equal(256, interest.NpcVisibilityDecisions.Count);
        Assert.True(interest.NpcVisibilityDecisions[0].Sequence > 1);
    }

    [Fact]
    public void OriginalKatia_HasNoExplicitGraphPath_IsNotMislabelledAsAnExecutedHide()
    {
        string? root = AppContext.BaseDirectory;
        while (root != null && !Directory.Exists(Path.Combine(root, "assets", "config"))) root = Directory.GetParent(root)?.FullName;
        Assert.NotNull(root);
        var audit = NpcVisibilityAudit.Analyze(Path.Combine(root, "assets"), "map01_lv002");
        var katia = audit.Npcs.Single(n => n.Id == 20008);
        Assert.True(katia.DefaultHide);
        Assert.Empty(katia.ScriptActions);
        Assert.Contains("dlg_e1m6q1", katia.DialogHideActors);
        Assert.Empty(katia.PublicDialogs);
    }

    private static SceneData Scene()
    {
        var scene = new SceneData { SceneId = "test" };
        scene.Npcs.Add(new() { LevelLogicId = 99, EntityType = 256, EntityDataIdKey = "npc-test", DefaultHide = true });
        scene.RebuildIndexes(); return scene;
    }

    private static string Frame<T>(CmdId command, T packet)
    {
        using var head = new MemoryStream(); Serializer.Serialize(head, new CsHead { MsgId = (int)command, UpSeqId = 1 });
        using var body = new MemoryStream(); Serializer.Serialize(body, packet);
        return Convert.ToBase64String(new byte[] { (byte)head.Length, (byte)body.Length, (byte)(body.Length >> 8) }
            .Concat(head.ToArray()).Concat(body.ToArray()).ToArray());
    }
}

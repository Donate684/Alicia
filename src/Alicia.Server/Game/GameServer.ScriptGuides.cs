using System.Security.Cryptography;
using System.Text;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    private async Task AcceptScriptEventGuidesAsync(Stream stream, SceneInterestManager interest,
        CancellationToken ct, int? eventScriptId = null, string? eventName = null)
    {
        var scene = _levelData.GetScene(interest.CurrentScene);
        if (scene == null) return;
        foreach (var binding in _tables.Guides.ScriptEventTriggers)
        {
            if (binding.SceneId != interest.CurrentScene || string.IsNullOrEmpty(binding.GuideGroupId) ||
                interest.Missions.IsGuideGroupCompleted(binding.GuideGroupId) ||
                interest.LevelScripts.GetScriptState(interest.CurrentScene, binding.ScriptId) != LevelScriptState.Active) continue;
            var owner = scene.LevelScripts.SingleOrDefault(s => s.ScriptId == binding.ScriptId);
            if (owner?.EmbeddedActionMap == null || !string.Equals(binding.SourceGraphSha256,
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(owner.EmbeddedActionMap))), StringComparison.OrdinalIgnoreCase)) continue;
            if (eventScriptId.HasValue)
            {
                if (eventScriptId != binding.ScriptId || eventName != binding.EventName) continue;
            }
            else if (string.IsNullOrEmpty(binding.RecoveryProperty) ||
                interest.LevelScripts.GetProperty(binding.SceneId, binding.ScriptId, binding.RecoveryProperty)?.ValueBoolList.FirstOrDefault() != true) continue;
            // Real event or persisted source completion marker, never map presence.
            // The client owns the popup and GuideGroupComplete camera/input release.
            if (!interest.AcceptedGuideGroups.Add(binding.GuideGroupId)) continue;
            await SendPacketAsync(stream, CmdId.ScAcceptGuideGroup, Interlocked.Increment(ref _serverNotifySeqId),
                new ScAcceptGuideGroup { GuideGroupId = binding.GuideGroupId }, ct);
            OnLog?.Invoke("INFO", "Guide", $"Accepted {binding.GuideGroupId} from {binding.SceneId}/{binding.ScriptId}, recovery={!eventScriptId.HasValue}.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Alicia.Core.Server;

/// <summary>
/// Manages named snapshots (backups) of a player's save directory.
/// Layout: %APPDATA%\Alicia\backups\{uid}\{slotName}\{*.json}
/// Lives in Alicia.Core so both Alicia.Server (runtime flush/reload) and
/// Alicia.App (offline GUI management) can access it directly.
/// </summary>
public static class SaveBackupManager
{
    public const string MasterSlotName = "master";
    private static readonly System.Threading.AsyncLocal<string?> OverrideRoot = new();

    public static IDisposable UseIsolatedRoot(string path)
    {
        string? previous = OverrideRoot.Value;
        OverrideRoot.Value = Path.GetFullPath(path);
        return new SaveRootLease(() => OverrideRoot.Value = previous);
    }
    private sealed class SaveRootLease(Action restore) : IDisposable
    {
        public void Dispose() => restore();
    }

    private static readonly string[] SaveFiles =
    [
        "world.json",
        "inventory.json",
        "missions.json",
        "level_scripts.json",
        "wallet.json",
        "bitsets.json",
        "mail.json",
        "dungeons.json"
    ];

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    // ── Path helpers ─────────────────────────────────────────────────────────

    public static string GetAliciaDataDir() =>
        OverrideRoot.Value ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alicia");

    public static string GetSavesBaseDir() =>
        Path.Combine(GetAliciaDataDir(), "saves");

    public static string GetBackupsBaseDir() =>
        Path.Combine(GetAliciaDataDir(), "backups");

    public static string GetSaveDir(string uid) =>
        Path.Combine(GetSavesBaseDir(), SanitizeUid(uid));

    public static string GetBackupRootDir(string uid) =>
        Path.Combine(GetBackupsBaseDir(), SanitizeUid(uid));

    public static string SanitizeUid(string? uid)
    {
        if (string.IsNullOrWhiteSpace(uid))
            return "default";
        string s = string.Concat(uid.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-'));
        return string.IsNullOrWhiteSpace(s) ? "default" : s;
    }

    public static string SanitizeSlot(string? slot)
    {
        if (string.IsNullOrWhiteSpace(slot))
            return $"slot_{DateTime.Now:yyyyMMdd_HHmmss}";
        string s = string.Concat(slot.Where(c => char.IsLetterOrDigit(c) || c is '_' or '-' or ' '))
            .Trim()
            .Replace(' ', '_');
        return string.IsNullOrWhiteSpace(s) ? "backup" : s;
    }

    // ── Discovery ─────────────────────────────────────────────────────────────

    /// <summary>Lists all UIDs that have either live saves or backups on disk.</summary>
    public static List<string> ListAvailableUids()
    {
        var uids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string baseDir in new[] { GetSavesBaseDir(), GetBackupsBaseDir() })
        {
            if (!Directory.Exists(baseDir))
                continue;

            try
            {
                foreach (string dir in Directory.GetDirectories(baseDir))
                {
                    string name = Path.GetFileName(dir);
                    if (!string.IsNullOrWhiteSpace(name))
                        uids.Add(name);
                }
            }
            catch
            {
                // Ignore inaccessible directories
            }
        }

        if (uids.Count == 0)
            uids.Add("default");

        return uids.OrderBy(u => u, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Returns a short summary of the current live save on disk for display in the UI.</summary>
    public static string GetLiveSaveSummary(string uid)
    {
        string saveDir = GetSaveDir(uid);
        if (!Directory.Exists(saveDir))
            return $"UID '{SanitizeUid(uid)}': no live save files on disk yet.";

        var (sceneHint, posHint) = ReadWorldHints(saveDir);
        string missionHint = ReadMissionHint(saveDir);

        if (string.IsNullOrEmpty(sceneHint) && string.IsNullOrEmpty(missionHint))
            return $"UID '{SanitizeUid(uid)}': save folder exists (no scene/mission metadata yet).";

        string scenePart = string.IsNullOrEmpty(sceneHint) ? "?" : sceneHint;
        string posPart = string.IsNullOrEmpty(posHint) ? "" : $" @ ({posHint})";
        string missionPart = string.IsNullOrEmpty(missionHint) ? "" : $" | Mission: {missionHint}";
        return $"UID '{SanitizeUid(uid)}' — {scenePart}{posPart}{missionPart}";
    }

    // ── Backup / Restore / Delete / List ──────────────────────────────────────

    /// <summary>Creates (or overwrites) a named snapshot of all live save files for a player.</summary>
    public static string CreateBackup(string uid, string slotName)
    {
        try
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string srcDir = GetSaveDir(safeUid);
            string dstDir = Path.Combine(GetBackupRootDir(safeUid), slot);

            if (!Directory.Exists(srcDir) || Directory.GetFiles(srcDir, "*.json").Length == 0)
                return $"No save data found for UID '{safeUid}'. Log into the game first to generate a save.";

            Directory.CreateDirectory(dstDir);

            var (sceneHint, posHint) = ReadWorldHints(srcDir);
            string missionHint = ReadMissionHint(srcDir);

            var meta = new BackupSlotInfo
            {
                Uid = safeUid,
                SlotName = slot,
                Label = string.IsNullOrWhiteSpace(slotName) ? slot : slotName.Trim(),
                SceneHint = sceneHint,
                PositionHint = posHint,
                MissionHint = missionHint,
                CreatedAt = DateTimeOffset.Now
            };

            int copied = 0;
            foreach (string file in SaveFiles)
            {
                string src = Path.Combine(srcDir, file);
                string dst = Path.Combine(dstDir, file);
                if (File.Exists(src))
                {
                    File.Copy(src, dst, overwrite: true);
                    copied++;
                }
                else if (File.Exists(dst)) File.Delete(dst); // Overwritten slot must retain current absence too.
            }

            // Copy any extra json files (except metadata) for future-proofing
            foreach (string src in Directory.GetFiles(srcDir, "*.json"))
            {
                string fileName = Path.GetFileName(src);
                if (SaveFiles.Contains(fileName, StringComparer.OrdinalIgnoreCase))
                    continue;
                File.Copy(src, Path.Combine(dstDir, fileName), overwrite: true);
                copied++;
            }

            string metaPath = Path.Combine(dstDir, "backup_meta.json");
            string metaTmp = metaPath + ".tmp";
            File.WriteAllBytes(metaTmp, JsonSerializer.SerializeToUtf8Bytes(meta, JsonOptions));
            File.Move(metaTmp, metaPath, overwrite: true);

            string details = string.IsNullOrEmpty(missionHint)
                ? $"scene='{sceneHint}'"
                : $"scene='{sceneHint}', mission='{missionHint}'";
            return $"Backup '{slot}' saved ({copied} file(s), {details}).";
        }
        catch (Exception ex)
        {
            return $"ERROR: Backup failed: {ex.Message}";
        }
    }

    /// <summary>Restores a named snapshot over the player's live save files.</summary>
    public static string RestoreBackup(string uid, string slotName)
    {
        try
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string srcDir = Path.Combine(GetBackupRootDir(safeUid), slot);

            if (!Directory.Exists(srcDir))
                return $"ERROR: Backup slot '{slot}' not found for UID '{safeUid}'.";

            string dstDir = GetSaveDir(safeUid);
            Directory.CreateDirectory(dstDir);

            // Clear files that did not exist in the snapshot so stale level_scripts/missions don't leak
            foreach (string file in SaveFiles)
            {
                string src = Path.Combine(srcDir, file);
                string dst = Path.Combine(dstDir, file);
                if (!File.Exists(src) && File.Exists(dst))
                    File.Delete(dst);
            }

            int restored = 0;
            foreach (string src in Directory.GetFiles(srcDir, "*.json"))
            {
                string fileName = Path.GetFileName(src);
                if (string.Equals(fileName, "backup_meta.json", StringComparison.OrdinalIgnoreCase))
                    continue;

                string dst = Path.Combine(dstDir, fileName);
                string tmp = dst + ".restore.tmp";
                File.Copy(src, tmp, overwrite: true);
                File.Move(tmp, dst, overwrite: true);
                restored++;
            }

            return $"Backup '{slot}' restored ({restored} file(s) for UID '{safeUid}').";
        }
        catch (Exception ex)
        {
            return $"ERROR: Restore failed: {ex.Message}";
        }
    }

    /// <summary>Deletes a named snapshot.</summary>
    public static string DeleteBackup(string uid, string slotName)
    {
        try
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string dir = Path.Combine(GetBackupRootDir(safeUid), slot);

            if (!Directory.Exists(dir))
                return $"ERROR: Backup slot '{slot}' not found.";

            Directory.Delete(dir, recursive: true);
            return $"Backup '{slot}' deleted.";
        }
        catch (Exception ex)
        {
            return $"ERROR: Delete failed: {ex.Message}";
        }
    }

    /// <summary>Returns metadata for all backup slots of a player (master pinned first, then newest first).</summary>
    public static List<BackupSlotInfo> ListBackups(string uid)
    {
        var result = new List<BackupSlotInfo>();
        try
        {
            string root = GetBackupRootDir(uid);
            if (!Directory.Exists(root))
                return result;

            foreach (string slotDir in Directory.GetDirectories(root))
            {
                string slotName = Path.GetFileName(slotDir);
                string metaPath = Path.Combine(slotDir, "backup_meta.json");
                BackupSlotInfo? meta = null;

                if (File.Exists(metaPath))
                {
                    try
                    {
                        meta = JsonSerializer.Deserialize<BackupSlotInfo>(File.ReadAllText(metaPath), JsonOptions);
                    }
                    catch
                    {
                        // Fall back to reconstructing from folder
                    }
                }

                if (meta == null)
                {
                    var (sceneHint, posHint) = ReadWorldHints(slotDir);
                    string missionHint = ReadMissionHint(slotDir);
                    meta = new BackupSlotInfo
                    {
                        Uid = SanitizeUid(uid),
                        SlotName = slotName,
                        Label = slotName,
                        SceneHint = sceneHint,
                        PositionHint = posHint,
                        MissionHint = missionHint,
                        CreatedAt = Directory.GetLastWriteTime(slotDir)
                    };
                }

                meta.AgeText = FormatAge(meta.CreatedAt);
                result.Add(meta);
            }
        }
        catch
        {
            // Return partial list
        }

        result.Sort((a, b) =>
        {
            bool aMaster = string.Equals(a.SlotName, MasterSlotName, StringComparison.OrdinalIgnoreCase);
            bool bMaster = string.Equals(b.SlotName, MasterSlotName, StringComparison.OrdinalIgnoreCase);
            if (aMaster != bMaster) return aMaster ? -1 : 1;
            return b.CreatedAt.CompareTo(a.CreatedAt);
        });
        return result;
    }

    // ── Metadata Extraction Helpers ───────────────────────────────────────────

    private static (string Scene, string Pos) ReadWorldHints(string dir)
    {
        string worldPath = Path.Combine(dir, "world.json");
        if (!File.Exists(worldPath))
            return (string.Empty, string.Empty);

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(worldPath));
            var root = doc.RootElement;
            string scene = root.TryGetProperty("SceneName", out var sEl) ? sEl.GetString() ?? string.Empty : string.Empty;

            string pos = string.Empty;
            if (root.TryGetProperty("PosX", out var xEl) &&
                root.TryGetProperty("PosY", out var yEl) &&
                root.TryGetProperty("PosZ", out var zEl))
            {
                pos = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:F1}, {1:F1}, {2:F1}",
                    xEl.GetDouble(), yEl.GetDouble(), zEl.GetDouble());
            }

            return (scene, pos);
        }
        catch
        {
            return (string.Empty, string.Empty);
        }
    }

    private static string ReadMissionHint(string dir)
    {
        string missionsPath = Path.Combine(dir, "missions.json");
        if (!File.Exists(missionsPath))
            return string.Empty;

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(missionsPath));
            var root = doc.RootElement;
            string trackId = root.TryGetProperty("TrackMissionId", out var tEl) ? tEl.GetString() ?? string.Empty : string.Empty;

            if (root.TryGetProperty("Quests", out var questsEl) && questsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var q in questsEl.EnumerateArray())
                {
                    if (q.TryGetProperty("QuestState", out var stEl) && stEl.GetInt32() == 2 && // Processing
                        q.TryGetProperty("QuestId", out var idEl))
                    {
                        string? qid = idEl.GetString();
                        if (!string.IsNullOrEmpty(qid) && (string.IsNullOrEmpty(trackId) || qid.StartsWith(trackId, StringComparison.OrdinalIgnoreCase)))
                            return qid;
                    }
                }
            }

            return trackId;
        }
        catch
        {
            return string.Empty;
        }
    }

    public static string FormatAge(DateTimeOffset createdAt)
    {
        var diff = DateTimeOffset.Now - createdAt;
        if (diff.TotalSeconds < 60) return $"{Math.Max(0, (int)diff.TotalSeconds)}s ago";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m ago";
        if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h ago";
        return $"{(int)diff.TotalDays}d ago";
    }
}

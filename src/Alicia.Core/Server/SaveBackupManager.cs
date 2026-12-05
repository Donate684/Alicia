using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Alicia.Core.Server;

/// <summary>
/// Manages named snapshots (backups) of a player's save directory.
/// Layout: %APPDATA%\Alicia\backups\{uid}\{slotName}\profile.alice
/// Lives in Alicia.Core so both Alicia.Server (runtime flush/reload) and
/// Alicia.App (offline GUI management) can access it directly.
/// </summary>
public static partial class SaveBackupManager
{
    private static readonly System.Threading.AsyncLocal<string?> OverrideRoot = new();
    private static string? _defaultDataDir;

    public static void SetDefaultDataDir(string? path) =>
        _defaultDataDir = string.IsNullOrWhiteSpace(path) ? null : Path.GetFullPath(path);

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
        OverrideRoot.Value ?? _defaultDataDir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alicia");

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

        SaveArchive? archive;
        try { archive = SaveArchive.ReadDirectory(saveDir); }
        catch (Exception ex) { return $"UID '{SanitizeUid(uid)}': {ex.Message}"; }
        var (sceneHint, posHint) = ReadWorldHints(saveDir, archive);
        string missionHint = ReadMissionHint(saveDir, archive);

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
        return RunSlotOperation("Backup", () =>
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            if (IsAutoSlotName(slot))
                return "ERROR: Names starting with auto_ are reserved for checkpoints.";
            string root = GetBackupRootDir(safeUid);
            lock (SaveArchive.Gate(root))
            {
                string target = Path.Combine(root, slot);
                var old = ReadSlot(target, safeUid);
                if (old?.IsPinned == true)
                    return $"ERROR: Backup '{slot}' is protected.";
                string source = GetSaveDir(safeUid);
                var archive = SaveArchive.ReadDirectory(source);
                if (archive == null && !SaveFiles.Any(name => File.Exists(Path.Combine(source, name))))
                    return $"No save data found for UID '{safeUid}'. Log into the game first to generate a save.";
                var snapshot = archive ?? new SaveArchive { Domains = ReadLegacyDomains(source) };
                var meta = BuildSlotInfo(snapshot, safeUid, slot, slotName, old?.Note);
                new SaveArchive { Domains = snapshot.Domains, Slot = meta }.WriteDirectory(target, overwrite: old != null);
                return $"Backup '{slot}' saved (scene='{meta.SceneHint}').";
            }
        });
    }

    /// <summary>Restores a named snapshot over the player's live save files.</summary>
    public static string RestoreBackup(string uid, string slotName) => RestoreBackup(uid, slotName, null);

    public static string RestoreBackup(string uid, string slotName, Action<Dictionary<string, JsonElement>>? validate)
    {
        try
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string srcDir = Path.Combine(GetBackupRootDir(safeUid), slot);

            if (!Directory.Exists(srcDir))
                return $"ERROR: Backup slot '{slot}' not found for UID '{safeUid}'.";

            string dstDir = GetSaveDir(safeUid);
            var archive = SaveArchive.ReadDirectory(srcDir);
            var domains = archive?.Domains ?? ReadLegacyDomains(srcDir);
            validate?.Invoke(domains);
            lock (SaveArchive.Gate(dstDir))
                new SaveArchive { Domains = domains }.WriteDirectory(dstDir);
            return $"Backup '{slot}' restored (1 file for UID '{safeUid}').";
        }
        catch (Exception ex)
        {
            return $"ERROR: Restore failed: {ex.Message}";
        }
    }

    private static Dictionary<string, JsonElement> ReadLegacyDomains(string directory)
    {
        var domains = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (string name in SaveFiles)
        {
            string path = Path.Combine(directory, name);
            if (!File.Exists(path)) continue;
            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    throw new InvalidDataException("Expected a JSON object.");
                domains.Add(name, document.RootElement.Clone());
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Failed to read '{name}': {ex.Message}", ex);
            }
        }
        if (domains.Count == 0)
            throw new InvalidDataException("The backup contains no saved domains.");
        return domains;
    }

    /// <summary>Deletes a named snapshot.</summary>
    public static string DeleteBackup(string uid, string slotName)
    {
        try
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string root = GetBackupRootDir(safeUid);
            string dir = Path.GetFullPath(Path.Combine(root, slot));
            if (!string.Equals(Path.GetDirectoryName(dir), Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase))
                return "ERROR: Invalid backup path.";
            lock (SaveArchive.Gate(root))
            {
                var metadata = ReadSlot(dir, safeUid);
                if (metadata == null)
                    return $"ERROR: Backup slot '{slot}' not found.";
                if (metadata.IsPinned)
                    return $"ERROR: Backup '{slot}' is protected.";
                if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0)
                    return "ERROR: Backup links cannot be deleted through the save manager.";
                Directory.Delete(dir, recursive: true);
                return $"Backup '{slot}' deleted.";
            }
        }
        catch (Exception ex)
        {
            return $"ERROR: Delete failed: {ex.Message}";
        }
    }

    /// <summary>Lists pinned backups first, then sorts by newest within each group.</summary>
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
                if (ReadSlot(slotDir, SanitizeUid(uid)) is not { } meta)
                    continue;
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
            if (a.IsPinned != b.IsPinned) return a.IsPinned ? -1 : 1;
            return b.CreatedAt.CompareTo(a.CreatedAt);
        });
        return result;
    }

    // ── Metadata Extraction Helpers ───────────────────────────────────────────

    private static (string Scene, string Pos) ReadWorldHints(string dir, SaveArchive? archive)
    {
        try
        {
            using var doc = archive == null ? JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "world.json"))) : null;
            var root = doc?.RootElement ?? archive!.Domains.GetValueOrDefault("world.json");
            if (root.ValueKind != JsonValueKind.Object) return (string.Empty, string.Empty);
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

    private static string ReadMissionHint(string dir, SaveArchive? archive)
    {
        try
        {
            using var doc = archive == null ? JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "missions.json"))) : null;
            var root = doc?.RootElement ?? archive!.Domains.GetValueOrDefault("missions.json");
            if (root.ValueKind != JsonValueKind.Object) return string.Empty;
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

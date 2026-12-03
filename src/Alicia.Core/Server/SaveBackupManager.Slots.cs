using System.Text.Json;

namespace Alicia.Core.Server;

public static partial class SaveBackupManager
{
    public const int AutoSlotCount = 5;
    private const int MaxNoteLength = 500;
    private const string AutoPrefix = "auto_";

    private static bool IsAutoSlotName(string slot) => slot.StartsWith(AutoPrefix, StringComparison.OrdinalIgnoreCase);

    private static BackupSlotKind GetSlotKind(string name) =>
        IsAutoSlotName(name) ? BackupSlotKind.Auto : BackupSlotKind.Manual;

    private static BackupSlotInfo? ReadSlot(string directory, string uid)
    {
        if (!Directory.Exists(directory)) return null;
        string slot = Path.GetFileName(directory);
        SaveArchive? archive = null;
        BackupSlotInfo? meta = null;
        bool invalid = false;
        try
        {
            archive = SaveArchive.ReadDirectory(directory);
            string legacy = Path.Combine(directory, "backup_meta.json");
            if (archive == null && File.Exists(legacy))
                meta = JsonSerializer.Deserialize<BackupSlotInfo>(File.ReadAllText(legacy), JsonOptions);
        }
        catch (Exception)
        {
            invalid = true;
        }
        meta = archive?.Slot ?? meta;
        if (meta == null)
        {
            var hints = ReadWorldHints(directory, archive);
            meta = new BackupSlotInfo
            {
                Label = slot,
                SceneHint = invalid ? "Unreadable backup" : hints.Scene,
                PositionHint = hints.Pos,
                MissionHint = ReadMissionHint(directory, archive),
                CreatedAt = Directory.GetLastWriteTimeUtc(directory)
            };
        }
        meta.SlotName = slot;
        meta.Uid = uid;
        meta.Kind = GetSlotKind(slot);
        // A damaged slot may have been pinned. Fail closed when its metadata is unavailable.
        meta.IsPinned |= invalid;
        return meta;
    }

    private static BackupSlotInfo BuildSlotInfo(SaveArchive snapshot, string uid, string slot, string label, string? note)
    {
        var (scene, position) = ReadWorldHints("", snapshot);
        return new BackupSlotInfo
        {
            Uid = uid, SlotName = slot, Label = string.IsNullOrWhiteSpace(label) ? slot : label.Trim(),
            Note = note ?? string.Empty, Kind = GetSlotKind(slot),
            SceneHint = scene, PositionHint = position, MissionHint = ReadMissionHint("", snapshot),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public static string WriteAutomaticBackup(string uid, byte[] committedSnapshot, string note) =>
        RunSlotOperation("Automatic backup", () => WriteAutomaticBackup(uid, SaveArchive.ReadSnapshot(committedSnapshot), note));

    private static string WriteAutomaticBackup(string uid, SaveArchive snapshot, string note)
    {
        return RunSlotOperation("Automatic backup", () =>
        {
            string safeUid = SanitizeUid(uid);
            string root = GetBackupRootDir(safeUid);
            lock (SaveArchive.Gate(root))
            {
                var target = Enumerable.Range(1, AutoSlotCount)
                    .Select(number => Path.Combine(root, $"{AutoPrefix}{number:D2}"))
                    .Select(dir => (Directory: dir, Info: ReadSlot(dir, safeUid)))
                    .Where(slot => slot.Info?.IsPinned != true)
                    .OrderBy(slot => slot.Info?.CreatedAt ?? DateTimeOffset.MinValue)
                    .FirstOrDefault();
                if (target.Directory == null)
                    return "Automatic checkpoint skipped because all reserve slots are protected.";
                string slot = Path.GetFileName(target.Directory);
                var meta = BuildSlotInfo(snapshot, safeUid, slot, slot, NormalizeNote(note));
                new SaveArchive { Domains = snapshot.Domains, Slot = meta }.WriteDirectory(target.Directory);
                return $"Automatic checkpoint '{slot}' saved.";
            }
        });
    }

    public static string UpdateBackupDetails(string uid, string slotName, string? note, bool pinned)
    {
        return RunSlotOperation("Backup details", () =>
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string root = GetBackupRootDir(safeUid);
            string directory = Path.Combine(root, slot);
            lock (SaveArchive.Gate(root))
            {
                var meta = ReadSlot(directory, safeUid);
                if (meta == null)
                    return $"ERROR: Backup slot '{slot}' not found.";
                var snapshot = SaveArchive.ReadDirectory(directory);
                var domains = snapshot?.Domains ?? ReadLegacyDomains(directory);
                meta.Note = NormalizeNote(note);
                meta.IsPinned = pinned;
                new SaveArchive { Domains = domains, Slot = meta }.WriteDirectory(directory);
                return $"Backup '{slot}' updated.";
            }
        });
    }

    public static string ExportBackup(string uid, string slotName, string destination)
    {
        return RunSlotOperation("Export", () =>
        {
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            string root = GetBackupRootDir(safeUid);
            var directory = Path.Combine(root, slot);
            string target = Path.GetFullPath(destination);
            if (!string.Equals(Path.GetExtension(target), ".alice", StringComparison.OrdinalIgnoreCase) ||
                IsUnderDirectory(target, GetSavesBaseDir()) || IsUnderDirectory(target, GetBackupsBaseDir()))
                return "ERROR: Select a .alice file outside the active save and backup folders.";
            lock (SaveArchive.Gate(root))
            {
                var meta = ReadSlot(directory, safeUid);
                if (meta == null)
                    return $"ERROR: Backup slot '{slot}' not found.";
                var snapshot = SaveArchive.ReadDirectory(directory);
                new SaveArchive { Domains = snapshot?.Domains ?? ReadLegacyDomains(directory), Slot = meta }.WriteFile(target);
                return $"Backup '{slot}' exported.";
            }
        });
    }

    public static string ImportBackup(string uid, string slotName, string source)
    {
        return RunSlotOperation("Import", () =>
        {
            var snapshot = SaveArchive.ReadFile(source);
            if (!snapshot.Domains.ContainsKey("world.json"))
                return "ERROR: The archive has no world state.";
            string safeUid = SanitizeUid(uid);
            string slot = SanitizeSlot(slotName);
            if (IsAutoSlotName(slot))
                return "ERROR: Import requires a new manual slot name.";
            string root = GetBackupRootDir(safeUid);
            string target = Path.Combine(root, slot);
            lock (SaveArchive.Gate(root))
            {
                if (Directory.Exists(target))
                    return $"ERROR: A backup named '{slot}' already exists.";
                var meta = BuildSlotInfo(snapshot, safeUid, slot, slotName, NormalizeNote(snapshot.Slot?.Note));
                new SaveArchive { Domains = snapshot.Domains, Slot = meta }.WriteDirectory(target, overwrite: false);
                return $"Backup imported into '{slot}'.";
            }
        });
    }

    private static string NormalizeNote(string? note)
    {
        string normalized = note?.Trim() ?? string.Empty;
        return normalized.Length <= MaxNoteLength ? normalized : throw new InvalidDataException("Notes may contain up to 500 characters.");
    }

    private static bool IsUnderDirectory(string path, string directory) =>
        path.StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory)) + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase);

    private static string RunSlotOperation(string operation, Func<string> action)
    {
        try { return action(); }
        catch (Exception ex) { return $"ERROR: {operation} failed: {ex.Message}"; }
    }
}

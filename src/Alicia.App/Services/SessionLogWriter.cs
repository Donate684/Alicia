using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Alicia.Core.Network;

namespace Alicia.App.Services;

/// <summary>
/// Persists clean rolling session logs (%APPDATA%\Alicia\logs\latest.log and packets_detail.log)
/// with Ping/Move spam filtered out and previous-session rotation.
/// </summary>
public sealed class SessionLogWriter
{
    private readonly Lock _lock = new();
    private readonly string _logDir;
    private readonly string _latestPath;
    private readonly string _detailPath;

    public string LogDirectory => _logDir;
    public string StateDumpPath => Path.Combine(_logDir, "state_dump.json");

    public SessionLogWriter()
    {
        _logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Alicia",
            "logs");
        _latestPath = Path.Combine(_logDir, "latest.log");
        _detailPath = Path.Combine(_logDir, "packets_detail.log");

        try
        {
            Directory.CreateDirectory(_logDir);
            RotateIfExists(_latestPath, Path.Combine(_logDir, "prev.log"));
            RotateIfExists(_detailPath, Path.Combine(_logDir, "packets_detail.prev.log"));

            string banner = $"=== Alicia Session Log ({DateTime.Now:yyyy-MM-dd HH:mm:ss}) ==={Environment.NewLine}";
            File.WriteAllText(_latestPath, banner, Encoding.UTF8);
            File.WriteAllText(_detailPath, banner, Encoding.UTF8);
        }
        catch
        {
            // Ignore filesystem failures so UI logging never breaks.
        }
    }

    public void WriteLog(string time, string level, string source, string message)
    {
        AppendLine(_latestPath, $"[{time}] [{level}] [{source}] {message}");
    }

    public void WritePacket(PacketSniffItem item)
    {
        if (CmdIdHelper.IsNoiseCommand(item.Direction, item.CmdId))
            return;

        string t = item.Timestamp.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        string baseLine = $"[PKT] [{t}] {item.Direction,-3} {item.CmdId,3} {item.CmdName,-34} Seq={item.SeqId} Size={item.BodyLength}B Hex=[{item.HexPreview}] {item.Summary}";
        AppendLine(_latestPath, baseLine);

        string detailPart = string.IsNullOrEmpty(item.Detail) ? item.Summary : item.Detail;
        AppendLine(_detailPath, $"[{t}] {item.Direction,-3} {item.CmdId,3} {item.CmdName,-34} Seq={item.SeqId} Size={item.BodyLength}B | {detailPart}");
    }

    public void OpenLogsFolder()
    {
        try
        {
            Directory.CreateDirectory(_logDir);
            Process.Start(new ProcessStartInfo
            {
                FileName = _logDir,
                UseShellExecute = true
            });
        }
        catch
        {
            // Ignore shell launch errors.
        }
    }

    private static void RotateIfExists(string currentPath, string prevPath)
    {
        if (!File.Exists(currentPath)) return;
        if (new FileInfo(currentPath).Length < 80) return;
        File.Copy(currentPath, prevPath, overwrite: true);
    }

    private void AppendLine(string path, string line)
    {
        lock (_lock)
        {
            try
            {
                File.AppendAllText(path, line + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
                // Non-fatal.
            }
        }
    }
}

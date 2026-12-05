using System;
using System.IO;
using System.Text.Json;
using Alicia.Core.Server;
using Avalonia;
using Avalonia.Controls;

namespace Alicia.App.Services;

public class WindowStateModel
{
    public double Width { get; set; } = 760;
    public double Height { get; set; } = 470;
    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;
    public bool IsMaximized { get; set; }
}

public static class WindowStateManager
{
#if ALICIA_PUBLIC
    private static string SettingsFilePath => Path.Combine(SaveBackupManager.GetAliciaDataDir(), "window_state.json");
#else
    private static readonly string SettingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "window_state.json");
#endif

    public static void Load(Window window)
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                return;
            }

            string json = File.ReadAllText(SettingsFilePath);
            var state = JsonSerializer.Deserialize<WindowStateModel>(json);
            if (state == null)
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                return;
            }

            if (state.Width >= window.MinWidth) window.Width = state.Width;
            if (state.Height >= window.MinHeight) window.Height = state.Height;

            if (state.X >= 0 && state.Y >= 0)
            {
                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Position = new PixelPoint(state.X, state.Y);
            }
            else
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            if (state.IsMaximized)
            {
                window.WindowState = WindowState.Maximized;
            }
        }
        catch
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
    }

    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    public static void Save(Window window)
    {
        try
        {
            if (window.WindowState == WindowState.Minimized) return;

            WindowStateModel state;
            if (File.Exists(SettingsFilePath))
            {
                try { state = JsonSerializer.Deserialize<WindowStateModel>(File.ReadAllText(SettingsFilePath)) ?? new WindowStateModel(); }
                catch { state = new WindowStateModel(); }
            }
            else
            {
                state = new WindowStateModel();
            }

            if (window.WindowState == WindowState.Maximized)
            {
                state.IsMaximized = true;
            }
            else
            {
                state.IsMaximized = false;
                if (window.Bounds.Width >= window.MinWidth) state.Width = window.Bounds.Width;
                if (window.Bounds.Height >= window.MinHeight) state.Height = window.Bounds.Height;
                state.X = window.Position.X;
                state.Y = window.Position.Y;
            }

            string json = JsonSerializer.Serialize(state, SerializerOptions);
            string? dir = Path.GetDirectoryName(SettingsFilePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(SettingsFilePath, json);
        }
        catch
        {
            // Ignore persistence errors on exit
        }
    }
}

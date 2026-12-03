using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using Alicia.App.Helpers;
using Alicia.App.Services;
using Alicia.App.ViewModels;

namespace Alicia.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        WindowStateManager.Load(this);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        WindowStateManager.Save(this);
        base.OnClosing(e);
    }

    private void OnTitleBarPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnNavTabClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { Tag: string tagStr } && int.TryParse(tagStr, out int index))
        {
            if (DataContext is MainWindowViewModel vm)
            {
                vm.SelectedTabIndex = index;
            }
        }
    }

    private static readonly FilePickerFileType AliciaSaveFile = new("Alicia save") { Patterns = ["*.alice"] };

    private async void OnImportSaveClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm) return;
        string uid = vm.SaveManager.SelectedUid;
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Import Alicia backup", AllowMultiple = false, FileTypeFilter = [AliciaSaveFile]
            });
            if (files.Count == 0) return;
            var path = files[0].TryGetLocalPath();
            if (path == null) vm.SaveManager.ReportPickerError("Choose a local .alice file.");
            else await vm.SaveManager.ImportSlotAsync(uid, path);
        }
        catch (Exception ex) { vm.SaveManager.ReportPickerError(ex.Message); }
    }

    private async void OnExportSaveClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm || vm.SaveManager.SelectedSlot is not { } slot) return;
        string uid = vm.SaveManager.SelectedUid;
        try
        {
            var output = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Export Alicia backup", SuggestedFileName = $"{slot.SlotName}.alice",
                DefaultExtension = "alice", FileTypeChoices = [AliciaSaveFile], ShowOverwritePrompt = true
            });
            if (output == null) return;
            var path = output.TryGetLocalPath();
            if (path == null) vm.SaveManager.ReportPickerError("Choose a local export destination.");
            else await vm.SaveManager.ExportSlotAsync(uid, slot.SlotName, path);
        }
        catch (Exception ex) { vm.SaveManager.ReportPickerError(ex.Message); }
    }

    private async void OnCopyLogLineClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem { DataContext: LogItemViewModel item })
        {
            await ClipboardHelper.CopyTextAsync($"[{item.Time}] [{item.Level}] [{item.Source}] {item.Message}");
        }
    }

    private async void OnCopyAllLogsClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            await vm.CopyAllLogsCommand.ExecuteAsync(null);
        }
    }

    private async void OnCopyPacketDetailsClicked(object? sender, RoutedEventArgs e)
    {
        var item = (sender as MenuItem)?.DataContext as PacketSniffViewModel ?? (PacketDataGrid.SelectedItem as PacketSniffViewModel);
        if (item != null)
        {
            string extra = string.IsNullOrEmpty(item.Detail) ? string.Empty : $"\nDetail: {item.Detail}";
            await ClipboardHelper.CopyTextAsync($"[{item.Time}] {item.Dir} | Cmd: {item.CmdName} ({item.CmdId}) | Seq: {item.SeqId} | Size: {item.Size}B\nHex: {item.Hex}\nSummary: {item.Summary}{extra}");
        }
    }

    private async void OnCopyPacketHexClicked(object? sender, RoutedEventArgs e)
    {
        var item = (sender as MenuItem)?.DataContext as PacketSniffViewModel ?? (PacketDataGrid.SelectedItem as PacketSniffViewModel);
        if (item != null)
        {
            await ClipboardHelper.CopyTextAsync(item.Hex);
        }
    }

    private async void OnCopyPacketNameClicked(object? sender, RoutedEventArgs e)
    {
        var item = (sender as MenuItem)?.DataContext as PacketSniffViewModel ?? (PacketDataGrid.SelectedItem as PacketSniffViewModel);
        if (item != null)
        {
            await ClipboardHelper.CopyTextAsync(item.CmdName);
        }
    }

    private async void OnCopyAllPacketsClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            await vm.CopyAllPacketsCommand.ExecuteAsync(null);
        }
    }
}

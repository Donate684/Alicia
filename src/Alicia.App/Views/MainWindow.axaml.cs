using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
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

    private async void OnAdvanceWorldDayClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm || !vm.IsServerRunning) return;
        var dialog = new Window
        {
            Title = "Новый игровой день", Width = 420, SizeToContent = SizeToContent.Height,
            CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var message = new TextBlock
        {
            Text = "Восстановить возобновляемые руды, растения и обычных противников, а также обновить доступную доску заданий? Сюжетный прогресс, постройки и одноразовые находки сохранятся.",
            TextWrapping = TextWrapping.Wrap
        };
        var cancel = new Button { Content = "Отмена", IsCancel = true };
        var confirm = new Button { Content = "Начать новый день" };
        confirm.Classes.Add("AccentButton");
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8, Children = { cancel, confirm }
        };
        dialog.Content = new StackPanel { Margin = new Thickness(20), Spacing = 16, Children = { message, buttons } };
        cancel.Click += (_, _) => dialog.Close();
        confirm.Click += async (_, _) =>
        {
            confirm.IsEnabled = false;
            cancel.IsEnabled = false;
            var submit = Guid.NewGuid();
            message.Text = "Сохраняю новый игровой день…";
            message.Text = await vm.AdvanceWorldDayAsync(submit);
            confirm.IsVisible = false;
            cancel.Content = "Закрыть";
            cancel.IsEnabled = true;
        };
        await dialog.ShowDialog(this);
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

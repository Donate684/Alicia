using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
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

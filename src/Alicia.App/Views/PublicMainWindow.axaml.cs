using System;
using Alicia.App.Services;
using Alicia.App.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace Alicia.App.Views;

public partial class PublicMainWindow : Window
{
    private static readonly FilePickerFileType AliciaSaveFile = new("Alicia save") { Patterns = ["*.alice"] };

    public PublicMainWindow()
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
            BeginMoveDrag(e);
    }

    private void OnNavTabClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { Tag: string tagStr } &&
            int.TryParse(tagStr, out int index) &&
            DataContext is PublicMainWindowViewModel vm)
        {
            vm.SelectedTabIndex = index;
        }
    }

    private async void OnBrowseClientFolderClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PublicMainWindowViewModel vm)
            return;

        try
        {
            var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = vm.Text.SelectGameFolderDialogTitle,
                AllowMultiple = false
            });
            if (folders.Count == 0)
                return;

            var path = folders[0].TryGetLocalPath();
            if (!string.IsNullOrWhiteSpace(path))
                await vm.ApplySelectedClientFolderAsync(path);
        }
        catch (Exception ex)
        {
            vm.NoticeMessage = ex.Message;
        }
    }

    private async void OnAdvanceWorldDayClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PublicMainWindowViewModel vm || !vm.IsServerRunning)
            return;

        var text = vm.Text;
        var dialog = new Window
        {
            Title = text.WorldDayDialogTitle,
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var message = new TextBlock
        {
            Text = text.WorldDayDialogPrompt,
            TextWrapping = TextWrapping.Wrap
        };
        var cancel = new Button { Content = text.Cancel, IsCancel = true };
        var confirm = new Button { Content = text.ConfirmNewDay };
        confirm.Classes.Add("Primary");
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8,
            Children = { cancel, confirm }
        };
        dialog.Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 16,
            Children = { message, buttons }
        };
        cancel.Click += (_, _) => dialog.Close();
        confirm.Click += async (_, _) =>
        {
            confirm.IsEnabled = false;
            cancel.IsEnabled = false;
            var submit = Guid.NewGuid();
            message.Text = text.SavingNewDay;
            message.Text = await vm.AdvanceWorldDayAsync(submit);
            confirm.IsVisible = false;
            cancel.Content = text.Close;
            cancel.IsEnabled = true;
        };
        await dialog.ShowDialog(this);
    }

    private async void OnImportSaveClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PublicMainWindowViewModel vm)
            return;

        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = vm.Text.ImportDialogTitle,
                AllowMultiple = false,
                FileTypeFilter = [AliciaSaveFile]
            });
            if (files.Count == 0)
                return;

            var path = files[0].TryGetLocalPath();
            if (path == null)
                vm.SaveManager.ReportPickerError(vm.Text.ImportPathError);
            else
                await vm.SaveManager.ImportSlotAsync(path);
        }
        catch (Exception ex)
        {
            vm.SaveManager.ReportPickerError(ex.Message);
        }
    }

    private async void OnExportSaveClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PublicMainWindowViewModel vm || vm.SaveManager.SelectedSlot is not { } slot)
            return;

        try
        {
            var output = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = vm.Text.ExportDialogTitle,
                SuggestedFileName = $"{slot.SlotName}.alice",
                DefaultExtension = "alice",
                FileTypeChoices = [AliciaSaveFile],
                ShowOverwritePrompt = true
            });
            if (output == null)
                return;

            var path = output.TryGetLocalPath();
            if (path == null)
                vm.SaveManager.ReportPickerError(vm.Text.ExportPathError);
            else
                await vm.SaveManager.ExportSlotAsync(slot.SlotName, path);
        }
        catch (Exception ex)
        {
            vm.SaveManager.ReportPickerError(ex.Message);
        }
    }
}

using Avalonia.Controls;
using Avalonia.Interactivity;
using Alicia.App.ViewModels;
using System.Linq;

namespace Alicia.App.Views;

public partial class LocalizationView : UserControl
{
    public LocalizationView() => InitializeComponent();

    private async void OnCopySelection(object? sender, RoutedEventArgs args)
    {
        if (DataContext is LocalizationViewModel model)
            await model.CopySelectionAsync(TranslationRowsGrid.SelectedItems.OfType<LocalizationLineViewModel>()
                .OrderBy(line => model.Lines.IndexOf(line)).ToList());
    }

    private async void OnMarkNotRequired(object? sender, RoutedEventArgs args)
    {
        if (DataContext is LocalizationViewModel model)
            await model.SetNotRequiredAsync(TranslationRowsGrid.SelectedItems.OfType<LocalizationLineViewModel>().ToList(), true);
    }

    private async void OnClearNotRequired(object? sender, RoutedEventArgs args)
    {
        if (DataContext is LocalizationViewModel model)
            await model.SetNotRequiredAsync(TranslationRowsGrid.SelectedItems.OfType<LocalizationLineViewModel>().ToList(), false);
    }

    private async void OnCopyReviewSelection(object? sender, RoutedEventArgs args)
    {
        if (DataContext is LocalizationViewModel model)
            await model.CopyReviewSelectionAsync(TranslationRowsGrid.SelectedItems.OfType<LocalizationLineViewModel>()
                .OrderBy(line => model.Lines.IndexOf(line)).ToList());
    }
}

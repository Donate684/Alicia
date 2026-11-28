using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Alicia.App.Helpers;
using Alicia.Localization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class LocalizationViewModel
{
    [ObservableProperty] private string _translationInput = "";
    [ObservableProperty] private string _clipboardReviewSummary = "Вставьте #номер Перевод; имя говорящего необязательно. Пропущенные номера не меняются.";
    [ObservableProperty] private int _selectedDetailsTab;
    public ObservableCollection<ClipboardTranslationChange> ClipboardChanges { get; } = [];

    public async Task SetNotRequiredAsync(IEnumerable<LocalizationLineViewModel> selection, bool value)
    {
        var ids = selection.SelectMany(line => line.Row.TargetIds).Distinct(StringComparer.Ordinal).ToList();
        await WorkAsync(async () =>
        {
            if (ids.Count == 0) { Status = "Выделите строки в списке."; return; }
            int count = await Task.Run(() => TranslationCompletion.SetNotRequired(RequireWorkspace(), ids, value));
            RefreshCatalog();
            // Clear the preview because its previous-state column is now out of date.
            ClipboardChanges.Clear();
            Status = value ? $"Не требуют перевода: {count} ID. Оригинал сохранён; строки учтены в прогрессе." :
                $"Снята отметка «Не требует перевода»: {count} ID.";
        });
    }

    [RelayCommand]
    private async Task CopySectionAsync()
    {
        var pending = Lines.Where(line => line.NeedsTranslation).ToList();
        if (pending.Count == 0) { Status = "В показанном списке нет строк, требующих перевода."; return; }
        await CopySelectionAsync(pending);
    }

    public async Task CopySelectionAsync(IEnumerable<LocalizationLineViewModel> selection) => await WorkAsync(async () =>
    {
        var rows = selection.Select(line => line.Row).ToList();
        if (rows.Count == 0) { Status = "Выделите строки или скопируйте весь раздел."; return; }
        string text = await Task.Run(() => ChineseTxtExchange.CopyRows(RequireWorkspace(), rows));
        await ClipboardHelper.CopyTextAsync(text);
        RefreshCatalog();
        Status = $"Скопировано {rows.Count} уникальных строк с постоянными номерами. Вставьте ответ в редактор перевода.";
    });

    [RelayCommand]
    private async Task PasteClipboardAsync() => await WorkAsync(async () =>
    {
        TranslationInput = await ClipboardHelper.ReadTextAsync();
        SelectedDetailsTab = 0;
        ShowClipboardReview(await Task.Run(() => ChineseTxtExchange.PreviewClipboard(RequireWorkspace(), TranslationInput)));
    });

    [RelayCommand]
    private async Task PreviewTranslationAsync() => await WorkAsync(async () =>
    {
        string input = TranslationInput;
        ShowClipboardReview(await Task.Run(() => ChineseTxtExchange.PreviewClipboard(RequireWorkspace(), input)));
    });

    [RelayCommand]
    private async Task AcceptTranslationAsync() => await WorkAsync(async () =>
    {
        string input = TranslationInput;
        var review = await Task.Run(() => ChineseTxtExchange.ApplyClipboard(RequireWorkspace(), input));
        ShowClipboardReview(review);
        RefreshCatalog();
        ClipboardReviewSummary = $"Сохранено: {review.ImportedIds} ID. " + review.Summary;
        Status = ClipboardReviewSummary;
        // The editor reflects the result, while keeping rejected rows available for correction.
        for (int i = 0; i < ClipboardChanges.Count; i++)
            if (ClipboardChanges[i].CanApply)
                ClipboardChanges[i] = ClipboardChanges[i] with { Status = "Принято", CanApply = false };
    });

    partial void OnTranslationInputChanged(string value)
    {
        ClipboardChanges.Clear();
        ClipboardReviewSummary = "Текст изменён. Проверьте или примите перевод; пропущенные номера не меняются.";
    }

    private void ShowClipboardReview(ClipboardTranslationReview review)
    {
        ClipboardChanges.Clear();
        foreach (var change in review.Changes) ClipboardChanges.Add(change);
        ClipboardReviewSummary = review.Summary;
        Status = review.Summary;
    }
}

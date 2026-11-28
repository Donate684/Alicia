using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Alicia.App.Helpers;
using Alicia.Localization;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class LocalizationViewModel
{
    [RelayCommand]
    private async Task CopyReviewSectionAsync()
    {
        if (SelectedGroup == null) { Status = "Выберите раздел для перепроверки."; return; }
        await CopyReviewSelectionAsync(_rows[SelectedGroup.Id]);
    }

    public async Task CopyReviewSelectionAsync(IEnumerable<LocalizationLineViewModel> selection)
    {
        var rows = selection.Select(line => line.Row).ToList();
        await WorkAsync(async () =>
        {
            var result = await Task.Run(() => ChineseTxtExchange.CopyForReview(RequireWorkspace(), rows));
            if (result.Lines == 0) { Status = "Нет сохранённых переводов для перепроверки."; return; }
            await ClipboardHelper.CopyTextAsync(result.Text);
            RefreshCatalog();
            Status = $"Скопировано для перепроверки: {result.Lines} строк. Китайский оригинал, ниже русский перевод.";
        });
    }
}

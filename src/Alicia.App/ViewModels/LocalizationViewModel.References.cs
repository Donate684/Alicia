using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Alicia.App.Helpers;
using Alicia.Localization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class LocalizationViewModel
{
    private TranslationReferenceBook _referenceBook = new();
    private List<string>? _referenceScope;
    private string? _referencePreviewRevision;
    [ObservableProperty] private string _styleguideText = "";
    [ObservableProperty] private string _glossaryText = "";
    [ObservableProperty] private string _cardName = "";
    [ObservableProperty] private string _cardBody = "";
    [ObservableProperty] private TranslationCard? _selectedReferenceCard;
    [ObservableProperty] private string _referencePatchText = "";
    [ObservableProperty] private string _referencePatchSummary = "Патч изменяет только перечисленные записи. Сначала проверьте изменения.";
    [ObservableProperty] private string _referenceStatus = "Карточки копируются все. Термины — только найденные в последнем скопированном наборе строк.";
    [ObservableProperty] private int _referenceTabIndex;
    public ObservableCollection<TranslationCard> ReferenceCards { get; } = [];
    public ObservableCollection<ReferencePatchChange> ReferenceChanges { get; } = [];

    private TranslationReferenceLibrary ReferenceLibrary() => new(RequireWorkspace().DirectoryPath);

    private void LoadReferenceBook()
    {
        string? selected = SelectedReferenceCard?.Name;
        _referenceBook = ReferenceLibrary().Load();
        StyleguideText = _referenceBook.Styleguide;
        GlossaryText = string.Join(Environment.NewLine, _referenceBook.Terms.Select(term => term.Canonical));
        ReferenceCards.Clear();
        foreach (var card in _referenceBook.Cards) ReferenceCards.Add(card);
        SelectedReferenceCard = ReferenceCards.FirstOrDefault(card => card.Name == selected);
        _referencePreviewRevision = null;
        ReferenceChanges.Clear();
        ReferenceStatus = $"Карточек: {_referenceBook.Cards.Count}; терминов: {_referenceBook.Terms.Count}. Карточки копируются все, термины — по тексту.";
    }

    private void SetReferenceScope(IEnumerable<CatalogDisplayRow> rows)
    {
        var catalog = RequireWorkspace().Catalog!;
        _referenceScope = rows.SelectMany(row => row.Occurrences.Select(line => ChineseTxtExchange.DisplaySpeaker(line.Speaker))
            .Prepend(catalog.Entries[row.Occurrence.TextId].Original)).ToList();
        ReferenceStatus = "Контекст будет подобран для последнего скопированного набора. Все карточки включаются целиком.";
    }

    [RelayCommand]
    private async Task CopyReferenceContextAsync() => await WorkAsync(async () =>
    {
        // Source scope follows the copied translation batch; no occurrence is guessed from a character card.
        if (_referenceScope == null) SetReferenceScope(Lines.Select(line => line.Row));
        var context = await Task.Run(() => TranslationReferenceLibrary.BuildContext(ReferenceLibrary().Load(), _referenceScope!));
        if (context.Text.Length == 0) { Status = "Нет сохранённых карточек/правил или подходящих терминов."; return; }
        await ClipboardHelper.CopyTextAsync(context.Text);
        ReferenceStatus = $"Скопировано: все карточки ({context.Cards}), термины {context.MatchedTerms}/{context.TotalTerms}, сохранённый стайлгид.";
        Status = ReferenceStatus;
    });

    [RelayCommand]
    private async Task SaveStyleguideAsync() => await WorkAsync(async () =>
    {
        var next = TranslationReferenceLibrary.Clone(_referenceBook);
        next.Styleguide = StyleguideText;
        await Task.Run(() => ReferenceLibrary().Save(next, _referenceBook.Revision));
        LoadReferenceBook();
        Status = "Стайлгид сохранён рядом с базой перевода.";
    });

    [RelayCommand]
    private async Task SaveGlossaryAsync() => await WorkAsync(async () =>
    {
        var next = TranslationReferenceLibrary.Clone(_referenceBook);
        next.Terms = GlossaryText.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n')
            .Where(line => !string.IsNullOrWhiteSpace(line)).Select(TranslationReferencePatch.ParseTerm).ToList();
        await Task.Run(() => ReferenceLibrary().Save(next, _referenceBook.Revision));
        LoadReferenceBook();
        Status = "Глоссарий сохранён. Для точечных правок используйте вкладку «Патч».";
    });

    [RelayCommand]
    private void NewReferenceCard()
    {
        SelectedReferenceCard = null;
        CardName = "";
        CardBody = "";
    }

    partial void OnSelectedReferenceCardChanged(TranslationCard? value)
    {
        CardName = value?.Name ?? "";
        CardBody = value?.Body ?? "";
    }

    [RelayCommand]
    private async Task SaveReferenceCardAsync() => await WorkAsync(async () =>
    {
        string name = CardName.Trim(), body = CardBody;
        if (name.Length == 0 || string.IsNullOrWhiteSpace(body)) throw new InvalidDataException("Заполните имя и текст карточки.");
        var next = TranslationReferenceLibrary.Clone(_referenceBook);
        if (next.Cards.Any(card => card.Name == name && card.Name != SelectedReferenceCard?.Name))
            throw new InvalidDataException("Карточка с таким именем уже существует.");
        next.Cards.RemoveAll(card => card.Name == SelectedReferenceCard?.Name);
        next.Cards.Add(new(name, body));
        await Task.Run(() => ReferenceLibrary().Save(next, _referenceBook.Revision));
        LoadReferenceBook();
        SelectedReferenceCard = ReferenceCards.First(card => card.Name == name);
        Status = "Карточка сохранена. При копировании контекста она включается всегда.";
    });

    [RelayCommand]
    private async Task DeleteReferenceCardAsync() => await WorkAsync(async () =>
    {
        if (SelectedReferenceCard == null) return;
        var next = TranslationReferenceLibrary.Clone(_referenceBook);
        next.Cards.RemoveAll(card => card.Name == SelectedReferenceCard.Name);
        await Task.Run(() => ReferenceLibrary().Save(next, _referenceBook.Revision));
        LoadReferenceBook();
        Status = "Карточка удалена; предыдущая версия осталась в backups.";
    });

    [RelayCommand]
    private async Task ReloadReferencesAsync() => await WorkAsync(() =>
    {
        LoadReferenceBook();
        Status = "Справочник перечитан с диска.";
        return Task.CompletedTask;
    });

    [RelayCommand]
    private async Task PasteReferencePatchAsync() => await WorkAsync(async () =>
    {
        ReferencePatchText = await ClipboardHelper.ReadTextAsync();
        ReferenceTabIndex = 3;
        ShowReferencePatch();
    });

    [RelayCommand]
    private void PreviewReferencePatch() => ShowReferencePatch();

    private void ShowReferencePatch()
    {
        try
        {
            var review = TranslationReferencePatch.Preview(ReferenceLibrary().Load(), ReferencePatchText);
            _referencePreviewRevision = review.Revision;
            ReferenceChanges.Clear();
            foreach (var change in review.Changes) ReferenceChanges.Add(change);
            ReferencePatchSummary = review.Summary;
        }
        catch (Exception ex) { Status = ex.Message; }
    }

    [RelayCommand]
    private async Task AcceptReferencePatchAsync() => await WorkAsync(async () =>
    {
        string patch = ReferencePatchText;
        string? expected = _referencePreviewRevision;
        await Task.Run(() => TranslationReferencePatch.Apply(ReferenceLibrary(), patch, expected));
        LoadReferenceBook();
        ReferencePatchSummary = "Патч сохранён. Предыдущая версия справочника — в backups.";
        Status = ReferencePatchSummary;
        ReferenceChanges.Clear();
    });

    [RelayCommand]
    private async Task CopyReferencePatchFormatAsync()
    {
        await ClipboardHelper.CopyTextAsync(TranslationReferencePatch.Instructions);
        Status = "Формат патча скопирован. Вставьте его нейронке вместе с нужным контекстом.";
    }

    partial void OnReferencePatchTextChanged(string value)
    {
        ReferenceChanges.Clear();
        _referencePreviewRevision = null;
        ReferencePatchSummary = "Текст патча изменён. Проверьте изменения перед сохранением.";
    }
}

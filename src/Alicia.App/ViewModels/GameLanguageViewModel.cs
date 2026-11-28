using System;
using System.Collections.Generic;
using Alicia.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Alicia.App.ViewModels;

public partial class GameLanguageViewModel : ObservableObject
{
    public IReadOnlyList<string> Options { get; } = new[] { "Русский", "English" };
    [ObservableProperty] private int _selectedIndex = -1;
    [ObservableProperty] private string _status = "Для следующего запуска игры.";
    private bool _loading;
    private int _savedIndex = -1;

    public GameLanguageViewModel()
    {
        _loading = true;
        try
        {
            var mode = ClientLanguagePreferences.Read(ClientLanguagePreferences.FindClientDirectory());
            SelectedIndex = mode.HasValue ? (int)mode.Value : -1;
            _savedIndex = SelectedIndex;
        }
        catch (Exception ex) { Status = ex.Message; }
        finally { _loading = false; }
    }

    partial void OnSelectedIndexChanged(int value)
    {
        if (_loading || value is < 0 or > 1) return;
        try
        {
            ClientLanguagePreferences.Save(ClientLanguagePreferences.FindClientDirectory(), (ClientLanguageMode)value);
            _savedIndex = value;
            Status = "Сохранено. Перезапустите игру.";
        }
        catch (Exception ex)
        {
            _loading = true;
            SelectedIndex = _savedIndex;
            _loading = false;
            Status = "Не удалось сохранить: " + ex.Message;
        }
    }
}

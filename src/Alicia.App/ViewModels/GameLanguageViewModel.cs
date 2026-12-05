using System;
using System.Collections.Generic;
using Alicia.App.Services;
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
        ReloadFromClient();
    }

    public void ReloadFromClient()
    {
        _loading = true;
        try
        {
            var mode = GameLanguagePreferences.Read(GameLanguagePreferences.FindClientDirectory());
            SelectedIndex = mode.HasValue ? (int)mode.Value : -1;
            _savedIndex = SelectedIndex;
            Status = "Для следующего запуска игры.";
        }
        catch (Exception ex) { Status = ex.Message; }
        finally { _loading = false; }
    }

    public void EnsureDefaultIfUnset(GameLanguageMode fallback = GameLanguageMode.Russian)
    {
        if (SelectedIndex is 0 or 1)
            return;

        try
        {
            string dir = GameLanguagePreferences.FindClientDirectory();
            var existing = GameLanguagePreferences.Read(dir);
            if (existing.HasValue)
            {
                ReloadFromClient();
                return;
            }

            GameLanguagePreferences.Save(dir, fallback);
            ReloadFromClient();
        }
        catch
        {
            // Keep UI responsive if client directory isn't configured yet.
        }
    }

    partial void OnSelectedIndexChanged(int value)
    {
        if (_loading || value is < 0 or > 1) return;
        try
        {
            GameLanguagePreferences.Save(GameLanguagePreferences.FindClientDirectory(), (GameLanguageMode)value);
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

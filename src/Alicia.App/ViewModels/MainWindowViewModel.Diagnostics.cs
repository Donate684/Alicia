using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class MainWindowViewModel
{
    internal async Task<string> AdvanceWorldDayAsync(Guid requestId)
    {
        try
        {
            string result = await _serverManager.ExecuteGmCommandAsync($"newday {requestId:D}");
            AddLog("INFO", "World Day", result);
            return result;
        }
        catch (Exception ex)
        {
            AddLog("ERROR", "World Day", ex.Message);
            return "Сервер не подтвердил обновление дня. Подробности в журнале.";
        }
    }

    [RelayCommand]
    private async Task StartDiagnosticRecording() => await RunDiagnosticCommandAsync("diag start");
    [RelayCommand]
    private async Task StopDiagnosticRecording() => await RunDiagnosticCommandAsync("diag stop");
    [RelayCommand]
    private async Task ExportDiagnosticRecording() => await RunDiagnosticCommandAsync("diag export");
    [RelayCommand]
    private async Task DiagnosticRecordingStatus() => await RunDiagnosticCommandAsync("diag status");
    private async Task RunDiagnosticCommandAsync(string command)
    {
        try
        {
            string result = await _serverManager.ExecuteGmCommandAsync(command);
            AddLog("INFO", "Diagnostics", result);
        }
        catch (Exception ex) { AddLog("ERROR", "Diagnostics", ex.Message); }
    }
}

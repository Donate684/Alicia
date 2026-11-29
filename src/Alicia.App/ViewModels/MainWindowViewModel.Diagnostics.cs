using CommunityToolkit.Mvvm.Input;

namespace Alicia.App.ViewModels;

public partial class MainWindowViewModel
{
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

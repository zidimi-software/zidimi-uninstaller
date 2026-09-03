using Zidimi.Uninstaller.Platform.Windows;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.InstallMonitor;

public sealed class WindowsInstallMonitorProvider : IInstallMonitorProvider
{
    private readonly InstallMonitorService _monitor = new();

    public int ObservedChangeCount => _monitor.ObservedChangeCount;
    public bool WatcherOverflowed => _monitor.WatcherOverflowed;

    public Task BeginAsync(string? installerPath = null) => _monitor.BeginAsync(installerPath);

    public void LaunchInstaller(string installerPath)
    {
        _monitor.LaunchInstaller(installerPath);
    }

    public Task<IReadOnlyList<InstallLogEntry>> FinishAsync() => _monitor.FinishAsync();
    public Task CancelAsync() => _monitor.CancelAsync();

    public IReadOnlyList<ApplicationEntry> GetInstalledApplications()
        => RegistryService.GetInstalledApplications();

    public IReadOnlyList<LeftoverItem> BuildRollbackCandidates(InstallLogEntry log)
        => WindowsInstallLogEvidence.BuildRollbackCandidates(log);

    public int CloseRunningProcesses(ApplicationEntry application)
    {
        var processes = ProcessHunterService.FindRunningProcesses(application);
        return processes.Count == 0 ? 0 : ProcessHunterService.TerminateProcesses(processes);
    }

    public DeepCleanResult CleanLeftovers(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool createRecoveryPoint,
        bool enableRecoveryVault,
        string operation)
    {
        var result = DeepCleanService.CleanLeftovers(
            items,
            recycleBin,
            recoveryTitle,
            applicationName,
            createRecoveryPoint,
            operation,
            enableRecoveryVault);
        return new DeepCleanResult(result.DeletedCount, result.FreedBytes, result.DeletedItems);
    }

    public void OpenFolder(string path)
    {
        try
        {
            Directory.CreateDirectory(path);
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{path}\"",
                UseShellExecute = true
            });
        }
        catch (Win32Exception)
        {
            // Shell launch is best-effort.
        }
    }

    public void Dispose() => _monitor.Dispose();
}

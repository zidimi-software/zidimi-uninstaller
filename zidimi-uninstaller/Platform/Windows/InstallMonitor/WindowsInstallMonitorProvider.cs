using Zidimi.Uninstaller.Platform.Windows;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Diagnostics;

namespace Zidimi.Uninstaller.Platform.Windows.InstallMonitor;

public sealed class WindowsInstallMonitorProvider : IInstallMonitorProvider
{
    private readonly InstallMonitorService _monitor = new();
    private readonly IAppLogger _logger;

    public WindowsInstallMonitorProvider(IAppLogger? logger = null)
        => _logger = logger ?? NullAppLogger.Instance;

    public int ObservedChangeCount => _monitor.ObservedChangeCount;
    public bool WatcherOverflowed => _monitor.WatcherOverflowed;

    public Task BeginAsync(string? installerPath = null, CancellationToken cancellationToken = default) => _monitor.BeginAsync(installerPath, cancellationToken);

    public void LaunchInstaller(string installerPath)
    {
        _monitor.LaunchInstaller(installerPath);
    }

    public Task<IReadOnlyList<InstallLogEntry>> FinishAsync(CancellationToken cancellationToken = default) => _monitor.FinishAsync(cancellationToken);
    public Task CancelAsync(CancellationToken cancellationToken = default) => _monitor.CancelAsync(cancellationToken);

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
        catch (Win32Exception ex)
        {
            _logger.Warning("InstallMonitor.OpenLogFolder", $"Failed to open log folder: {path}", ex, ex.NativeErrorCode);
        }
    }

    public void Dispose() => _monitor.Dispose();
}

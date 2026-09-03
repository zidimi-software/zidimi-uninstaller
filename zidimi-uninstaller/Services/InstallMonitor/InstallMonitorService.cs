using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.InstallMonitor;

public sealed class InstallMonitorService : IInstallMonitorService
{
    private readonly IInstallMonitorProvider _provider;

    public InstallMonitorService(IInstallMonitorProvider provider) => _provider = provider;

    public int ObservedChangeCount => _provider.ObservedChangeCount;
    public bool WatcherOverflowed => _provider.WatcherOverflowed;

    public Task BeginAsync(string? installerPath = null, CancellationToken cancellationToken = default) => _provider.BeginAsync(installerPath, cancellationToken);
    public void LaunchInstaller(string installerPath) => _provider.LaunchInstaller(installerPath);
    public Task<IReadOnlyList<InstallLogEntry>> FinishAsync(CancellationToken cancellationToken = default) => _provider.FinishAsync(cancellationToken);
    public Task CancelAsync(CancellationToken cancellationToken = default) => _provider.CancelAsync(cancellationToken);

    public IReadOnlyList<InstallLogEntry> LoadLogs()
    {
        var installedApps = _provider.GetInstalledApplications();
        var logs = InstallLogService.LoadAll();
        foreach (var log in logs)
            log.IsCurrentlyInstalled = InstallLogService.MatchesInstalledApplication(log, installedApps);
        return logs;
    }

    public bool DeleteLog(string id) => InstallLogService.Delete(id);

    public void OpenLogFolder() => _provider.OpenFolder(InstallLogService.LogsDirectory);

    public Task<IReadOnlyList<LeftoverItem>> BuildRollbackCandidatesAsync(
        InstallLogEntry log,
        CancellationToken cancellationToken = default)
        => Task.Run(
            () => _provider.BuildRollbackCandidates(log),
            cancellationToken);

    public Task<int> CloseRunningProcessesAsync(
        ApplicationEntry application,
        CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.CloseRunningProcesses(application), cancellationToken);

    public Task<DeepCleanResult> RollbackAsync(
        IEnumerable<LeftoverItem> candidates,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default)
        => Task.Run(
            () => _provider.CleanLeftovers(
                candidates,
                recycleBin,
                recoveryTitle,
                applicationName,
                createRecoveryPoint: true,
                enableRecoveryVault: enableRecoveryVault,
                operation: "InstallRollback"),
            cancellationToken);

    public void Dispose() => _provider.Dispose();
}

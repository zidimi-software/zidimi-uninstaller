using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IInstallMonitorService : IDisposable
{
    int ObservedChangeCount { get; }
    bool WatcherOverflowed { get; }

    Task BeginAsync(string? installerPath = null, CancellationToken cancellationToken = default);
    void LaunchInstaller(string installerPath);
    Task<IReadOnlyList<InstallLogEntry>> FinishAsync(CancellationToken cancellationToken = default);
    Task CancelAsync(CancellationToken cancellationToken = default);

    IReadOnlyList<InstallLogEntry> LoadLogs();
    bool DeleteLog(string id);
    void OpenLogFolder();

    Task<IReadOnlyList<LeftoverItem>> BuildRollbackCandidatesAsync(
        InstallLogEntry log,
        CancellationToken cancellationToken = default);

    Task<int> CloseRunningProcessesAsync(
        ApplicationEntry application,
        CancellationToken cancellationToken = default);

    Task<DeepCleanResult> RollbackAsync(
        IEnumerable<LeftoverItem> candidates,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default);
}

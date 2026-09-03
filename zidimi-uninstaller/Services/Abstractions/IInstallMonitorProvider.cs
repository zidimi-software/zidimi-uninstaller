using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IInstallMonitorProvider : IDisposable
{
    int ObservedChangeCount { get; }
    bool WatcherOverflowed { get; }

    Task BeginAsync(string? installerPath = null, CancellationToken cancellationToken = default);
    void LaunchInstaller(string installerPath);
    Task<IReadOnlyList<InstallLogEntry>> FinishAsync(CancellationToken cancellationToken = default);
    Task CancelAsync(CancellationToken cancellationToken = default);

    IReadOnlyList<ApplicationEntry> GetInstalledApplications();
    IReadOnlyList<LeftoverItem> BuildRollbackCandidates(InstallLogEntry log);
    int CloseRunningProcesses(ApplicationEntry application);

    DeepCleanResult CleanLeftovers(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool createRecoveryPoint,
        bool enableRecoveryVault,
        string operation);

    void OpenFolder(string path);
}

using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IInstallMonitorProvider : IDisposable
{
    int ObservedChangeCount { get; }
    bool WatcherOverflowed { get; }

    Task BeginAsync(string? installerPath = null);
    void LaunchInstaller(string installerPath);
    Task<IReadOnlyList<InstallLogEntry>> FinishAsync();
    Task CancelAsync();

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

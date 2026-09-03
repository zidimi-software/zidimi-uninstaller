using System.Diagnostics;
using System.Windows.Media;
using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IApplicationsService
{
    Task<IReadOnlyList<ApplicationEntry>> GetInstalledApplicationsAsync(CancellationToken cancellationToken = default);
    Task<ImageSource> GetIconAsync(string? displayIconPath, CancellationToken cancellationToken = default);
    Task<bool> CreateRestorePointAsync(string description, CancellationToken cancellationToken = default);
    Task<int> CloseRunningProcessesAsync(ApplicationEntry application, CancellationToken cancellationToken = default);
    Process? RunUninstaller(ApplicationEntry application, bool quiet);
    Task<ForceTargetResolution> ResolveTargetAsync(
        string inputPath,
        IEnumerable<ApplicationEntry> applications,
        ForceTargetSource source,
        int? processId = null,
        string? windowTitle = null,
        CancellationToken cancellationToken = default);
    Task<HunterWindowTarget?> CaptureHunterTargetAsync(CancellationToken cancellationToken);
    Task<ForceUninstallResult> ForceUninstallAsync(
        ApplicationEntry application,
        bool recycleBin,
        bool enableRecoveryVault,
        string? explicitTargetPath = null,
        CancellationToken cancellationToken = default);
    Task<ForceUninstallResult> ForceUninstallPathAsync(
        string targetPath,
        bool recycleBin,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default);
    bool IsApplicationRegistered(ApplicationEntry application);
    Process? Modify(ApplicationEntry application);
    void OpenInExplorer(string path);
    void OpenUrl(string url);
}

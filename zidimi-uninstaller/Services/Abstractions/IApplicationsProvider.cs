using System.Diagnostics;
using System.Windows.Media;
using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IApplicationsProvider
{
    IReadOnlyList<ApplicationEntry> GetInstalledApplications();
    ImageSource GetIcon(string? displayIconPath);
    bool CreateRestorePoint(string description);
    int CloseRunningProcesses(ApplicationEntry application);
    Process? RunUninstaller(ApplicationEntry application, bool quiet);
    ForceTargetResolution ResolveTarget(
        string inputPath,
        IEnumerable<ApplicationEntry> applications,
        ForceTargetSource source,
        int? processId = null,
        string? windowTitle = null);
    Task<HunterWindowTarget?> CaptureHunterTargetAsync(CancellationToken cancellationToken);
    ForceUninstallResult ForceUninstall(ApplicationEntry application, bool recycleBin, bool enableRecoveryVault, string? explicitTargetPath = null);
    ForceUninstallResult ForceUninstallPath(string targetPath, bool recycleBin, bool enableRecoveryVault);
    bool IsApplicationRegistered(ApplicationEntry application);
    Process? Modify(ApplicationEntry application);
    void OpenInExplorer(string path);
    void OpenUrl(string url);
}

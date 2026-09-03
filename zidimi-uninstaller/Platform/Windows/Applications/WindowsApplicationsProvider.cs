using Zidimi.Uninstaller.Platform.Windows;
using System.Diagnostics;
using System.Windows.Media;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.Applications;

public sealed class WindowsApplicationsProvider : IApplicationsProvider
{
    public IReadOnlyList<ApplicationEntry> GetInstalledApplications() => RegistryService.GetInstalledApplications();
    public ImageSource GetIcon(string? displayIconPath) => IconService.GetIcon(displayIconPath);
    public bool CreateRestorePoint(string description) => RestorePointService.CreateRestorePoint(description);

    public int CloseRunningProcesses(ApplicationEntry application)
    {
        var processes = ProcessHunterService.FindRunningProcesses(application);
        return processes.Count == 0 ? 0 : ProcessHunterService.TerminateProcesses(processes);
    }

    public Process? RunUninstaller(ApplicationEntry application, bool quiet)
        => UninstallService.Run(application, quiet);

    public ForceTargetResolution ResolveTarget(
        string inputPath,
        IEnumerable<ApplicationEntry> applications,
        ForceTargetSource source,
        int? processId = null,
        string? windowTitle = null)
        => TargetResolverService.Resolve(inputPath, applications, source, processId, windowTitle);

    public Task<HunterWindowTarget?> CaptureHunterTargetAsync(CancellationToken cancellationToken)
        => HunterModeService.CaptureNextClickAsync(cancellationToken);

    public ForceUninstallResult ForceUninstall(
        ApplicationEntry application,
        bool recycleBin,
        bool enableRecoveryVault,
        string? explicitTargetPath = null)
        => ForceUninstallService.Run(application, recycleBin, enableRecoveryVault, explicitTargetPath);

    public ForceUninstallResult ForceUninstallPath(string targetPath, bool recycleBin, bool enableRecoveryVault)
        => ForceUninstallService.RunPath(targetPath, recycleBin, enableRecoveryVault);

    public bool IsApplicationRegistered(ApplicationEntry application)
        => RegistryService.IsApplicationRegistered(application);

    public Process? Modify(ApplicationEntry application) => UninstallService.Modify(application);
    public void OpenInExplorer(string path) => UninstallService.OpenInExplorer(path);
    public void OpenUrl(string url) => UninstallService.OpenUrl(url);
}

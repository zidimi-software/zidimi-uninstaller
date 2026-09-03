using System.Diagnostics;
using System.Windows.Media;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.Applications;

public sealed class ApplicationsService : IApplicationsService
{
    private readonly IApplicationsProvider _provider;

    public ApplicationsService(IApplicationsProvider provider) => _provider = provider;

    public Task<IReadOnlyList<ApplicationEntry>> GetInstalledApplicationsAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.GetInstalledApplications, cancellationToken);

    public Task<ImageSource> GetIconAsync(string? displayIconPath, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.GetIcon(displayIconPath), cancellationToken);

    public Task<bool> CreateRestorePointAsync(string description, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.CreateRestorePoint(description), cancellationToken);

    public Task<int> CloseRunningProcessesAsync(ApplicationEntry application, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.CloseRunningProcesses(application), cancellationToken);

    public Process? RunUninstaller(ApplicationEntry application, bool quiet)
        => _provider.RunUninstaller(application, quiet);

    public Task<ForceTargetResolution> ResolveTargetAsync(
        string inputPath,
        IEnumerable<ApplicationEntry> applications,
        ForceTargetSource source,
        int? processId = null,
        string? windowTitle = null,
        CancellationToken cancellationToken = default)
        => Task.Run(
            () => _provider.ResolveTarget(inputPath, applications, source, processId, windowTitle),
            cancellationToken);

    public Task<HunterWindowTarget?> CaptureHunterTargetAsync(CancellationToken cancellationToken)
        => _provider.CaptureHunterTargetAsync(cancellationToken);

    public Task<ForceUninstallResult> ForceUninstallAsync(
        ApplicationEntry application,
        bool recycleBin,
        bool enableRecoveryVault,
        string? explicitTargetPath = null,
        CancellationToken cancellationToken = default)
        => Task.Run(
            () => _provider.ForceUninstall(application, recycleBin, enableRecoveryVault, explicitTargetPath),
            cancellationToken);

    public Task<ForceUninstallResult> ForceUninstallPathAsync(
        string targetPath,
        bool recycleBin,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.ForceUninstallPath(targetPath, recycleBin, enableRecoveryVault), cancellationToken);

    public bool IsApplicationRegistered(ApplicationEntry application) => _provider.IsApplicationRegistered(application);
    public Process? Modify(ApplicationEntry application) => _provider.Modify(application);
    public void OpenInExplorer(string path) => _provider.OpenInExplorer(path);
    public void OpenUrl(string url) => _provider.OpenUrl(url);
}

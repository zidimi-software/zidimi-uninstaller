using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface ILeftoversService
{
    Task<IReadOnlyList<LeftoverItem>> ScanSystemOrphanedLeftoversAsync(
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default);

    Task<DeepCleanResult> CleanLeftoversAsync(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default);

    void OpenRegistryKey(string path);
    void OpenInExplorer(string path);
    void OpenManagementConsole(string fileName);
}

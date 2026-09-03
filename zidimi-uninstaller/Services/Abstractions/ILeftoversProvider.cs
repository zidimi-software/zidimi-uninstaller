using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface ILeftoversProvider
{
    IReadOnlyList<LeftoverItem> ScanSystemOrphanedLeftovers(IProgress<string>? progress = null);

    DeepCleanResult CleanLeftovers(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool createRecoveryPoint,
        bool enableRecoveryVault,
        string operation);

    void OpenRegistryKey(string path);
    void OpenInExplorer(string path);
    void OpenManagementConsole(string fileName);
}

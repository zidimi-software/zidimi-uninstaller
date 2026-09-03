using Zidimi.Uninstaller.Platform.Windows;
using System.Diagnostics;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.Leftovers;

public sealed class WindowsLeftoversProvider : ILeftoversProvider
{
    public IReadOnlyList<LeftoverItem> ScanSystemOrphanedLeftovers(IProgress<string>? progress = null)
        => DeepCleanService.ScanSystemOrphanedLeftovers(progress);

    public DeepCleanResult CleanLeftovers(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string applicationName,
        bool createRecoveryPoint,
        bool enableRecoveryVault,
        string operation)
    {
        var result = DeepCleanService.CleanLeftovers(
            items,
            recycleBin,
            recoveryTitle,
            applicationName,
            createRecoveryPoint,
            operation,
            enableRecoveryVault);
        return new DeepCleanResult(result.DeletedCount, result.FreedBytes, result.DeletedItems);
    }

    public void OpenRegistryKey(string path) => StartupService.OpenRegistryKey(path);
    public void OpenInExplorer(string path) => UninstallService.OpenInExplorer(path);

    public void OpenManagementConsole(string fileName)
    {
        try
        {
            Process.Start(new ProcessStartInfo(fileName) { UseShellExecute = true });
        }
        catch
        {
            // Convenience-only shell action.
        }
    }
}

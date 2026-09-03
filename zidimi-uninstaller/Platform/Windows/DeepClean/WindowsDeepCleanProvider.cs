using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.DeepClean;

public sealed class WindowsDeepCleanProvider : IDeepCleanProvider
{
    public IReadOnlyList<LeftoverItem> ScanLeftovers(ApplicationEntry application)
        => DeepCleanService.ScanLeftovers(application);

    public DeepCleanResult CleanLeftovers(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string recoveryApplicationName,
        bool createRecoveryPoint,
        bool enableRecoveryVault,
        string operation)
    {
        var result = DeepCleanService.CleanLeftovers(
            items,
            recycleBin,
            recoveryTitle,
            recoveryApplicationName,
            createRecoveryPoint,
            operation,
            enableRecoveryVault);

        return new DeepCleanResult(result.DeletedCount, result.FreedBytes, result.DeletedItems);
    }
}

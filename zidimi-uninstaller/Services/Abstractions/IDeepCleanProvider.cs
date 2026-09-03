using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IDeepCleanProvider
{
    IReadOnlyList<LeftoverItem> ScanLeftovers(ApplicationEntry application);
    DeepCleanResult CleanLeftovers(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string recoveryApplicationName,
        bool createRecoveryPoint,
        bool enableRecoveryVault,
        string operation);
}

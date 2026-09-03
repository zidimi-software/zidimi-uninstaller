using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IDeepCleanService
{
    Task<IReadOnlyList<LeftoverItem>> ScanLeftoversAsync(ApplicationEntry application, CancellationToken cancellationToken = default);
    Task<DeepCleanResult> CleanLeftoversAsync(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string recoveryApplicationName,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default);
}

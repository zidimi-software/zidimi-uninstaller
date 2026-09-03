using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.DeepClean;

public sealed class DeepCleanService : IDeepCleanService
{
    private readonly IDeepCleanProvider _provider;

    public DeepCleanService(IDeepCleanProvider provider) => _provider = provider;

    public Task<IReadOnlyList<LeftoverItem>> ScanLeftoversAsync(
        ApplicationEntry application,
        CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.ScanLeftovers(application), cancellationToken);

    public Task<DeepCleanResult> CleanLeftoversAsync(
        IEnumerable<LeftoverItem> items,
        bool recycleBin,
        string recoveryTitle,
        string recoveryApplicationName,
        bool enableRecoveryVault,
        CancellationToken cancellationToken = default)
        => Task.Run(
            () => _provider.CleanLeftovers(
                items,
                recycleBin,
                recoveryTitle,
                recoveryApplicationName,
                createRecoveryPoint: true,
                enableRecoveryVault: enableRecoveryVault,
                operation: "DeepClean"),
            cancellationToken);
}

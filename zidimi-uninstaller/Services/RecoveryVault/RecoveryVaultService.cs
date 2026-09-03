using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.RecoveryVault;

public sealed class RecoveryVaultService : IRecoveryVaultService
{
    private readonly IRecoveryVaultProvider _provider;

    public RecoveryVaultService(IRecoveryVaultProvider provider) => _provider = provider;

    public IReadOnlyList<RecoveryVaultEntry> LoadAll() => _provider.LoadAll();

    public Task<RecoveryRestoreResult> RestoreAsync(string entryId, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.Restore(entryId), cancellationToken);

    public bool Delete(string entryId) => _provider.Delete(entryId);

    public Task<int> ClearRestoredAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.ClearRestored, cancellationToken);

    public long GetVaultSizeBytes() => _provider.GetVaultSizeBytes();
    public void OpenVaultFolder() => _provider.OpenVaultFolder();
}

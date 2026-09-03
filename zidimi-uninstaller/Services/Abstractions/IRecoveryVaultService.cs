using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IRecoveryVaultService
{
    IReadOnlyList<RecoveryVaultEntry> LoadAll();
    Task<RecoveryRestoreResult> RestoreAsync(string entryId, CancellationToken cancellationToken = default);
    bool Delete(string entryId);
    Task<int> ClearRestoredAsync(CancellationToken cancellationToken = default);
    long GetVaultSizeBytes();
    void OpenVaultFolder();
}

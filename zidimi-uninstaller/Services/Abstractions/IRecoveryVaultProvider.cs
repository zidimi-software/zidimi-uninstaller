using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IRecoveryVaultProvider
{
    IReadOnlyList<RecoveryVaultEntry> LoadAll();
    RecoveryRestoreResult Restore(string entryId);
    bool Delete(string entryId);
    int ClearRestored();
    long GetVaultSizeBytes();
    void OpenVaultFolder();
}

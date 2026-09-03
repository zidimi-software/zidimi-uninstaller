using Zidimi.Uninstaller.Platform.Windows;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.RecoveryVault;

public sealed class WindowsRecoveryVaultProvider : IRecoveryVaultProvider
{
    public IReadOnlyList<RecoveryVaultEntry> LoadAll() => RecoveryVaultService.LoadAll();
    public RecoveryRestoreResult Restore(string entryId) => RecoveryVaultService.Restore(entryId);
    public bool Delete(string entryId) => RecoveryVaultService.Delete(entryId);
    public int ClearRestored() => RecoveryVaultService.ClearRestored();
    public long GetVaultSizeBytes() => RecoveryVaultService.GetVaultSizeBytes();

    public void OpenVaultFolder()
    {
        try
        {
            Directory.CreateDirectory(RecoveryVaultService.VaultDirectory);
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{RecoveryVaultService.VaultDirectory}\"")
            {
                UseShellExecute = true
            });
        }
        catch (Win32Exception)
        {
            // Shell launch is best-effort.
        }
    }
}

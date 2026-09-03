namespace Zidimi.Uninstaller.Infrastructure.Settings;

/// <summary>
/// Application-settings abstraction used by presentation and orchestration layers.
/// The concrete persistence mechanism is wired only at the composition root.
/// </summary>
public interface ISettingsStore
{
    bool HideSystemComponents { get; set; }
    bool PreferQuietUninstall { get; set; }
    bool ConfirmBeforeUninstall { get; set; }
    bool EnableDeepClean { get; set; }
    bool CreateRestorePoint { get; set; }
    bool AutoKillProcesses { get; set; }
    bool SendToRecycleBin { get; set; }
    bool EnableRecoveryVault { get; set; }
    string DisplayLanguage { get; set; }
    bool UseDarkTheme { get; set; }
    bool BypassUacViaTaskScheduler { get; set; }

    void Save();
}

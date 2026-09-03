using System;
using System.IO;
using System.Text.Json;
using Zidimi.Uninstaller.Infrastructure.Metadata;

namespace Zidimi.Uninstaller.Infrastructure.Settings;
public sealed class AppSettings : ISettingsStore
{
    public bool HideSystemComponents { get; set; } = true;
    public bool PreferQuietUninstall { get; set; } = false;
    public bool ConfirmBeforeUninstall { get; set; } = true;
    public bool EnableDeepClean { get; set; } = true;
    public bool CreateRestorePoint { get; set; } = false;
    public bool AutoKillProcesses { get; set; } = true;
    public bool SendToRecycleBin { get; set; } = true;
    public bool EnableRecoveryVault { get; set; } = true;
    public string DisplayLanguage { get; set; } = "en-US";
    public bool UseDarkTheme { get; set; } = false;
    public bool BypassUacViaTaskScheduler { get; set; } = false;

    private static string SettingsPath => AppDataPaths.SettingsFile;

    private static AppSettings? _instance;

    public static AppSettings Instance => _instance ??= Load();

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var s = JsonSerializer.Deserialize<AppSettings>(json);
                if (s != null) return s;
            }
        }
        catch
        {
            // ignore
        }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            var tempPath = SettingsPath + ".tmp";
            File.WriteAllText(tempPath,
                JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tempPath, SettingsPath, overwrite: true);
        }
        catch
        {
            // ignore
        }
    }
}

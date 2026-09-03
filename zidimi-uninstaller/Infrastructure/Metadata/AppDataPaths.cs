using System.IO;

namespace Zidimi.Uninstaller.Infrastructure.Metadata;

public static class AppDataPaths
{
    private static readonly object MigrationLock = new();

    public static string ProductRoot { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Zidimi",
        "Uninstaller");

    public static string LegacyRoot { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ZidimiUninstaller");

    public static string SettingsFile => EnsureMigratedFile(
        Path.Combine(ProductRoot, "settings.json"),
        Path.Combine(LegacyRoot, "settings.json"));

    public static string HistoryFile => EnsureMigratedFile(
        Path.Combine(ProductRoot, "History", "uninstall-history.json"),
        Path.Combine(LegacyRoot, "uninstall-history.json"));

    public static string StartupDisabledFile => EnsureMigratedFile(
        Path.Combine(ProductRoot, "Startup", "disabled-startup.json"),
        Path.Combine(LegacyRoot, "disabled-startup.json"));

    public static string LogsDirectory => Path.Combine(ProductRoot, "Logs");

    public static string InstallLogsDirectory => EnsureMigratedDirectory(
        Path.Combine(ProductRoot, "InstallMonitor", "Logs"),
        Path.Combine(LegacyRoot, "install-logs"));

    public static string RecoveryVaultDirectory => EnsureMigratedDirectory(
        Path.Combine(ProductRoot, "RecoveryVault"),
        Path.Combine(LegacyRoot, "recovery-vault"));

    private static string EnsureMigratedFile(string targetPath, string legacyPath)
    {
        lock (MigrationLock)
        {
            try
            {
                if (!File.Exists(targetPath) && File.Exists(legacyPath))
                {
                    var targetDirectory = Path.GetDirectoryName(targetPath);
                    if (!string.IsNullOrWhiteSpace(targetDirectory))
                        Directory.CreateDirectory(targetDirectory);
                    File.Copy(legacyPath, targetPath, overwrite: false);
                }
            }
            catch
            {
                // Migration is best-effort. New writes still target the canonical Zidimi path.
            }
        }

        return targetPath;
    }

    private static string EnsureMigratedDirectory(string targetPath, string legacyPath)
    {
        lock (MigrationLock)
        {
            try
            {
                if (!Directory.Exists(targetPath) && Directory.Exists(legacyPath))
                {
                    CopyDirectory(legacyPath, targetPath);
                }
            }
            catch
            {
                // A damaged/locked legacy directory must not block application startup.
            }
        }

        return targetPath;
    }

    private static void CopyDirectory(string sourceDirectory, string targetDirectory)
    {
        Directory.CreateDirectory(targetDirectory);

        foreach (var file in Directory.EnumerateFiles(sourceDirectory, "*", SearchOption.TopDirectoryOnly))
        {
            var targetFile = Path.Combine(targetDirectory, Path.GetFileName(file));
            if (!File.Exists(targetFile))
                File.Copy(file, targetFile);
        }

        foreach (var directory in Directory.EnumerateDirectories(sourceDirectory, "*", SearchOption.TopDirectoryOnly))
        {
            CopyDirectory(
                directory,
                Path.Combine(targetDirectory, Path.GetFileName(directory)));
        }
    }
}

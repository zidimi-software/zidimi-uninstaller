using System.IO;
using Microsoft.Win32;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.InstallMonitor;

namespace Zidimi.Uninstaller.Platform.Windows.InstallMonitor;

internal static class WindowsInstallLogEvidence
{
    public static List<LeftoverItem> GetLoggedLeftovers(ApplicationEntry app)
    {
        var log = InstallLogService.FindBestMatch(app);
        if (log == null) return new List<LeftoverItem>();

        // Install logs become cleanup evidence only after the application is no longer registered.
        var installedApps = RegistryService.GetInstalledApplications();
        if (InstallLogService.MatchesInstalledApplication(log, installedApps))
            return new List<LeftoverItem>();

        var result = new List<LeftoverItem>();
        var currentWindows = WindowsArtifactService.CaptureInstallationSnapshot();

        foreach (var artifact in log.Artifacts
                     .Where(a => a.CleanupEligible && a.ConfidenceScore >= 95)
                     .OrderByDescending(a => a.ConfidenceScore))
        {
            if (!StillExistsAndMatches(artifact, currentWindows)) continue;
            var converted = ConvertToLeftover(artifact, log);
            if (converted != null) result.Add(converted);
        }

        return result;
    }

    public static List<LeftoverItem> BuildRollbackCandidates(InstallLogEntry log)
    {
        if (log == null || !log.ResolvedApplication) return new List<LeftoverItem>();

        var result = new List<LeftoverItem>();
        var currentWindows = WindowsArtifactService.CaptureInstallationSnapshot();
        foreach (var artifact in log.Artifacts
                     .Where(a => a.Change == InstallArtifactChange.Created)
                     .Where(a => a.CleanupEligible && a.ConfidenceScore >= 95)
                     .OrderByDescending(a => a.ConfidenceScore))
        {
            if (!StillExistsAndMatches(artifact, currentWindows)) continue;
            var converted = ConvertToLeftover(artifact, log);
            if (converted != null) result.Add(converted);
        }

        if (!string.IsNullOrWhiteSpace(log.RegistryPath)
            && RegistryPathExists(log.RegistryPath)
            && !result.Any(item => item.Type == LeftoverType.RegistryKey
                && item.Path.Equals(log.RegistryPath, StringComparison.OrdinalIgnoreCase)))
        {
            result.Add(new LeftoverItem
            {
                Type = LeftoverType.RegistryKey,
                SafetyLevel = LeftoverSafetyLevel.Safe,
                Path = log.RegistryPath,
                Name = string.IsNullOrWhiteSpace(log.RegistryKeyName) ? log.ApplicationName : log.RegistryKeyName,
                Description = LanguageManager.T(
                    "Lng.RecoveryVaultV2.InstallMonitor_RollbackRegistration",
                    "Add/Remove Programs registration recorded by Install Monitor"),
                ConfidenceScore = 100,
                Evidence = LanguageManager.T(
                    "Lng.RecoveryVaultV2.InstallMonitor_RollbackRegistrationEvidence",
                    "Exact uninstall registration captured for this logged installation."),
                IsSelected = true,
                Scope = log.RegistryPath.StartsWith("HKEY_LOCAL_MACHINE", StringComparison.OrdinalIgnoreCase)
                    ? "Machine"
                    : "User"
            });
        }

        var directoryRoots = result
            .Where(item => item.Type == LeftoverType.Directory)
            .Select(item => NormalizePath(item.Path))
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        result = result.Where(item =>
        {
            if (item.Type is not (LeftoverType.File or LeftoverType.Directory or LeftoverType.Shortcut))
                return true;

            var candidate = NormalizePath(item.Path);
            if (string.IsNullOrWhiteSpace(candidate)) return true;

            return !directoryRoots.Any(root =>
                !root.Equals(candidate, StringComparison.OrdinalIgnoreCase)
                && candidate.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
        }).ToList();

        return result
            .GroupBy(
                item => $"{item.Type}|{item.Scope}|{item.NativeId}|{NormalizePath(item.Path)}",
                StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .ToList();
    }

    private static bool StillExistsAndMatches(
        InstallLogArtifact artifact,
        IReadOnlyList<InstallLogArtifact> currentWindows)
    {
        return artifact.Kind switch
        {
            InstallArtifactKind.File => File.Exists(artifact.Path),
            InstallArtifactKind.Directory => Directory.Exists(artifact.Path),
            InstallArtifactKind.RegistryKey => RegistryPathExists(artifact.Path),
            InstallArtifactKind.WindowsService
                or InstallArtifactKind.ScheduledTask
                or InstallArtifactKind.EnvironmentPath
                or InstallArtifactKind.EnvironmentVariable
                or InstallArtifactKind.FirewallRule
                => currentWindows.Any(current =>
                    current.Kind == artifact.Kind
                    && current.NativeId.Equals(artifact.NativeId, StringComparison.OrdinalIgnoreCase)
                    && current.Scope.Equals(artifact.Scope, StringComparison.OrdinalIgnoreCase)
                    && NativeDataEquivalent(current.NativeData, artifact.NativeData)),
            _ => false
        };
    }

    private static LeftoverItem? ConvertToLeftover(InstallLogArtifact artifact, InstallLogEntry log)
    {
        var type = artifact.Kind switch
        {
            InstallArtifactKind.File => LeftoverType.File,
            InstallArtifactKind.Directory => LeftoverType.Directory,
            InstallArtifactKind.RegistryKey => LeftoverType.RegistryKey,
            InstallArtifactKind.WindowsService => LeftoverType.WindowsService,
            InstallArtifactKind.ScheduledTask => LeftoverType.ScheduledTask,
            InstallArtifactKind.EnvironmentPath => LeftoverType.EnvironmentPath,
            InstallArtifactKind.EnvironmentVariable => LeftoverType.EnvironmentVariable,
            InstallArtifactKind.FirewallRule => LeftoverType.FirewallRule,
            _ => (LeftoverType?)null
        };
        if (!type.HasValue) return null;

        long size = 0;
        if (artifact.Kind == InstallArtifactKind.File)
        {
            try { size = new FileInfo(artifact.Path).Length; } catch { }
        }

        return new LeftoverItem
        {
            Type = type.Value,
            SafetyLevel = LeftoverSafetyLevel.Safe,
            Path = artifact.Path,
            Name = string.IsNullOrWhiteSpace(artifact.Name)
                ? Path.GetFileName(artifact.Path.TrimEnd(Path.DirectorySeparatorChar))
                : artifact.Name,
            Description = LanguageManager.T(
                "Lng.InstallMonitor.LoggedTraceDescription",
                "Recorded by Install Monitor"),
            SizeInBytes = size,
            ConfidenceScore = Math.Max(95, artifact.ConfidenceScore),
            Evidence = string.Format(
                LanguageManager.T(
                    "Lng.InstallMonitor.LoggedTraceEvidence",
                    "Install Monitor observed this artifact being created for {0}. {1}"),
                log.ApplicationName,
                artifact.Evidence),
            IsSelected = true,
            NativeId = artifact.NativeId,
            NativeData = artifact.NativeData,
            Scope = artifact.Scope
        };
    }

    private static bool RegistryPathExists(string path)
    {
        try
        {
            var slash = path.IndexOf('\\');
            if (slash <= 0) return false;

            var root = path[..slash];
            var sub = path[(slash + 1)..];
            RegistryKey? hive = root.Equals("HKEY_LOCAL_MACHINE", StringComparison.OrdinalIgnoreCase)
                ? Registry.LocalMachine
                : root.Equals("HKEY_CURRENT_USER", StringComparison.OrdinalIgnoreCase)
                    ? Registry.CurrentUser
                    : null;

            if (hive == null) return false;
            using var key = hive.OpenSubKey(sub, writable: false);
            return key != null;
        }
        catch
        {
            return false;
        }
    }

    private static bool NativeDataEquivalent(string first, string second)
    {
        if (first.Equals(second, StringComparison.OrdinalIgnoreCase)) return true;

        var firstParts = first.Split(
            '|',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var secondParts = second.Split(
            '|',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return firstParts.Length == secondParts.Length
            && firstParts.All(part => secondParts.Contains(part, StringComparer.OrdinalIgnoreCase));
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return string.Empty;
        try { return Path.GetFullPath(path).TrimEnd('\\', '/'); }
        catch { return path.Trim().TrimEnd('\\', '/'); }
    }
}

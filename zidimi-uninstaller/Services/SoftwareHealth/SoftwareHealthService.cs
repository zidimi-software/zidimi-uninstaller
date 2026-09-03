using System.IO;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.SoftwareHealth;

public sealed class SoftwareHealthService : ISoftwareHealthService
{
    public (int Score, IReadOnlyList<SoftwareHealthIssue> Issues) Evaluate(
        IEnumerable<ApplicationEntry> applications,
        IEnumerable<PackageEntry> packages,
        IEnumerable<StartupEntry> startupEntries,
        IEnumerable<BrowserExtensionEntry> browserExtensions,
        IEnumerable<InstallLogEntry> installLogs,
        IEnumerable<LeftoverItem>? knownLeftovers = null)
    {
        var apps = applications.ToList();
        var packageList = packages.ToList();
        var startup = startupEntries.ToList();
        var extensions = browserExtensions.ToList();
        var logs = installLogs.ToList();
        var issues = new List<SoftwareHealthIssue>();
        var penalty = 0;

        var brokenApps = apps.Count(a => a.IsBroken || (!string.IsNullOrWhiteSpace(a.UninstallString) && !HasUsableUninstaller(a.UninstallString)));
        if (brokenApps > 0)
        {
            penalty += Math.Min(24, brokenApps * 5);
            issues.Add(new SoftwareHealthIssue(
                SoftwareHealthIssueKind.BrokenUninstallers,
                brokenApps,
                brokenApps >= 4 ? SoftwareHealthSeverity.Critical : SoftwareHealthSeverity.Warning,
                AppSection.Applications));
        }

        var updates = packageList.Count(p => p.HasUpdate);
        if (updates > 0)
        {
            penalty += Math.Min(16, updates * 2);
            issues.Add(new SoftwareHealthIssue(
                SoftwareHealthIssueKind.UpdatesAvailable,
                updates,
                SoftwareHealthSeverity.Warning,
                AppSection.Packages));
        }

        var brokenStartup = startup.Count(s => s.IsEnabled && !string.IsNullOrWhiteSpace(s.ExecutablePath) && !File.Exists(s.ExecutablePath));
        if (brokenStartup > 0)
        {
            penalty += Math.Min(15, brokenStartup * 4);
            issues.Add(new SoftwareHealthIssue(
                SoftwareHealthIssueKind.BrokenStartupEntries,
                brokenStartup,
                SoftwareHealthSeverity.Warning,
                AppSection.Startup));
        }

        var highCapabilityExtensions = extensions.Count(e => e.IsEnabled && e.RiskLevel == ExtensionRiskLevel.High);
        var elevatedExtensions = extensions.Count(e => e.IsEnabled && e.RiskLevel == ExtensionRiskLevel.Elevated);
        if (highCapabilityExtensions > 0 || elevatedExtensions > 0)
        {
            penalty += Math.Min(20, highCapabilityExtensions * 5 + elevatedExtensions * 2);
            issues.Add(new SoftwareHealthIssue(
                SoftwareHealthIssueKind.ElevatedBrowserExtensions,
                highCapabilityExtensions,
                highCapabilityExtensions > 0 ? SoftwareHealthSeverity.Warning : SoftwareHealthSeverity.Info,
                AppSection.BrowserExtensions,
                elevatedExtensions));
        }

        var unresolvedLogs = logs.Count(l => !l.ResolvedApplication);
        if (unresolvedLogs > 0)
        {
            penalty += Math.Min(10, unresolvedLogs * 2);
            issues.Add(new SoftwareHealthIssue(
                SoftwareHealthIssueKind.UnresolvedInstallLogs,
                unresolvedLogs,
                SoftwareHealthSeverity.Info,
                AppSection.InstallMonitor));
        }

        if (knownLeftovers != null)
        {
            var safeLeftovers = knownLeftovers.Count(i => i.SafetyLevel == LeftoverSafetyLevel.Safe && i.ConfidenceScore >= 90);
            if (safeLeftovers > 0)
            {
                penalty += Math.Min(15, 4 + safeLeftovers / 5);
                issues.Add(new SoftwareHealthIssue(
                    SoftwareHealthIssueKind.ConfirmedLeftovers,
                    safeLeftovers,
                    SoftwareHealthSeverity.Warning,
                    AppSection.Leftovers));
            }
        }

        if (issues.Count == 0)
        {
            issues.Add(new SoftwareHealthIssue(
                SoftwareHealthIssueKind.NoObviousIssues,
                0,
                SoftwareHealthSeverity.Info,
                AppSection.Dashboard));
        }

        return (Math.Max(0, 100 - Math.Min(100, penalty)), issues);
    }

    private static bool HasUsableUninstaller(string uninstallString)
    {
        if (string.IsNullOrWhiteSpace(uninstallString))
            return false;

        var text = uninstallString.Trim();
        if (text.StartsWith("msiexec", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("MsiExec", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("rundll32", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("powershell", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("cmd", StringComparison.OrdinalIgnoreCase))
            return true;

        string executable;
        if (text.StartsWith('"'))
        {
            var closing = text.IndexOf('"', 1);
            executable = closing > 1 ? text[1..closing] : text.Trim('"');
        }
        else
        {
            var exeIndex = text.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            executable = exeIndex >= 0 ? text[..(exeIndex + 4)] : text.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        }

        return string.IsNullOrWhiteSpace(executable) || !Path.IsPathRooted(executable) || File.Exists(executable);
    }
}

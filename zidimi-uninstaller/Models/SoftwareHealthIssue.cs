namespace Zidimi.Uninstaller.Models;

public enum SoftwareHealthSeverity
{
    Info,
    Warning,
    Critical
}

public enum SoftwareHealthIssueKind
{
    BrokenUninstallers,
    UpdatesAvailable,
    BrokenStartupEntries,
    ElevatedBrowserExtensions,
    UnresolvedInstallLogs,
    ConfirmedLeftovers,
    NoObviousIssues
}

/// <summary>
/// Semantic health finding. User-facing wording is intentionally owned by presentation.
/// SecondaryCount is used by findings that need two numeric dimensions (for example high/elevated extensions).
/// </summary>
public sealed record SoftwareHealthIssue(
    SoftwareHealthIssueKind Kind,
    int Count,
    SoftwareHealthSeverity Severity,
    AppSection NavigationSection,
    int SecondaryCount = 0);

using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.ViewModels.Items;

public sealed class SoftwareHealthIssueItem : ObservableObject
{
    public SoftwareHealthIssue Model { get; }

    public SoftwareHealthIssueItem(SoftwareHealthIssue model) => Model = model;

    public int Count => Model.Count + (Model.Kind == SoftwareHealthIssueKind.ElevatedBrowserExtensions ? Model.SecondaryCount : 0);
    public SoftwareHealthSeverity Severity => Model.Severity;
    public AppSection NavigationSection => Model.NavigationSection;

    public string Category => Model.Kind switch
    {
        SoftwareHealthIssueKind.BrokenUninstallers => LanguageManager.T("Lng.SoftwareHealth.CategoryApplications", "Applications"),
        SoftwareHealthIssueKind.UpdatesAvailable => LanguageManager.T("Lng.SoftwareHealth.CategoryUpdates", "Updates"),
        SoftwareHealthIssueKind.BrokenStartupEntries => LanguageManager.T("Lng.SoftwareHealth.CategoryStartup", "Startup"),
        SoftwareHealthIssueKind.ElevatedBrowserExtensions => LanguageManager.T("Lng.SoftwareHealth.CategoryExtensions", "Browser Extensions"),
        SoftwareHealthIssueKind.UnresolvedInstallLogs => LanguageManager.T("Lng.SoftwareHealth.CategoryMonitor", "Install Monitor"),
        SoftwareHealthIssueKind.ConfirmedLeftovers => LanguageManager.T("Lng.SoftwareHealth.CategoryLeftovers", "Leftovers"),
        _ => LanguageManager.T("Lng.SoftwareHealth.CategorySystem", "System")
    };

    public string Title => Model.Kind switch
    {
        SoftwareHealthIssueKind.BrokenUninstallers => LanguageManager.T("Lng.SoftwareHealth.IssueBrokenTitle", "Broken uninstallers"),
        SoftwareHealthIssueKind.UpdatesAvailable => LanguageManager.T("Lng.SoftwareHealth.IssueUpdatesTitle", "Software updates available"),
        SoftwareHealthIssueKind.BrokenStartupEntries => LanguageManager.T("Lng.SoftwareHealth.IssueStartupTitle", "Broken startup entries"),
        SoftwareHealthIssueKind.ElevatedBrowserExtensions => LanguageManager.T("Lng.SoftwareHealth.IssueExtensionsTitle", "Extensions with elevated capabilities"),
        SoftwareHealthIssueKind.UnresolvedInstallLogs => LanguageManager.T("Lng.SoftwareHealth.IssueLogsTitle", "Unresolved install logs"),
        SoftwareHealthIssueKind.ConfirmedLeftovers => LanguageManager.T("Lng.SoftwareHealth.IssueLeftoversTitle", "Confirmed leftover traces"),
        _ => LanguageManager.T("Lng.SoftwareHealth.IssueNoneTitle", "No obvious software maintenance issues")
    };

    public string Description => Model.Kind switch
    {
        SoftwareHealthIssueKind.BrokenUninstallers => string.Format(
            LanguageManager.T("Lng.SoftwareHealth.IssueBrokenDescription", "{0} installed application(s) have a missing or unusable uninstall command."), Model.Count),
        SoftwareHealthIssueKind.UpdatesAvailable => string.Format(
            LanguageManager.T("Lng.SoftwareHealth.IssueUpdatesDescription", "{0} WinGet package(s) have a newer version available."), Model.Count),
        SoftwareHealthIssueKind.BrokenStartupEntries => string.Format(
            LanguageManager.T("Lng.SoftwareHealth.IssueStartupDescription", "{0} enabled startup item(s) point to a missing executable."), Model.Count),
        SoftwareHealthIssueKind.ElevatedBrowserExtensions => string.Format(
            LanguageManager.T("Lng.SoftwareHealth.IssueExtensionsDescription", "{0} high-capability and {1} elevated extension(s) are enabled. Review permissions; this is not a malware verdict."), Model.Count, Model.SecondaryCount),
        SoftwareHealthIssueKind.UnresolvedInstallLogs => string.Format(
            LanguageManager.T("Lng.SoftwareHealth.IssueLogsDescription", "{0} captured installation(s) could not be mapped confidently to an installed program."), Model.Count),
        SoftwareHealthIssueKind.ConfirmedLeftovers => string.Format(
            LanguageManager.T("Lng.SoftwareHealth.IssueLeftoversDescription", "{0} high-confidence leftover trace(s) are currently known from the last Trace Cleaner scan."), Model.Count),
        _ => LanguageManager.T("Lng.SoftwareHealth.IssueNoneDescription", "The currently loaded application, package, startup, extension, and monitor data does not show an obvious issue.")
    };

    public string SeverityText => Severity switch
    {
        SoftwareHealthSeverity.Critical => LanguageManager.T("Lng.SoftwareHealth.SeverityCritical", "Needs attention"),
        SoftwareHealthSeverity.Warning => LanguageManager.T("Lng.SoftwareHealth.SeverityWarning", "Warning"),
        _ => LanguageManager.T("Lng.SoftwareHealth.SeverityInfo", "Info")
    };

    public string SeverityBadgeVariant => Severity switch
    {
        SoftwareHealthSeverity.Critical => "Danger",
        SoftwareHealthSeverity.Warning => "Info",
        _ => "Neutral"
    };

    public void RefreshLocalization()
    {
        OnPropertyChanged(nameof(Category));
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Description));
        OnPropertyChanged(nameof(SeverityText));
    }
}

using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface ISoftwareHealthService
{
    (int Score, IReadOnlyList<SoftwareHealthIssue> Issues) Evaluate(
        IEnumerable<ApplicationEntry> applications,
        IEnumerable<PackageEntry> packages,
        IEnumerable<StartupEntry> startupEntries,
        IEnumerable<BrowserExtensionEntry> browserExtensions,
        IEnumerable<InstallLogEntry> installLogs,
        IEnumerable<LeftoverItem>? knownLeftovers = null);
}

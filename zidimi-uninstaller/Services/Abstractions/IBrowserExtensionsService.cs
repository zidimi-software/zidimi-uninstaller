using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IBrowserExtensionsService
{
    Task<IReadOnlyList<BrowserExtensionEntry>> ScanAllAsync(CancellationToken cancellationToken = default);
    void OpenManagementPage(BrowserExtensionEntry? extension);
    void OpenExtensionFolder(BrowserExtensionEntry? extension);
}

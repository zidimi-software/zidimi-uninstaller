using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IBrowserExtensionsProvider
{
    IReadOnlyList<BrowserExtensionEntry> ScanAll();
    void OpenManagementPage(BrowserExtensionEntry? extension);
    void OpenExtensionFolder(BrowserExtensionEntry? extension);
}

using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.BrowserExtensions;

public sealed class WindowsBrowserExtensionsProvider : IBrowserExtensionsProvider
{
    public IReadOnlyList<BrowserExtensionEntry> ScanAll() => BrowserExtensionService.ScanAll();
    public void OpenManagementPage(BrowserExtensionEntry? extension) => BrowserExtensionService.OpenManagementPage(extension);
    public void OpenExtensionFolder(BrowserExtensionEntry? extension) => BrowserExtensionService.OpenExtensionFolder(extension);
}

using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.BrowserExtensions;

public sealed class BrowserExtensionsService : IBrowserExtensionsService
{
    private readonly IBrowserExtensionsProvider _provider;
    public BrowserExtensionsService(IBrowserExtensionsProvider provider) => _provider = provider;

    public Task<IReadOnlyList<BrowserExtensionEntry>> ScanAllAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.ScanAll, cancellationToken);

    public void OpenManagementPage(BrowserExtensionEntry? extension) => _provider.OpenManagementPage(extension);
    public void OpenExtensionFolder(BrowserExtensionEntry? extension) => _provider.OpenExtensionFolder(extension);
}

using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.StoreApps;

public sealed class StoreAppsService : IStoreAppsService
{
    private readonly IStoreAppsProvider _provider;
    public StoreAppsService(IStoreAppsProvider provider) => _provider = provider;

    public Task<IReadOnlyList<StoreAppEntry>> GetStoreAppsAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.GetStoreApps, cancellationToken);

    public Task<bool> UninstallAsync(StoreAppEntry entry, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.Uninstall(entry), cancellationToken);
}

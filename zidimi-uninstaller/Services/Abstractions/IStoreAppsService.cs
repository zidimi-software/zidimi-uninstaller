using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IStoreAppsService
{
    Task<IReadOnlyList<StoreAppEntry>> GetStoreAppsAsync(CancellationToken cancellationToken = default);
    Task<bool> UninstallAsync(StoreAppEntry entry, CancellationToken cancellationToken = default);
}

using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IStoreAppsProvider
{
    IReadOnlyList<StoreAppEntry> GetStoreApps();
    bool Uninstall(StoreAppEntry entry);
}

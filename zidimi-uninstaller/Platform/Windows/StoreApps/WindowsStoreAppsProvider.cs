using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.StoreApps;

public sealed class WindowsStoreAppsProvider : IStoreAppsProvider
{
    public IReadOnlyList<StoreAppEntry> GetStoreApps()
    {
        var apps = StoreAppService.GetStoreApps();
        foreach (var app in apps)
            app.IconData = WindowsStoreAppIconResolver.Resolve(app);
        return apps;
    }
    public bool Uninstall(StoreAppEntry entry) => StoreAppService.Uninstall(entry);
}

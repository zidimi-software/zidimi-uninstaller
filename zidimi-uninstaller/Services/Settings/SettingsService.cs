using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.Settings;

public sealed class SettingsService : ISettingsService
{
    private readonly ISettingsProvider _provider;

    public SettingsService(ISettingsProvider provider) => _provider = provider;

    public bool IsAdministrator() => _provider.IsAdministrator();
    public bool IsElevationTaskRegistered() => _provider.IsElevationTaskRegistered();
    public bool RegisterElevationTask() => _provider.RegisterElevationTask();
    public bool UnregisterElevationTask() => _provider.UnregisterElevationTask();
    public bool CreateNoUacDesktopShortcut() => _provider.CreateNoUacDesktopShortcut();
    public void ClearIconCache() => _provider.ClearIconCache();
}

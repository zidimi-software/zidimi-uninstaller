using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.Settings;

public sealed class WindowsSettingsProvider : ISettingsProvider
{
    public bool IsAdministrator() => TaskSchedulerService.IsAdministrator();
    public bool IsElevationTaskRegistered() => TaskSchedulerService.IsTaskRegistered();
    public bool RegisterElevationTask() => TaskSchedulerService.RegisterTask();
    public bool UnregisterElevationTask() => TaskSchedulerService.UnregisterTask();
    public bool CreateNoUacDesktopShortcut() => TaskSchedulerService.CreateDesktopShortcut();
    public void ClearIconCache() => IconService.ClearCache();
}

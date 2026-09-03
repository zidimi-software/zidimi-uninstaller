using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Diagnostics;

namespace Zidimi.Uninstaller.Platform.Windows.Settings;

public sealed class WindowsSettingsProvider : ISettingsProvider
{
    private readonly IAppLogger _logger;

    public WindowsSettingsProvider(IAppLogger? logger = null)
        => _logger = logger ?? NullAppLogger.Instance;
    public bool IsAdministrator() => TaskSchedulerService.IsAdministrator();
    public bool IsElevationTaskRegistered() => TaskSchedulerService.IsTaskRegistered();
    public bool RegisterElevationTask()
    {
        var success = TaskSchedulerService.RegisterTask();
        if (!success) _logger.Warning("TaskScheduler.Register", "Failed to register the elevated launch task.");
        return success;
    }
    public bool UnregisterElevationTask()
    {
        var success = TaskSchedulerService.UnregisterTask();
        if (!success) _logger.Warning("TaskScheduler.Unregister", "Failed to remove the elevated launch task.");
        return success;
    }
    public bool CreateNoUacDesktopShortcut()
    {
        var success = TaskSchedulerService.CreateDesktopShortcut();
        if (!success) _logger.Warning("TaskScheduler.Shortcut", "Failed to create the No-UAC desktop shortcut.");
        return success;
    }
    public void ClearIconCache() => IconService.ClearCache();
}

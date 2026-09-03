namespace Zidimi.Uninstaller.Services.Abstractions;

public interface ISettingsService
{
    bool IsAdministrator();
    bool IsElevationTaskRegistered();
    bool RegisterElevationTask();
    bool UnregisterElevationTask();
    bool CreateNoUacDesktopShortcut();
    void ClearIconCache();
}

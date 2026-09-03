namespace Zidimi.Uninstaller.Services.Abstractions;

public interface ISettingsProvider
{
    bool IsAdministrator();
    bool IsElevationTaskRegistered();
    bool RegisterElevationTask();
    bool UnregisterElevationTask();
    bool CreateNoUacDesktopShortcut();
    void ClearIconCache();
}

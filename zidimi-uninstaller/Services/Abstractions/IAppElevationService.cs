namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IAppElevationService
{
    bool IsAdministrator { get; }
    bool IsEnabled { get; }
    Task<bool> SetEnabledAsync(bool enabled, CancellationToken cancellationToken);
    bool CreateNoUacDesktopShortcut();
}

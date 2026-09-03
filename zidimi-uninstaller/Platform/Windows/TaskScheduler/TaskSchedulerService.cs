using System.IO;
using System.Security.Principal;
using Zidimi.Uninstaller.Infrastructure.Diagnostics;
using Zidimi.Uninstaller.Platform.Windows.TaskScheduler;

namespace Zidimi.Uninstaller.Platform.Windows;

/// <summary>
/// Compatibility facade retained for existing Windows providers.
/// New application-level elevation flow is owned by WindowsTaskSchedulerElevationService.
/// </summary>
public static class TaskSchedulerService
{
    public static bool IsAdministrator()
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch
        {
            return false;
        }
    }

    public static bool IsTaskRegistered()
        => CreateService().IsTaskRegistered;

    public static bool RegisterTask(string? executablePath = null)
    {
        // The application-level service intentionally owns the current executable path.
        // A caller-supplied path is not accepted for elevation task registration.
        if (!string.IsNullOrWhiteSpace(executablePath) &&
            !string.Equals(
                NormalizeExecutablePath(executablePath),
                NormalizeExecutablePath(Environment.ProcessPath),
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return CreateService()
            .SetEnabledAsync(true, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    public static bool UnregisterTask()
        => CreateService()
            .SetEnabledAsync(false, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

    public static bool CreateDesktopShortcut()
        => CreateService().CreateNoUacDesktopShortcut();

    public static bool RunElevatedViaTask()
        => CreateService().TryLaunchElevated();

    private static WindowsTaskSchedulerElevationService CreateService()
        => new(AppSettings.Instance, NullAppLogger.Instance);

    private static string NormalizeExecutablePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        var expanded = Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'));
        try
        {
            return Path.GetFullPath(expanded).TrimEnd('\\', '/');
        }
        catch
        {
            return expanded.TrimEnd('\\', '/');
        }
    }
}

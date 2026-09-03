using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Zidimi.Uninstaller.Infrastructure.Diagnostics;
using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.TaskScheduler;

public sealed class WindowsTaskSchedulerElevationService : IAppElevationService
{
    internal const string InstallArgument = "--install-app-elevation-task";
    internal const string RemoveArgument = "--remove-app-elevation-task";
    internal const string ScheduledStartupArgument = "--scheduled-elevated-startup";

    private const string TaskName = "ZidimiUninstaller_NoUAC";
    private const int TaskActionExec = 0;
    private const int TaskRunLevelHighest = 1;

    private readonly ISettingsStore _settingsStore;
    private readonly IAppLogger _logger;
    private readonly SemaphoreSlim _updateGate = new(1, 1);

    public WindowsTaskSchedulerElevationService(ISettingsStore settingsStore, IAppLogger logger)
    {
        _settingsStore = settingsStore;
        _logger = logger;
    }

    public bool IsAdministrator => TaskSchedulerService.IsAdministrator();

    public bool IsEnabled => _settingsStore.BypassUacViaTaskScheduler && IsTaskReady();

    public bool IsTaskRegistered => IsTaskReady();

    public async Task<bool> SetEnabledAsync(bool enabled, CancellationToken cancellationToken)
    {
        await _updateGate.WaitAsync(cancellationToken);
        try
        {
            if (enabled)
            {
                if (!IsTaskReady() && !await InstallOrRepairAsync(cancellationToken))
                {
                    SaveRequestedState(false);
                    return false;
                }

                SaveRequestedState(true);
                if (IsTaskReady())
                    return true;

                SaveRequestedState(false);
                return false;
            }

            // Disable the automatic handoff first. Even if task removal fails, the user's
            // requested state is respected on the next normal application launch.
            SaveRequestedState(false);
            return await RemoveAsync(cancellationToken);
        }
        finally
        {
            _updateGate.Release();
        }
    }

    public bool TryLaunchElevated()
    {
        if (IsAdministrator || IsScheduledStartup() || !IsEnabled)
            return false;

        try
        {
            var exitCode = RunSchtasks(
                5_000,
                "/run", "/tn", TaskName);

            if (exitCode == 0)
            {
                _logger.Information(
                    "TaskScheduler.Launch",
                    "Started Zidimi Uninstaller through the pre-approved Task Scheduler task.");
                return true;
            }

            _logger.Warning(
                "TaskScheduler.Launch",
                $"Could not start the pre-approved Task Scheduler task. ExitCode={exitCode?.ToString() ?? "null"}.");
            return false;
        }
        catch (Exception exception)
        {
            _logger.Warning(
                "TaskScheduler.Launch",
                "Could not start Zidimi Uninstaller through Task Scheduler.",
                exception);
            return false;
        }
    }

    public bool TryHandleStartupCommand(IReadOnlyList<string> arguments, out int exitCode)
    {
        exitCode = 0;
        if (arguments.Count == 0)
            return false;

        try
        {
            switch (arguments[0])
            {
                case InstallArgument:
                    exitCode = RegisterTaskDirect() ? 0 : 1;
                    return true;

                case RemoveArgument:
                    exitCode = DeleteTaskDirect() ? 0 : 1;
                    return true;

                case ScheduledStartupArgument:
                    // This process was started by the pre-approved task. Continue normal app startup.
                    return false;

                default:
                    return false;
            }
        }
        catch (Exception exception)
        {
            _logger.Warning(
                "TaskScheduler.StartupCommand",
                $"Elevation startup command '{arguments[0]}' failed.",
                exception);
            exitCode = 1;
            return true;
        }
    }

    public bool CreateNoUacDesktopShortcut()
    {
        try
        {
            var executablePath = CurrentExecutablePath;
            if (!IsTaskReady())
                return false;

            var executableDirectory = Path.GetDirectoryName(executablePath) ?? string.Empty;
            var desktopDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var shortcutPath = Path.Combine(desktopDirectory, "Zidimi Uninstaller (No UAC).lnk");
            var schtasksPath = Environment.ExpandEnvironmentVariables(@"%SystemRoot%\System32\schtasks.exe");

            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null)
                return false;

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = schtasksPath;
            shortcut.Arguments = $"/run /tn \"{TaskName}\"";
            shortcut.WorkingDirectory = executableDirectory;
            shortcut.IconLocation = $"{executablePath},0";
            shortcut.Description = "Zidimi Uninstaller - Launch with Administrator privileges without repeated UAC prompts";
            shortcut.Save();
            return true;
        }
        catch (Exception exception)
        {
            _logger.Warning(
                "TaskScheduler.Shortcut",
                "Failed to create the No-UAC desktop shortcut.",
                exception);
            return false;
        }
    }

    private async Task<bool> InstallOrRepairAsync(CancellationToken cancellationToken)
    {
        if (IsAdministrator)
            return RegisterTaskDirect();

        try
        {
            var exitCode = await RunSelfAsAdministratorAsync(InstallArgument, cancellationToken);
            return exitCode == 0 && IsTaskReady();
        }
        catch (Win32Exception exception) when (exception.NativeErrorCode == 1223)
        {
            _logger.Warning(
                "TaskScheduler.RegisterCancelled",
                "Task Scheduler registration was cancelled by the user.",
                exception,
                exception.NativeErrorCode);
            return false;
        }
        catch (Exception exception)
        {
            _logger.Warning(
                "TaskScheduler.Register",
                "Failed to register or repair the elevated launch task.",
                exception);
            return false;
        }
    }

    private async Task<bool> RemoveAsync(CancellationToken cancellationToken)
    {
        if (!TaskExists())
            return true;

        if (IsAdministrator)
            return DeleteTaskDirect();

        try
        {
            var exitCode = await RunSelfAsAdministratorAsync(RemoveArgument, cancellationToken);
            return exitCode == 0 && !TaskExists();
        }
        catch (Win32Exception exception) when (exception.NativeErrorCode == 1223)
        {
            _logger.Warning(
                "TaskScheduler.RemoveCancelled",
                "Task Scheduler removal was cancelled by the user.",
                exception,
                exception.NativeErrorCode);
            return false;
        }
        catch (Exception exception)
        {
            _logger.Warning(
                "TaskScheduler.Unregister",
                "Failed to remove the elevated launch task.",
                exception);
            return false;
        }
    }

    private bool RegisterTaskDirect()
    {
        if (!IsAdministrator)
        {
            _logger.Warning(
                "TaskScheduler.Register",
                "Administrator approval is required to modify the elevated launch task.");
            return false;
        }

        var executablePath = CurrentExecutablePath;
        if (!File.Exists(executablePath))
            return false;

        var taskAction = $"\"{executablePath}\" {ScheduledStartupArgument}";
        var exitCode = RunSchtasks(
            10_000,
            "/create", "/tn", TaskName,
            "/tr", taskAction,
            "/rl", "HIGHEST",
            "/f",
            "/sc", "ONCE",
            "/st", "00:00");

        var ready = exitCode == 0 && IsTaskReady();
        if (ready)
        {
            _logger.Information(
                "TaskScheduler.Register",
                "Registered the Zidimi Uninstaller elevated launch task.");
        }
        else
        {
            _logger.Warning(
                "TaskScheduler.Register",
                $"The elevated launch task could not be registered or verified. ExitCode={exitCode?.ToString() ?? "null"}.");
        }

        return ready;
    }

    private bool DeleteTaskDirect()
    {
        if (!TaskExists())
            return true;

        if (!IsAdministrator)
        {
            _logger.Warning(
                "TaskScheduler.Unregister",
                "Administrator approval is required to remove the elevated launch task.");
            return false;
        }

        var exitCode = RunSchtasks(
            10_000,
            "/delete", "/tn", TaskName, "/f");

        var removed = exitCode == 0 && !TaskExists();
        if (removed)
        {
            _logger.Information(
                "TaskScheduler.Unregister",
                "Removed the Zidimi Uninstaller elevated launch task.");
        }
        else
        {
            _logger.Warning(
                "TaskScheduler.Unregister",
                $"The elevated launch task could not be removed. ExitCode={exitCode?.ToString() ?? "null"}.");
        }

        return removed;
    }

    private bool IsTaskReady()
    {
        var currentExecutable = NormalizeExecutablePath(CurrentExecutablePath);
        if (string.IsNullOrWhiteSpace(currentExecutable))
            return false;

        try
        {
            var schedulerType = Type.GetTypeFromProgID("Schedule.Service");
            if (schedulerType is null)
                return false;

            dynamic scheduler = Activator.CreateInstance(schedulerType)!;
            scheduler.Connect();
            dynamic root = scheduler.GetFolder("\\");
            dynamic task = root.GetTask(TaskName);
            dynamic definition = task.Definition;
            dynamic actions = definition.Actions;

            if (!Convert.ToBoolean(task.Enabled) ||
                Convert.ToInt32(definition.Principal.RunLevel) != TaskRunLevelHighest ||
                Convert.ToInt32(actions.Count) != 1)
            {
                return false;
            }

            dynamic action = actions.Item(1);
            if (Convert.ToInt32(action.Type) != TaskActionExec)
                return false;

            var actionPath = NormalizeExecutablePath(Convert.ToString(action.Path));
            var actionArguments = Convert.ToString(action.Arguments)?.Trim() ?? string.Empty;

            return PathsEqual(actionPath, currentExecutable) &&
                   string.Equals(actionArguments, ScheduledStartupArgument, StringComparison.Ordinal);
        }
        catch
        {
            // Missing, inaccessible or outdated task => not ready for automatic elevation.
            return false;
        }
    }

    private static bool TaskExists()
    {
        try
        {
            var schedulerType = Type.GetTypeFromProgID("Schedule.Service");
            if (schedulerType is null)
                return false;

            dynamic scheduler = Activator.CreateInstance(schedulerType)!;
            scheduler.Connect();
            dynamic root = scheduler.GetFolder("\\");
            _ = root.GetTask(TaskName);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static int? RunSchtasks(int timeoutMs, params string[] arguments)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            foreach (var argument in arguments)
                startInfo.ArgumentList.Add(argument);

            using var process = Process.Start(startInfo);
            if (process is null)
                return null;

            if (!process.WaitForExit(timeoutMs))
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                    process.WaitForExit(2_000);
                }
                catch
                {
                    // Best effort: timeout is already treated as failure.
                }

                return null;
            }

            return process.ExitCode;
        }
        catch
        {
            return null;
        }
    }

    private void SaveRequestedState(bool enabled)
    {
        _settingsStore.BypassUacViaTaskScheduler = enabled;
        _settingsStore.Save();
    }

    private async Task<int> RunSelfAsAdministratorAsync(string argument, CancellationToken cancellationToken)
    {
        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = CurrentExecutablePath,
            Arguments = argument,
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = Path.GetDirectoryName(CurrentExecutablePath) ?? string.Empty
        }) ?? throw new InvalidOperationException("Could not start the elevated Zidimi Uninstaller process.");

        await process.WaitForExitAsync(cancellationToken);
        return process.ExitCode;
    }

    private static bool IsScheduledStartup()
        => Environment.GetCommandLineArgs()
            .Skip(1)
            .Any(argument => string.Equals(
                argument,
                ScheduledStartupArgument,
                StringComparison.OrdinalIgnoreCase));

    private static string CurrentExecutablePath
        => NormalizeExecutablePath(Environment.ProcessPath ?? Assembly.GetEntryAssembly()?.Location);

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

    private static bool PathsEqual(string left, string right)
        => !string.IsNullOrWhiteSpace(left)
           && !string.IsNullOrWhiteSpace(right)
           && string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}

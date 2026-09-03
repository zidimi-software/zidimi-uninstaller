using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Principal;

namespace Zidimi.Uninstaller.Platform.Windows;

public static class TaskSchedulerService
{
    public const string TaskName = "ZidimiUninstaller_NoUAC";
    private const int TaskActionExec = 0;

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

    /// <summary>
    /// A task is considered registered only when its executable action still points to the
    /// currently running Zidimi binary. This prevents a moved/updated portable installation
    /// from reporting an old task as valid.
    /// </summary>
    public static bool IsTaskRegistered()
        => IsTaskRegisteredForExecutable(GetCurrentExecutablePath());

    private static bool IsTaskRegisteredForExecutable(string? expectedExecutable)
    {
        var currentExecutable = NormalizeExecutablePath(expectedExecutable);
        if (string.IsNullOrWhiteSpace(currentExecutable)) return false;

        try
        {
            var schedulerType = Type.GetTypeFromProgID("Schedule.Service");
            if (schedulerType == null) return false;

            dynamic scheduler = Activator.CreateInstance(schedulerType)!;
            scheduler.Connect();
            dynamic root = scheduler.GetFolder("\\");
            dynamic task = root.GetTask(TaskName);
            dynamic actions = task.Definition.Actions;

            var actionCount = Convert.ToInt32(actions.Count);
            for (var i = 1; i <= actionCount; i++)
            {
                dynamic action = actions.Item(i);
                if (Convert.ToInt32(action.Type) != TaskActionExec) continue;

                var actionPath = NormalizeExecutablePath(Convert.ToString(action.Path));
                if (PathsEqual(actionPath, currentExecutable))
                    return true;
            }
        }
        catch
        {
            // Missing task, unavailable COM service, or inaccessible task => not a valid registration.
        }

        return false;
    }

    public static bool RegisterTask(string? executablePath = null)
    {
        var exe = NormalizeExecutablePath(executablePath ?? GetCurrentExecutablePath());
        if (string.IsNullOrWhiteSpace(exe) || !File.Exists(exe)) return false;

        var created = ProcessTools.RunAndWait(
            "schtasks.exe",
            $"/create /tn \"{TaskName}\" /tr \"\\\"{exe}\\\"\" /rl HIGHEST /f /sc ONCE /st 00:00",
            5_000) == 0;

        return created && IsTaskRegisteredForExecutable(exe);
    }

    public static bool UnregisterTask()
    {
        // Treat an already-missing task as a successful desired state.
        if (!TaskExists()) return true;

        return ProcessTools.RunAndWait(
            "schtasks.exe",
            $"/delete /tn \"{TaskName}\" /f",
            5_000) == 0 && !TaskExists();
    }

    public static bool CreateDesktopShortcut()
    {
        try
        {
            var exe = GetCurrentExecutablePath();
            if (string.IsNullOrWhiteSpace(exe) || !IsTaskRegistered()) return false;

            var exeDir = Path.GetDirectoryName(exe) ?? string.Empty;
            var desktopDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var shortcutPath = Path.Combine(desktopDir, "Zidimi Uninstaller (No UAC).lnk");

            var schtasksPath = Environment.ExpandEnvironmentVariables(@"%SystemRoot%\System32\schtasks.exe");

            Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return false;

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = schtasksPath;
            shortcut.Arguments = $"/run /tn \"{TaskName}\"";
            shortcut.WorkingDirectory = exeDir;
            shortcut.IconLocation = $"{exe},0";
            shortcut.Description = "Zidimi Uninstaller - Launch with Administrator privileges without UAC prompt";
            shortcut.Save();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool RunElevatedViaTask()
    {
        if (!IsTaskRegistered()) return false;

        return ProcessTools.RunAndWait(
            "schtasks.exe",
            $"/run /tn \"{TaskName}\"",
            3_000) == 0;
    }

    private static bool TaskExists()
        => ProcessTools.RunAndWait(
            "schtasks.exe",
            $"/query /tn \"{TaskName}\"",
            3_000) == 0;

    private static string GetCurrentExecutablePath()
        => NormalizeExecutablePath(Environment.ProcessPath ?? Assembly.GetEntryAssembly()?.Location);

    private static string NormalizeExecutablePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return string.Empty;
        var expanded = Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'));
        try { return Path.GetFullPath(expanded).TrimEnd('\\', '/'); }
        catch { return expanded.TrimEnd('\\', '/'); }
    }

    private static bool PathsEqual(string left, string right)
        => !string.IsNullOrWhiteSpace(left)
           && !string.IsNullOrWhiteSpace(right)
           && string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}

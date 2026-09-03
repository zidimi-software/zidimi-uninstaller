using Zidimi.Uninstaller.Platform.Windows;
using System.Diagnostics;
using System.Reflection;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.WindowsFeatures;

public sealed class WindowsFeaturesProvider : IWindowsFeaturesProvider
{
    public bool IsAdministrator() => TaskSchedulerService.IsAdministrator();
    public IReadOnlyList<WindowsFeatureEntry> GetFeatures() => WindowsFeatureService.GetFeatures();
    public bool SetFeatureState(WindowsFeatureEntry feature, bool enabled)
        => WindowsFeatureService.SetFeatureState(feature, enabled);

    public bool RestartElevated()
    {
        try
        {
            var executable = Environment.ProcessPath ?? Assembly.GetEntryAssembly()?.Location;
            if (string.IsNullOrWhiteSpace(executable))
                return false;

            Process.Start(new ProcessStartInfo
            {
                FileName = executable,
                UseShellExecute = true,
                Verb = "runas"
            });
            return true;
        }
        catch
        {
            return false;
        }
    }
}

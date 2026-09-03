using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IWindowsFeaturesProvider
{
    bool IsAdministrator();
    IReadOnlyList<WindowsFeatureEntry> GetFeatures();
    bool SetFeatureState(WindowsFeatureEntry feature, bool enabled);
    bool RestartElevated();
}

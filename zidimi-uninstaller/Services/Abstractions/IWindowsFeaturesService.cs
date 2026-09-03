using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IWindowsFeaturesService
{
    bool IsAdministrator();
    Task<IReadOnlyList<WindowsFeatureEntry>> GetFeaturesAsync(CancellationToken cancellationToken = default);
    Task<bool> SetFeatureStateAsync(WindowsFeatureEntry feature, bool enabled, CancellationToken cancellationToken = default);
    bool RestartElevated();
}

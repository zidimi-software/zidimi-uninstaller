using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.WindowsFeatures;

public sealed class WindowsFeaturesService : IWindowsFeaturesService
{
    private readonly IWindowsFeaturesProvider _provider;

    public WindowsFeaturesService(IWindowsFeaturesProvider provider) => _provider = provider;

    public bool IsAdministrator() => _provider.IsAdministrator();

    public Task<IReadOnlyList<WindowsFeatureEntry>> GetFeaturesAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.GetFeatures, cancellationToken);

    public Task<bool> SetFeatureStateAsync(
        WindowsFeatureEntry feature,
        bool enabled,
        CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.SetFeatureState(feature, enabled), cancellationToken);

    public bool RestartElevated() => _provider.RestartElevated();
}

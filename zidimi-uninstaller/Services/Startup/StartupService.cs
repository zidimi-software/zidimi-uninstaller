using System.Windows.Media;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.Startup;

public sealed class StartupService : IStartupService
{
    private readonly IStartupProvider _provider;

    public StartupService(IStartupProvider provider) => _provider = provider;

    public Task<IReadOnlyList<StartupEntry>> GetEntriesAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.GetEntries, cancellationToken);

    public Task<ImageSource> GetIconAsync(string? path, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.GetIcon(path), cancellationToken);

    public bool SetEnabled(StartupEntry entry, bool enabled) => _provider.SetEnabled(entry, enabled);
    public void OpenRegistryKey(string keyPath) => _provider.OpenRegistryKey(keyPath);
    public bool OpenCommandLocation(StartupEntry entry) => _provider.OpenCommandLocation(entry);
}

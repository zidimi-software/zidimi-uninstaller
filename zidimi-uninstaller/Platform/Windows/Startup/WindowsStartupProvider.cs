using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Diagnostics;

namespace Zidimi.Uninstaller.Platform.Windows.Startup;

public sealed class WindowsStartupProvider : IStartupProvider
{
    private readonly IAppLogger _logger;

    public WindowsStartupProvider(IAppLogger? logger = null)
        => _logger = logger ?? NullAppLogger.Instance;
    public IReadOnlyList<StartupEntry> GetEntries() => StartupService.GetEntries();
    public byte[] GetIconData(string? path) => IconDataService.GetIconData(path);
    public bool SetEnabled(StartupEntry entry, bool enabled)
    {
        var success = StartupService.SetEnabled(entry, enabled);
        if (!success)
            _logger.Warning("Startup.SetEnabled", $"Failed to set startup entry '{entry.Name}' enabled={enabled}.");
        return success;
    }
    public void OpenRegistryKey(string keyPath) => StartupService.OpenRegistryKey(keyPath);
    public bool OpenCommandLocation(StartupEntry entry) => StartupService.OpenCommandLocation(entry);
}

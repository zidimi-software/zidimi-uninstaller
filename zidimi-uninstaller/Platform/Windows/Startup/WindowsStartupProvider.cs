using Zidimi.Uninstaller.Platform.Windows;
using System.Windows.Media;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.Startup;

public sealed class WindowsStartupProvider : IStartupProvider
{
    public IReadOnlyList<StartupEntry> GetEntries() => StartupService.GetEntries();
    public ImageSource GetIcon(string? path) => IconService.GetIcon(path);
    public bool SetEnabled(StartupEntry entry, bool enabled) => StartupService.SetEnabled(entry, enabled);
    public void OpenRegistryKey(string keyPath) => StartupService.OpenRegistryKey(keyPath);
    public bool OpenCommandLocation(StartupEntry entry) => StartupService.OpenCommandLocation(entry);
}

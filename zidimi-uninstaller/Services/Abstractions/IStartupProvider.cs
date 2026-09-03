using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IStartupProvider
{
    IReadOnlyList<StartupEntry> GetEntries();
    byte[] GetIconData(string? path);
    bool SetEnabled(StartupEntry entry, bool enabled);
    void OpenRegistryKey(string keyPath);
    bool OpenCommandLocation(StartupEntry entry);
}

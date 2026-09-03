using System.Windows.Media;
using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IStartupService
{
    Task<IReadOnlyList<StartupEntry>> GetEntriesAsync(CancellationToken cancellationToken = default);
    Task<ImageSource> GetIconAsync(string? path, CancellationToken cancellationToken = default);
    bool SetEnabled(StartupEntry entry, bool enabled);
    void OpenRegistryKey(string keyPath);
    bool OpenCommandLocation(StartupEntry entry);
}

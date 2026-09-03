using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IUninstallHistoryService
{
    IReadOnlyList<UninstallHistoryEntry> Load();
    void Add(UninstallHistoryEntry entry);
    void Clear();
}

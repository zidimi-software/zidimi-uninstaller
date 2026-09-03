namespace Zidimi.Uninstaller.Models;

public sealed record DeepCleanResult(
    int DeletedCount,
    long FreedBytes,
    IReadOnlyList<LeftoverItem> DeletedItems);

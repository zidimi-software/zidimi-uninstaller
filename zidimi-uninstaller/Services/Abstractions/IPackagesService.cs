using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IPackagesService
{
    Task<IReadOnlyList<PackageEntry>> GetInstalledPackagesAsync(CancellationToken cancellationToken = default);
    Task<bool> UninstallPackageAsync(PackageEntry package, CancellationToken cancellationToken = default);
    Task<bool> UpgradePackageAsync(PackageEntry package, CancellationToken cancellationToken = default);
}

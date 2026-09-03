using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Services.Packages;

public sealed class PackagesService : IPackagesService
{
    private readonly IPackagesProvider _provider;
    public PackagesService(IPackagesProvider provider) => _provider = provider;

    public Task<IReadOnlyList<PackageEntry>> GetInstalledPackagesAsync(CancellationToken cancellationToken = default)
        => Task.Run(_provider.GetInstalledPackages, cancellationToken);

    public Task<bool> UninstallPackageAsync(PackageEntry package, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.UninstallPackage(package), cancellationToken);

    public Task<bool> UpgradePackageAsync(PackageEntry package, CancellationToken cancellationToken = default)
        => Task.Run(() => _provider.UpgradePackage(package), cancellationToken);
}

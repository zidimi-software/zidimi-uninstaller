using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.Services.Abstractions;

public interface IPackagesProvider
{
    IReadOnlyList<PackageEntry> GetInstalledPackages();
    bool UninstallPackage(PackageEntry package);
    bool UpgradePackage(PackageEntry package);
}

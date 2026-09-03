using Zidimi.Uninstaller.Platform.Windows;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;

namespace Zidimi.Uninstaller.Platform.Windows.Packages;

public sealed class WindowsPackagesProvider : IPackagesProvider
{
    public IReadOnlyList<PackageEntry> GetInstalledPackages() => WinGetService.GetInstalledPackages();
    public bool UninstallPackage(PackageEntry package) => WinGetService.UninstallPackage(package);
    public bool UpgradePackage(PackageEntry package) => WinGetService.UpgradePackage(package);
}

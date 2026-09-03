using Zidimi.Uninstaller.Platform.Windows.BrowserExtensions;
using Zidimi.Uninstaller.Platform.Windows.InstallMonitor;
using Zidimi.Uninstaller.Platform.Windows.Leftovers;
using Zidimi.Uninstaller.Platform.Windows.Packages;
using Zidimi.Uninstaller.Platform.Windows.StoreApps;
using Zidimi.Uninstaller.Services.BrowserExtensions;
using Zidimi.Uninstaller.Services.InstallMonitor;
using Zidimi.Uninstaller.Services.Leftovers;
using Zidimi.Uninstaller.Services.Packages;
using Zidimi.Uninstaller.Services.StoreApps;
using Zidimi.Uninstaller.Platform.Windows.Applications;
using Zidimi.Uninstaller.Platform.Windows.DeepClean;
using Zidimi.Uninstaller.Platform.Windows.RecoveryVault;
using Zidimi.Uninstaller.Platform.Windows.Settings;
using Zidimi.Uninstaller.Platform.Windows.Startup;
using Zidimi.Uninstaller.Platform.Windows.WindowsFeatures;
using Zidimi.Uninstaller.Services.Applications;
using Zidimi.Uninstaller.Services.DeepClean;
using Zidimi.Uninstaller.Services.RecoveryVault;
using Zidimi.Uninstaller.Services.Settings;
using Zidimi.Uninstaller.Services.Startup;
using Zidimi.Uninstaller.Services.WindowsFeatures;
using Zidimi.Uninstaller.Services.History;
using Zidimi.Uninstaller.Services.SoftwareHealth;
using Zidimi.Uninstaller.ViewModels;

namespace Zidimi.Uninstaller.Infrastructure.Composition;

public static class AppCompositionRoot
{
    public static MainViewModel CreateMainViewModel()
    {
        ISettingsStore settingsStore = AppSettings.Instance;
        var applications = new ApplicationsService(new WindowsApplicationsProvider());
        var startup = new StartupService(new WindowsStartupProvider());
        var settings = new SettingsService(new WindowsSettingsProvider());
        var windowsFeatures = new WindowsFeaturesService(new WindowsFeaturesProvider());
        var deepClean = new DeepCleanService(new WindowsDeepCleanProvider());
        var recoveryVault = new RecoveryVaultService(new WindowsRecoveryVaultProvider());
        var browserExtensions = new BrowserExtensionsService(new WindowsBrowserExtensionsProvider());
        var storeApps = new StoreAppsService(new WindowsStoreAppsProvider());
        var packages = new PackagesService(new WindowsPackagesProvider());
        var leftovers = new LeftoversService(new WindowsLeftoversProvider());
        var installMonitor = new InstallMonitorService(new WindowsInstallMonitorProvider());
        var history = new UninstallHistoryService();
        var softwareHealth = new SoftwareHealthService();

        return new MainViewModel(
            applications,
            startup,
            settings,
            windowsFeatures,
            deepClean,
            recoveryVault,
            browserExtensions,
            storeApps,
            packages,
            leftovers,
            installMonitor,
            history,
            softwareHealth,
            settingsStore);
    }
}

using System.Windows;
using Zidimi.Uninstaller.Infrastructure.Appearance;
using Zidimi.Uninstaller.Infrastructure.Diagnostics;
using Zidimi.Uninstaller.Platform.Windows.Applications;
using Zidimi.Uninstaller.Platform.Windows.BrowserExtensions;
using Zidimi.Uninstaller.Platform.Windows.DeepClean;
using Zidimi.Uninstaller.Platform.Windows.InstallMonitor;
using Zidimi.Uninstaller.Platform.Windows.Leftovers;
using Zidimi.Uninstaller.Platform.Windows.Packages;
using Zidimi.Uninstaller.Platform.Windows.RecoveryVault;
using Zidimi.Uninstaller.Platform.Windows.Settings;
using Zidimi.Uninstaller.Platform.Windows.Startup;
using Zidimi.Uninstaller.Platform.Windows.StoreApps;
using Zidimi.Uninstaller.Platform.Windows.TaskScheduler;
using Zidimi.Uninstaller.Platform.Windows.WindowsFeatures;
using Zidimi.Uninstaller.Services.Applications;
using Zidimi.Uninstaller.Services.BrowserExtensions;
using Zidimi.Uninstaller.Services.DeepClean;
using Zidimi.Uninstaller.Services.History;
using Zidimi.Uninstaller.Services.InstallMonitor;
using Zidimi.Uninstaller.Services.Leftovers;
using Zidimi.Uninstaller.Services.Packages;
using Zidimi.Uninstaller.Services.RecoveryVault;
using Zidimi.Uninstaller.Services.Settings;
using Zidimi.Uninstaller.Services.SoftwareHealth;
using Zidimi.Uninstaller.Services.Startup;
using Zidimi.Uninstaller.Services.StoreApps;
using Zidimi.Uninstaller.Services.WindowsFeatures;
using Zidimi.Uninstaller.ViewModels;

namespace Zidimi.Uninstaller;

public partial class App : Application
{
    private IAppLogger? _logger;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settingsStore = AppSettings.Instance;
        _logger = new FileAppLogger();
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        var appElevationService = new WindowsTaskSchedulerElevationService(settingsStore, _logger);
        if (appElevationService.TryHandleStartupCommand(e.Args, out var elevationExitCode))
        {
            Shutdown(elevationExitCode);
            return;
        }

        // A standard-user process hands off once to the pre-approved highest-privilege task.
        // The scheduled instance carries --scheduled-elevated-startup and continues normally.
        if (appElevationService.TryLaunchElevated())
        {
            Shutdown();
            return;
        }

        _ = LanguageManager.Instance;
        ThemeManager.Apply(settingsStore.UseDarkTheme);

        var mainWindow = new MainWindow(CreateMainViewModel(_logger, settingsStore, appElevationService));
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        DispatcherUnhandledException -= OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException -= OnUnhandledException;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
        base.OnExit(e);
    }

    private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        => _logger?.Error("App.DispatcherUnhandledException", "Unhandled exception on the WPF dispatcher.", e.Exception);

    private void OnUnhandledException(object? sender, UnhandledExceptionEventArgs e)
        => _logger?.Error(
            "App.UnhandledException",
            $"Unhandled AppDomain exception. IsTerminating={e.IsTerminating}.",
            e.ExceptionObject as Exception);

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        => _logger?.Error("App.UnobservedTaskException", "Unobserved task exception.", e.Exception);

    private static MainViewModel CreateMainViewModel(
        IAppLogger logger,
        ISettingsStore settingsStore,
        IAppElevationService appElevationService)
    {

        var applications = new ApplicationsService(new WindowsApplicationsProvider());
        var startup = new StartupService(new WindowsStartupProvider(logger));
        var settings = new SettingsService(new WindowsSettingsProvider(logger));
        var windowsFeatures = new WindowsFeaturesService(new WindowsFeaturesProvider());
        var deepClean = new DeepCleanService(new WindowsDeepCleanProvider());
        var recoveryVault = new RecoveryVaultService(new WindowsRecoveryVaultProvider());
        var browserExtensions = new BrowserExtensionsService(new WindowsBrowserExtensionsProvider());
        var storeApps = new StoreAppsService(new WindowsStoreAppsProvider());
        var packages = new PackagesService(new WindowsPackagesProvider());
        var leftovers = new LeftoversService(new WindowsLeftoversProvider());
        var installMonitor = new InstallMonitorService(new WindowsInstallMonitorProvider(logger));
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
            settingsStore,
            appElevationService);
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.ViewModels;

public class MainViewModel : ObservableObject, IDisposable
{
    private readonly IApplicationsService _applicationsService;
    private readonly ISettingsStore _settingsStore;
    private sealed record NavigationDefinition(
        AppSection Section,
        string NavTextKey,
        string NavFallback,
        string TitleKey,
        string TitleFallback,
        string SubtitleKey,
        string SubtitleFallback,
        string IconResourceKey,
        object ViewModel);

    private readonly IReadOnlyList<NavigationDefinition> _navigation;
    private readonly IReadOnlyDictionary<AppSection, NavigationDefinition> _navigationBySection;
    private AppSection _currentSection = AppSection.Dashboard;
    private object? _currentView;
    private string _pageTitle = string.Empty;
    private string _pageSubtitle = string.Empty;
    private bool _isAboutModalOpen;
    private bool _isSettingsActive;
    private bool _showHeaderActions;
    private readonly SemaphoreSlim _reloadGate = new(1, 1);
    private Task? _initializationTask;

    public ObservableCollection<NavItem> NavItems { get; } = new();

    public DashboardViewModel Dashboard { get; }
    public ApplicationsViewModel Applications { get; }
    public StoreAppsViewModel StoreApps { get; }
    public StartupViewModel Startup { get; }
    public SettingsViewModel Settings { get; }
    public PackagesViewModel Packages { get; }
    public WindowsFeaturesViewModel WindowsFeatures { get; }
    public DeepCleanViewModel DeepClean { get; }
    public LeftoversViewModel Leftovers { get; }
    public HistoryViewModel History { get; }
    public InstallMonitorViewModel InstallMonitor { get; }
    public BrowserExtensionsViewModel BrowserExtensions { get; }
    public SoftwareHealthViewModel SoftwareHealth { get; }
    public RecoveryVaultViewModel RecoveryVault { get; }
    public BatchViewModel Batch { get; }
    public ForceViewModel Force { get; }
    public ToolsViewModel Tools { get; }
    public HunterViewModel Hunter { get; }

    public object? CurrentView
    {
        get => _currentView;
        private set => SetProperty(ref _currentView, value);
    }

    public string PageTitle
    {
        get => _pageTitle;
        private set => SetProperty(ref _pageTitle, value);
    }

    public string PageSubtitle
    {
        get => _pageSubtitle;
        private set => SetProperty(ref _pageSubtitle, value);
    }

    public bool IsAboutModalOpen
    {
        get => _isAboutModalOpen;
        set => SetProperty(ref _isAboutModalOpen, value);
    }

    public bool IsSettingsActive
    {
        get => _isSettingsActive;
        private set => SetProperty(ref _isSettingsActive, value);
    }

    public bool ShowHeaderActions
    {
        get => _showHeaderActions;
        private set => SetProperty(ref _showHeaderActions, value);
    }

    public string AppVersion { get; }

    public RelayCommand NavigateCommand { get; }
    public AsyncRelayCommand ReloadAllCommand { get; }
    public RelayCommand OpenAboutCommand { get; }
    public RelayCommand CloseAboutCommand { get; }
    public RelayCommand OpenGitHubCommand { get; }
    public RelayCommand OpenReleasesCommand { get; }
    public RelayCommand OpenIssuesCommand { get; }

    public MainViewModel(
        IApplicationsService applicationsService,
        IStartupService startupService,
        ISettingsService settingsService,
        IWindowsFeaturesService windowsFeaturesService,
        IDeepCleanService deepCleanService,
        IRecoveryVaultService recoveryVaultService,
        IBrowserExtensionsService browserExtensionsService,
        IStoreAppsService storeAppsService,
        IPackagesService packagesService,
        ILeftoversService leftoversService,
        IInstallMonitorService installMonitorService,
        IUninstallHistoryService historyService,
        ISoftwareHealthService softwareHealthService,
        ISettingsStore settingsStore,
        IAppElevationService appElevationService)
    {
        _applicationsService = applicationsService;
        _settingsStore = settingsStore;
        AppVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "2.3.0";

        Dashboard = new DashboardViewModel();
        Applications = new ApplicationsViewModel(applicationsService, historyService, settingsStore);
        StoreApps = new StoreAppsViewModel(storeAppsService, settingsStore);
        Startup = new StartupViewModel(startupService);
        Packages = new PackagesViewModel(packagesService);
        WindowsFeatures = new WindowsFeaturesViewModel(windowsFeaturesService);
        Settings = new SettingsViewModel(settingsService, settingsStore, appElevationService);
        DeepClean = new DeepCleanViewModel(deepCleanService, settingsStore);
        Leftovers = new LeftoversViewModel(leftoversService, settingsStore);
        History = new HistoryViewModel(historyService);
        InstallMonitor = new InstallMonitorViewModel(installMonitorService, settingsStore);
        BrowserExtensions = new BrowserExtensionsViewModel(browserExtensionsService);
        SoftwareHealth = new SoftwareHealthViewModel(softwareHealthService);
        RecoveryVault = new RecoveryVaultViewModel(recoveryVaultService);
        Batch = new BatchViewModel();
        Force = new ForceViewModel();
        Tools = new ToolsViewModel();
        Hunter = new HunterViewModel();

        _navigation = CreateNavigationDefinitions();
        _navigationBySection = _navigation.ToDictionary(item => item.Section);

        NavigateCommand = new RelayCommand(parameter => Navigate(parameter is AppSection section ? section : AppSection.Dashboard));
        ReloadAllCommand = new AsyncRelayCommand(async _ => await ReloadAllAsync());
        OpenAboutCommand = new RelayCommand(_ => IsAboutModalOpen = true);
        CloseAboutCommand = new RelayCommand(_ => IsAboutModalOpen = false);
        OpenGitHubCommand = new RelayCommand(_ => _applicationsService.OpenUrl("https://github.com/khanh779-9/zidimi-uninstaller"));
        OpenReleasesCommand = new RelayCommand(_ => _applicationsService.OpenUrl("https://github.com/khanh779-9/zidimi-uninstaller/releases"));
        OpenIssuesCommand = new RelayCommand(_ => _applicationsService.OpenUrl("https://github.com/khanh779-9/zidimi-uninstaller/issues"));

        Applications.ReloadRequested += RefreshDashboardSnapshot;
        Applications.HistoryChanged += () =>
        {
            History.Load();
            RecoveryVault.Load();
        };
        StoreApps.ReloadRequested += RefreshDashboardSnapshot;
        Settings.ReloadDataRequested += () => _ = ReloadAllAsync();
        Dashboard.RescanRequested += ReloadDashboardAsync;
        Dashboard.ReloadAllRequested += ReloadAllAsync;
        Applications.DeepCleanRequested += async app => await DeepClean.StartScanAsync(app);
        History.ScanLeftoversRequested += async app => await DeepClean.StartScanAsync(app);
        InstallMonitor.ScanLeftoversRequested += async app => await DeepClean.StartScanAsync(app);
        InstallMonitor.RollbackCompleted += () =>
        {
            RecoveryVault.Load();
            _ = ReloadAllAsync();
        };
        SoftwareHealth.RefreshRequested += ReloadAllAsync;
        SoftwareHealth.NavigateRequested += Navigate;
        DeepClean.CleanCompleted += () =>
        {
            RecoveryVault.Load();
            _ = ReloadAllAsync();
        };
        RecoveryVault.Restored += () => _ = ReloadAllAsync();
        LanguageManager.Instance.LanguageChanged += OnLanguageChanged;

        RefreshNavigationLabels();
        Navigate(_currentSection);
    }

    public void Navigate(AppSection section)
    {
        if (!_navigationBySection.TryGetValue(section, out var destination))
            return;

        if (destination.Section == AppSection.Applications)
            Applications.HideSystemComponents = _settingsStore.HideSystemComponents;
        if (destination.Section == AppSection.SoftwareHealth)
            RefreshSoftwareHealthSnapshot();
        if (destination.Section == AppSection.RecoveryVault)
            RecoveryVault.Load();

        _currentSection = destination.Section;
        PageTitle = LanguageManager.T(destination.TitleKey, destination.TitleFallback);
        PageSubtitle = LanguageManager.T(destination.SubtitleKey, destination.SubtitleFallback);
        CurrentView = destination.ViewModel;
        IsSettingsActive = destination.Section == AppSection.Settings;
        ShowHeaderActions = destination.Section == AppSection.Dashboard;

        foreach (var navItem in NavItems)
            navItem.IsActive = navItem.Section == destination.Section;
    }

    public Task InitializeAsync() => _initializationTask ??= ReloadAllAsync();

    public async Task ReloadAllAsync()
    {
        await _reloadGate.WaitAsync();

        try
        {
            await ReloadCoreAsync(loadAllModules: true);
        }
        finally
        {
            _reloadGate.Release();
        }
    }

    private async Task ReloadDashboardAsync()
    {
        await _reloadGate.WaitAsync();

        try
        {
            await ReloadCoreAsync(loadAllModules: false);
        }
        finally
        {
            _reloadGate.Release();
        }
    }

    public void Dispose()
    {
        LanguageManager.Instance.LanguageChanged -= OnLanguageChanged;
        Applications.Dispose();
        StoreApps.Dispose();
        History.Dispose();
        InstallMonitor.Dispose();
        RecoveryVault.Dispose();
        SoftwareHealth.Dispose();
        GC.SuppressFinalize(this);
    }

    private void OnLanguageChanged()
    {
        RefreshNavigationLabels();
        RefreshSoftwareHealthSnapshot();
        Navigate(_currentSection);
    }

    private void RefreshNavigationLabels()
    {
        foreach (var definition in _navigation)
        {
            var title = LanguageManager.T(definition.NavTextKey, definition.NavFallback);
            var existing = NavItems.FirstOrDefault(item => item.Section == definition.Section);

            if (existing is not null)
            {
                existing.Title = title;
                UpdateNavBadges();
                continue;
            }

            NavItems.Add(new NavItem
            {
                Section = definition.Section,
                Title = title,
                Icon = FindGeometry(definition.IconResourceKey)
            });
        }

        UpdateNavBadges();
    }

    private void UpdateNavBadges()
    {
        var healthItem = NavItems.FirstOrDefault(i => i.Section == AppSection.SoftwareHealth);
        if (healthItem is not null)
        {
            var count = SoftwareHealth.Issues.Count(i => i.Count > 0);
            healthItem.Badge = count > 0 ? count.ToString() : string.Empty;
        }
    }

    private async Task ReloadCoreAsync(bool loadAllModules)
    {
        Applications.HideSystemComponents = _settingsStore.HideSystemComponents;
        Dashboard.IsLoading = true;

        var applicationsTask = Applications.LoadAsync();
        var storeAppsTask = StoreApps.LoadAsync();
        var startupTask = Startup.LoadAsync();

        var packagesTask = loadAllModules ? Packages.LoadAsync() : Task.CompletedTask;
        var featuresTask = loadAllModules ? WindowsFeatures.LoadAsync() : Task.CompletedTask;
        var browserExtensionsTask = loadAllModules ? BrowserExtensions.LoadAsync() : Task.CompletedTask;

        try
        {
            // Dashboard only depends on these three data sources. Show it as soon as they are ready
            // instead of waiting for WinGet and DISM scans to finish.
            await Task.WhenAll(applicationsTask, storeAppsTask, startupTask);
            RefreshDashboardSnapshot();
            Dashboard.IsLoading = false;

            await Task.WhenAll(packagesTask, featuresTask, browserExtensionsTask);
            if (loadAllModules)
            {
                InstallMonitor.LoadLogs();
                RecoveryVault.Load();
                RefreshSoftwareHealthSnapshot();
            }
        }
        finally
        {
            // Keep a best-effort snapshot even when one source fails internally.
            RefreshDashboardSnapshot();
            Dashboard.IsLoading = false;
        }
    }

    private void RefreshDashboardSnapshot()
        => Dashboard.UpdateFromLoadedData(Applications.Apps, StoreApps.Apps.Count, Startup.Entries.Count);

    private void RefreshSoftwareHealthSnapshot()
    {
        SoftwareHealth.Update(
            Applications.Apps,
            Packages.Packages,
            Startup.Entries,
            BrowserExtensions.Extensions,
            InstallMonitor.Logs,
            Leftovers.Items);
        UpdateNavBadges();
    }

    private IReadOnlyList<NavigationDefinition> CreateNavigationDefinitions() =>
    [
        new(
            AppSection.Dashboard, "Lng.Sidebar.Dashboard", "Dashboard",
            "Lng.Pages.DashboardTitle", "Dashboard",
            "Lng.Pages.DashboardSubtitle", "Quick overview of installed applications",
            "StrokeIconDashboard", Dashboard),
        new(
            AppSection.SoftwareHealth, "Lng.Sidebar.SoftwareHealth", "Software Health",
            "Lng.Pages.SoftwareHealthTitle", "Software Health",
            "Lng.Pages.SoftwareHealthSubtitle", "Review software maintenance signals from loaded system data",
            "StrokeIconHeart", SoftwareHealth),
        new(
            AppSection.Applications, "Lng.Sidebar.Applications", "Applications",
            "Lng.Pages.AppsTitle", "Installed Applications",
            "Lng.Pages.AppsSubtitle", "Manage and uninstall software",
            "StrokeIconApps", Applications),
        new(
            AppSection.StoreApps, "Lng.Sidebar.StoreApps", "Store Apps",
            "Lng.Pages.StoreTitle", "Microsoft Store Apps",
            "Lng.Pages.StoreSubtitle", "Manage UWP/MSIX packages",
            "StrokeIconStore", StoreApps),
        new(
            AppSection.Packages, "Lng.Sidebar.Packages", "WinGet",
            "Lng.Pages.PackagesTitle", "WinGet Packages",
            "Lng.Pages.PackagesSubtitle", "Manage modern software packages",
            "StrokeIconFolder", Packages),
        new(
            AppSection.WindowsFeatures, "Lng.Sidebar.Features", "Features",
            "Lng.Pages.FeaturesTitle", "Windows Features",
            "Lng.Pages.FeaturesSubtitle", "Enable or disable optional features (DISM)",
            "StrokeIconFeatures", WindowsFeatures),
        new(
            AppSection.Startup, "Lng.Sidebar.Startup", "Startup",
            "Lng.Pages.StartupTitle", "Windows Startup",
            "Lng.Pages.StartupSubtitle", "Manage auto-start programs",
            "StrokeIconStartup", Startup),
        new(
            AppSection.BrowserExtensions, "Lng.Sidebar.BrowserExtensions", "Browser Extensions",
            "Lng.Pages.BrowserExtensionsTitle", "Browser Extensions",
            "Lng.Pages.BrowserExtensionsSubtitle", "Review extensions, profiles, permissions, and capability signals",
            "StrokeIconPuzzle", BrowserExtensions),
        new(
            AppSection.InstallMonitor, "Lng.Sidebar.InstallMonitor", "Install Monitor",
            "Lng.Pages.InstallMonitorTitle", "Install Monitor",
            "Lng.Pages.InstallMonitorSubtitle", "Record installation changes and review logged programs",
            "StrokeIconActivity", InstallMonitor),
        new(
            AppSection.Leftovers, "Lng.Sidebar.Leftovers", "Trace Cleaner",
            "Lng.Pages.LeftoversTitle", "Leftovers Cleaner",
            "Lng.Pages.LeftoversSubtitle", "Scan and clean orphaned files, folders, and registry keys",
            "StrokeIconTrash", Leftovers),
        new(
            AppSection.RecoveryVault, "Lng.RecoveryVaultV2.Sidebar_RecoveryVault", "Recovery Vault",
            "Lng.RecoveryVaultV2.Pages_RecoveryVaultTitle", "Recovery Vault",
            "Lng.RecoveryVaultV2.Pages_RecoveryVaultSubtitle", "Restore protected cleanup transactions without overwriting newer data",
            "StrokeIconRestore", RecoveryVault),
        new(
            AppSection.History, "Lng.Sidebar.History", "History",
            "Lng.Pages.HistoryTitle", "Uninstall History",
            "Lng.Pages.HistorySubtitle", "Review completed, failed, and force-uninstall operations",
            "StrokeIconHistory", History),
        new(
            AppSection.Settings, "Lng.Sidebar.Settings", "Settings",
            "Lng.Pages.SettingsTitle", "Preferences",
            "Lng.Pages.SettingsSubtitle", "Application behavior and configuration",
            "StrokeIconSettings", Settings),
        new(
            AppSection.Batch, "Lng.Sidebar.Batch", "Batch Uninstall",
            "Lng.Pages.BatchTitle", "Batch Uninstall",
            "Lng.Pages.BatchSubtitle", "Uninstall multiple applications at once",
            "StrokeIconFolder", Batch),
        new(
            AppSection.Force, "Lng.Sidebar.Force", "Force Uninstall",
            "Lng.Pages.ForceTitle", "Force Uninstall",
            "Lng.Pages.ForceSubtitle", "Force remove stubborn applications",
            "StrokeIconDanger", Force),
        new(
            AppSection.Tools, "Lng.Sidebar.Tools", "Tools",
            "Lng.Pages.ToolsTitle", "Tools",
            "Lng.Pages.ToolsSubtitle", "System utilities and maintenance",
            "StrokeIconTools", Tools),
        new(
            AppSection.Hunter, "Lng.Sidebar.Hunter", "Hunter",
            "Lng.Pages.HunterTitle", "Hunter",
            "Lng.Pages.HunterSubtitle", "Scan and target applications for uninstall",
            "StrokeIconHunter", Hunter)
    ];

    private static Geometry? FindGeometry(string resourceKey)
        => Application.Current.TryFindResource(resourceKey) as Geometry;
}

using System;
using System.Collections.ObjectModel;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Notifications;
using Zidimi.Uninstaller.Infrastructure.Appearance;

namespace Zidimi.Uninstaller.ViewModels;

public class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly ISettingsStore _settingsStore;
    private readonly IAppElevationService _appElevationService;
    private bool _bypassUacViaTaskScheduler;

    public bool HideSystemComponents
    {
        get => _settingsStore.HideSystemComponents;
        set
        {
            if (_settingsStore.HideSystemComponents == value) return;
            _settingsStore.HideSystemComponents = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool PreferQuietUninstall
    {
        get => _settingsStore.PreferQuietUninstall;
        set
        {
            if (_settingsStore.PreferQuietUninstall == value) return;
            _settingsStore.PreferQuietUninstall = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool ConfirmBeforeUninstall
    {
        get => _settingsStore.ConfirmBeforeUninstall;
        set
        {
            if (_settingsStore.ConfirmBeforeUninstall == value) return;
            _settingsStore.ConfirmBeforeUninstall = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool EnableDeepClean
    {
        get => _settingsStore.EnableDeepClean;
        set
        {
            if (_settingsStore.EnableDeepClean == value) return;
            _settingsStore.EnableDeepClean = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool CreateRestorePoint
    {
        get => _settingsStore.CreateRestorePoint;
        set
        {
            if (_settingsStore.CreateRestorePoint == value) return;
            _settingsStore.CreateRestorePoint = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool AutoKillProcesses
    {
        get => _settingsStore.AutoKillProcesses;
        set
        {
            if (_settingsStore.AutoKillProcesses == value) return;
            _settingsStore.AutoKillProcesses = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool SendToRecycleBin
    {
        get => _settingsStore.SendToRecycleBin;
        set
        {
            if (_settingsStore.SendToRecycleBin == value) return;
            _settingsStore.SendToRecycleBin = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }

    public bool EnableRecoveryVault
    {
        get => _settingsStore.EnableRecoveryVault;
        set
        {
            if (_settingsStore.EnableRecoveryVault == value) return;
            _settingsStore.EnableRecoveryVault = value;
            _settingsStore.Save();
            OnPropertyChanged();
        }
    }


    public bool UseDarkTheme
    {
        get => _settingsStore.UseDarkTheme;
        set
        {
            if (_settingsStore.UseDarkTheme == value) return;
            _settingsStore.UseDarkTheme = value;
            _settingsStore.Save();
            ThemeManager.Apply(value);
            OnPropertyChanged();
        }
    }

    public bool BypassUacViaTaskScheduler => _bypassUacViaTaskScheduler;

    public bool IsAdministrator => _appElevationService.IsAdministrator;

    public ObservableCollection<LanguageInfo> AvailableLanguages => LanguageManager.Instance.AvailableLanguages;

    public LanguageInfo? SelectedLanguage
    {
        get => LanguageManager.Instance.CurrentLanguage;
        set
        {
            if (LanguageManager.Instance.CurrentLanguage != value && value != null)
            {
                LanguageManager.Instance.CurrentLanguage = value;
                OnPropertyChanged();
            }
        }
    }


    public RelayCommand ClearIconCacheCommand { get; }
    public RelayCommand ReloadDataCommand { get; }
    public AsyncRelayCommand ToggleBypassUacCommand { get; }
    public AsyncRelayCommand CreateNoUacShortcutCommand { get; }
    public event Action? ReloadDataRequested;

    public SettingsViewModel(
        ISettingsService settingsService,
        ISettingsStore settingsStore,
        IAppElevationService appElevationService)
    {
        _settingsService = settingsService;
        _settingsStore = settingsStore;
        _appElevationService = appElevationService;
        RefreshElevationState();
        ClearIconCacheCommand = new RelayCommand(_ =>
        {
            _settingsService.ClearIconCache();
            AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.CacheCleared"], NotificationKind.Success);
        });

        ToggleBypassUacCommand = new AsyncRelayCommand(async parameter =>
        {
            var enabled = parameter is bool value && value;
            var success = await _appElevationService.SetEnabledAsync(enabled, CancellationToken.None);
            RefreshElevationState();

            AppServices.Toast.Show(
                LanguageManager.Instance[success
                    ? enabled ? "Lng.Toasts.TaskSchedulerRegistered" : "Lng.Toasts.TaskSchedulerRemoved"
                    : "Lng.Toasts.TaskSchedulerFailed"],
                success
                    ? enabled ? NotificationKind.Success : NotificationKind.Info
                    : NotificationKind.Error);
        });

        CreateNoUacShortcutCommand = new AsyncRelayCommand(async _ =>
        {
            var taskReady = _appElevationService.IsEnabled ||
                            await _appElevationService.SetEnabledAsync(true, CancellationToken.None);
            RefreshElevationState();

            var success = taskReady && _appElevationService.CreateNoUacDesktopShortcut();
            AppServices.Toast.Show(
                LanguageManager.Instance[success ? "Lng.Toasts.ShortcutCreated" : "Lng.Toasts.ShortcutFailed"],
                success ? NotificationKind.Success : NotificationKind.Error);
        });

        ReloadDataCommand = new RelayCommand(_ => ReloadDataRequested?.Invoke());
    }

    private void RefreshElevationState()
    {
        _bypassUacViaTaskScheduler = _appElevationService.IsEnabled;
        OnPropertyChanged(nameof(BypassUacViaTaskScheduler));
        OnPropertyChanged(nameof(IsAdministrator));
    }
}

using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Notifications;

namespace Zidimi.Uninstaller.ViewModels;

public class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly ISettingsStore _settingsStore;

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

    public bool BypassUacViaTaskScheduler
    {
        get => _settingsService.IsElevationTaskRegistered();
        set
        {
            if (value)
            {
                var ok = _settingsService.RegisterElevationTask();
                if (ok)
                {
                    AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.TaskSchedulerRegistered"], NotificationKind.Success);
                }
                else
                {
                    AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.TaskSchedulerFailed"], NotificationKind.Error);
                }
            }
            else
            {
                var ok = _settingsService.UnregisterElevationTask();
                if (ok || !_settingsService.IsElevationTaskRegistered())
                {
                    AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.TaskSchedulerRemoved"], NotificationKind.Info);
                }
                else
                {
                    AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.TaskSchedulerFailed"], NotificationKind.Error);
                }
            }
            OnPropertyChanged();
        }
    }

    public bool IsAdministrator => _settingsService.IsAdministrator();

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

    public string AppVersion { get; }
    public string SettingsPath { get; }

    public RelayCommand ClearIconCacheCommand { get; }
    public RelayCommand ReloadDataCommand { get; }
    public RelayCommand ReloadCommand => ReloadDataCommand;
    public RelayCommand CreateNoUacShortcutCommand { get; }
    public event Action? ReloadDataRequested;

    public SettingsViewModel(ISettingsService settingsService, ISettingsStore settingsStore)
    {
        _settingsService = settingsService;
        _settingsStore = settingsStore;
        AppVersion = (Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3)) ?? "1.0.0";
        SettingsPath = _settingsStore.FilePath;

        ClearIconCacheCommand = new RelayCommand(_ =>
        {
            _settingsService.ClearIconCache();
            AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.CacheCleared"], NotificationKind.Success);
        });

        CreateNoUacShortcutCommand = new RelayCommand(_ =>
        {
            var taskReady = _settingsService.IsElevationTaskRegistered() || _settingsService.RegisterElevationTask();
            var success = taskReady && _settingsService.CreateNoUacDesktopShortcut();
            if (success)
            {
                OnPropertyChanged(nameof(BypassUacViaTaskScheduler));
                AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.ShortcutCreated"], NotificationKind.Success);
            }
            else
            {
                AppServices.Toast.Show(LanguageManager.Instance["Lng.Toasts.ShortcutFailed"], NotificationKind.Error);
            }
        });

        ReloadDataCommand = new RelayCommand(_ => ReloadDataRequested?.Invoke());
    }
}

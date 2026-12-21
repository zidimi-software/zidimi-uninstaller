using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;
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
    public RelayCommand ImportSettingsCommand { get; }
    public RelayCommand ExportSettingsCommand { get; }
    public RelayCommand ResetSettingsCommand { get; }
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
        ExportSettingsCommand = new RelayCommand(_ => ExportSettings());
        ImportSettingsCommand = new RelayCommand(_ => ImportSettings());
        ResetSettingsCommand = new RelayCommand(_ => ResetSettings());
    }

    private sealed class SettingsBackup
    {
        public bool HideSystemComponents { get; set; } = true;
        public bool PreferQuietUninstall { get; set; }
        public bool ConfirmBeforeUninstall { get; set; } = true;
        public bool EnableDeepClean { get; set; } = true;
        public bool CreateRestorePoint { get; set; }
        public bool AutoKillProcesses { get; set; } = true;
        public bool SendToRecycleBin { get; set; } = true;
        public bool EnableRecoveryVault { get; set; } = true;
        public bool UseDarkTheme { get; set; }
    }

    private SettingsBackup CaptureBackup() => new()
    {
        HideSystemComponents = _settingsStore.HideSystemComponents,
        PreferQuietUninstall = _settingsStore.PreferQuietUninstall,
        ConfirmBeforeUninstall = _settingsStore.ConfirmBeforeUninstall,
        EnableDeepClean = _settingsStore.EnableDeepClean,
        CreateRestorePoint = _settingsStore.CreateRestorePoint,
        AutoKillProcesses = _settingsStore.AutoKillProcesses,
        SendToRecycleBin = _settingsStore.SendToRecycleBin,
        EnableRecoveryVault = _settingsStore.EnableRecoveryVault,
        UseDarkTheme = _settingsStore.UseDarkTheme
    };

    private void ApplyBackup(SettingsBackup backup)
    {
        _settingsStore.HideSystemComponents = backup.HideSystemComponents;
        _settingsStore.PreferQuietUninstall = backup.PreferQuietUninstall;
        _settingsStore.ConfirmBeforeUninstall = backup.ConfirmBeforeUninstall;
        _settingsStore.EnableDeepClean = backup.EnableDeepClean;
        _settingsStore.CreateRestorePoint = backup.CreateRestorePoint;
        _settingsStore.AutoKillProcesses = backup.AutoKillProcesses;
        _settingsStore.SendToRecycleBin = backup.SendToRecycleBin;
        _settingsStore.EnableRecoveryVault = backup.EnableRecoveryVault;
        _settingsStore.UseDarkTheme = backup.UseDarkTheme;
        _settingsStore.Save();
        ThemeManager.Apply(backup.UseDarkTheme);
        OnPropertyChanged(string.Empty);
    }

    private void ExportSettings()
    {
        var dialog = new SaveFileDialog
        {
            Title = LanguageManager.T("Lng.Settings.ExportDialogTitle", "Export settings"),
            FileName = "zidimi-settings.json",
            Filter = "JSON (*.json)|*.json|All files (*.*)|*.*",
            DefaultExt = ".json",
            AddExtension = true
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            var json = JsonSerializer.Serialize(CaptureBackup(), new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dialog.FileName, json);
            AppServices.Toast.Show(LanguageManager.T("Lng.Toasts.SettingsExported", "Settings exported."), NotificationKind.Success);
        }
        catch
        {
            AppServices.Toast.Show(LanguageManager.T("Lng.Toasts.SettingsExportFailed", "Could not export settings."), NotificationKind.Error);
        }
    }

    private void ImportSettings()
    {
        var dialog = new OpenFileDialog
        {
            Title = LanguageManager.T("Lng.Settings.ImportDialogTitle", "Import settings"),
            Filter = "JSON (*.json)|*.json|All files (*.*)|*.*",
            CheckFileExists = true
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            var backup = JsonSerializer.Deserialize<SettingsBackup>(File.ReadAllText(dialog.FileName));
            if (backup is null) throw new InvalidDataException();
            ApplyBackup(backup);
            AppServices.Toast.Show(LanguageManager.T("Lng.Toasts.SettingsImported", "Settings imported."), NotificationKind.Success);
        }
        catch
        {
            AppServices.Toast.Show(LanguageManager.T("Lng.Toasts.SettingsImportFailed", "Could not import settings: the file is not valid."), NotificationKind.Error);
        }
    }

    private void ResetSettings()
    {
        ApplyBackup(new SettingsBackup());
        AppServices.Toast.Show(LanguageManager.T("Lng.Toasts.SettingsReset", "Settings restored to defaults."), NotificationKind.Success);
    }

    private void RefreshElevationState()
    {
        _bypassUacViaTaskScheduler = _appElevationService.IsEnabled;
        OnPropertyChanged(nameof(BypassUacViaTaskScheduler));
        OnPropertyChanged(nameof(IsAdministrator));
    }
}

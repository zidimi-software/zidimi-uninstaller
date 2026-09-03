using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Notifications;

namespace Zidimi.Uninstaller.ViewModels;

public class WindowsFeaturesViewModel : ObservableObject
{
    private readonly IWindowsFeaturesService _windowsFeaturesService;

    public ObservableCollection<WindowsFeatureEntry> Features { get; } = new();

    private readonly ListCollectionView _itemsView;
    public ICollectionView ItemsView => _itemsView;

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                _itemsView.Refresh();
                UpdateCounts();
            }
        }
    }

    private bool _isLoading;
    public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }

    private string _statusText = string.Empty;
    public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }

    private int _totalCount;
    public int TotalCount { get => _totalCount; set => SetProperty(ref _totalCount, value); }

    private int _visibleCount;
    public int VisibleCount { get => _visibleCount; set => SetProperty(ref _visibleCount, value); }

    private int _enabledCount;
    public int EnabledCount { get => _enabledCount; set => SetProperty(ref _enabledCount, value); }

    public string TotalBadgeText => string.Format(LanguageManager.T("Lng.Features.TotalBadge", "{0} features"), TotalCount);
    public string EnabledBadgeText => string.Format(LanguageManager.T("Lng.Features.EnabledBadge", "{0} enabled"), EnabledCount);

    public bool IsAdministrator => _windowsFeaturesService.IsAdministrator();

    private bool _showElevationRequired;
    public bool ShowElevationRequired { get => _showElevationRequired; set => SetProperty(ref _showElevationRequired, value); }

    private bool _showEmptyState;
    public bool ShowEmptyState { get => _showEmptyState; set => SetProperty(ref _showEmptyState, value); }

    private bool _showNoResults;
    public bool ShowNoResults { get => _showNoResults; set => SetProperty(ref _showNoResults, value); }

    public AsyncRelayCommand RescanCommand { get; }
    public RelayCommand RestartAsAdminCommand { get; }

    public WindowsFeaturesViewModel(IWindowsFeaturesService windowsFeaturesService)
    {
        _windowsFeaturesService = windowsFeaturesService;
        _itemsView = new ListCollectionView(Features) { Filter = Filter };
        RescanCommand = new AsyncRelayCommand(async _ => await LoadAsync());
        RestartAsAdminCommand = new RelayCommand(_ =>
        {
            if (_windowsFeaturesService.RestartElevated())
                Application.Current.Shutdown();
        });
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        StatusText = LanguageManager.T("Lng.Status.ScanningFeatures", "Reading Windows Features (DISM)…");
        try
        {
            var list = await _windowsFeaturesService.GetFeaturesAsync();
            foreach (var item in Features)
                item.PropertyChanged -= OnFeaturePropertyChanged;

            Features.Clear();
            foreach (var item in list)
            {
                item.PropertyChanged += OnFeaturePropertyChanged;
                Features.Add(item);
            }
            StatusText = string.Format(LanguageManager.T("Lng.Status.FeaturesCount", "{0} Windows features"), Features.Count);
        }
        catch
        {
            StatusText = LanguageManager.T("Lng.Status.CannotReadFeatures", "Unable to read Windows features");
        }
        finally
        {
            IsLoading = false;
            UpdateCounts();
        }
    }

    private bool _reverting;

    private async void OnFeaturePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(WindowsFeatureEntry.IsEnabled)) return;
        if (sender is not WindowsFeatureEntry feature) return;
        if (_reverting || feature.IsOperating) return;

        var targetState = feature.IsEnabled;
        feature.IsOperating = true;
        try
        {
            var actionWord = targetState
                ? LanguageManager.T("Lng.Dialogs.ActionEnable", "enable")
                : LanguageManager.T("Lng.Dialogs.ActionDisable", "disable");
            var actionWordCap = targetState
                ? LanguageManager.T("Lng.Dialogs.ActionEnableCapital", "Enable")
                : LanguageManager.T("Lng.Dialogs.ActionDisableCapital", "Disable");

            var title = targetState
                ? LanguageManager.T("Lng.Dialogs.FeatureEnableTitle", "Enable Windows Feature")
                : LanguageManager.T("Lng.Dialogs.FeatureDisableTitle", "Disable Windows Feature");
            var msg = string.Format(
                LanguageManager.T("Lng.Dialogs.FeatureToggleMsg", "Are you sure you want to {0} \"{1}\"?\nThis operation may take several minutes."),
                actionWord,
                feature.DisplayName);

            var ok = await AppServices.Dialog.ConfirmAsync(title, msg, actionWordCap);
            if (!ok)
            {
                RevertFeatureToggle(feature, targetState);
                return;
            }

            AppServices.Toast.Show(
                string.Format(LanguageManager.T("Lng.Toasts.FeatureToggling", "Applying \"{0}\" state via DISM…"), feature.DisplayName),
                NotificationKind.Info);

            var success = await _windowsFeaturesService.SetFeatureStateAsync(feature, targetState);
            if (success)
            {
                AppServices.Toast.Show(
                    string.Format(LanguageManager.T("Lng.Toasts.FeatureToggleSuccess", "Successfully {0}d \"{1}\"!"), actionWord, feature.DisplayName),
                    NotificationKind.Success);
                UpdateCounts();
            }
            else
            {
                RevertFeatureToggle(feature, targetState);
                AppServices.Toast.Show(
                    string.Format(LanguageManager.T("Lng.Toasts.FeatureToggleFailed", "Failed to change state for \"{0}\"."), feature.DisplayName),
                    NotificationKind.Error);
            }
        }
        catch
        {
            RevertFeatureToggle(feature, targetState);
            AppServices.Toast.Show(
                string.Format(LanguageManager.T("Lng.Toasts.FeatureToggleFailed", "Failed to change state for \"{0}\"."), feature.DisplayName),
                NotificationKind.Error);
        }
        finally
        {
            feature.IsOperating = false;
        }
    }

    private void RevertFeatureToggle(WindowsFeatureEntry feature, bool attemptedState)
    {
        _reverting = true;
        try
        {
            feature.IsEnabled = !attemptedState;
        }
        finally
        {
            _reverting = false;
        }
    }

    private bool Filter(object obj)
    {
        if (obj is not WindowsFeatureEntry entry) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim();
        return entry.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase)
            || entry.Name.Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    private void UpdateCounts()
    {
        TotalCount = Features.Count;
        VisibleCount = _itemsView.Cast<object>().Count();
        EnabledCount = Features.Count(f => f.IsEnabled);
        ShowElevationRequired = !IsLoading && !_windowsFeaturesService.IsAdministrator() && Features.Count == 0;
        ShowEmptyState = !IsLoading && _windowsFeaturesService.IsAdministrator() && Features.Count == 0;
        ShowNoResults = !IsLoading && Features.Count > 0 && VisibleCount == 0;
        OnPropertyChanged(nameof(TotalBadgeText));
        OnPropertyChanged(nameof(EnabledBadgeText));
    }
}

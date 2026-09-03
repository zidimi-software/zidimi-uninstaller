using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Notifications;

namespace Zidimi.Uninstaller.ViewModels;

public class StoreAppsViewModel : ObservableObject, IDisposable
{
    private readonly IStoreAppsService _storeAppsService;
    private readonly ISettingsStore _settingsStore;
    public ObservableCollection<StoreAppEntry> Apps { get; } = new();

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

    private int _selectedCount;
    public int SelectedCount { get => _selectedCount; set => SetProperty(ref _selectedCount, value); }

    public string SelectedCountText => string.Format(LanguageManager.T("Lng.Store.SelectedCountText", "{0} Store apps selected"), SelectedCount);

    public bool HasSelection => SelectedCount > 0;

    private bool _showEmptyState;
    public bool ShowEmptyState { get => _showEmptyState; set => SetProperty(ref _showEmptyState, value); }

    private bool _showNoResults;
    public bool ShowNoResults { get => _showNoResults; set => SetProperty(ref _showNoResults, value); }

    private StoreAppEntry? _selectedApp;
    public StoreAppEntry? SelectedApp
    {
        get => _selectedApp;
        set => SetProperty(ref _selectedApp, value);
    }

    public AsyncRelayCommand RescanCommand { get; }
    public AsyncRelayCommand UninstallCommand { get; }

    public event Action? ReloadRequested;

    public StoreAppsViewModel(IStoreAppsService storeAppsService, ISettingsStore settingsStore)
    {
        _storeAppsService = storeAppsService;
        _settingsStore = settingsStore;
        _itemsView = new ListCollectionView(Apps) { Filter = Filter };

        RescanCommand = new AsyncRelayCommand(async _ => await LoadAsync());
        UninstallCommand = new AsyncRelayCommand(async p => await UninstallAsync(p));
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        StatusText = LanguageManager.T("Lng.Status.ScanningStore", "Scanning Microsoft Store apps…");
        try
        {
            var list = await _storeAppsService.GetStoreAppsAsync();
            DetachEntries();
            Apps.Clear();
            foreach (var entry in list)
            {
                entry.PropertyChanged += OnEntryPropertyChanged;
                Apps.Add(entry);
            }
            SelectedApp = null;
            StatusText = string.Format(LanguageManager.T("Lng.Status.StoreAppsCount", "{0} Store apps"), Apps.Count);
        }
        catch
        {
            StatusText = LanguageManager.T("Lng.Status.CannotReadStore", "Unable to read Store applications");
        }
        finally
        {
            IsLoading = false;
            UpdateCounts();
        }
    }

    private bool Filter(object obj)
    {
        if (obj is not StoreAppEntry entry) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim();
        return entry.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase)
            || entry.Publisher.Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    private void OnEntryPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StoreAppEntry.IsSelected))
            UpdateCounts();
    }

    private void DetachEntries()
    {
        foreach (var entry in Apps)
            entry.PropertyChanged -= OnEntryPropertyChanged;
    }

    private void UpdateCounts()
    {
        TotalCount = Apps.Count;
        VisibleCount = _itemsView.Cast<object>().Count();
        SelectedCount = Apps.Count(a => a.IsSelected);
        ShowEmptyState = !IsLoading && Apps.Count == 0;
        ShowNoResults = !IsLoading && Apps.Count > 0 && VisibleCount == 0;
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(SelectedCountText));
    }

    private List<StoreAppEntry> GetTargets(object? param = null)
    {
        if (param is StoreAppEntry single)
            return new List<StoreAppEntry> { single };

        var selected = Apps.Where(a => a.IsSelected).ToList();
        if (selected.Count > 0) return selected;
        if (SelectedApp != null) return new List<StoreAppEntry> { SelectedApp };
        return new List<StoreAppEntry>();
    }

    private async Task UninstallAsync(object? param = null)
    {
        var targets = GetTargets(param);
        if (targets.Count == 0) return;

        var title = targets.Count == 1
            ? LanguageManager.T("Lng.Dialogs.ConfirmUninstallSingleTitle", "Uninstall Application")
            : string.Format(LanguageManager.T("Lng.Dialogs.ConfirmUninstallMultiTitle", "Uninstall {0} Applications"), targets.Count);
        var msg = targets.Count == 1
            ? string.Format(LanguageManager.T("Lng.Dialogs.ConfirmUninstallSingleMsg", "Are you sure you want to uninstall \"{0}\"?"), targets[0].DisplayName)
            : string.Format(LanguageManager.T("Lng.Dialogs.ConfirmUninstallMultiMsg", "Are you sure you want to uninstall {0} selected applications?"), targets.Count);
        var btn = LanguageManager.T("Lng.Dialogs.ConfirmBtn", "Uninstall");

        if (_settingsStore.ConfirmBeforeUninstall)
        {
            var ok = await AppServices.Dialog.ConfirmAsync(title, msg, btn);
            if (!ok) return;
        }

        int removed = 0;
        foreach (var entry in targets)
        {
            var success = false;
            entry.IsUninstalling = true;
            try
            {
                success = await _storeAppsService.UninstallAsync(entry);
            }
            finally
            {
                entry.IsUninstalling = false;
            }

            if (success)
            {
                entry.PropertyChanged -= OnEntryPropertyChanged;
                Apps.Remove(entry);
                if (ReferenceEquals(SelectedApp, entry))
                    SelectedApp = null;
                removed++;
            }
            else
            {
                AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.StoreUninstallFailed", "Failed to uninstall \"{0}\". Check administrator privileges."), entry.DisplayName), NotificationKind.Error);
            }
        }

        if (removed > 0)
        {
            AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.StoreUninstallSuccess", "Successfully uninstalled {0} Store app(s)."), removed), NotificationKind.Success);
            UpdateCounts();
            ReloadRequested?.Invoke();
        }
    }

    public void Dispose()
    {
        DetachEntries();
        GC.SuppressFinalize(this);
    }
}
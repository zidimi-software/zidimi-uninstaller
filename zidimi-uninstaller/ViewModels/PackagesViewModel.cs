using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Services.Abstractions;
using Zidimi.Uninstaller.Infrastructure.Notifications;

namespace Zidimi.Uninstaller.ViewModels;

public class PackagesViewModel : ObservableObject
{
    private readonly IPackagesService _packagesService;
    public ObservableCollection<PackageEntry> Packages { get; } = new();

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

    private int _updatesCount;
    public int UpdatesCount { get => _updatesCount; set => SetProperty(ref _updatesCount, value); }

    private bool _showEmptyState;
    public bool ShowEmptyState { get => _showEmptyState; set => SetProperty(ref _showEmptyState, value); }

    private bool _showNoResults;
    public bool ShowNoResults { get => _showNoResults; set => SetProperty(ref _showNoResults, value); }

    private PackageEntry? _selectedPackage;
    public PackageEntry? SelectedPackage
    {
        get => _selectedPackage;
        set => SetProperty(ref _selectedPackage, value);
    }

    public AsyncRelayCommand RescanCommand { get; }
    public AsyncRelayCommand UninstallCommand { get; }
    public AsyncRelayCommand UpgradeCommand { get; }

    public PackagesViewModel(IPackagesService packagesService)
    {
        _packagesService = packagesService;
        _itemsView = new ListCollectionView(Packages) { Filter = Filter };

        RescanCommand = new AsyncRelayCommand(async _ => await LoadAsync());
        UninstallCommand = new AsyncRelayCommand(async p => await UninstallAsync(p));
        UpgradeCommand = new AsyncRelayCommand(async p => await UpgradeAsync(p));
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        StatusText = LanguageManager.T("Lng.Status.ScanningPackages", "Scanning packages from WinGet…");
        try
        {
            var list = await _packagesService.GetInstalledPackagesAsync();
            Packages.Clear();
            foreach (var item in list) Packages.Add(item);
            StatusText = string.Format(LanguageManager.T("Lng.Status.PackagesCount", "{0} packages"), Packages.Count);
        }
        catch
        {
            StatusText = LanguageManager.T("Lng.Status.CannotReadPackages", "Unable to read WinGet packages");
        }
        finally
        {
            IsLoading = false;
            UpdateCounts();
        }
    }

    private bool Filter(object obj)
    {
        if (obj is not PackageEntry entry) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var q = SearchText.Trim();
        return entry.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
            || entry.Id.Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    private void UpdateCounts()
    {
        TotalCount = Packages.Count;
        VisibleCount = _itemsView.Cast<object>().Count();
        UpdatesCount = Packages.Count(p => p.HasUpdate);
        ShowEmptyState = !IsLoading && Packages.Count == 0;
        ShowNoResults = !IsLoading && Packages.Count > 0 && VisibleCount == 0;
    }

    private async Task UninstallAsync(object? param)
    {
        var target = param as PackageEntry ?? SelectedPackage;
        if (target == null || target.IsOperating) return;

        var title = LanguageManager.T("Lng.Dialogs.PackageUninstallTitle", "Uninstall WinGet Package");
        var msg = string.Format(LanguageManager.T("Lng.Dialogs.PackageUninstallMsg", "Are you sure you want to remove package \"{0}\" (ID: {1})?"), target.Name, target.Id);
        var btn = LanguageManager.T("Lng.Dialogs.ConfirmBtn", "Uninstall");

        var ok = await AppServices.Dialog.ConfirmAsync(title, msg, btn);
        if (!ok) return;

        var success = false;
        target.IsOperating = true;
        try
        {
            success = await _packagesService.UninstallPackageAsync(target);
        }
        finally
        {
            target.IsOperating = false;
        }

        if (success)
        {
            Packages.Remove(target);
            UpdateCounts();
            AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.PackageUninstallSuccess", "Uninstalled \"{0}\"."), target.Name), NotificationKind.Success);
        }
        else
        {
            AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.PackageUninstallFailed", "Failed to uninstall \"{0}\"."), target.Name), NotificationKind.Error);
        }
    }

    private async Task UpgradeAsync(object? param)
    {
        var target = param as PackageEntry ?? SelectedPackage;
        if (target == null || target.IsOperating) return;

        target.IsOperating = true;
        AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.PackageUpgrading", "Upgrading \"{0}\" to latest version…"), target.Name), NotificationKind.Info);
        var success = false;
        try
        {
            success = await _packagesService.UpgradePackageAsync(target);
        }
        finally
        {
            target.IsOperating = false;
        }

        if (success)
        {
            target.Version = target.AvailableVersion;
            target.AvailableVersion = string.Empty;
            UpdateCounts();
            AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.PackageUpgradeSuccess", "Successfully upgraded \"{0}\"!"), target.Name), NotificationKind.Success);
        }
        else
        {
            AppServices.Toast.Show(string.Format(LanguageManager.T("Lng.Toasts.PackageUpgradeFailed", "Failed to upgrade \"{0}\"."), target.Name), NotificationKind.Error);
        }
    }
}

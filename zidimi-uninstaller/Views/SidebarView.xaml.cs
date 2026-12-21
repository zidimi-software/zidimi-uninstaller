using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.ViewModels;

namespace Zidimi.Uninstaller.Views;

public partial class SidebarView : UserControl
{
    private MainViewModel? _viewModel;
    private bool _group1Open = true;
    private bool _group2Open = true;

    public SidebarView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _viewModel = DataContext as MainViewModel;
        if (_viewModel is null)
            return;

        _viewModel.NavItems.CollectionChanged += (_, _) => RebindGroups();
        RebindGroups();
    }

    private void RebindGroups()
    {
        if (_viewModel is null)
            return;

        var all = _viewModel.NavItems.ToList();

        // Top item: Dashboard (Tổng quan)
        var topItems = all.Where(i => i.Section == AppSection.Dashboard).ToList();
        TopItemsControl.ItemsSource = topItems;

        // Group 1: Gỡ cài đặt -> Applications, StoreApps, Packages, WindowsFeatures
        var group1Sections = new HashSet<AppSection>
        {
            AppSection.Applications,
            AppSection.StoreApps,
            AppSection.Packages,
            AppSection.WindowsFeatures
        };
        var group1Items = all.Where(i => group1Sections.Contains(i.Section)).ToList();
        Group1ItemsControl.ItemsSource = group1Items;

        // Group 2: Bảo trì và công cụ -> SoftwareHealth, Startup, BrowserExtensions, InstallMonitor, Leftovers, History
        var group2Sections = new HashSet<AppSection>
        {
            AppSection.SoftwareHealth,
            AppSection.Startup,
            AppSection.BrowserExtensions,
            AppSection.InstallMonitor,
            AppSection.Leftovers,
            AppSection.RecoveryVault,
            AppSection.History
        };
        var group2Items = all.Where(i => group2Sections.Contains(i.Section)).ToList();
        Group2ItemsControl.ItemsSource = group2Items;

        ApplyGroupLayout();
    }

    private void OnGroupHeaderClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string tag)
        {
            if (tag == "Group1")
            {
                _group1Open = !_group1Open;
                ApplyGroupLayout();
            }
            else if (tag == "Group2")
            {
                _group2Open = !_group2Open;
                ApplyGroupLayout();
            }
        }
    }

    private void ApplyGroupLayout()
    {
        Group1Rows.Height = _group1Open ? new GridLength(1, GridUnitType.Auto) : new GridLength(0);
        Group2Rows.Height = _group2Open ? new GridLength(1, GridUnitType.Auto) : new GridLength(0);
        if (Group1Chevron.RenderTransform is RotateTransform r1)
            r1.Angle = _group1Open ? 90 : 0;
        if (Group2Chevron.RenderTransform is RotateTransform r2)
            r2.Angle = _group2Open ? 90 : 0;
    }
}

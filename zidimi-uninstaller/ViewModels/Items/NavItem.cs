using System.Windows.Media;
using Zidimi.Uninstaller.Models;

namespace Zidimi.Uninstaller.ViewModels.Items;
public class NavItem : ObservableObject
{
    public AppSection Section { get; init; }

    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public Geometry? Icon { get; init; }

    private bool _isActive;
    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    private string _badge = string.Empty;
    public string Badge
    {
        get => _badge;
        set => SetProperty(ref _badge, value);
    }
}
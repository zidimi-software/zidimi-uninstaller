using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Models;
public class StoreAppEntry : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string Name { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string PublisherId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Architecture { get; set; } = string.Empty;
    public string PackageFullName { get; set; } = string.Empty;
    public string PackageFamilyName { get; set; } = string.Empty;
    public string InstallLocation { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime InstallDate { get; set; } = DateTime.MinValue;

    public string DisplayName => string.IsNullOrEmpty(Name) ? PackageFamilyName : Name;
    public string InstallDateText => InstallDate == DateTime.MinValue ? string.Empty : InstallDate.ToString("dd/MM/yyyy");
    public bool HasInstallLocation => !string.IsNullOrEmpty(InstallLocation);
    public bool IsProvisioned => string.IsNullOrEmpty(InstallLocation);

    private bool _isUninstalling;
    public bool IsUninstalling
    {
        get => _isUninstalling;
        set { _isUninstalling = value; OnPropertyChanged(); }
    }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set { _isSelected = value; OnPropertyChanged(); }
    }

    public string Summary
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(Publisher)) parts.Add(Publisher);
            if (!string.IsNullOrWhiteSpace(Version)) parts.Add("v" + Version);
            parts.Add(Architecture);
            return string.Join(" · ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));
        }
    }

    private ImageSource? _icon;
    public ImageSource? Icon
    {
        get => _icon;
        set
        {
            if (ReferenceEquals(_icon, value)) return;
            _icon = value;
            OnPropertyChanged();
        }
    }

    public override string ToString() => DisplayName;
}
using Zidimi.Uninstaller.Infrastructure.Commands;

namespace Zidimi.Uninstaller.ViewModels;

/// <summary>
/// Màn hình "Gỡ cưỡng bức" (Force) - stub giao diện theo template.
/// Chức năng nghiệp vụ giữ tạm, sẽ kết nối sau khi UI hoàn tất.
/// </summary>
public class ForceViewModel : ObservableObject
{
    public string Title => "Gỡ cưỡng bức";
    public string Subtitle => "Gỡ các ứng dụng không thể gỡ bình thường";

    private string _targetPath = string.Empty;
    public string TargetPath
    {
        get => _targetPath;
        set => SetProperty(ref _targetPath, value);
    }

    public RelayCommand BrowseCommand { get; }
    public RelayCommand ForceUninstallCommand { get; }

    public ForceViewModel()
    {
        BrowseCommand = new RelayCommand(_ => { });
        ForceUninstallCommand = new RelayCommand(_ => { });
    }
}

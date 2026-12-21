using Zidimi.Uninstaller.Infrastructure.Commands;

namespace Zidimi.Uninstaller.ViewModels;

/// <summary>
/// Màn hình "Hunter overlay" - stub giao diện theo template.
/// Chức năng nghiệp vụ giữ tạm, sẽ kết nối sau khi UI hoàn tất.
/// </summary>
public class HunterViewModel : ObservableObject
{
    public string Title => "Hunter overlay";
    public string Subtitle => "Quét và quy định mục tiêu gỡ cài đặt";

    public RelayCommand ScanCommand { get; }

    public HunterViewModel()
    {
        ScanCommand = new RelayCommand(_ => { });
    }
}

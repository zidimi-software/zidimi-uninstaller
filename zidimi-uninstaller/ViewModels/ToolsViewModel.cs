using Zidimi.Uninstaller.Infrastructure.Commands;

namespace Zidimi.Uninstaller.ViewModels;

/// <summary>
/// Màn hình "Công cụ" (Tools) - stub giao diện theo template.
/// Chức năng nghiệp vụ giữ tạm, sẽ kết nối sau khi UI hoàn tất.
/// </summary>
public class ToolsViewModel : ObservableObject
{
    public string Title => "Công cụ";
    public string Subtitle => "Tiện ích hỗ trợ hệ thống và bảo trì";

    public RelayCommand OpenCommand { get; }

    public ToolsViewModel()
    {
        OpenCommand = new RelayCommand(_ => { });
    }
}

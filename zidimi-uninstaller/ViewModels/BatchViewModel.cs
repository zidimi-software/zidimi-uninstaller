using Zidimi.Uninstaller.Infrastructure.Commands;

namespace Zidimi.Uninstaller.ViewModels;

/// <summary>
/// Màn hình "Gỡ hàng loạt" (Batch) - stub giao diện theo template.
/// Chức năng nghiệp vụ giữ tạm, sẽ kết nối sau khi UI hoàn tất.
/// </summary>
public class BatchViewModel : ObservableObject
{
    public string Title => "Gỡ hàng loạt";
    public string Subtitle => "Chọn nhiều ứng dụng và gỡ cài đặt cùng lúc";

    private bool _isBusy;
    public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

    public RelayCommand SelectAllCommand { get; }
    public RelayCommand DeselectAllCommand { get; }
    public RelayCommand UninstallSelectedCommand { get; }

    public BatchViewModel()
    {
        SelectAllCommand = new RelayCommand(_ => { });
        DeselectAllCommand = new RelayCommand(_ => { });
        UninstallSelectedCommand = new RelayCommand(_ => { });
    }
}

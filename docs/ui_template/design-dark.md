# Quy chuẩn thiết kế dark theme

Zidimi Uninstaller (WPF, .NET 8, MVVM). Nền tối, tông xanh ngọc. Cửa sổ mặc định 1040 × 680.


## 1. Nguyên tắc

- Một ngôn ngữ control duy nhất: cùng chiều cao 36, bo góc 6, viền 1px, trạng thái giống nhau ở mọi màn hình.
- Màu chỉ lấy từ token ở mục 2. Không hard-code HEX trong View.
- Màu không phải tín hiệu duy nhất: trạng thái luôn có chữ hoặc icon đi kèm.
- Hành động nguy hiểm dùng nút Danger và luôn có hộp thoại xác nhận.
- Màu nhấn dùng tiết kiệm: nút chính, mục đang chọn, switch bật, vòng điểm. Không tô nền mảng lớn, không gradient, không icon trong ô màu, không đổ bóng thẻ.
- Bám phong cách Windows 11 (Fluent): bo góc nhỏ, viền mảnh, chữ Segoe UI, phân cấp bằng cỡ chữ và độ đậm thay vì màu.
- Mật độ vừa phải cho app desktop: hàng 48, khoảng cách 8/12/16/20. Hướng tới người dùng phổ thông: chữ tiếng Việt dễ hiểu, hạn chế thuật ngữ kỹ thuật (Registry ghi kèm giải thích).


## 2. Màu sắc (token)

|  | HEX | Key (XAML / CSS) | Dùng cho |
|---|---|---|---|
|  | #0D1311 | Bg (`--bg`) | Nền cửa sổ, vùng nội dung |
|  | #131B18 | Surface (`--surface`) | Thẻ, sidebar, dialog, popup, ô nhập |
|  | #1A2420 | SurfaceSecondary (`--alt`) | Header bảng, hàng nhóm, nền track |
|  | #212D28 | Hover (`--hover`) | Nền khi rê chuột lên hàng, nút, mục menu |
|  | #2B3832 | Border (`--stroke`) | Viền thẻ, đường chia vùng |
|  | #1F2A25 | Divider (`--divider`) | Đường kẻ giữa các hàng |
|  | #3F504A | BorderControl (`--ctl`) | Viền nút, chip |
|  | #7F958B | BorderInput (`--input`) | Viền ô nhập, combobox, checkbox (đạt 3:1) |
|  | #E8F1EC | TextPrimary (`--text`) | Chữ chính |
|  | #C9D8D1 | TextSecondary (`--text2`) | Chữ phụ, nhãn nút |
|  | #9DB3A9 | TextTertiary (`--muted`) | Chú thích, placeholder, tiêu đề cột |
|  | #34D399 | Accent (`--p`) | Nút chính, tab chọn, switch bật |
|  | #2BBF88 | AccentHover (`--p-hover`) | Nút chính khi hover |
|  | #22A877 | AccentPressed (`--p-press`) | Nút chính khi nhấn |
|  | #04251A | OnAccent (`--on-p`) | Chữ/icon trên nền Accent |
|  | #6EE7B7 | AccentText (`--p-text`) | Chữ nhấn màu xanh trên nền sáng |
|  | #14352A | AccentSoft (`--p-soft`) | Nền mục chọn, chip chọn, banner nhấn |
|  | #FF8F85 | Danger (`--danger`) | Nút xóa, trạng thái nguy hiểm |
|  | #3A0905 | OnDanger (`--on-danger`) | Chữ trên nút Danger |
|  | #FFA79F | DangerHover (`--danger-hover`) | Danger khi hover |
|  | #8BE0B8 | SuccessText (`--ok-t`) | Chữ trạng thái thành công |
|  | #14301F | SuccessSoft (`--ok-s`) | Nền thành công |
|  | #F5C26B | WarningText (`--warn-t`) | Chữ cảnh báo |
|  | #38290E | WarningSoft (`--warn-s`) | Nền cảnh báo |
|  | #8A6A24 | WarningBorder (`--warn-b`) | Viền cảnh báo |
|  | #FFB4AB | ErrorText (`--bad-t`) | Chữ lỗi |
|  | #4A1511 | ErrorSoft (`--bad-s`) | Nền lỗi |
|  | #9CC4F5 | InfoText (`--info-t`) | Chữ thông tin |
|  | #172A42 | InfoSoft (`--info-s`) | Nền thông tin |
|  | #0A0F0D | SidebarBg (`--side`) | Nền thanh điều hướng bên trái |
|  | #E8F1EC | BarBg (`--bar`) | Thanh hành động nổi |
|  | #0C8466 | BarAccent (`--bar-p`) | Nút chính trên thanh hành động |
|  | #FFFFFF | OnBarAccent (`--bar-on-p`) | Chữ trên BarAccent |
|  | #6F847A | SwitchOff (`--sw-off`) | Switch tắt (đạt 3:1) |


## 3. Độ tương phản đã tính

| Cặp màu | Tỉ lệ | Kết quả |
|---|---|---|
| Text trên Bg | 16.3 | Đạt |
| TextSecondary trên Surface | 11.9 | Đạt |
| TextTertiary trên Surface | 7.9 | Đạt |
| TextTertiary trên SurfaceSecondary | 7.2 | Đạt |
| AccentText trên Surface | 11.5 | Đạt |
| AccentText trên AccentSoft | 8.8 | Đạt |
| OnAccent trên Accent (nút chính) | 8.5 | Đạt |
| OnDanger trên Danger | 7.8 | Đạt |
| BorderInput trên Surface (UI 3:1) | 5.5 | Đạt |
| SwitchOff trên Surface (UI 3:1) | 4.4 | Đạt |
| SuccessText trên SuccessSoft | 9.1 | Đạt |
| WarningText trên WarningSoft | 8.6 | Đạt |
| ErrorText trên ErrorSoft | 8.8 | Đạt |
| InfoText trên InfoSoft | 8.0 | Đạt |


## 4. Typography

Font: Segoe UI Variable (Windows 11), dự phòng Segoe UI. Bản xem trước trên web dùng Be Vietnam Pro.

| Vai trò | Cỡ / đậm | Dùng cho |
|---|---|---|
| H1 | 22 / 700 | Tên trang |
| H2 | 16 / 700 | Tiêu đề thẻ, modal (18) |
| Body | 14 / 400 | Nội dung |
| Control | 13.5 / 500-600 | Nút, ô nhập, hàng bảng |
| Caption | 12 / 400-600 | Chú thích, badge, header bảng |
| Mono | 12 / Consolas | Đường dẫn, ID, Registry |


## 5. Bố cục và kích thước cửa sổ

| Thông số | Giá trị | Ghi chú |
|---|---|---|
| Cửa sổ chính | 1040 × 680 (mặc định), tối thiểu 820 × 540 | Thiết kế board 1050 px |
| Sidebar | Rộng 216 (Tổng quan, 2 nhóm thu gọn được, Cài đặt ở chân), nền Surface, viền phải 1px Border | Nền riêng (SidebarBg). Mục cao 38, bo 6, icon 18; mục đang chọn nền Surface + thanh trái 3px Accent |
| Vùng nội dung | Padding 24 (dọc) × 28 (ngang) | Khoảng cách giữa các khối 20; giữa các nút 12 |
| Tiêu đề trang | H1 22px đậm + mô tả 14px TextTertiary | Nút hành động chính căn phải cùng hàng |
| Lưới 2 cột (danh sách, chi tiết) | 300 \| 1fr, gap 16 | Cột trái là danh sách chọn, cột phải là chi tiết |
| Thanh trạng thái chân trang | Cao 32, chữ 12px, hai đầu trái/phải | Trái: trạng thái, phải: hiển thị/tổng |
| Cài đặt | Tab dọc 200 + nội dung, gap 20 | Mỗi nhóm là thẻ có header thu gọn được |


## 6. Kích thước và bo góc control

| Mục | Chiều cao | Radius | Ghi chú |
|---|---|---|---|
| Button / Input / Combobox | 36 (nhỏ 28) | 6 (nhỏ 5) | Padding ngang 16, chữ 14px |
| Chip | 32 | 6 | Padding ngang 14 |
| Tab | 38 | Underline 2px | Padding ngang 14 |
| DataGrid header | 40 | 0 | Chữ 12px đậm, TextTertiary |
| DataGrid hàng | 48 (hàng 2 dòng 56) | 0 | Đường kẻ Divider |
| Hàng nhóm (Expander) | 40 | 0 | Nền SurfaceSecondary |
| Card, Stat card | Tự động | 8 | Viền 1px Border, không đổ bóng |
| Badge | Tự động | 4 | Chữ 12px, đậm vừa |
| Alert / Banner / Toast / Popup | Tự động | 8 | Popup, Toast có shadow nhẹ |
| Dialog / Modal | Tự động | 12 | Dialog 430, Modal 560 đến 700 |
| Switch | 22 × 40 | Pill | Núm 16, lề 3 |
| Checkbox / Radio | 18 × 18 | 5 / tròn | Viền 1.5px BorderInput |


## 7. Khoảng cách (spacing)

| Token | Giá trị | Dùng cho |
|---|---|---|
| space-1 | 4 | Khoảng cách icon-chữ nhỏ |
| space-2 | 8 | Gap giữa nút, chip, tag |
| space-3 | 12 | Padding hàng, gap thẻ |
| space-4 | 16 | Gap giữa khối, padding thẻ |
| space-5 | 20 | Padding trang dọc, padding modal |
| space-6 | 24 | Padding trang ngang, lề modal |


## 8. Biểu tượng

| Thuộc tính | Quy chuẩn |
|---|---|
| Bộ icon | Stroke, viewBox 24, nét 1.8 (2 cho icon 16), round cap/join, màu currentColor |
| Kích thước | 16 (nút nhỏ, hàng), 18 (nút, sidebar, alert), 20 (stat), 22 đến 26 (modal) |
| Cách đặt | Icon đơn sắc đặt trực tiếp, không bọc trong ô màu; màu TextTertiary, AccentText hoặc màu trạng thái |
| Trong WPF | Path trong Themes/Icons.xaml, Fill dùng DynamicResource, không dùng ảnh bitmap |


## 9. Trạng thái truy cập và tương tác

| Trạng thái | Nút / ô / hàng | Quy tắc |
|---|---|---|
| Rest | Nền Surface, viền Control | Mặc định |
| Hover | Nền Hover, viền BorderInput; nút chính dùng AccentHover | Chuyển 120ms |
| Pressed | Nền SurfaceSecondary; nút chính AccentPressed | Không đổi kích thước |
| Focus | Viền Accent + vòng 3px AccentSoft (ô nhập); outline 2px Accent offset 2 (nút) | Luôn hiển thị khi dùng bàn phím |
| Selected | Nền AccentSoft, chữ AccentText, thanh trái 3px Accent (hàng danh sách) | Không chỉ dựa vào màu: kèm check hoặc thanh trái |
| Disabled | Opacity 45%, con trỏ not-allowed | Không dùng cho thông tin quan trọng |
| Busy | Ring 28px Accent + chữ trạng thái | Phủ lên vùng danh sách, chặn thao tác |
| Danger | Nền Danger, chữ OnDanger; luôn kèm xác nhận | Xóa, Force Uninstall, Dọn dẹp |


## 10. Danh mục màn hình

| # | Màn hình | File thiết kế | Ghi chú |
|---|---|---|---|
| 1 | Tổng quan | Dashboard | 4 stat card, thanh hành động, Cài đặt gần đây |
| 2 | Tình trạng phần mềm | Health | Điểm 0 đến 100, phát hiện, nút Xem |
| 3 | Ứng dụng đã cài | Main | DataGrid nhóm, banner kéo thả / Force Target, thanh hành động nổi |
| 4 | Ứng dụng Store | Store | Chọn nhiều, gỡ |
| 5 | Gói WinGet / Scoop | WinGet | Badge phiên bản, Cập nhật, Gỡ |
| 6 | Tính năng Windows | Features | Switch + trạng thái cần quyền Admin |
| 7 | Khởi động | Startup | Switch bật/tắt, modal chi tiết |
| 8 | Tiện ích trình duyệt | Extensions | 2 cột, tín hiệu rủi ro |
| 9 | Giám sát cài đặt | Monitor | Một cột: phiên ghi, các lần đã ghi, chi tiết thay đổi theo nhóm |
| 10 | Dọn dấu vết | Leftover | Chọn an toàn, dọn dẹp |
| 11 | Lịch sử | History | Nhật ký gỡ |
| 12 | Cài đặt | Settings | Tab dọc, combobox, switch |
| M1 | Modal chi tiết ứng dụng | AppDetails | 660px |
| M2 | Modal chi tiết mục khởi động | StartupDetails | 660px |
| M3 | Modal thông tin phần mềm | About | 560px |
| M4 | Modal Deep Clean | DeepClean | 700px, bảng chọn mục tàn dư |
| D1 | Dialog xác nhận nguy hiểm | DialogConfirm | Nút Danger |
| D2 | Dialog câu hỏi | DialogQuestion | Nút chính |
| D3 | Dialog kết quả | DialogResult | Một nút Đóng |
| N1 | Toast | Toast | 4 loại: thành công, cảnh báo, lỗi, thông tin |
| N2 | Banner và alert | Banner | 5 loại |
| N3 | Lớp phủ đang xử lý | Loading | Ring + dòng trạng thái |
| N4 | Trạng thái rỗng | EmptyStates | Không kết quả, chưa có dữ liệu, cần Admin |
| X | Ngoài mô tả (đề xuất thêm) | Batch, Force, Hunter, Tools | Gỡ hàng loạt, Force Target, Hunter overlay, công cụ |


## 11. Thư viện thành phần (control / style control mẫu)

Mẫu thật, dùng đúng token của theme này. Agent dựng ControlTemplate/Style khớp từng mẫu.


## Gỡ cài đặt ứng dụng

Bạn có chắc muốn gỡ cài đặt "Visual Studio Code"?


## 12. Ánh xạ sang WPF

```
<!-- Themes/Dark.xaml: cùng bộ key với Light.xaml -->
<SolidColorBrush x:Key="Accent" Color="#34D399"/>
<SolidColorBrush x:Key="AccentSoft" Color="#14352A"/>
<SolidColorBrush x:Key="Surface" Color="#131B18"/>

<!-- Dùng -->
<Border Background="{DynamicResource Surface}" BorderBrush="{DynamicResource Border}" BorderThickness="1" CornerRadius="12"/>

ThemeManager.Apply(isDark) thay MergedDictionaries; không hard-code màu trong View.
```

| Control (ZidimiXxx) | Style |
|---|---|
| ZidimiButton | Variant Primary, Secondary, Ghost, Danger; cao 36, radius 8 |
| ZidimiComboBox (mới) | Template tuỳ chỉnh: nút + Popup (mục 11); IsDropDownOpen đổi viền Accent |
| ZidimiToggleButton | Switch 40×22 hoặc chip lọc |
| ZidimiBadge | Accent, Success, Info, Warning, Danger, Neutral; radius 6 |
| ZidimiDialog / ModalOverlay | Dialog 430 bo 12, Modal 560-700; Scrim theo token |
| ZidimiToastHost | Toast 340 bo 8, 4.5 giây |
| ZidimiEmptyState / ProgressRing | Theo mục 11 |


### Checklist trước khi giao

- Mọi màu lấy từ DynamicResource, Light.xaml và Dark.xaml cùng bộ key.
- Mọi control có đủ Rest, Hover, Pressed, Focus, Disabled.
- Cửa sổ 820 × 540 không bị cắt nội dung; bảng cuộn ngang khi hẹp.
- Thanh tiêu đề tối dùng DwmSetWindowAttribute khi theme tối.


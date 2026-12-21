# Quy chuẩn thiết kế light theme

Zidimi Uninstaller (WPF, .NET 8, MVVM). Nền sáng, tông xanh ngọc. Cửa sổ mặc định 1040 × 680.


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
|  | #F5F8F7 | Bg (`--bg`) | Nền cửa sổ, vùng nội dung |
|  | #FFFFFF | Surface (`--surface`) | Thẻ, sidebar, dialog, popup, ô nhập |
|  | #ECF1EF | SurfaceSecondary (`--alt`) | Header bảng, hàng nhóm, nền track |
|  | #F1F5F4 | Hover (`--hover`) | Nền khi rê chuột lên hàng, nút, mục menu |
|  | #DDE5E2 | Border (`--stroke`) | Viền thẻ, đường chia vùng |
|  | #E8EEEC | Divider (`--divider`) | Đường kẻ giữa các hàng |
|  | #C5D1CD | BorderControl (`--ctl`) | Viền nút, chip |
|  | #6B7F77 | BorderInput (`--input`) | Viền ô nhập, combobox, checkbox (đạt 3:1) |
|  | #0F1A16 | TextPrimary (`--text`) | Chữ chính |
|  | #33443D | TextSecondary (`--text2`) | Chữ phụ, nhãn nút |
|  | #4E625A | TextTertiary (`--muted`) | Chú thích, placeholder, tiêu đề cột |
|  | #0C8466 | Accent (`--p`) | Nút chính, tab chọn, switch bật |
|  | #0A7458 | AccentHover (`--p-hover`) | Nút chính khi hover |
|  | #086349 | AccentPressed (`--p-press`) | Nút chính khi nhấn |
|  | #FFFFFF | OnAccent (`--on-p`) | Chữ/icon trên nền Accent |
|  | #0A6E55 | AccentText (`--p-text`) | Chữ nhấn màu xanh trên nền sáng |
|  | #E1F5EE | AccentSoft (`--p-soft`) | Nền mục chọn, chip chọn, banner nhấn |
|  | #B42318 | Danger (`--danger`) | Nút xóa, trạng thái nguy hiểm |
|  | #FFFFFF | OnDanger (`--on-danger`) | Chữ trên nút Danger |
|  | #9A1D14 | DangerHover (`--danger-hover`) | Danger khi hover |
|  | #0B5C3F | SuccessText (`--ok-t`) | Chữ trạng thái thành công |
|  | #DDF3E9 | SuccessSoft (`--ok-s`) | Nền thành công |
|  | #7A4700 | WarningText (`--warn-t`) | Chữ cảnh báo |
|  | #FFF0D6 | WarningSoft (`--warn-s`) | Nền cảnh báo |
|  | #E3B25A | WarningBorder (`--warn-b`) | Viền cảnh báo |
|  | #8A1A12 | ErrorText (`--bad-t`) | Chữ lỗi |
|  | #FDE8E6 | ErrorSoft (`--bad-s`) | Nền lỗi |
|  | #1A4B82 | InfoText (`--info-t`) | Chữ thông tin |
|  | #E3EEFB | InfoSoft (`--info-s`) | Nền thông tin |
|  | #EBF1EE | SidebarBg (`--side`) | Nền thanh điều hướng bên trái |
|  | #0F1A16 | BarBg (`--bar`) | Thanh hành động nổi |
|  | #34D399 | BarAccent (`--bar-p`) | Nút chính trên thanh hành động |
|  | #04251A | OnBarAccent (`--bar-on-p`) | Chữ trên BarAccent |
|  | #7B8D85 | SwitchOff (`--sw-off`) | Switch tắt (đạt 3:1) |


## 3. Độ tương phản đã tính

| Cặp màu | Tỉ lệ | Kết quả |
|---|---|---|
| Text trên Bg | 16.7 | Đạt |
| TextSecondary trên Surface | 10.3 | Đạt |
| TextTertiary trên Surface | 6.5 | Đạt |
| TextTertiary trên SurfaceSecondary | 5.7 | Đạt |
| AccentText trên Surface | 6.2 | Đạt |
| AccentText trên AccentSoft | 5.5 | Đạt |
| OnAccent trên Accent (nút chính) | 4.7 | Đạt |
| OnDanger trên Danger | 6.6 | Đạt |
| BorderInput trên Surface (UI 3:1) | 4.3 | Đạt |
| SwitchOff trên Surface (UI 3:1) | 3.5 | Đạt |
| SuccessText trên SuccessSoft | 6.9 | Đạt |
| WarningText trên WarningSoft | 6.8 | Đạt |
| ErrorText trên ErrorSoft | 8.0 | Đạt |
| InfoText trên InfoSoft | 7.5 | Đạt |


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
<!-- Themes/Light.xaml: cùng bộ key với Dark.xaml -->
<SolidColorBrush x:Key="Accent" Color="#0C8466"/>
<SolidColorBrush x:Key="AccentSoft" Color="#E1F5EE"/>
<SolidColorBrush x:Key="Surface" Color="#FFFFFF"/>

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


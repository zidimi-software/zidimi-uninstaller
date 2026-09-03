# Zidimi Uninstaller — Architecture Compliance Report

> Audit date: 2026-09-03  
> Reference: `ZIDIMI_ECOSYSTEM_ARCHITECTURE_ENGINEERING_GUIDE_1.md`  
> Principle: use the guide as an architectural baseline, not as a checklist that must be copied mechanically. Product-specific capability and low-value churn are intentionally preserved when the current design is safer or simpler.

## 1. Kết luận

Cấu trúc hiện tại đã bám khá sát kiến trúc mục tiêu `View -> ViewModel -> Service abstraction -> Service/Platform implementation -> Windows API` và các concrete Windows provider hiện được lắp ở `App.xaml.cs`.

Những lệch lớn của vòng audit trước đã được xử lý trong pass này:

- feature UI không còn dùng trực tiếp `ZBrush*` / `ZColor*` hoặc literal HEX;
- `Dark.xaml` là dark palette thật và có runtime theme switching + persistence;
- Models/service contracts không còn leak WPF `ImageSource`;
- Models không còn phụ thuộc kiểu `Microsoft.Win32.RegistryView` / `RegistryValueKind`;
- shell navigation dùng `AppSection` thay vì identity string;
- Install Monitor public service/provider API đã xuyên `CancellationToken` cho Begin/Finish/Cancel;
- `SoftwareHealthService` trả semantic issue thay vì localized display text;
- có `IAppLogger` + file logger + global last-line exception logging;
- concrete dependency wiring được chuyển về `App.xaml.cs`; `MainWindow` chỉ nhận `MainViewModel`.
- brand accent đã đổi sang `#21AA5E`; destructive/error states được tách khỏi accent để không biến nút Close/Uninstall thành màu xanh;
- Dashboard Startup icon dùng `WarningBrush`; Store Apps dùng `InfoBrush`;
- sửa reload-request drop, Dashboard recent 6/7-item hole và dialog template/animation race;
- xóa dead controls/resources/assets/helpers đã xác nhận không có consumer; `Platform/Windows/**` giữ nguyên byte-for-byte.

Project **chưa nên được gọi là 100% strict-compliant** vì vẫn còn presentation state/localization trong một số Model và localization trong các Windows helper cũ. Đây là phần nên refactor theo từng feature cùng build/runtime test, thay vì rewrite hàng loạt chỉ để khớp sơ đồ.

## 2. Compliance matrix sau refactor

| Area | Status | Notes |
|---|---|---|
| Root namespace | PASS | `Zidimi.Uninstaller.*` |
| Top-level structure | PASS | `Controls`, `Converters`, `Infrastructure`, `Languages`, `Models`, `Platform/Windows`, `Services`, `Themes`, `ViewModels`, `Views` |
| Reusable branded controls | PASS | branded controls nằm dưới `Controls/ZidimiXxx.*` |
| Service contracts | PASS | contracts nằm trong `Services/Abstractions/` |
| Use-case services | PASS | orchestration nằm trong `Services/<Feature>/` |
| Windows implementation | PASS | Registry/process/Task Scheduler/native/system capability nằm dưới `Platform/Windows/` |
| Composition root | PASS | concrete `Windows*Provider` construction chỉ còn trong `App.xaml.cs`; `StartupUri` đã bỏ |
| ViewModel -> concrete Windows | PASS | không import `Platform.Windows`, không `DllImport`, không Registry API trong ViewModels |
| Services -> concrete Windows | PASS | `Services/` không import concrete `Platform.Windows` implementation |
| Native declarations | PASS | `DllImport` / `LibraryImport` không xuất hiện ngoài `Platform/` |
| Semantic theme usage | PASS | không còn `ZBrush*` / `ZColor*` trong source XAML; feature Views/MainWindow/Controls không còn literal HEX |
| Theme key parity | PASS | `Light.xaml` = 95 keys, `Dark.xaml` = 95 keys, mismatch = 0 |
| Functional dark theme | PASS (static) | dark palette có giá trị khác light; `ThemeManager` thay dictionary runtime; setting được persist |
| XAML resource resolution | PASS | 723 `StaticResource` / `DynamicResource` references, 0 unresolved project keys |
| Language pack parity | PASS | 7 packs, 668 canonical keys/pack, 0 missing/extra/duplicate |
| WPF-free Models/Services boundary | PASS | không còn `ImageSource` / `System.Windows` type trong Models hoặc Services |
| Neutral Registry metadata | PASS | Models dùng `RegistryArchitecture` / `RegistryDataKind`; native mapping nằm ở Platform |
| Navigation identity | PASS | dùng `AppSection` enum |
| Install Monitor cancellation contract | PASS | Begin/Finish/Cancel service + provider đều nhận `CancellationToken` |
| Software Health semantic result | PASS | Service không gọi `LanguageManager`; ViewModel item chịu trách nhiệm localize |
| Logging abstraction | PASS / PARTIAL COVERAGE | đã có `IAppLogger` và file logger; một số legacy Windows helper/static catch vẫn chưa structured-log |
| UI-independent Models | PARTIAL | 7 model vẫn là observable/editable item và có selection/loading/display state |
| Localization boundary | PARTIAL | `Services`: 0 call; `Models`: 81; `Platform`: 109 `LanguageManager` references |
| Long-running cancellation depth | PARTIAL | public long-running APIs phần lớn có token; một số native/COM/process đoạn dưới vẫn coarse-grained |
| Strict contract purity | PARTIAL / LOW PRIORITY | `IApplicationsService` / provider vẫn trả `System.Diagnostics.Process` cho launch/modify; không phải WPF/Win32 Registry leak nhưng ViewModel vẫn biết process handle |

## 3. Refactor thực hiện trong pass này

### 3.1 Semantic theme hoàn chỉnh

- Migrate mọi feature View, `MainWindow`, và branded control khỏi palette name `ZBrush*` / `ZColor*` sang semantic brush/token.
- Bổ sung semantic tokens cho surface/sidebar/overlay/hover/pressed/info/danger/success/disabled/shadow states.
- Xóa toàn bộ 52 legacy palette aliases sau khi xác nhận không còn lookup.
- `Light.xaml` và `Dark.xaml` dùng cùng key contract nhưng khác palette thực tế.
- Thêm `Infrastructure/Appearance/ThemeManager.cs`.
- Thêm `UseDarkTheme` vào settings store và toggle trong Settings UI.
- Theme switch dùng `DynamicResource`, không rebuild ViewModel graph.

### 3.2 Bỏ WPF icon type khỏi Models/contracts

Trước đây `ApplicationEntry`, `StartupEntry`, `StoreAppEntry` và các Applications/Startup service contracts mang `ImageSource`.

Hiện tại:

- boundary dùng PNG `byte[]` / `byte[]?` (`IconData`);
- `Platform/Windows/Shell/IconDataService.cs` chịu trách nhiệm chuyển WPF/native icon -> PNG bytes;
- `ByteArrayToImageSourceConverter` chỉ chuyển bytes -> `BitmapImage` ở presentation/XAML.

Như vậy WPF type không còn chảy ngược vào Model/service abstraction.

### 3.3 Neutral Registry model

Thêm:

- `RegistryArchitecture`
- `RegistryDataKind`

`RegistryService` / Startup Windows implementation map sang `Microsoft.Win32.RegistryView` / `RegistryValueKind` ở adapter layer.

Để tránh phá dữ liệu cũ, `disabled-startup.json` vẫn giữ JSON property names `RegistryView` và `RegistryValueKind`; enum numeric values cũng được giữ tương thích.

### 3.4 Navigation enum

Thêm `Models/AppSection.cs` và đổi `NavItem`, `MainViewModel`, Software Health navigation sang enum. Identity string như `dashboard`, `apps`, `health` không còn là navigation contract.

### 3.5 Install Monitor cancellation

`IInstallMonitorService` và `IInstallMonitorProvider` hiện expose token cho:

- `BeginAsync(..., CancellationToken)`
- `FinishAsync(CancellationToken)`
- `CancelAsync(CancellationToken)`

Token được propagate xuống Windows implementation, gate/snapshot/delay có cancellation check.

### 3.6 Software Health localization boundary

`SoftwareHealthService` giờ chỉ trả semantic data:

- issue kind;
- count / secondary count;
- severity;
- navigation section.

`ViewModels/Items/SoftwareHealthIssueItem` mới chịu trách nhiệm title/description/badge/localization refresh. Kết quả: `Services/` hiện có **0** `LanguageManager` reference.

### 3.7 Composition root đúng vị trí

Concrete graph trước đây được tạo trong `Infrastructure/Composition/AppCompositionRoot.cs` rồi `MainWindow` gọi vào.

Hiện tại:

- `App.xaml` bỏ `StartupUri`;
- `App.OnStartup()` load language/settings/theme/logger, tạo toàn bộ service/provider graph, tạo `MainWindow`;
- `MainWindow` chỉ nhận `MainViewModel` qua constructor;
- `Infrastructure/Composition` cũ được bỏ;
- `AppServices` được đặt lại dưới `Infrastructure/Notifications` vì nó là presentation notification/dialog bridge, không phải composition root.

### 3.8 Structured logging foundation

Thêm:

- `Infrastructure/Diagnostics/IAppLogger.cs`
- `FileAppLogger.cs`
- `NullAppLogger.cs`
- `%LOCALAPPDATA%/Zidimi/Uninstaller/Logs/`

Logger được inject vào các Windows provider đã chỉnh sửa và App đăng ký WPF/AppDomain/TaskScheduler unhandled hooks để log như last line of defense. Các hook không đánh dấu lỗi là handled và không swallow logic exception.

## 4. Những phần còn lệch và lý do chưa rewrite hàng loạt

### A. 7 Model vẫn kiêm presentation item state — PARTIAL

Các model còn `ObservableObject` / `INotifyPropertyChanged`:

- `ApplicationEntry`
- `BrowserExtensionEntry`
- `LeftoverItem`
- `PackageEntry`
- `StartupEntry`
- `StoreAppEntry`
- `WindowsFeatureEntry`

Chúng còn các state như selection/loading/badge/formatted display text. Strict architecture sẽ tách thành immutable DTO/result ở `Models/` + editable `ViewModels/Items/*Item` wrapper.

**Không rewrite toàn bộ trong pass này** vì thay đổi đó đụng mạnh vào binding/XAML/selection flow của nhiều feature. Không có .NET/WPF compiler trong môi trường audit nên làm hàng loạt sẽ tăng rủi ro compile/runtime regression mà lợi ích trước mắt thấp hơn các boundary leak đã xử lý.

### B. Localization còn ở Models và Platform — PARTIAL

Static count hiện tại:

- Models: **81** `LanguageManager` references
- Services: **0**
- Platform: **109**
- ViewModels: **256**

Các Platform area như Recovery Vault / artifact / target-resolution vẫn xây một số user-facing evidence/status text. Hướng refactor đúng là trả `ResultCode`/semantic evidence + raw context rồi localize ở presentation, nhưng nên migrate theo từng feature và viết regression tests cho persisted logs/history trước khi thay contract.

### C. Logging coverage chưa phủ toàn bộ legacy Windows helpers — PARTIAL

`IAppLogger` đã có, nhưng Platform hiện còn nhiều best-effort `catch` trong static helper cũ. Không nên thêm logger vào mọi `catch` một cách máy móc: expected race/access-denied có thể được xử lý im lặng, trong khi native/system failure có ý nghĩa mới cần structured status/error code.

Ưu tiên tiếp theo nếu mở rộng logging: Recovery Vault, Registry mutation, uninstall launch/exit, Task Scheduler, install monitor persistence.

### D. `Process` vẫn xuất hiện ở Applications abstraction — LOW PRIORITY

`IApplicationsService`/provider trả `System.Diagnostics.Process?` cho uninstall/modify để ViewModel có thể `WaitForExitAsync` và đọc exit code. Đây không phải WPF leak hoặc direct `Process.Start` trong ViewModel, nhưng strict use-case boundary có thể thay bằng `Launch/ExecutionResult` trung lập và để service sở hữu wait/exit-code handling.

Nên làm khi refactor uninstall orchestration, không cần đổi chỉ để đạt hình thức “0 BCL process type”.

## 5. Những thứ cố ý KHÔNG copy từ guide

- Giữ Task Scheduler vì đây là capability thật của Zidimi Uninstaller.
- Không thêm native API catalog mà product không dùng.
- Không split mọi native helper thành `NativeXxxApi.cs` / `NativeXxxTypes.cs` nếu file nhỏ và chưa đủ phức tạp.
- Không tạo elevation broker chỉ để giống một product khác.
- Không tạo empty `Windows/` directory chỉ để khớp tree; `MainWindow` là canonical root window, modal hiện tại là View/UserControl.
- Không tách shared library `Zidimi.Core` / `Zidimi.Platform.Windows` khi chưa có ít nhất hai product thật sự tái sử dụng cùng contract/behavior.

## 6. Static validation sau refactor

- XAML files XML-parse: **43 / 43**
- XML parse errors: **0**
- C# files scanned: **164**
- lightweight lexical delimiter errors: **0**
- unique explicit keyed XAML resources: **136**
- resource references (`StaticResource` + `DynamicResource`): **723**
- unresolved project resource references: **0**
- Light theme keys: **95**
- Dark theme keys: **95**
- theme-key mismatch: **0**
- legacy `ZBrush*` / `ZColor*` references/definitions: **0**
- literal HEX colors in feature Views/MainWindow/Controls: **0**
- invalid `<Color>{StaticResource ...}</Color>` patterns: **0**
- language packs: **7**
- canonical keys/pack: **668**
- language missing/extra/duplicate keys: **0**
- WPF type files in Models + Services: **0**
- Services importing `Platform.Windows`: **0**
- ViewModels importing `Platform.Windows`: **0**
- concrete Windows provider creation outside `App.xaml.cs`: **0**
- native import declarations outside Platform: **0**

The lexical scan is **not a C# compiler**; it only catches malformed delimiter/comment/string structure and complements the XAML/resource/dependency scans.

## 7. Build/runtime verification limitation

Môi trường audit không có `dotnet`, MSBuild hoặc Windows WPF runtime, vì vậy không thể chạy `dotnet build` hay smoke-test Windows integrations tại đây.

Trước khi merge/release cần chạy trên Windows + .NET 8:

1. `dotnet build` / Visual Studio Build;
2. launch Light theme và switch Dark <-> Light nhiều lần;
3. restart app để kiểm tra persisted theme/language;
4. scan Applications / Store Apps / Startup và kiểm tra icon decode;
5. enable/disable Startup ở Registry32/Registry64 và thử đọc store cũ;
6. Install Monitor Begin -> Cancel và Begin -> Finish;
7. uninstall/modify flow + exit-code handling;
8. Task Scheduler No-UAC registration/validation;
9. Recovery Vault / Deep Clean / Force Uninstall safety flow;
10. kiểm tra `%LOCALAPPDATA%/Zidimi/Uninstaller/Logs/` khi tạo lỗi có chủ đích.

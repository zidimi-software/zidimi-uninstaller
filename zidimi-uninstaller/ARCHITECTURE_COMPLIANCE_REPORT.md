# Zidimi Uninstaller — Architecture Compliance Report

> Audit date: 2026-09-03  
> Reference: `ZIDIMI_ECOSYSTEM_ARCHITECTURE_ENGINEERING_GUIDE.md`  
> Approach: structural rules are treated as requirements; catalog/examples that are product-specific remain contextual.

## 1. Current architecture status

| Area | Status | Notes |
|---|---|---|
| Root namespace | PASS | `Zidimi.Uninstaller.*` |
| Reusable controls | PASS | branded controls are under `Controls/ZidimiXxx.*` |
| Infrastructure | PASS | commands, composition, localization, notifications, settings, formatting and metadata are separated |
| Service contracts | PASS | contracts live under `Services/Abstractions/` |
| Use-case services | PASS | orchestration lives under `Services/<Feature>/` |
| Windows implementation | PASS | Registry/process/Task Scheduler/native/system implementation is physically under `Platform/Windows/` |
| Composition root | PASS | concrete wiring is centralized in `Infrastructure/Composition/AppCompositionRoot.cs` |
| ViewModel -> concrete Windows implementation | PASS | no direct `Platform.Windows`, `DllImport`, `Process.Start`, or Registry API use was found in ViewModels |
| Services -> concrete Windows implementation | PASS | `Services/` does not import concrete `Platform.Windows` implementations |
| Native declarations | PASS | current `DllImport` declarations are below `Platform/Windows/` |
| Task Scheduler placement | PASS | kept as a real product capability under `Platform/Windows/TaskScheduler/` |
| Theme key parity | PASS | `Light.xaml` and `Dark.xaml` both expose 82 keyed resources |
| XAML resource-key resolution | PASS | all 660 `StaticResource`/`DynamicResource` references resolve to an existing project key |
| Language-pack key parity | PASS | all 7 packs expose the same 666 canonical keys without duplicates |
| Semantic-theme usage in feature Views | PARTIAL | 48 legacy `ZBrush*`/`ZColor*` palette references and 16 literal hex colors remain across feature Views/MainWindow |
| Functional dark theme | PARTIAL | `Dark.xaml` currently has the same color values as `Light.xaml`; key parity exists, but dark appearance is not implemented |
| UI-independent Models | PARTIAL | several models still contain `ObservableObject`/`INotifyPropertyChanged`, `ImageSource`, localization, or `Microsoft.Win32` enum types |
| UI-independent service contracts | PARTIAL | application/startup icon contracts expose WPF `ImageSource` |
| Localization boundary | PARTIAL | presentation localization is implemented, but several Model/Service/Platform classes still construct localized user-facing strings |
| Navigation identity | PARTIAL | shell navigation still uses stable string keys rather than an `AppSection` enum |
| Cancellation | PARTIAL | most scan/cleanup contracts accept `CancellationToken`; Install Monitor Begin/Finish/Cancel still do not expose one |
| Logging abstraction | NOT IMPLEMENTED | no `IAppLogger` / structured diagnostics boundary yet |

## 2. Runtime defect fixed in this pass

### WPF `Color` resource parse crash

Both `Themes/Light.xaml` and `Themes/Dark.xaml` contained semantic color aliases in this form:

```xml
<Color x:Key="TextPrimaryColor">{StaticResource ZColorBlack}</Color>
```

For a `Color` element, WPF treats the element body as text to be converted by `ColorConverter`. The string `{StaticResource ZColorBlack}` therefore reaches the converter as a token instead of being resolved as a resource, producing:

```text
XamlParseException
Failed to create a 'Color' from the text '{StaticResource ZColorBlack}'.
Inner: FormatException: Token is not valid.
```

The semantic Color keys now contain valid color literals while the public semantic resource keys and brush contract remain unchanged, e.g.:

```xml
<Color x:Key="TextPrimaryColor">#121012</Color>
<SolidColorBrush x:Key="TextPrimaryBrush"
                 Color="{StaticResource TextPrimaryColor}"/>
```

The same fix was applied to all 15 semantic Color tokens in both themes. A static guard check now reports no `<Color>...</Color>` resource-markup body patterns.

## 3. Remaining differences from the guide

These are the items that are not yet 100% aligned with the engineering guide.

### A. Theme migration is incomplete

Feature Views should consume semantic resources, but legacy palette resources are still referenced directly. Examples include `ZBrushWhite`, `ZBrushMidGray`, `ZBrushBrown`, `ZBrushDarkGray`, and sidebar-specific `ZBrush*` resources. Literal ARGB values also remain for modal overlays, shadows, and tinted borders.

This is primarily a maintainability/theme-switching gap, not a current crash after the Color fix.

### B. `Dark.xaml` is only structurally present

`Light.xaml` and `Dark.xaml` currently have identical values. This satisfies resource-key parity but not a real dark theme. There is also no theme-selection/runtime replacement flow at present.

### C. Models still carry presentation/platform concerns

Examples:

- `ApplicationEntry` / `StartupEntry`: WPF `ImageSource`, mutable selection/state, `Microsoft.Win32.RegistryView` / `RegistryValueKind`.
- multiple models: `LanguageManager` calls for display strings.
- multiple item models: `ObservableObject` / `INotifyPropertyChanged` presentation state.

A strict guide implementation would split domain/operation DTOs from presentation item models.

### D. WPF type leaks through service abstractions

`IApplicationsService`, `IApplicationsProvider`, `IStartupService`, and `IStartupProvider` expose `System.Windows.Media.ImageSource`. This couples the service boundary to WPF. A stricter architecture would return neutral icon data/metadata and let presentation adapt it to `ImageSource`.

### E. Localization is not fully presentation-owned

Localized strings are still built below the presentation layer in several places, notably Windows artifact/recovery/target-resolution logic, Software Health service logic, and display properties on models. The guide prefers semantic result/status data below presentation and localization in ViewModel/View.

### F. Shell navigation still uses string identity

`MainViewModel` uses keys such as `"dashboard"`, `"apps"`, and `"health"`. They are centralized and stable, so this is not currently fragile, but it does not follow the guide's preferred enum identity.

### G. Logging abstraction is still absent

Best-effort boundary catches are common in Windows/system code, but there is no `IAppLogger` and no structured log path. This makes native/system diagnostics weaker than the guide recommends.

### H. Some long-running flows still need deeper cancellation

Most scan/cleanup APIs already accept `CancellationToken`, but Install Monitor's `BeginAsync`, `FinishAsync`, and `CancelAsync` contract does not. Some lower-level native/COM/process operations are also necessarily coarse-grained.

## 4. Items intentionally not copied literally from the guide

The following are contextual and should not be added merely to make the tree look identical:

- Task Scheduler is retained because Zidimi Uninstaller actually uses the No-UAC scheduled-task capability.
- The native API catalog is reference material; unused APIs should not be implemented.
- `NativeXxxApi.cs` / `NativeXxxTypes.cs` splitting is only useful when an interop area is complex enough to justify it.
- An elevation broker/worker should be introduced only as a deliberate product/security architecture change.
- An empty `Windows/` folder is not needed while the only top-level WPF window is the canonical root `MainWindow` and modal overlays are Views/UserControls.

## 5. Static verification after the fix

- XAML files parsed as XML: **46 / 46**
- XML parse errors: **0**
- keyed XAML resources discovered: **174**
- project resource references checked: **660**
- unresolved project resource references: **0**
- Light theme keys: **82**
- Dark theme keys: **82**
- theme-key mismatch: **0**
- language packs: **7**
- canonical language keys per pack: **666**
- duplicate/missing language keys: **0**
- invalid `<Color>{StaticResource ...}</Color>` patterns: **0**

## 6. Build/runtime verification limitation

The audit environment does not contain the .NET SDK/MSBuild and is not a Windows WPF runtime, so a real WPF compile and Windows integration test cannot be executed here. The project should still be built and smoke-tested on Windows with .NET 8 before release, especially theme/resource loading, Task Scheduler, Registry, DISM, WinGet, Recovery Vault, and uninstall flows.

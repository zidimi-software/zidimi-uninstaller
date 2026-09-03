# Zidimi Uninstaller — Refactor notes

The ecosystem guide is treated as a **reference architecture**, not something to mirror mechanically. This project keeps product-specific capability and avoids adding unused layers/API wrappers solely for structural similarity.

## Earlier structural/runtime hardening retained

- Preserved `Zidimi.Uninstaller.*` as canonical root namespace.
- Feature contracts live in `Services/Abstractions`; use-case orchestration in `Services/<Feature>`; Windows implementation under `Platform/Windows/<Area>`.
- Kept Task Scheduler because the product actually uses No-UAC scheduled-task capability.
- Removed ViewModel dependency on branded controls for toast semantics by using `Infrastructure/Notifications/NotificationKind`.
- Hardened scheduled-task executable validation, Install Monitor finish/cancel race handling, DISM/WinGet timeout behavior, WiX Burn classification, Startup writes, Recovery Vault/install-history IDs, shared install-path safety, safe filesystem enumeration, per-key language fallback, and serialized dialog requests.
- Fixed the WPF `Color` XAML parse crash caused by `{StaticResource ...}` being placed as `Color` element text.

## 2026-09-03 architecture follow-up

### Theme / presentation

- Migrated Views, `MainWindow`, and branded Controls to semantic theme resources.
- Removed all remaining `ZBrush*` / `ZColor*` lookups and the 52 unused legacy palette aliases.
- Expanded semantic tokens for sidebar/surface/overlay/state/shadow needs.
- Implemented a real `Dark.xaml` palette while retaining exact Light/Dark key parity.
- Added `Infrastructure/Appearance/ThemeManager` for runtime dictionary replacement.
- Added persisted `UseDarkTheme` setting and Settings UI toggle.
- Added `Settings.DarkTheme` and `Settings.DarkThemeDesc` to all 7 language packs.

### Model / contract boundaries

- Added neutral `RegistryArchitecture` and `RegistryDataKind` enums in Models.
- Moved `RegistryView` / `RegistryValueKind` mapping to Windows adapter code.
- Preserved legacy `disabled-startup.json` property names for backward compatibility.
- Replaced WPF `ImageSource` on application/startup/store-app models and service contracts with neutral PNG bytes (`IconData`).
- Added `Platform/Windows/Shell/IconDataService` and presentation-only `ByteArrayToImageSourceConverter`.

### Navigation

- Added `AppSection` enum.
- Updated `NavItem`, shell navigation, and Software Health issue navigation to use enum identity instead of route magic strings.

### Cancellation

- Added `CancellationToken` to Install Monitor Begin/Finish/Cancel service and provider contracts.
- Propagated cancellation through the Windows implementation gate/snapshot/delay flow.

### Localization ownership

- Reworked Software Health to return semantic `SoftwareHealthIssue` data only.
- Added `ViewModels/Items/SoftwareHealthIssueItem` for localized title/description/badge presentation.
- `Services/` now contains zero `LanguageManager` calls.

### Composition root

- Removed `StartupUri` from `App.xaml`.
- Moved concrete provider/service wiring into `App.xaml.cs`.
- `MainWindow` now receives `MainViewModel` rather than constructing the application graph.
- Removed old `Infrastructure/Composition/AppCompositionRoot`.
- Moved static dialog/toast bridge to `Infrastructure/Notifications/AppServices`.

### Diagnostics

- Added `IAppLogger`, `FileAppLogger`, and `NullAppLogger`.
- Added the Logs path to application metadata.
- Injected logger into touched Windows providers.
- Added dispatcher/AppDomain/unobserved-task exception logging as a last line of defense without swallowing exceptions.

## 2026-09-03 color, logic & cleanup follow-up

- Changed the canonical brand accent in both Light/Dark themes to `#21AA5E` and rebuilt its soft/hover/pressed/border/sidebar-active variants.
- Dashboard stat semantics are now: installed apps = Accent, Store apps = Info, Startup items = Warning, total size = neutral. Startup no longer uses the too-light `AccentSoftBrush` as a stroke.
- Decoupled destructive UI from the old red brand accent: window/icon Close hover and uninstall/force-delete/delete-backup actions now use Danger semantics. Recovery Vault error text also uses `DangerBrush` instead of the brand accent.
- Fixed Dashboard recent-item aggregation so 6-7 dated entries are still filled to the 8-item target when additional applications exist.
- Reload requests now wait for the shell reload gate instead of being silently dropped while another reload is active.
- Hardened `ZidimiDialog` against duplicate template event subscriptions and a close-animation/reopen race; dialog continuations are scheduled asynchronously.
- Removed three unused branded controls (`ZidimiProgressBar`, `ZidimiIconText`, `ZidimiToggleSwitch`), 48 unused legacy icon geometries, unused converter resources/classes, dead view-model/settings properties/helpers, two unused `.ico` assets, and a stale service-abstraction migration README.
- `Platform/Windows/**` was intentionally not modified. SHA-256 comparison confirms all 35 files are byte-identical before/after this pass.

## Deliberately deferred follow-ups

- Seven `Models/*Entry` / item types still own observable selection/loading/display state. Moving these to `ViewModels/Items` should be a feature-by-feature migration with WPF compile/runtime tests.
- Model/Platform localization still exists; migrate to semantic result/error codes per feature rather than changing persisted/system evidence contracts in bulk.
- Logger coverage should be expanded selectively across meaningful native/system failures, not blindly added to every expected best-effort catch.
- `IApplicationsService` still exposes `System.Diagnostics.Process?` for uninstall/modify execution. A future uninstall-orchestration pass can replace this with a neutral execution result and move process waiting fully behind the service boundary.

## Static validation snapshot

- 43/43 XAML files XML-parse, 0 errors.
- 164 C# files pass lightweight delimiter/comment/string balance scan.
- 136 unique explicit keyed XAML resources; 723 project resource references; 0 unresolved; 0 definition-only dead keys.
- Light/Dark = 95/95 resource keys; 0 mismatch.
- 0 legacy `ZBrush*` / `ZColor*`; 0 feature-UI literal HEX colors.
- 7 language packs x 668 keys; 0 missing/extra/duplicate.
- Models/Services contain no WPF `ImageSource`/`System.Windows` types.
- Services and ViewModels do not import concrete `Platform.Windows` implementations.
- Concrete Windows provider creation exists only in `App.xaml.cs`.
- Native import declarations remain inside `Platform`.

A real Windows/.NET 8 build and smoke test is still required because this audit environment has no .NET SDK/MSBuild/WPF runtime.

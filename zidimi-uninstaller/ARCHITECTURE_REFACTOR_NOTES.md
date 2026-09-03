# Zidimi Uninstaller — Refactor v3 notes

This pass is intentionally **pragmatic**: the ecosystem guide is used to organize ownership and dependency direction, while optional examples/catalogs are only adopted when they fit Zidimi Uninstaller.

## Structural changes

- Preserved `Zidimi.Uninstaller.*` as the canonical namespace.
- Kept `Views -> ViewModels -> Services.Abstractions -> Services/Platform` dependency direction.
- Split every feature provider contract into its own `IFooProvider.cs` file.
- Removed ViewModel dependency on `Controls` by moving toast semantics to `Infrastructure/Notifications/NotificationKind`.
- Normalized Windows implementation ownership into feature/system folders, including:
  - `Platform/Windows/TaskScheduler/`
  - `Platform/Windows/WindowsFeatures/`
  - `Platform/Windows/StoreApps/`
  - `Platform/Windows/Startup/`
  - `Platform/Windows/InstallMonitor/`
  - `Platform/Windows/BrowserExtensions/`
  - `Platform/Windows/DeepClean/`
  - `Platform/Windows/RecoveryVault/`
  - `Platform/Windows/Uninstall/`
  - `Platform/Windows/FileSystem/`
- Kept Task Scheduler as a real platform subsystem because the product uses it.
- Did not add unused native APIs, an elevation broker, or artificial native-file splits solely to mirror examples in the guide.
- Removed unused `AppSettingKeys`; strongly typed `ISettingsStore` remains the settings abstraction.

## Runtime/logic fixes

- Detect stale No-UAC scheduled tasks by validating the task executable action.
- Make actual scheduled-task state the No-UAC setting source of truth.
- Fix Install Monitor cancel/finish race and empty capture logs.
- Stop killing DISM/WinGet installer trees on short UI timeouts.
- Correct WiX Burn `Package Cache\\{GUID}` classification so it is not sent through MSI uninstall logic.
- Prevent Startup enable/disable from silently overwriting files.
- Make Registry startup restore tolerant of missing Run/RunOnce keys.
- Stop contaminating parseable stdout with stderr warnings.
- Harden Recovery Vault and install-history IDs/paths against tampered JSON path traversal.
- Treat overlapping registered install folders as shared across Deep Clean, Force Uninstall, target resolution, and Install Monitor.
- Do not preselect shared install locations for destructive cleanup.
- Add safe recursive filesystem enumeration that ignores inaccessible paths and skips reparse points.
- Add English-per-key localization fallback via baseline + selected-language overlay.
- Serialize modal dialog requests to prevent callback overwrite/deadlock-like hangs.
- Replace undefined XAML resources `AccentBrushLight` and `BorderBrushStrong` with existing semantic dynamic resources.

## Build/runtime verification

Static validation is included in `ARCHITECTURE_COMPLIANCE_REPORT.md`.

A real `dotnet build`/MSBuild and Windows integration test remain required because the refactor environment does not contain the .NET SDK and cannot execute WPF/Registry/Task Scheduler/DISM/WinGet behavior directly.

## 2026-09-03 follow-up

- Fixed the runtime `XamlParseException` caused by semantic `<Color>` aliases containing `{StaticResource ...}` as element text in both `Themes/Light.xaml` and `Themes/Dark.xaml`.
- Preserved all semantic resource key names and brush contracts; only the invalid Color declarations were changed to valid literal Color values.
- Re-ran static XAML/resource/theme/language validation after the fix.
- Re-audited the project against the ecosystem guide and documented remaining PARTIAL areas in `ARCHITECTURE_COMPLIANCE_REPORT.md` rather than claiming full 100% compliance.

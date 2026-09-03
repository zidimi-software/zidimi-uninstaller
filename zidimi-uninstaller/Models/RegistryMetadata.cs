namespace Zidimi.Uninstaller.Models;

/// <summary>
/// Neutral registry architecture marker used outside the Windows adapter layer.
/// The Platform/Windows implementation maps this value to Microsoft.Win32.RegistryView.
/// </summary>
public enum RegistryArchitecture
{
    Default = 0,
    Registry64 = 1,
    Registry32 = 2
}

/// <summary>
/// Neutral registry value kind used by startup metadata without leaking Microsoft.Win32 types.
/// Member names intentionally mirror RegistryValueKind so persisted metadata remains readable.
/// </summary>
public enum RegistryDataKind
{
    Unknown = 0,
    String = 1,
    ExpandString = 2,
    Binary = 3,
    DWord = 4,
    MultiString = 7,
    QWord = 11,
    None = -1
}

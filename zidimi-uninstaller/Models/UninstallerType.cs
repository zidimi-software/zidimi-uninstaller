namespace Zidimi.Uninstaller.Models;
public enum UninstallerType
{
    Unknown = 0,
    Msiexec,
    WixBurn,
    InnoSetup,
    Steam,
    Nsis,
    InstallShield,
    SdbInst,
    WindowsFeature,
    WindowsUpdate,
    StoreApp,
    SimpleDelete,
    Chocolatey,
    Oculus,
    PowerShell
}

public static class UninstallerTypeExtensions
{
    public static string GetDisplayName(this UninstallerType type) => type switch
    {
        UninstallerType.Msiexec => "Windows Installer (MSI)",
        UninstallerType.WixBurn => "WiX Burn",
        UninstallerType.InnoSetup => "Inno Setup",
        UninstallerType.Steam => "Steam",
        UninstallerType.Nsis => "NSIS",
        UninstallerType.InstallShield => "InstallShield",
        UninstallerType.SdbInst => "SDB",
        UninstallerType.WindowsFeature => "Windows Feature",
        UninstallerType.WindowsUpdate => "Windows Update",
        UninstallerType.StoreApp => "Store App",
        UninstallerType.SimpleDelete => "Folder Removal",
        UninstallerType.Chocolatey => "Chocolatey",
        UninstallerType.Oculus => "Oculus",
        UninstallerType.PowerShell => "PowerShell",
        _ => "Standard"
    };
}
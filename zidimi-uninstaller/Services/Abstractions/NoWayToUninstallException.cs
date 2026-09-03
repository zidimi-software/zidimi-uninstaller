namespace Zidimi.Uninstaller.Services.Abstractions;

public sealed class NoWayToUninstallException : Exception
{
    public NoWayToUninstallException()
        : base("No uninstaller found for this application.")
    {
    }
}

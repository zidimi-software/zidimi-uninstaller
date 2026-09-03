namespace Zidimi.Uninstaller.Infrastructure.Notifications;

/// <summary>
/// Presentation-neutral notification severity used by ViewModels and the composition layer.
/// Controls decide how each kind is rendered.
/// </summary>
public enum NotificationKind
{
    Info,
    Success,
    Warning,
    Error
}

using Zidimi.Uninstaller.Infrastructure.Notifications;

namespace Zidimi.Uninstaller.Infrastructure.Composition;
public class DialogService
{
    private readonly SemaphoreSlim _dialogGate = new(1, 1);

    public Func<string, string, string, string, Task<bool>>? ConfirmHandler { get; set; }
    public Func<string, string, Task<bool>>? MessageHandler { get; set; }

    public async Task<bool> ConfirmAsync(string title, string message, string confirmText = "Confirm", string cancelText = "Cancel")
    {
        await _dialogGate.WaitAsync();
        try
        {
            var handler = ConfirmHandler;
            return handler != null
                ? await handler(title, message, confirmText, cancelText)
                : false;
        }
        finally
        {
            _dialogGate.Release();
        }
    }

    public async Task ShowMessageAsync(string title, string message)
    {
        await _dialogGate.WaitAsync();
        try
        {
            var handler = MessageHandler;
            if (handler != null)
                await handler(title, message);
        }
        finally
        {
            _dialogGate.Release();
        }
    }
}
public class ToastService
{
    public Action<string, NotificationKind, string?>? ShowHandler { get; set; }

    public void Show(string message, NotificationKind type = NotificationKind.Info, string? title = null)
        => ShowHandler?.Invoke(message, type, title);
}
public static class AppServices
{
    public static DialogService Dialog { get; } = new();
    public static ToastService Toast { get; } = new();
}
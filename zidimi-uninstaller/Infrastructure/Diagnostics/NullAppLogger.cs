namespace Zidimi.Uninstaller.Infrastructure.Diagnostics;

public sealed class NullAppLogger : IAppLogger
{
    public static NullAppLogger Instance { get; } = new();
    private NullAppLogger() { }

    public void Information(string eventName, string message) { }
    public void Warning(string eventName, string message, Exception? exception = null, int? nativeCode = null) { }
    public void Error(string eventName, string message, Exception? exception = null, int? nativeCode = null) { }
}

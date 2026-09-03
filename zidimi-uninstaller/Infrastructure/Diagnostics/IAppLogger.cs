namespace Zidimi.Uninstaller.Infrastructure.Diagnostics;

public interface IAppLogger
{
    void Information(string eventName, string message);
    void Warning(string eventName, string message, Exception? exception = null, int? nativeCode = null);
    void Error(string eventName, string message, Exception? exception = null, int? nativeCode = null);
}

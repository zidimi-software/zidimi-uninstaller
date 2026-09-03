using System.IO;
using System.Text.Json;
using Zidimi.Uninstaller.Infrastructure.Metadata;

namespace Zidimi.Uninstaller.Infrastructure.Diagnostics;

public sealed class FileAppLogger : IAppLogger
{
    private readonly object _writeLock = new();
    private readonly string _logFilePath;

    public FileAppLogger()
    {
        var directory = AppDataPaths.LogsDirectory;
        _logFilePath = Path.Combine(directory, $"zidimi-uninstaller-{DateTime.Now:yyyyMMdd}.jsonl");
    }

    public void Information(string eventName, string message)
        => Write("Information", eventName, message, null, null);

    public void Warning(string eventName, string message, Exception? exception = null, int? nativeCode = null)
        => Write("Warning", eventName, message, exception, nativeCode);

    public void Error(string eventName, string message, Exception? exception = null, int? nativeCode = null)
        => Write("Error", eventName, message, exception, nativeCode);

    private void Write(string level, string eventName, string message, Exception? exception, int? nativeCode)
    {
        try
        {
            var record = new
            {
                TimestampUtc = DateTimeOffset.UtcNow,
                Level = level,
                Event = eventName,
                Message = message,
                NativeCode = nativeCode,
                ExceptionType = exception?.GetType().FullName,
                ExceptionMessage = exception?.Message
            };

            var line = JsonSerializer.Serialize(record);
            lock (_writeLock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath)!);
                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
        }
        catch
        {
            // Logging must never become a new failure source.
        }
    }
}

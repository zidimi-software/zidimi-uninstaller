using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Infrastructure.Metadata;

namespace Zidimi.Uninstaller.Services.InstallMonitor;

/// <summary>
/// Persists Install Monitor captures in the user's LocalAppData. Logs are intentionally stored
/// separately from settings so they can be reviewed, deleted, and later used as cleanup evidence.
/// </summary>
public static class InstallLogService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string DataDirectory => Path.Combine(AppDataPaths.ProductRoot, "InstallMonitor");
    public static string LogsDirectory => AppDataPaths.InstallLogsDirectory;

    public static IReadOnlyList<InstallLogEntry> LoadAll()
    {
        var logs = new List<InstallLogEntry>();
        try
        {
            if (!Directory.Exists(LogsDirectory)) return logs;
            foreach (var file in Directory.EnumerateFiles(LogsDirectory, "*.json", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    var fileId = Path.GetFileNameWithoutExtension(file);
                    if (!TryNormalizeId(fileId, out var canonicalId)) continue;

                    var json = File.ReadAllText(file);
                    var entry = JsonSerializer.Deserialize<InstallLogEntry>(json, JsonOptions);
                    if (entry != null)
                    {
                        // The file name is the authoritative log identity.
                        entry.Id = canonicalId;
                        logs.Add(entry);
                    }
                }
                catch
                {
                    // A malformed/partially written log must not prevent other logs from loading.
                }
            }
        }
        catch { }

        return logs
            .OrderByDescending(log => log.CompletedAt == default ? log.StartedAt : log.CompletedAt)
            .ToList();
    }

    public static bool Save(InstallLogEntry entry)
    {
        if (entry == null || !TryNormalizeId(entry.Id, out var canonicalId)) return false;
        try
        {
            entry.Id = canonicalId;
            Directory.CreateDirectory(LogsDirectory);
            var finalPath = Path.Combine(LogsDirectory, canonicalId + ".json");
            var tempPath = finalPath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(entry, JsonOptions));
            File.Move(tempPath, finalPath, overwrite: true);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool Delete(string id)
    {
        if (!TryNormalizeId(id, out var canonicalId)) return false;
        try
        {
            var path = Path.Combine(LogsDirectory, canonicalId + ".json");
            if (!File.Exists(path)) return true;
            File.Delete(path);
            return !File.Exists(path);
        }
        catch
        {
            return false;
        }
    }

    public static InstallLogEntry? FindBestMatch(ApplicationEntry app)
    {
        InstallLogEntry? best = null;
        var bestScore = 0;

        foreach (var log in LoadAll())
        {
            var score = ScoreMatch(app, log);
            if (score <= bestScore) continue;
            bestScore = score;
            best = log;
        }

        return bestScore >= 80 ? best : null;
    }

    public static bool MatchesInstalledApplication(InstallLogEntry log, IEnumerable<ApplicationEntry> installedApps)
        => installedApps.Any(app => ScoreMatch(app, log) >= 80);

    private static int ScoreMatch(ApplicationEntry app, InstallLogEntry log)
    {
        if (!string.IsNullOrWhiteSpace(app.RegistryPath)
            && !string.IsNullOrWhiteSpace(log.RegistryPath)
            && app.RegistryPath.Equals(log.RegistryPath, StringComparison.OrdinalIgnoreCase))
            return 100;

        if (!string.IsNullOrWhiteSpace(app.RegistryKeyName)
            && !string.IsNullOrWhiteSpace(log.RegistryKeyName)
            && app.RegistryKeyName.Equals(log.RegistryKeyName, StringComparison.OrdinalIgnoreCase))
            return 98;

        if (!string.IsNullOrWhiteSpace(app.InstallLocation)
            && !string.IsNullOrWhiteSpace(log.InstallLocation)
            && PathsEqual(app.InstallLocation, log.InstallLocation))
            return 96;

        var nameEqual = !string.IsNullOrWhiteSpace(app.DisplayName)
            && app.DisplayName.Equals(log.ApplicationName, StringComparison.OrdinalIgnoreCase);
        var publisherEqual = string.IsNullOrWhiteSpace(app.Publisher)
            || string.IsNullOrWhiteSpace(log.Publisher)
            || app.Publisher.Equals(log.Publisher, StringComparison.OrdinalIgnoreCase);

        if (nameEqual && publisherEqual) return 92;
        if (nameEqual) return 84;
        return 0;
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return string.Empty;
        try { return Path.GetFullPath(path).TrimEnd('\\', '/'); }
        catch { return path.Trim().TrimEnd('\\', '/'); }
    }

    private static bool PathsEqual(string first, string second)
    {
        try
        {
            return Path.GetFullPath(Environment.ExpandEnvironmentVariables(first)).TrimEnd('\\', '/')
                .Equals(
                    Path.GetFullPath(Environment.ExpandEnvironmentVariables(second)).TrimEnd('\\', '/'),
                    StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return first.TrimEnd('\\', '/').Equals(second.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
        }
    }
    private static bool TryNormalizeId(string? id, out string canonicalId)
    {
        canonicalId = string.Empty;
        if (!Guid.TryParseExact(id, "N", out var parsed)) return false;
        canonicalId = parsed.ToString("N");
        return true;
    }

}

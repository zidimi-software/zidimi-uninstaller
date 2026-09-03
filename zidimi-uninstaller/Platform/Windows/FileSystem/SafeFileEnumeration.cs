using System.IO;

namespace Zidimi.Uninstaller.Platform.Windows.FileSystem;

/// <summary>
/// Shared traversal policy for best-effort filesystem inspection.
/// It ignores inaccessible entries and never follows reparse points, so a scan
/// cannot accidentally walk outside the requested tree through a junction/symlink.
/// </summary>
internal static class SafeFileEnumeration
{
    private static EnumerationOptions CreateRecursiveOptions() => new()
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = true,
        ReturnSpecialDirectories = false,
        AttributesToSkip = FileAttributes.ReparsePoint
    };

    public static IEnumerable<string> EnumerateFiles(string root, string searchPattern = "*")
    {
        if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
            return Enumerable.Empty<string>();

        try
        {
            return Directory.EnumerateFiles(root, searchPattern, CreateRecursiveOptions());
        }
        catch
        {
            return Enumerable.Empty<string>();
        }
    }
}

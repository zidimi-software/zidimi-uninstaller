using System.IO;
using System.Windows.Media;
using System.Xml.Linq;
using Zidimi.Uninstaller.Models;
using Zidimi.Uninstaller.Platform.Windows;

namespace Zidimi.Uninstaller.Platform.Windows.StoreApps;

internal static class WindowsStoreAppIconResolver
{
    public static ImageSource? Resolve(StoreAppEntry entry)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(entry.InstallLocation) || !Directory.Exists(entry.InstallLocation))
                return null;

            foreach (var candidate in GetManifestLogoCandidates(entry.InstallLocation))
            {
                var resolved = ResolveAssetVariant(candidate);
                if (resolved is not null)
                    return IconService.GetIcon(resolved);
            }

            var assets = Path.Combine(entry.InstallLocation, "Assets");
            if (!Directory.Exists(assets))
                return null;

            var fallback = Directory.EnumerateFiles(assets, "*.png", SearchOption.TopDirectoryOnly)
                .Where(path => !IsDecorativeAsset(path))
                .OrderBy(AssetScore)
                .FirstOrDefault();

            return fallback is null ? null : IconService.GetIcon(fallback);
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<string> GetManifestLogoCandidates(string installLocation)
    {
        var manifestPath = Path.Combine(installLocation, "AppxManifest.xml");
        if (!File.Exists(manifestPath))
            yield break;

        XDocument document;
        try
        {
            document = XDocument.Load(manifestPath, LoadOptions.None);
        }
        catch
        {
            yield break;
        }

        var preferredAttributes = new[]
        {
            "Square44x44Logo",
            "Square30x30Logo",
            "SmallLogo",
            "Logo"
        };

        foreach (var attributeName in preferredAttributes)
        {
            foreach (var attribute in document.Descendants().Attributes()
                         .Where(a => a.Name.LocalName.Equals(attributeName, StringComparison.OrdinalIgnoreCase)))
            {
                if (string.IsNullOrWhiteSpace(attribute.Value))
                    continue;

                var relative = attribute.Value.Replace('/', Path.DirectorySeparatorChar);
                yield return Path.Combine(installLocation, relative);
            }
        }
    }

    private static string? ResolveAssetVariant(string manifestPath)
    {
        if (File.Exists(manifestPath))
            return manifestPath;

        var directory = Path.GetDirectoryName(manifestPath);
        var stem = Path.GetFileNameWithoutExtension(manifestPath);
        if (string.IsNullOrWhiteSpace(directory) || string.IsNullOrWhiteSpace(stem) || !Directory.Exists(directory))
            return null;

        return Directory.EnumerateFiles(directory, stem + "*.png", SearchOption.TopDirectoryOnly)
            .Where(path => !IsDecorativeAsset(path))
            .OrderBy(AssetScore)
            .FirstOrDefault();
    }

    private static bool IsDecorativeAsset(string path)
    {
        var name = Path.GetFileName(path);
        return name.Contains("Badge", StringComparison.OrdinalIgnoreCase)
               || name.Contains("Splash", StringComparison.OrdinalIgnoreCase)
               || name.Contains("Wide", StringComparison.OrdinalIgnoreCase)
               || name.Contains("LockScreen", StringComparison.OrdinalIgnoreCase);
    }

    private static int AssetScore(string path)
    {
        var name = Path.GetFileName(path);

        if (name.Contains("targetsize-64", StringComparison.OrdinalIgnoreCase)) return 0;
        if (name.Contains("targetsize-48", StringComparison.OrdinalIgnoreCase)) return 1;
        if (name.Contains("targetsize-72", StringComparison.OrdinalIgnoreCase)) return 2;
        if (name.Contains("targetsize-96", StringComparison.OrdinalIgnoreCase)) return 3;
        if (name.Contains("scale-200", StringComparison.OrdinalIgnoreCase)) return 4;
        if (name.Contains("scale-150", StringComparison.OrdinalIgnoreCase)) return 5;
        if (name.Contains("scale-100", StringComparison.OrdinalIgnoreCase)) return 6;
        if (name.Contains("Square44x44Logo", StringComparison.OrdinalIgnoreCase)) return 7;
        if (name.Contains("Logo", StringComparison.OrdinalIgnoreCase)) return 8;
        return 20;
    }
}

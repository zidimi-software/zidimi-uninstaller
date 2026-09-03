using System.Windows;

namespace Zidimi.Uninstaller.Infrastructure.Appearance;

/// <summary>
/// Owns runtime replacement of the active theme dictionary. Feature views consume
/// semantic DynamicResource keys, so switching theme does not rebuild the ViewModel graph.
/// </summary>
public static class ThemeManager
{
    private const string LightTheme = "Themes/Light.xaml";
    private const string DarkTheme = "Themes/Dark.xaml";

    public static void Apply(bool useDarkTheme)
    {
        var application = Application.Current;
        if (application is null)
            return;

        var dictionaries = application.Resources.MergedDictionaries;
        var targetSource = useDarkTheme ? DarkTheme : LightTheme;
        var replacement = new ResourceDictionary
        {
            Source = new Uri(targetSource, UriKind.Relative)
        };

        for (var i = 0; i < dictionaries.Count; i++)
        {
            var source = dictionaries[i].Source?.OriginalString;
            if (source is null)
                continue;

            if (source.EndsWith(LightTheme, StringComparison.OrdinalIgnoreCase)
                || source.EndsWith(DarkTheme, StringComparison.OrdinalIgnoreCase)
                || source.EndsWith("Light.xaml", StringComparison.OrdinalIgnoreCase)
                || source.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase))
            {
                dictionaries[i] = replacement;
                return;
            }
        }

        // Defensive fallback for hosts/tests that did not merge a theme yet.
        dictionaries.Insert(0, replacement);
    }
}

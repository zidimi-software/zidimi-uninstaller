using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiSectionHeader : ContentControl
{
    static ZidimiSectionHeader()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiSectionHeader), new FrameworkPropertyMetadata(typeof(ZidimiSectionHeader)));
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ZidimiSectionHeader), new PropertyMetadata(string.Empty));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(ZidimiSectionHeader), new PropertyMetadata(string.Empty));

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(ZidimiSectionHeader), new PropertyMetadata(null));

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
}
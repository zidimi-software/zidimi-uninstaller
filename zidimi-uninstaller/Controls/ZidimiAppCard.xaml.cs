using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiAppCard : ContentControl
{
    static ZidimiAppCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiAppCard), new FrameworkPropertyMetadata(typeof(ZidimiAppCard)));
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(ImageSource), typeof(ZidimiAppCard), new PropertyMetadata(null));

    public ImageSource? Icon
    {
        get => (ImageSource?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ZidimiAppCard), new PropertyMetadata(string.Empty));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(ZidimiAppCard), new PropertyMetadata(string.Empty));

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }
}
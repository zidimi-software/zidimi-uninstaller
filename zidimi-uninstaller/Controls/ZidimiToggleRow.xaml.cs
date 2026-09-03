using System.Windows;
using System.Windows.Controls;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiToggleRow : ContentControl
{
    static ZidimiToggleRow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiToggleRow), new FrameworkPropertyMetadata(typeof(ZidimiToggleRow)));
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ZidimiToggleRow), new PropertyMetadata(string.Empty));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(ZidimiToggleRow), new PropertyMetadata(string.Empty));

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public static readonly DependencyProperty IsOnProperty =
        DependencyProperty.Register(nameof(IsOn), typeof(bool), typeof(ZidimiToggleRow), new PropertyMetadata(false));

    public bool IsOn
    {
        get => (bool)GetValue(IsOnProperty);
        set => SetValue(IsOnProperty, value);
    }
}
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiToggleSwitch : ToggleButton
{
    static ZidimiToggleSwitch()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiToggleSwitch), new FrameworkPropertyMetadata(typeof(ZidimiToggleSwitch)));
    }

    public static readonly DependencyProperty OnTextProperty =
        DependencyProperty.Register(nameof(OnText), typeof(string), typeof(ZidimiToggleSwitch), new PropertyMetadata("On"));

    public string OnText
    {
        get => (string)GetValue(OnTextProperty);
        set => SetValue(OnTextProperty, value);
    }

    public static readonly DependencyProperty OffTextProperty =
        DependencyProperty.Register(nameof(OffText), typeof(string), typeof(ZidimiToggleSwitch), new PropertyMetadata("Off"));

    public string OffText
    {
        get => (string)GetValue(OffTextProperty);
        set => SetValue(OffTextProperty, value);
    }
}
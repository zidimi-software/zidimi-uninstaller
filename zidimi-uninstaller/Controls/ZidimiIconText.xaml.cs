using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiIconText : ContentControl
{
    static ZidimiIconText()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiIconText), new FrameworkPropertyMetadata(typeof(ZidimiIconText)));
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(ZidimiIconText), new PropertyMetadata(null));

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(ZidimiIconText), new PropertyMetadata(string.Empty));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DependencyProperty IconSizeProperty =
        DependencyProperty.Register(nameof(IconSize), typeof(double), typeof(ZidimiIconText), new PropertyMetadata(14.0));

    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }
}
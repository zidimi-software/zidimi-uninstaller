using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Controls;

public enum ZIconButtonVariant { Default, Sidebar, Close, Danger }
public class ZidimiIconButton : Button
{
    static ZidimiIconButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiIconButton), new FrameworkPropertyMetadata(typeof(ZidimiIconButton)));
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(ZidimiIconButton), new PropertyMetadata(null));

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty GlyphSizeProperty =
        DependencyProperty.Register(nameof(GlyphSize), typeof(double), typeof(ZidimiIconButton), new PropertyMetadata(13.0));

    public double GlyphSize
    {
        get => (double)GetValue(GlyphSizeProperty);
        set => SetValue(GlyphSizeProperty, value);
    }

    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(nameof(Variant), typeof(ZIconButtonVariant), typeof(ZidimiIconButton),
            new PropertyMetadata(ZIconButtonVariant.Default));

    public ZIconButtonVariant Variant
    {
        get => (ZIconButtonVariant)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }
}
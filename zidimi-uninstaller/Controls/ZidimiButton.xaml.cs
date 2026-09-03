using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Controls;

public enum ZButtonVariant { Primary, Secondary, Ghost, Danger }
public class ZidimiButton : Button
{
    static ZidimiButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiButton), new FrameworkPropertyMetadata(typeof(ZidimiButton)));
    }

    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(nameof(Variant), typeof(ZButtonVariant), typeof(ZidimiButton),
            new PropertyMetadata(ZButtonVariant.Primary));

    public ZButtonVariant Variant
    {
        get => (ZButtonVariant)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(ZidimiButton), new PropertyMetadata(null));

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(ZidimiButton),
            new PropertyMetadata(new CornerRadius(8)));

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }
}
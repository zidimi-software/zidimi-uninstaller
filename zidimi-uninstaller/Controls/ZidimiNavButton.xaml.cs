using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Zidimi.Uninstaller.Controls;

public class ZidimiNavButton : Button
{
    static ZidimiNavButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiNavButton), new FrameworkPropertyMetadata(typeof(ZidimiNavButton)));
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(ZidimiNavButton), new PropertyMetadata(null));

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(ZidimiNavButton), new PropertyMetadata(false));

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
}

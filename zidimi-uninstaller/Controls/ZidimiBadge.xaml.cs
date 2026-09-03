using System.Windows;
using System.Windows.Controls;

namespace Zidimi.Uninstaller.Controls;

public enum ZBadgeVariant { Neutral, Accent, Danger, Info, Success }
public class ZidimiBadge : ContentControl
{
    static ZidimiBadge()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiBadge), new FrameworkPropertyMetadata(typeof(ZidimiBadge)));
    }

    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(nameof(Variant), typeof(ZBadgeVariant), typeof(ZidimiBadge),
            new PropertyMetadata(ZBadgeVariant.Neutral));

    public ZBadgeVariant Variant
    {
        get => (ZBadgeVariant)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }
}
using System.Windows;
using System.Windows.Controls;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiInfoRow : ContentControl
{
    static ZidimiInfoRow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiInfoRow), new FrameworkPropertyMetadata(typeof(ZidimiInfoRow)));
    }

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(ZidimiInfoRow), new PropertyMetadata(string.Empty));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(ZidimiInfoRow), new PropertyMetadata(string.Empty));

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty IsAccentProperty =
        DependencyProperty.Register(nameof(IsAccent), typeof(bool), typeof(ZidimiInfoRow), new PropertyMetadata(false));
    public bool IsAccent
    {
        get => (bool)GetValue(IsAccentProperty);
        set => SetValue(IsAccentProperty, value);
    }
}
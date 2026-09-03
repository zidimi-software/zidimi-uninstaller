using System.Windows;
using System.Windows.Controls.Primitives;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiToggleButton : ToggleButton
{
    static ZidimiToggleButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiToggleButton), new FrameworkPropertyMetadata(typeof(ZidimiToggleButton)));
    }
}
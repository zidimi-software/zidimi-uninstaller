using System.Windows;
using System.Windows.Controls;

namespace Zidimi.Uninstaller.Controls;
public class ZidimiCheckBox : CheckBox
{
    static ZidimiCheckBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiCheckBox), new FrameworkPropertyMetadata(typeof(ZidimiCheckBox)));
    }
}
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Zidimi.Uninstaller.Controls;

/// <summary>
/// Full-window modal backdrop. Set <see cref="IsOpen"/> to show/hide it and put the
/// actual modal view (AboutModal, AppDetailsModal, ...) as its Content. Clicking the
/// dimmed backdrop itself (not the modal content) plays the same "can't dismiss here"
/// beep every modal in this app already used.
/// </summary>
public class ZidimiModalOverlay : ContentControl
{
    static ZidimiModalOverlay()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiModalOverlay), new FrameworkPropertyMetadata(typeof(ZidimiModalOverlay)));
    }

    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(ZidimiModalOverlay), new PropertyMetadata(false));

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    private Border? _backdrop;

    public override void OnApplyTemplate()
    {
        DetachBackdropHandler();
        base.OnApplyTemplate();

        _backdrop = GetTemplateChild("PART_Backdrop") as Border;
        AttachBackdropHandler();
    }

    private void AttachBackdropHandler()
    {
        if (_backdrop != null)
            _backdrop.PreviewMouseDown += OnBackdropPreviewMouseDown;
    }

    private void DetachBackdropHandler()
    {
        if (_backdrop != null)
            _backdrop.PreviewMouseDown -= OnBackdropPreviewMouseDown;
    }

    private void OnBackdropPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (ReferenceEquals(e.OriginalSource, _backdrop))
            System.Media.SystemSounds.Beep.Play();
    }
}

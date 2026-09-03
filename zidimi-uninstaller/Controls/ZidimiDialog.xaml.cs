using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Zidimi.Uninstaller.Controls;

public class ZidimiDialog : ContentControl
{
    static ZidimiDialog()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ZidimiDialog), new FrameworkPropertyMetadata(typeof(ZidimiDialog)));
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ZidimiDialog), new PropertyMetadata(string.Empty));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(ZidimiDialog), new PropertyMetadata(string.Empty));

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(ZidimiDialog), new PropertyMetadata(null));

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty ConfirmTextProperty =
        DependencyProperty.Register(nameof(ConfirmText), typeof(string), typeof(ZidimiDialog), new PropertyMetadata("OK"));

    public string ConfirmText
    {
        get => (string)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    public static readonly DependencyProperty CancelTextProperty =
        DependencyProperty.Register(nameof(CancelText), typeof(string), typeof(ZidimiDialog), new PropertyMetadata("Cancel"));

    public string CancelText
    {
        get => (string)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public static readonly DependencyProperty HideCancelProperty =
        DependencyProperty.Register(nameof(HideCancel), typeof(bool), typeof(ZidimiDialog), new PropertyMetadata(false));

    public bool HideCancel
    {
        get => (bool)GetValue(HideCancelProperty);
        set => SetValue(HideCancelProperty, value);
    }

    public static readonly DependencyProperty ButtonsContentProperty =
        DependencyProperty.Register(nameof(ButtonsContent), typeof(object), typeof(ZidimiDialog), new PropertyMetadata(null));

    public object? ButtonsContent
    {
        get => GetValue(ButtonsContentProperty);
        set => SetValue(ButtonsContentProperty, value);
    }

    public Action<bool>? OnResult { get; set; }

    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(ZidimiDialog),
            new PropertyMetadata(false, OnIsOpenChanged));

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    private Border? _overlay;
    private Border? _card;
    private ButtonBase? _confirmButton;
    private ButtonBase? _cancelButton;

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((ZidimiDialog)d).UpdateOpenState();

    public override void OnApplyTemplate()
    {
        DetachTemplatePartHandlers();
        base.OnApplyTemplate();

        _overlay = GetTemplateChild("PART_Overlay") as Border;
        _card = GetTemplateChild("PART_Card") as Border;
        _confirmButton = GetTemplateChild("PART_ConfirmButton") as ButtonBase;
        _cancelButton = GetTemplateChild("PART_CancelButton") as ButtonBase;

        AttachTemplatePartHandlers();
        UpdateOpenState();
    }

    private void AttachTemplatePartHandlers()
    {
        if (_confirmButton != null)
            _confirmButton.Click += OnConfirmButtonClick;

        if (_cancelButton != null)
            _cancelButton.Click += OnCancelButtonClick;

        if (_overlay != null)
        {
            _overlay.Focusable = true;
            _overlay.KeyDown += OnOverlayKeyDown;
            _overlay.PreviewMouseDown += OnOverlayPreviewMouseDown;
        }
    }

    private void DetachTemplatePartHandlers()
    {
        if (_confirmButton != null)
            _confirmButton.Click -= OnConfirmButtonClick;

        if (_cancelButton != null)
            _cancelButton.Click -= OnCancelButtonClick;

        if (_overlay != null)
        {
            _overlay.KeyDown -= OnOverlayKeyDown;
            _overlay.PreviewMouseDown -= OnOverlayPreviewMouseDown;
        }
    }

    private void OnConfirmButtonClick(object sender, RoutedEventArgs e)
        => CloseWithResult(true);

    private void OnCancelButtonClick(object sender, RoutedEventArgs e)
        => CloseWithResult(false);

    private void OnOverlayKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            CloseWithResult(false);
    }

    private void OnOverlayPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (ReferenceEquals(e.OriginalSource, _overlay))
            System.Media.SystemSounds.Beep.Play();
    }

    private void CloseWithResult(bool result)
    {
        if (!IsOpen)
            return;

        var callback = OnResult;
        OnResult = null;
        IsOpen = false;
        callback?.Invoke(result);
    }

    private void UpdateOpenState()
    {
        if (_overlay == null || _card == null)
            return;

        if (IsOpen)
        {
            // Cancel any pending close animation before reopening the same dialog.
            _overlay.BeginAnimation(UIElement.OpacityProperty, null);
            _overlay.Visibility = Visibility.Visible;
            _overlay.Opacity = 0;
            _overlay.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160)));

            var scale = new ScaleTransform(0.94, 0.94);
            _card.RenderTransform = scale;
            _card.RenderTransformOrigin = new Point(0.5, 0.5);
            scale.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.94, 1, TimeSpan.FromMilliseconds(180)));
            scale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.94, 1, TimeSpan.FromMilliseconds(180)));
            _overlay.Focus();
            return;
        }

        var animation = new DoubleAnimation(_overlay.Opacity, 0, TimeSpan.FromMilliseconds(140));
        animation.Completed += (_, _) =>
        {
            // A queued dialog may already have reopened this control while the close animation was running.
            if (!IsOpen && _overlay != null)
                _overlay.Visibility = Visibility.Collapsed;
        };
        _overlay.BeginAnimation(UIElement.OpacityProperty, animation);
    }
}

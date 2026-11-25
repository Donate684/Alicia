using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Alicia.App.Controls;

public partial class TitleBarButtons : UserControl
{
    private Window? _parentWindow;

    public TitleBarButtons()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _parentWindow = TopLevel.GetTopLevel(this) as Window;

        if (_parentWindow != null)
        {
            _parentWindow.PropertyChanged += OnWindowPropertyChanged;
            UpdateWindowState(_parentWindow.WindowState);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (_parentWindow != null)
        {
            _parentWindow.PropertyChanged -= OnWindowPropertyChanged;
        }
    }

    private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Window.WindowStateProperty)
        {
            UpdateWindowState((WindowState)e.NewValue!);
        }
    }

    private void UpdateWindowState(WindowState state)
    {
        if (MaximizeIcon != null)
        {
            MaximizeIcon.Text = state == WindowState.Maximized ? "\uE923" : "\uE922";
        }
    }

    private void OnMinimizeClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (_parentWindow != null)
            _parentWindow.WindowState = WindowState.Minimized;
    }

    private void OnMaximizeClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (_parentWindow != null)
        {
            _parentWindow.WindowState = _parentWindow.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        _parentWindow?.Close();
    }
}

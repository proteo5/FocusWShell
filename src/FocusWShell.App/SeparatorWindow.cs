using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using FocusWShell.Core.Domain;
using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;
using FocusWShell.Win32;

namespace FocusWShell.App;

/// <summary>
/// El tirador de un separador (entre columnas o entre paneles apilados): una pastilla en el medio de la línea
/// que se arrastra con el ratón. Mientras se arrastra, una línea y el reparto en porcentaje muestran dónde
/// quedará; al soltar, las ventanas se acomodan. Doble clic: el reparto de siempre. No roba el foco.
/// </summary>
public sealed class SeparatorWindow : Window
{
    /// <summary>Grosor y largo de la pastilla, en píxeles a 100 %.</summary>
    private const int Thickness0 = 12, Length0 = 76;

    private static readonly Brush Idle = Frozen(Color.FromArgb(0xB0, 0x3A, 0x42, 0x52));
    private static readonly Brush Hot = Frozen(Color.FromRgb(0x28, 0x78, 0xDC));
    private static readonly Brush Grip = Frozen(Color.FromRgb(0xE6, 0xE9, 0xEF));

    private readonly Func<Command, Task> _run;
    private readonly Border _pill;
    private LayoutSeparator _separator;
    private GuideWindow? _guide;
    private int _dragAt;
    private bool _covered;

    public SeparatorWindow(LayoutSeparator separator, Func<Command, Task> run)
    {
        _separator = separator;
        _run = run;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Focusable = false;
        Topmost = true; // queda encima de las dos ventanas que separa, aunque se active una
        Title = "FocusWShell · separador";
        _pill = new Border
        {
            Background = Idle,
            CornerRadius = new CornerRadius(6),
            BorderBrush = Frozen(Color.FromArgb(0x80, 0x00, 0x00, 0x00)),
            BorderThickness = new Thickness(1),
            Child = new TextBlock
            {
                Foreground = Grip,
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        };
        Content = _pill;
        MouseEnter += (_, _) => _pill.Background = Hot;
        MouseLeave += (_, _) =>
        {
            if (!IsMouseCaptured)
            {
                _pill.Background = Idle;
            }
        };
        MouseLeftButtonDown += OnDown;
        MouseMove += OnMove;
        MouseLeftButtonUp += OnUp;
        LostMouseCapture += (_, _) => EndDrag();
        SourceInitialized += (_, _) => OwnWindows.MakeToolNoActivate(new WindowInteropHelper(this).Handle);
        Apply();
    }

    /// <summary>Si se está arrastrando: entonces no se mueve con el layout.</summary>
    public bool Dragging => _guide is not null;

    public void Update(LayoutSeparator separator)
    {
        if (Dragging)
        {
            return;
        }

        _separator = separator;
        Apply();
        if (_covered)
        {
            return; // se coloca al destaparse
        }

        if (!IsVisible)
        {
            Show();
        }

        Place(_separator.Position);
    }

    /// <summary>
    /// Se esconde si una ventana libre (o sacada del layout) tapa su sitio, y vuelve cuando deja de taparlo.
    /// Así no queda flotando encima de una ventana que no tiene nada que ver con el separador.
    /// </summary>
    public void CheckCovered(Func<nint, bool> laidOut)
    {
        if (Dragging)
        {
            return;
        }

        var handle = new WindowInteropHelper(this).EnsureHandle();
        bool covered = OwnWindows.IsCovered(handle, Rect(_separator.Position), laidOut);
        if (covered == _covered)
        {
            return;
        }

        _covered = covered;
        if (covered)
        {
            Hide();
        }
        else
        {
            Show();
            Place(_separator.Position);
        }
    }

    private void Apply()
    {
        bool v = _separator.Vertical;
        Cursor = v ? Cursors.SizeWE : Cursors.SizeNS;
        ((TextBlock)_pill.Child).Text = v ? "⋮" : "⋯";
        ToolTip = v ? Strings.Sep_TipWidth : Strings.Sep_TipHeight;
        System.Windows.Automation.AutomationProperties.SetName(this, Core.Text.F(Strings.Sep_Name, _separator.Before, _separator.After));
    }

    private double Scale => VisualTreeHelper.GetDpi(this).DpiScaleX;

    /// <summary>La pastilla, centrada en la línea en <paramref name="at"/>, a mitad de su largo.</summary>
    private void Place(int at) => OwnWindows.Place(new WindowInteropHelper(this).EnsureHandle(), Rect(at));

    private PixelRect Rect(int at)
    {
        int t = (int)Math.Round(Thickness0 * Scale), l = (int)Math.Round(Length0 * Scale);
        int mid = (_separator.Start + _separator.End) / 2;
        return _separator.Vertical
            ? new PixelRect(at - (t / 2), mid - (l / 2), at - (t / 2) + t, mid - (l / 2) + l)
            : new PixelRect(mid - (l / 2), at - (t / 2), mid - (l / 2) + l, at - (t / 2) + t);
    }

    private int Pointer(MouseEventArgs e)
    {
        var p = PointToScreen(e.GetPosition(this)); // píxeles físicos
        int at = (int)Math.Round(_separator.Vertical ? p.X : p.Y);
        return Math.Clamp(at, _separator.Min, _separator.Max);
    }

    private async void OnDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            EndDrag();
            await _run(_separator.Reset);
            return;
        }

        _dragAt = _separator.Position;
        _guide = new GuideWindow(_separator);
        _guide.Move(_dragAt, Strings.Sep_Share);
        CaptureMouse();
        e.Handled = true;
    }

    private void OnMove(object sender, MouseEventArgs e)
    {
        if (_guide is null || !IsMouseCaptured)
        {
            return;
        }

        _dragAt = Pointer(e);
        _guide.Move(_dragAt, Strings.Sep_Share);
        Place(_dragAt);
    }

    private async void OnUp(object sender, MouseButtonEventArgs e)
    {
        if (_guide is null)
        {
            return;
        }

        int at = _dragAt;
        bool moved = Math.Abs(at - _separator.Position) >= 3;
        EndDrag();
        if (moved)
        {
            await _run(_separator.MoveTo(at));
        }
    }

    private void EndDrag()
    {
        var guide = _guide;
        _guide = null;
        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }

        guide?.Close();
        _pill.Background = IsMouseOver ? Hot : Idle;
        Place(_separator.Position);
    }

    private static SolidColorBrush Frozen(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }

    /// <summary>
    /// Mientras se arrastra: la línea a lo largo de todo el separador y, a su lado, el reparto («Contexto 30 %
    /// · Foco 70 %»). Transparente a los clics.
    /// </summary>
    private sealed class GuideWindow : Window
    {
        private const int Band0 = 260; // ancho (o alto) de la ventana, para que quepa el texto al lado de la línea

        private readonly LayoutSeparator _separator;
        private readonly Rectangle _line = new() { Fill = Hot };
        private readonly Border _label;
        private readonly TextBlock _text = new() { Foreground = Grip, FontSize = 13, FontWeight = FontWeights.SemiBold };
        private readonly Canvas _canvas = new();

        public GuideWindow(LayoutSeparator separator)
        {
            _separator = separator;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            Focusable = false;
            IsHitTestVisible = false;
            Topmost = true;
            _label = new Border { Background = Hot, CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 3, 8, 3), Child = _text };
            _canvas.Children.Add(_line);
            _canvas.Children.Add(_label);
            Content = _canvas;
            SourceInitialized += (_, _) =>
            {
                var handle = new WindowInteropHelper(this).Handle;
                OwnWindows.MakeToolNoActivate(handle);
                OwnWindows.MakeClickThrough(handle);
            };
        }

        public void Move(int at, string format)
        {
            var handle = new WindowInteropHelper(this).EnsureHandle();
            if (!IsVisible)
            {
                Show();
            }

            double scale = VisualTreeHelper.GetDpi(this).DpiScaleX;
            int band = (int)Math.Round(Band0 * scale);
            var s = _separator;
            var rect = s.Vertical
                ? new PixelRect(at - (band / 2), s.Start, at - (band / 2) + band, s.End)
                : new PixelRect(s.Start, at - (band / 2), s.End, at - (band / 2) + band);
            OwnWindows.Place(handle, rect);

            int pct = s.PercentBefore(at);
            _text.Text = Core.Text.F(format, s.Before, pct, s.After, 100 - pct);
            _label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double w = rect.Width / scale, h = rect.Height / scale, lw = _label.DesiredSize.Width, lh = _label.DesiredSize.Height;
            if (s.Vertical)
            {
                _line.Width = 3;
                _line.Height = h;
                Canvas.SetLeft(_line, (w / 2) - 1.5);
                Canvas.SetTop(_line, 0);
                Canvas.SetLeft(_label, Math.Max(0, (w - lw) / 2));
                Canvas.SetTop(_label, Math.Max(0, (h / 2) - lh - 48));
            }
            else
            {
                _line.Width = w;
                _line.Height = 3;
                Canvas.SetLeft(_line, 0);
                Canvas.SetTop(_line, (h / 2) - 1.5);
                Canvas.SetLeft(_label, Math.Max(0, (w / 2) - lw - 48));
                Canvas.SetTop(_label, Math.Max(0, (h - lh) / 2));
            }
        }
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using FocusWShell.Win32;

namespace FocusWShell.App;

/// <summary>El aspecto común de las barras: las de los paneles y la del foco.</summary>
internal static class BarStyle
{
    public static readonly Brush Background = Frozen(Color.FromRgb(0x1E, 0x22, 0x2B));
    public static readonly Brush Active = Frozen(Color.FromRgb(0x1F, 0x66, 0xC2));
    public static readonly Brush Tab = Frozen(Color.FromRgb(0x46, 0x4F, 0x60));
    public static readonly Brush Text = Frozen(Color.FromRgb(0xF5, 0xF7, 0xFA));
    public static readonly Brush Dim = Frozen(Color.FromRgb(0xCB, 0xD2, 0xDC));

    /// <summary>
    /// Nuestro dibujo del botón: el de WPF pone un fondo celeste al pasar el ratón y el texto claro no se lee. Éste
    /// aclara un poco el color que ya tiene.
    /// </summary>
    private static readonly ControlTemplate Live = Template("0.10", "0.2");

    /// <summary>El de los atenuados: no responde al ratón.</summary>
    private static readonly ControlTemplate Still = Template("0", "0");

    private static ControlTemplate Template(string hover, string pressed) => (ControlTemplate)System.Windows.Markup.XamlReader.Parse($$"""
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" TargetType="Button">
          <Grid Background="{TemplateBinding Background}">
            <Rectangle x:Name="Glow" Fill="White" Opacity="0" />
            <ContentPresenter Margin="{TemplateBinding Padding}" HorizontalAlignment="Center" VerticalAlignment="Center" />
          </Grid>
          <ControlTemplate.Triggers>
            <Trigger Property="IsMouseOver" Value="True"><Setter TargetName="Glow" Property="Opacity" Value="{{hover}}" /></Trigger>
            <Trigger Property="IsPressed" Value="True"><Setter TargetName="Glow" Property="Opacity" Value="{{pressed}}" /></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
        """);

    /// <summary>Una ventana sin marco, fuera de la barra de tareas, que no toma el primer plano al tocarla.</summary>
    public static void Setup(Window window, string title)
    {
        window.WindowStyle = WindowStyle.None;
        window.ResizeMode = ResizeMode.NoResize;
        window.ShowInTaskbar = false;
        window.ShowActivated = false;
        window.Focusable = false;
        window.Background = Background;
        window.Title = $"FocusWShell · {title}";
        window.SourceInitialized += (_, _) => OwnWindows.MakeToolNoActivate(new WindowInteropHelper(window).Handle);
    }

    /// <summary>
    /// Un botón de la barra. Toca el lado de su ventana y deja aire en el otro: con dos paneles apilados, se ve de
    /// cuál es la barra.
    /// </summary>
    public static Button Button(string text, bool enabled, bool atBottom) => new()
    {
        Content = text,
        Template = enabled ? Live : Still,
        Margin = atBottom ? new Thickness(0, 0, 4, 5) : new Thickness(0, 5, 4, 0),
        Focusable = false,
        BorderThickness = new Thickness(0),
        // Atenuado a mano: el estilo de "desactivado" de WPF pinta un fondo blanco.
        Foreground = enabled ? Text : Dim,
        Background = enabled ? Tab : Background,
        Cursor = enabled ? Cursors.Hand : Cursors.Arrow,
    };

    /// <summary>
    /// La flecha ▾ que abre el menú de una app con un clic normal: el clic derecho no se ve (ADR 0023). Va dentro de
    /// otro control, y su clic no es también el de él.
    /// </summary>
    /// <param name="hoverOf">Si se da, sólo se ve con el ratón encima de ese control; su sitio queda reservado.</param>
    public static Button MenuArrow(string name, Func<FrameworkElement, Task> open, UIElement? hoverOf = null)
    {
        var arrow = new Button
        {
            Content = "▾",
            Template = Live,
            Width = 20,
            FontSize = 16,
            MinWidth = 0,
            Padding = new Thickness(0),
            Margin = new Thickness(0),
            VerticalAlignment = VerticalAlignment.Stretch,
            Focusable = false,
            BorderThickness = new Thickness(0),
            Background = Brushes.Transparent,
            Foreground = Text,
            Cursor = Cursors.Hand,
            ToolTip = Strings.Bar_ArrowTip,
        };
        System.Windows.Automation.AutomationProperties.SetName(arrow, $"{name}: {Strings.Bar_ArrowTip}");
        if (hoverOf is not null)
        {
            arrow.SetBinding(UIElement.OpacityProperty, new Binding(nameof(UIElement.IsMouseOver)) { Source = hoverOf, Converter = new OpaqueIfTrue() });
        }

        arrow.Click += async (_, e) =>
        {
            e.Handled = true;
            await open(arrow);
        };
        return arrow;
    }

    private sealed class OpaqueIfTrue : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => value is true ? 1.0 : 0.0;

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => throw new NotSupportedException();
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}

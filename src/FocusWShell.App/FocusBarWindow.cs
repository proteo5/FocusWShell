using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using FocusWShell.Core.Domain;
using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;
using FocusWShell.Win32;

namespace FocusWShell.App;

/// <summary>Qué muestra la barra del foco y dónde va (ADR 0023).</summary>
/// <param name="Handle">La app del foco, o <c>null</c> si está vacío.</param>
/// <param name="PanelName">El panel al que volverá.</param>
public sealed record FocusBarView(PixelRect Band, int Dpi, nint? Handle, string Name, string PanelName, CatalogApp? App)
{
    public bool AtBottom { get; init; }

    public bool HasPrevious { get; init; }

    public FocusPosition View { get; init; }

    public bool Ultrawide { get; init; }

    /// <summary>Nombre de las columnas de cada lado, para los globos.</summary>
    public string LeftName { get; init; } = "";

    public string RightName { get; init; } = "";
}

/// <summary>
/// La barra del foco: qué app es y de qué panel viene, anterior, al panel, pantalla completa y las columnas de los
/// lados. Opcional y apagada por defecto: el foco es lo único de la pantalla sin nada alrededor.
/// </summary>
public sealed class FocusBarWindow : Window
{
    /// <summary>Con menos ancho que esto (lógico), los botones van sólo con su icono.</summary>
    private const double WideFrom = 700;

    private readonly BarMenus _menus;
    private FocusBarView _view;

    public FocusBarWindow(FocusBarView view, BarMenus menus)
    {
        _view = view;
        _menus = menus;
        BarStyle.Setup(this, Strings.Gen_FocusBar);
        MouseRightButtonUp += async (_, e) =>
        {
            e.Handled = true;
            if (_view.Handle is { } h)
            {
                await _menus.ShowApp(h, this);
            }
            else
            {
                _menus.ShowSettings(this);
            }
        };
        Render();
    }

    public void Update(FocusBarView view)
    {
        _view = view;
        Render();
        if (!IsVisible)
        {
            Show();
        }

        OwnWindows.Place(new WindowInteropHelper(this).EnsureHandle(), _view.Band);
    }

    private void Render()
    {
        bool wide = _view.Band.Width * 96.0 / _view.Dpi >= WideFrom;
        var view = _view.View;
        var left = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4, 0, 4, 0) };
        var right = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4, 0, 0, 0) };

        // Las columnas, como en el deck (ADR 0012): cada botón, en el lado de la suya.
        void Column(StackPanel side, string icon, string tip, bool on, FocusPosition next)
        {
            var b = Button(icon, "", tip, true, () => _menus.Run(new SetView(next)));
            b.Foreground = on ? BarStyle.Text : BarStyle.Dim;
            b.Background = on ? BarStyle.Tab : BarStyle.Background;
            side.Children.Add(b);
        }

        if (MainArrangement.CanBorrowToLeft(view, _view.Ultrawide))
        {
            Column(left, "⇠", Core.Text.F(Strings.Deck_BorrowTip, _view.RightName), MainArrangement.RightBorrowedLeft(view), MainArrangement.ToggleBorrowToLeft(view));
        }

        Column(left, "◧", Core.Text.F(Strings.Deck_ColumnTip, _view.LeftName), MainArrangement.LeftOn(view), MainArrangement.ToggleLeft(view));

        bool any = _view.Handle is not null;
        var handle = _view.Handle ?? 0;
        right.Children.Add(Button("⇄", wide ? Strings.Deck_Previous : "", Strings.Deck_Previous, _view.HasPrevious, () => _menus.Run(new SwapWithPrevious())));
        right.Children.Add(Button("↓", wide ? Strings.Deck_ToPanelShort : "", any ? Core.Text.F(Strings.Bar_BackTo, _view.PanelName) : Strings.Deck_ToPanel, any,
            () => _menus.Run(new ReturnToPanel(handle))));
        right.Children.Add(Button("⛶", "", Strings.Tpl_Fill, any, () => _menus.Run(new EnterFullscreen(handle, null))));
        Column(right, "◨", Core.Text.F(Strings.Deck_ColumnTip, _view.RightName), MainArrangement.RightOn(view), MainArrangement.ToggleRight(view));
        if (MainArrangement.CanBorrowToRight(view, _view.Ultrawide))
        {
            Column(right, "⇢", Core.Text.F(Strings.Deck_BorrowTip, _view.LeftName), MainArrangement.LeftBorrowedRight(view), MainArrangement.ToggleBorrowToRight(view));
        }

        var name = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 6, 0) };
        if (any)
        {
            if (_view.App is { } app && AppIcons.Get(app) is { } icon)
            {
                name.Children.Add(new Image { Source = icon, Width = 16, Height = 16, Margin = new Thickness(0, 0, 6, 0) });
            }

            name.Children.Add(new TextBlock { Text = _view.Name, Foreground = BarStyle.Text, VerticalAlignment = VerticalAlignment.Center });
            name.Children.Add(new TextBlock
            {
                Text = "  ·  " + Core.Text.F(Strings.Deck_FocusFrom, _view.PanelName),
                Foreground = BarStyle.Dim,
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center,
            });
            name.Children.Add(BarStyle.MenuArrow(_view.Name, owner => _menus.ShowApp(handle, owner)));
        }
        else
        {
            name.Children.Add(new TextBlock { Text = Strings.Deck_FocusEmptyTile, Foreground = BarStyle.Dim, VerticalAlignment = VerticalAlignment.Center });
        }

        var root = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(left, Dock.Left);
        DockPanel.SetDock(right, Dock.Right);
        root.Children.Add(left);
        root.Children.Add(right);
        root.Children.Add(name);
        if (any)
        {
            root.ToolTip = Strings.Bar_MoreTip;
        }

        Content = root;
    }

    private Button Button(string icon, string text, string tip, bool enabled, Func<Task> click)
    {
        var b = BarStyle.Button(text.Length > 0 ? $"{icon}  {text}" : icon, enabled, _view.AtBottom);
        b.MinWidth = 30;
        b.Padding = new Thickness(text.Length > 0 ? 10 : 0, 0, text.Length > 0 ? 10 : 0, 0);
        b.ToolTip = tip;
        AutomationProperties.SetName(b, $"{Strings.Gen_FocusBar}: {tip}");
        b.Click += async (_, _) =>
        {
            if (enabled)
            {
                await click();
            }
        };
        return b;
    }
}

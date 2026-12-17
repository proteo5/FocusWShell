using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using FocusWShell.Core.Domain;
using FocusWShell.Core.Layout;
using FocusWShell.Win32;

namespace FocusWShell.App;

/// <summary>
/// La barra de un panel (03-arquitectura, "Overlays del gestor"): una pestaña por app y su vista. Vive en la franja
/// reservada encima o debajo de las ventanas del panel (ADR 0023), así que nunca tapa a ninguna. No roba el foco al
/// hacer clic; el clic derecho abre el menú de la app o del panel.
/// </summary>
public sealed class PanelStripWindow : Window
{
    private readonly BarMenus _menus;
    private readonly StackPanel _tabs = new() { Orientation = Orientation.Horizontal };
    private readonly TextBlock _title = new()
    {
        Foreground = BarStyle.Dim,
        FontSize = 11,
        Margin = new Thickness(8, 0, 8, 0),
        VerticalAlignment = VerticalAlignment.Center,
    };

    private PanelStrip _strip;

    /// <summary>▲ filas a–b de n ▼, si el panel en tiles no cabe entero (ADR 0015).</summary>
    private readonly StackPanel _pager = new() { Orientation = Orientation.Horizontal };

    /// <summary>El botón de la vista del panel: su icono, y al tocarlo, las demás.</summary>
    private readonly StackPanel _view = new() { Orientation = Orientation.Horizontal };

    /// <summary>Último clic en una pestaña: un segundo clic en la misma, a tiempo, es un doble clic.</summary>
    private (nint Handle, long Ticks)? _lastClick;

    /// <summary>
    /// Orden de las pestañas en esta tira: estable aunque el panel reordene sus ventanas (en pestañas, la
    /// visible pasa a ser la primera). Así el segundo clic de un doble clic cae en la misma pestaña.
    /// </summary>
    private readonly List<nint> _order = [];

    public PanelStripWindow(PanelStrip strip, BarMenus menus)
    {
        _strip = strip;
        _menus = menus;
        BarStyle.Setup(this, strip.Title);
        var root = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(_title, Dock.Left);
        root.Children.Add(_title);
        DockPanel.SetDock(_view, Dock.Right);
        root.Children.Add(_view);
        DockPanel.SetDock(_pager, Dock.Right);
        root.Children.Add(_pager);
        root.Children.Add(new ScrollViewer
        {
            Content = _tabs,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
        });
        Content = root;

        // La rueda del ratón sobre la tira recorre las filas.
        MouseWheel += async (_, e) =>
        {
            if (_strip.Pages is { } pages)
            {
                await _menus.Run(new ScrollPanel(_strip.PanelId, pages.First + (e.Delta > 0 ? -1 : 1)));
            }
        };
        // Clic derecho fuera de una pestaña (el nombre, la vista, el hueco): el menú del panel.
        MouseRightButtonUp += async (_, e) =>
        {
            e.Handled = true;
            await _menus.ShowPanel(_strip.PanelId, this);
        };
        Render();
    }

    public string Key => _strip.Key;

    /// <summary>Actualiza contenido y posición.</summary>
    public void Update(PanelStrip strip)
    {
        _strip = strip;
        Render();
        if (!IsVisible)
        {
            // Show() para que WPF la mida y la pinte (ShowActivated = false: no roba el foco).
            Show();
        }

        PlaceOnBand();
    }

    public void PlaceOnBand()
    {
        var handle = new WindowInteropHelper(this).EnsureHandle();
        OwnWindows.Place(handle, _strip.Band);
    }

    private void Render()
    {
        _title.Text = _strip.Title.ToUpperInvariant();
        _title.ToolTip = Strings.Bar_PanelTip;
        _view.Children.Clear();
        _view.Children.Add(ViewButton());
        _pager.Children.Clear();
        if (_strip.Pages is { } pages)
        {
            _pager.Children.Add(PagerButton("▲", Strings.Strip_RowsUp, pages.First > 0, pages.First - 1));
            _pager.Children.Add(new TextBlock
            {
                Text = $"{pages.First + 1}–{pages.First + pages.Visible} / {pages.Total}",
                Foreground = BarStyle.Dim,
                FontSize = 11,
                Margin = new Thickness(4, 0, 4, 0),
                VerticalAlignment = VerticalAlignment.Center,
            });
            _pager.Children.Add(PagerButton("▼", Strings.Strip_RowsDown, pages.First + pages.Visible < pages.Total, pages.First + 1));
        }

        _tabs.Children.Clear();
        var handles = _strip.Tabs.Select(t => t.Handle).ToHashSet();
        _order.RemoveAll(h => !handles.Contains(h));
        _order.AddRange(_strip.Tabs.Select(t => t.Handle).Where(h => !_order.Contains(h)));
        foreach (var tab in _strip.Tabs.OrderBy(t => _order.IndexOf(t.Handle)))
        {
            _tabs.Children.Add(MakeTab(tab));
        }
    }

    private Button PagerButton(string text, string name, bool enabled, int row)
    {
        var button = BarStyle.Button(text, enabled, _strip.AtBottom);
        button.Width = 26;
        System.Windows.Automation.AutomationProperties.SetName(button, $"{_strip.Title}: {name}");
        button.Click += async (_, _) =>
        {
            if (enabled)
            {
                await _menus.Run(new ScrollPanel(_strip.PanelId, row));
            }
        };
        return button;
    }

    private Button MakeTab(StripTab tab)
    {
        string prefix = tab.State switch
        {
            TabState.Parked => "⏸ ",
            TabState.InCenter => "↑ ",
            TabState.Detached => "↗ ",
            _ => "",
        };
        var button = BarStyle.Button("", true, _strip.AtBottom);
        button.Padding = new Thickness(10, 0, 2, 0);
        // En la que se ve, la flecha está siempre; en las demás, al pasar el ratón, para que la barra no distraiga.
        var label = new StackPanel { Orientation = Orientation.Horizontal };
        label.Children.Add(new TextBlock { Text = prefix + tab.Label, VerticalAlignment = VerticalAlignment.Center });
        label.Children.Add(BarStyle.MenuArrow($"{_strip.Title}: {tab.Label}", owner => _menus.ShowApp(tab.Handle, owner), tab.State == TabState.Active ? null : button));
        button.Content = label;
        button.MinWidth = 60;
        button.Foreground = tab.State is TabState.Active or TabState.Hidden ? BarStyle.Text : BarStyle.Dim;
        button.Background = tab.State == TabState.Active ? BarStyle.Active : BarStyle.Tab;
        button.FontStyle = tab.State == TabState.Parked ? FontStyles.Italic : FontStyles.Normal;
        button.ToolTip = tab.State switch
        {
            TabState.Active => Core.Text.F(Strings.Strip_TipActive, tab.Label),
            TabState.Hidden => Core.Text.F(Strings.Strip_TipHidden, tab.Label),
            TabState.Parked => Core.Text.F(Strings.Strip_TipParked, tab.Label),
            TabState.InCenter => Core.Text.F(Strings.Strip_TipInFocus, tab.Label),
            TabState.Detached => Core.Text.F(Strings.Strip_TipDetached, tab.Label),
            _ => tab.Label,
        } + Environment.NewLine + Strings.Bar_MoreTip;
        System.Windows.Automation.AutomationProperties.SetName(button, $"{_strip.Title}: {tab.Label} ({tab.State})");

        // Clic: la acción natural según su estado, al momento (S7). Un segundo clic en la misma pestaña
        // dentro del tiempo de doble clic: al Centro. Las pestañas no cambian de orden entre los dos clics.
        button.Click += async (_, _) =>
        {
            long now = Environment.TickCount64;
            if (_lastClick is { } last && last.Handle == tab.Handle
                && now - last.Ticks <= System.Windows.Forms.SystemInformation.DoubleClickTime)
            {
                _lastClick = null;
                if (tab.State != TabState.InCenter)
                {
                    await _menus.Run(new Promote(tab.Handle));
                }

                return;
            }

            _lastClick = (tab.Handle, now);
            Command? command = tab.State switch
            {
                TabState.Hidden => new MakeActiveInPanel(tab.Handle),
                TabState.Parked => new Restore(tab.Handle),
                TabState.InCenter => new ReturnToPanel(tab.Handle),
                TabState.Detached => new Reattach(tab.Handle),
                _ => null,
            };
            if (command is not null)
            {
                await _menus.Run(command);
            }
        };

        button.MouseRightButtonUp += async (_, e) =>
        {
            e.Handled = true;
            await _menus.ShowApp(tab.Handle, button);
        };
        return button;
    }

    private Button ViewButton()
    {
        var button = BarStyle.Button("", true, _strip.AtBottom);
        var content = new StackPanel { Orientation = Orientation.Horizontal };
        content.Children.Add(new TextBlock { Text = DeckWindow.TemplateIcon(_strip.Template), VerticalAlignment = VerticalAlignment.Center });
        content.Children.Add(new TextBlock { Text = "▾", FontSize = 16, Margin = new Thickness(5, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        button.Content = content;
        button.Width = 44;
        button.Padding = new Thickness(0);
        button.ToolTip = Core.Text.F(Strings.Bar_ViewTip, DeckWindow.TemplateName(_strip.Template));
        System.Windows.Automation.AutomationProperties.SetName(button, $"{_strip.Title}: {button.ToolTip}");
        button.Click += async (_, _) => await _menus.ShowPanel(_strip.PanelId, button);
        return button;
    }
}

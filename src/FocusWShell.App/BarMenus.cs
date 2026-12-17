using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using FocusWShell.Core.Domain;
using FocusWShell.Core.Layout;
using FocusWShell.Win32;

namespace FocusWShell.App;

/// <summary>Dónde van las barras de los paneles (ADR 0023).</summary>
public enum BarPosition
{
    Top,
    Bottom,

    /// <summary>Sin barras: todo desde el deck, los atajos o la ventana principal.</summary>
    Hidden,
}

/// <summary>Lo que hacen las barras fuera del layout: lo pone la app.</summary>
public sealed record BarActions(
    Action<ControllerResult> OnResult,
    Action<string, bool> SetPinned,
    Func<nint, Task> CloseApp,
    Action<BarPosition, bool> SetBars,
    Action OpenSettings);

/// <summary>
/// Los menús de clic derecho de las barras: el de una app y el de un panel (ADR 0023). Usan el mismo estado que el
/// deck, así que ofrecen lo mismo y con las mismas razones cuando un panel no puede recibir una app.
/// </summary>
public sealed class BarMenus(ShellController controller, BarActions actions)
{
    /// <summary>Ejecuta comandos; si algo fue al foco, queda en primer plano (sin mover el ratón, que está en la barra).</summary>
    public async Task Run(params Command[] commands) =>
        actions.OnResult(await Task.Run(() =>
        {
            var result = controller.Execute(commands);
            if (commands.Any(c => c is Promote or SwapWithPrevious or EnterFullscreen) && controller.FocusedWindow() is { } focused)
            {
                WindowMover.Activate(focused);
            }

            return result;
        }));

    /// <summary>El menú de una app: en su pestaña, o en la barra del foco.</summary>
    public async Task ShowApp(nint handle, FrameworkElement owner)
    {
        var state = await Task.Run(controller.DeckState);
        var app = state.Panels.SelectMany(p => p.Apps).FirstOrDefault(a => a.Handle == handle);
        var window = controller.Managed().FirstOrDefault(w => w.Handle == handle);
        if (app is null || window is null)
        {
            return; // se cerró, o está en otro escritorio
        }

        var menu = new ContextMenu();
        var own = state.Panels.FirstOrDefault(p => p.Id == app.PanelId);
        if (app.State == ListItemState.InFocus)
        {
            Item(menu, Core.Text.F(Strings.Bar_BackTo, own?.Name ?? Strings.Deck_ToPanelShort), () => Run(new ReturnToPanel(handle)));
        }
        else
        {
            Item(menu, Strings.Strip_ToFocus, () => Run(new Promote(handle)));
        }

        var fullscreen = Submenu(menu, Strings.DeckMenu_FullscreenOn);
        foreach (var (display, name) in state.Displays)
        {
            bool here = window.Placement == Placement.Fullscreen && controller.FullscreenDisplay == display;
            Check(fullscreen, name, here, () => Run(here ? new ExitFullscreen(handle) : new EnterFullscreen(handle, display)));
        }

        var move = Submenu(menu, Strings.DeckMenu_MoveTo);
        foreach (var panel in state.Panels.Where(p => p.Id != app.PanelId))
        {
            var why = panel.WhyNot(app);
            Item(move, why is null ? panel.Name : $"{panel.Name} ({why})", () => Run(new SendTo(handle, panel.Id)), why is null);
        }

        move.IsEnabled = move.Items.Count > 0;
        if (own?.Template == PanelTemplate.Tiles)
        {
            var size = Submenu(menu, Strings.Bar_Size);
            foreach (var (option, label) in new[] { (TileSize.Small, Strings.Tile_Small), (TileSize.Medium, Strings.Tile_Medium), (TileSize.Large, Strings.Tile_Large) })
            {
                Check(size, label, window.Size == option, () => Run(new SetTileSize(handle, option)));
            }
        }

        menu.Items.Add(new Separator());
        bool parked = app.State == ListItemState.Parked;
        Item(menu, parked ? Strings.DeckMenu_Unpark : Strings.DeckMenu_Park, () => Run(parked ? new Restore(handle) : new Park(handle)));
        if (app.State == ListItemState.Detached)
        {
            Item(menu, Strings.Main_Reattach, () => Run(new Reattach(handle)));
        }

        if (app.App is { } known)
        {
            Item(menu, known.Pinned ? Strings.DeckMenu_Unpin : Strings.DeckMenu_Pin, () =>
            {
                actions.SetPinned(app.AppKey, !known.Pinned);
                return Task.CompletedTask;
            });
        }

        menu.Items.Add(new Separator());
        Item(menu, Strings.DeckMenu_Release, () => Run(new Release(handle)));
        Item(menu, Core.Text.F(Strings.Bar_Close, app.Name), () => actions.CloseApp(handle));
        Open(menu, owner);
    }

    /// <summary>El menú de un panel: su vista, mover todas sus apps y los ajustes de las barras.</summary>
    public async Task ShowPanel(string panelId, FrameworkElement owner)
    {
        var state = await Task.Run(controller.DeckState);
        if (state.Panels.FirstOrDefault(p => p.Id == panelId) is not { } panel)
        {
            return;
        }

        var menu = new ContextMenu();
        foreach (var template in DeckWindow.TemplatesFor(panel.Display))
        {
            Check(menu, $"{DeckWindow.TemplateIcon(template)}  {DeckWindow.TemplateName(template)}", template == panel.Template,
                () => template == panel.Template ? Task.CompletedTask : Run(new SetPresentation(panelId, template)));
        }

        var apps = panel.Apps.Where(a => a.Handle is not null && a.State is ListItemState.InPanel or ListItemState.Parked).ToList();
        if (apps.Count > 1 && state.Panels.Count > 1)
        {
            menu.Items.Add(new Separator());
            var move = Submenu(menu, Strings.Bar_MoveAll);
            foreach (var target in state.Panels.Where(p => p.Id != panelId))
            {
                // Si alguna no cabe allí, se dice cuál: moverlas a medias confundiría.
                var unfit = apps.FirstOrDefault(a => target.WhyNot(a) is not null);
                Item(move, unfit is null ? target.Name : $"{target.Name} ({Core.Text.F(Strings.Deck_NoRoom, unfit.Name, target.WhyNot(unfit)!)})",
                    () => Run([.. apps.Select(a => new SendTo(a.Handle!.Value, target.Id))]), unfit is null);
            }
        }

        menu.Items.Add(new Separator());
        BarItems(menu);
        Open(menu, owner);
    }

    /// <summary>El menú de la barra del foco cuando no hay app: sólo los ajustes.</summary>
    public void ShowSettings(FrameworkElement owner)
    {
        var menu = new ContextMenu();
        BarItems(menu);
        Open(menu, owner);
    }

    private void BarItems(ContextMenu menu)
    {
        void Set(string header, bool on, BarPosition position, bool focusBar) =>
            Check(menu, header, on, () =>
            {
                actions.SetBars(position, focusBar);
                return Task.CompletedTask;
            });

        var (bars, focus) = (controller.Bars, controller.FocusBarOn);
        Set(Strings.Bar_OnTop, bars == BarPosition.Top, BarPosition.Top, focus);
        Set(Strings.Bar_AtBottom, bars == BarPosition.Bottom, BarPosition.Bottom, focus);
        Set(Strings.Gen_FocusBar, focus, bars, !focus);
        Item(menu, Strings.Bar_Settings, () =>
        {
            actions.OpenSettings();
            return Task.CompletedTask;
        });
    }

    private static MenuItem Item(ItemsControl parent, string header, Func<Task> action, bool enabled = true)
    {
        var item = new MenuItem { Header = NoAccessKey(header), IsEnabled = enabled };
        item.Click += async (_, e) =>
        {
            e.Handled = true; // el clic de un submenú no es también el de su menú
            await action();
        };
        parent.Items.Add(item);
        return item;
    }

    private static void Check(ItemsControl parent, string header, bool on, Func<Task> action) =>
        Item(parent, header, action).IsChecked = on;

    private static MenuItem Submenu(ItemsControl parent, string header)
    {
        var item = new MenuItem { Header = NoAccessKey(header) };
        parent.Items.Add(item);
        return item;
    }

    /// <summary>Un «_» en el nombre de un panel o de una app no es una tecla de acceso.</summary>
    private static string NoAccessKey(string text) => text.Replace("_", "__", StringComparison.Ordinal);

    /// <summary>
    /// Lo abre junto al ratón. Las barras no toman el primer plano, así que Windows no avisa de un clic en otra
    /// app: se mira cada poco para cerrarlo, como haría cualquier menú.
    /// </summary>
    private static void Open(ContextMenu menu, FrameworkElement owner)
    {
        menu.PlacementTarget = owner;
        menu.Placement = PlacementMode.MousePoint;
        OwnWindows.ClickedOutside(); // descarta el clic que lo abre
        var timer = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(60) };
        timer.Tick += (_, _) =>
        {
            if (OwnWindows.ClickedOutside())
            {
                menu.IsOpen = false;
            }
        };
        menu.Closed += (_, _) => timer.Stop();
        menu.IsOpen = true;
        timer.Start();
    }
}

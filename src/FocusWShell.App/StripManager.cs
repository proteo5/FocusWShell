namespace FocusWShell.App;

/// <summary>Crea, actualiza y cierra las barras de los paneles y la del foco según el layout. Sólo en el hilo de UI.</summary>
public sealed class StripManager(ShellController controller, BarActions actions)
{
    private readonly Dictionary<string, PanelStripWindow> _windows = [];
    private readonly BarMenus _menus = new(controller, actions);
    private FocusBarWindow? _focus;

    public void Refresh()
    {
        var strips = controller.Strips();
        foreach (var key in _windows.Keys.Except(strips.Select(s => s.Key)).ToList())
        {
            _windows[key].Close();
            _windows.Remove(key);
        }

        foreach (var strip in strips)
        {
            if (!_windows.TryGetValue(strip.Key, out var window))
            {
                window = new PanelStripWindow(strip, _menus);
                _windows[strip.Key] = window;
            }

            window.Update(strip);
        }

        if (controller.FocusBar() is { } view)
        {
            (_focus ??= new FocusBarWindow(view, _menus)).Update(view);
        }
        else
        {
            _focus?.Close();
            _focus = null;
        }
    }

    public void CloseAll()
    {
        foreach (var window in _windows.Values)
        {
            window.Close();
        }

        _windows.Clear();
        _focus?.Close();
        _focus = null;
    }
}

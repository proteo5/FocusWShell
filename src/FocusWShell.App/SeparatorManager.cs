using FocusWShell.Core.Domain;

namespace FocusWShell.App;

/// <summary>Crea, actualiza y cierra los tiradores de los separadores según el layout. Sólo en el hilo de UI.</summary>
public sealed class SeparatorManager(ShellController controller, Action<ControllerResult> onResult)
{
    private readonly Dictionary<string, SeparatorWindow> _windows = [];

    public void Refresh()
    {
        var separators = controller.Separators();
        foreach (var key in _windows.Keys.Except(separators.Select(s => s.Key)).ToList())
        {
            if (!_windows[key].Dragging)
            {
                _windows[key].Close();
                _windows.Remove(key);
            }
        }

        foreach (var separator in separators)
        {
            if (!_windows.TryGetValue(separator.Key, out var window))
            {
                window = new SeparatorWindow(separator, Run);
                _windows[separator.Key] = window;
            }

            window.Update(separator);
        }
    }

    public void CloseAll()
    {
        foreach (var window in _windows.Values)
        {
            window.Close();
        }

        _windows.Clear();
    }

    private async Task Run(Command command)
    {
        var result = await Task.Run(() => controller.Execute(command));
        onResult(result);
    }
}

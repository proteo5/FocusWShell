using System.Windows.Threading;
using FocusWShell.Core.Domain;

namespace FocusWShell.App;

/// <summary>Crea, actualiza y cierra los tiradores de los separadores según el layout. Sólo en el hilo de UI.</summary>
public sealed class SeparatorManager(ShellController controller, Action<ControllerResult> onResult)
{
    private readonly Dictionary<string, SeparatorWindow> _windows = [];
    private DispatcherTimer? _timer;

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

        CheckCovered();
        if (_windows.Count > 0)
        {
            // Una ventana libre se puede arrastrar encima sin que cambie nada más: se mira cada poco.
            _timer ??= new DispatcherTimer(TimeSpan.FromMilliseconds(400), DispatcherPriority.Background, (_, _) => CheckCovered(), Dispatcher.CurrentDispatcher);
            _timer.Start();
        }
        else
        {
            _timer?.Stop();
        }
    }

    /// <summary>Esconde los tiradores que tapa una ventana libre y muestra los que quedan a la vista.</summary>
    public void CheckCovered()
    {
        if (_windows.Count == 0)
        {
            return;
        }

        var laidOut = controller.LaidOutHandles();
        foreach (var window in _windows.Values)
        {
            window.CheckCovered(laidOut.Contains);
        }
    }

    public void CloseAll()
    {
        _timer?.Stop();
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

using FocusWShell.Core.Geometry;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace FocusWShell.Win32;

/// <summary>Ventanas propias del gestor (tiras de pestañas): sin foco, sin barra de tareas, en píxeles físicos.</summary>
public static class OwnWindows
{
    /// <summary>
    /// <c>WS_EX_TOOLWINDOW</c> (fuera de la barra de tareas y de Alt+Tab) y <c>WS_EX_NOACTIVATE</c>
    /// (hacer clic no le quita el foco a la app que lo tiene).
    /// </summary>
    public static unsafe void MakeToolNoActivate(nint handle)
    {
        var hwnd = new HWND((void*)handle);
        int ex = PInvoke.GetWindowLong(hwnd, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE);
        ex |= (int)(WINDOW_EX_STYLE.WS_EX_TOOLWINDOW | WINDOW_EX_STYLE.WS_EX_NOACTIVATE);
        ex &= ~(int)WINDOW_EX_STYLE.WS_EX_APPWINDOW;
        _ = PInvoke.SetWindowLong(hwnd, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE, ex);
    }

    /// <summary>Que los clics la atraviesen (<c>WS_EX_TRANSPARENT</c> en una ventana en capas): sólo se ve.</summary>
    public static unsafe void MakeClickThrough(nint handle)
    {
        var hwnd = new HWND((void*)handle);
        int ex = PInvoke.GetWindowLong(hwnd, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE);
        ex |= (int)(WINDOW_EX_STYLE.WS_EX_TRANSPARENT | WINDOW_EX_STYLE.WS_EX_LAYERED);
        _ = PInvoke.SetWindowLong(hwnd, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE, ex);
    }

    /// <summary>
    /// Si otra ventana normal (no del gestor, no «siempre encima», no el escritorio) tapa <paramref name="rect"/>
    /// por encima de las ventanas del layout: recorre el orden Z desde <paramref name="own"/> hacia abajo y mira
    /// la primera ventana visible que toca el rectángulo. Si es del layout (<paramref name="laidOut"/>), no está
    /// tapado; si es otra (una ventana libre), sí.
    /// </summary>
    public static unsafe bool IsCovered(nint own, PixelRect rect, Func<nint, bool> laidOut)
    {
        uint ownPid = PInvoke.GetCurrentProcessId();
        var hwnd = PInvoke.GetWindow(new HWND((void*)own), GET_WINDOW_CMD.GW_HWNDNEXT);
        for (int guard = 0; !hwnd.IsNull && guard < 2000; guard++)
        {
            if (Candidate(hwnd, ownPid) && Bounds(hwnd) is { } bounds && !bounds.Intersect(rect).IsEmpty)
            {
                return !laidOut((nint)hwnd.Value);
            }

            hwnd = PInvoke.GetWindow(hwnd, GET_WINDOW_CMD.GW_HWNDNEXT);
        }

        return false;

        static bool Candidate(HWND h, uint ownPid)
        {
            if (!PInvoke.IsWindowVisible(h) || PInvoke.IsIconic(h))
            {
                return false;
            }

            uint pid;
            if (PInvoke.GetWindowThreadProcessId(h, &pid) == 0 || pid == ownPid)
            {
                return false;
            }

            int ex = PInvoke.GetWindowLong(h, WINDOW_LONG_PTR_INDEX.GWL_EXSTYLE);
            if ((ex & (int)(WINDOW_EX_STYLE.WS_EX_TOPMOST | WINDOW_EX_STYLE.WS_EX_TRANSPARENT)) != 0)
            {
                return false; // capas de otras apps (superposiciones, avisos): no cuentan
            }

            uint cloaked = 0;
            if (PInvoke.DwmGetWindowAttribute(h, Windows.Win32.Graphics.Dwm.DWMWINDOWATTRIBUTE.DWMWA_CLOAKED, &cloaked, sizeof(uint)).Succeeded && cloaked != 0)
            {
                return false; // en otro escritorio virtual o suspendida
            }

            Span<char> buffer = stackalloc char[32];
            fixed (char* p = buffer)
            {
                string cls = new(p, 0, PInvoke.GetClassName(h, p, buffer.Length));
                return cls is not ("Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd");
            }
        }

        static PixelRect? Bounds(HWND h)
        {
            RECT r;
            var hr = PInvoke.DwmGetWindowAttribute(h, Windows.Win32.Graphics.Dwm.DWMWINDOWATTRIBUTE.DWMWA_EXTENDED_FRAME_BOUNDS, &r, (uint)sizeof(RECT));
            if (!hr.Succeeded && !PInvoke.GetWindowRect(h, out r))
            {
                return null;
            }

            return new PixelRect(r.left, r.top, r.right, r.bottom);
        }
    }

    /// <summary>
    /// Si se pulsó un botón del ratón fuera de las ventanas del gestor desde la última vez que se preguntó. Para
    /// cerrar un menú abierto desde una ventana que no toma el primer plano: Windows no avisa de ese clic.
    /// </summary>
    public static unsafe bool ClickedOutside()
    {
        // El bit bajo recuerda una pulsación corta entre dos preguntas. Hay que leer los dos botones siempre.
        bool left = PInvoke.GetAsyncKeyState(0x01) != 0, right = PInvoke.GetAsyncKeyState(0x02) != 0;
        if (!(left || right) || !PInvoke.GetCursorPos(out var point))
        {
            return false;
        }

        uint pid;
        _ = PInvoke.GetWindowThreadProcessId(PInvoke.WindowFromPoint(point), &pid);
        return pid != PInvoke.GetCurrentProcessId();
    }

    /// <summary>
    /// La coloca exactamente en <paramref name="rect"/> (píxeles físicos) y la muestra sin activarla.
    /// Dos pasadas: si cruza a otro DPI, el reescalado de WPF cambiaría el tamaño en la primera.
    /// </summary>
    public static unsafe void Place(nint handle, PixelRect rect)
    {
        var hwnd = new HWND((void*)handle);
        const SET_WINDOW_POS_FLAGS Flags = SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE | SET_WINDOW_POS_FLAGS.SWP_SHOWWINDOW;
        for (int i = 0; i < 2; i++)
        {
            PInvoke.SetWindowPos(hwnd, HWND.Null, // HWND_TOP = 0
                rect.Left, rect.Top, rect.Width, rect.Height, Flags);
        }
    }
}

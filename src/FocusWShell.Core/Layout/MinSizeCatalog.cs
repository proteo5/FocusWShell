using FocusWShell.Core.Geometry;
using FocusWShell.Core.Windows;

namespace FocusWShell.Core.Layout;

/// <summary>
/// Tamaños mínimos por app. Casi todas lo declaran si se les pregunta (<c>WM_GETMINMAXINFO</c>), y eso manda
/// (<see cref="Resolve"/>). Para las que no contestan o imponen más de lo que declaran, se aprende observando:
/// si una app queda más grande de lo pedido, eso es su mínimo. Se guardan en píxeles lógicos (96 DPI) para que sirvan en monitores con otra escala.
/// </summary>
public sealed class MinSizeCatalog
{
    private const int BaseDpi = 96;

    /// <summary>Versión de las reglas. Lo aprendido con las de antes (versión 1) podía ser falso y no se usa.</summary>
    public const int CurrentVersion = 2;

    /// <summary>Lo más que miden juntos los bordes invisibles de una ventana, en píxeles lógicos.</summary>
    private const int MaxFrame = 40;

    /// <summary>Versión de las reglas con que se aprendió; 1 si el archivo no lo dice.</summary>
    public int Version { get; init; } = 1;

    /// <summary>Mínimos por clave de app, en píxeles lógicos. Público para serializar.</summary>
    public Dictionary<string, PixelSize> Entries { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Lo que una app impuso en esta sesión por encima de lo que declara. No se guarda: si fue un tropiezo,
    /// se olvida al cerrar.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public Dictionary<string, PixelSize> Enforced { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Clave estable de una app: su AUMID si lo tiene; si no, el nombre del ejecutable.</summary>
    public static string KeyFor(WindowSnapshot window)
    {
        ArgumentNullException.ThrowIfNull(window);
        return !string.IsNullOrEmpty(window.AppUserModelId)
            ? window.AppUserModelId
            : window.ProcessName.ToLowerInvariant();
    }

    /// <summary>Mínimo conocido en píxeles físicos para un DPI dado.</summary>
    public PixelSize? Get(string appKey, int dpi) =>
        Entries.TryGetValue(appKey, out var logical) ? Physical(logical, dpi) : null;

    /// <summary>Un tamaño lógico en píxeles físicos para un DPI dado.</summary>
    public static PixelSize Physical(PixelSize logical, int dpi) => new(ToPhysical(logical.Width, dpi), ToPhysical(logical.Height, dpi));

    /// <summary>
    /// El mínimo visible de una ventana, en píxeles lógicos, a partir de lo que declara, y corrige con él lo
    /// aprendido de su app. Una dimensión que no declara (0) usa lo aprendido.
    /// </summary>
    /// <param name="declared">Lo que contesta la ventana, bordes invisibles incluidos, a su DPI.</param>
    /// <param name="frame">Sus bordes invisibles, o <c>null</c> si no se pueden medir (minimizada o maximizada).</param>
    /// <param name="dpi">DPI de la ventana.</param>
    public PixelSize Resolve(string appKey, PixelSize declared, PixelSize? frame, int dpi)
    {
        Entries.TryGetValue(appKey, out var known);
        Enforced.TryGetValue(appKey, out var enforced);
        var min = new PixelSize(
            One(declared.Width, frame?.Width, known.Width, enforced.Width),
            One(declared.Height, frame?.Height, known.Height, enforced.Height));
        if (min != known)
        {
            Entries[appKey] = min;
        }

        return min;

        int One(int track, int? border, int learned, int imposed)
        {
            if (track <= 0)
            {
                return learned;
            }

            int visible = ToLogical(Math.Max(0, track - (border ?? 0)), dpi);
            // Sin bordes que medir: si ya se sabía su mínimo visible, se queda; si no, vale el declarado.
            if (border is null && learned <= visible && learned >= visible - MaxFrame && learned > 0)
            {
                visible = learned;
            }

            return Math.Max(visible, imposed);
        }
    }

    /// <summary>
    /// La app está a la vista con este tamaño: si se creía que su mínimo era mayor, no lo era. Devuelve si corrigió.
    /// </summary>
    public bool Disprove(string appKey, PixelSize visible, int dpi)
    {
        bool changed = false;
        foreach (var sizes in new[] { Entries, Enforced })
        {
            if (sizes.TryGetValue(appKey, out var known))
            {
                var limit = new PixelSize(Math.Min(known.Width, ToLogical(visible.Width, dpi)), Math.Min(known.Height, ToLogical(visible.Height, dpi)));
                if (limit != known)
                {
                    sizes[appKey] = limit;
                    changed = true;
                }
            }
        }

        return changed;
    }

    /// <summary>
    /// Registra el resultado de una colocación. Devuelve <c>true</c> si se aprendió un mínimo nuevo o mayor.
    /// Sólo cuenta como mínimo una dimensión en la que la app quedó más grande de lo pedido (más de 1 px) y que
    /// cambió: si sigue como estaba antes de moverla, la app no hizo caso (estaba ocupada) y no enseña nada.
    /// </summary>
    /// <param name="before">Tamaño visible antes de moverla, si se conoce.</param>
    public bool Observe(string appKey, PixelSize requested, PixelSize actual, int dpi, PixelSize? before = null)
    {
        bool widthEnforced = actual.Width > requested.Width + 1 && !Same(actual.Width, before?.Width);
        bool heightEnforced = actual.Height > requested.Height + 1 && !Same(actual.Height, before?.Height);
        if (!widthEnforced && !heightEnforced)
        {
            return false;
        }

        Entries.TryGetValue(appKey, out var known);
        var observed = new PixelSize(
            widthEnforced ? ToLogical(actual.Width, dpi) : 0,
            heightEnforced ? ToLogical(actual.Height, dpi) : 0);
        var merged = new PixelSize(Math.Max(known.Width, observed.Width), Math.Max(known.Height, observed.Height));
        if (merged == known)
        {
            return false;
        }

        Entries[appKey] = merged;
        Enforced.TryGetValue(appKey, out var imposed);
        Enforced[appKey] = new PixelSize(Math.Max(imposed.Width, observed.Width), Math.Max(imposed.Height, observed.Height));
        return true;

        static bool Same(int size, int? other) => other is { } o && Math.Abs(size - o) <= 1;
    }

    // Redondeo hacia arriba en ambos sentidos: es preferible sobrestimar un mínimo que quedarse corto.
    private static int ToLogical(int physical, int dpi) => (int)Math.Ceiling(physical * (double)BaseDpi / Normalize(dpi));

    private static int ToPhysical(int logical, int dpi) => (int)Math.Ceiling(logical * (double)Normalize(dpi) / BaseDpi);

    private static int Normalize(int dpi) => dpi > 0 ? dpi : BaseDpi;
}

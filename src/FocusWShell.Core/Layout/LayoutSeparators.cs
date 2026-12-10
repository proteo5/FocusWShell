using FocusWShell.Core.Domain;
using FocusWShell.Core.Geometry;

namespace FocusWShell.Core.Layout;

/// <summary>
/// Un separador que se puede arrastrar en la pantalla: entre dos columnas del principal, entre las dos columnas
/// de un auxiliar, o entre dos paneles apilados. Arrastrarlo es lo mismo que arrastrar el borde compartido de una
/// ventana (ADR 0011 y 0012), pero con un tirador visible.
/// </summary>
/// <param name="Key">Identidad estable mientras el layout no cambie de forma (para reusar su ventana).</param>
/// <param name="Vertical">Línea vertical (se arrastra a izquierda y derecha) u horizontal (arriba y abajo).</param>
/// <param name="Position">Dónde está ahora: la x de la línea vertical, o la y de la horizontal (píxeles físicos).</param>
/// <param name="Start">Dónde empieza la línea: la y de arriba (vertical) o la x de la izquierda (horizontal).</param>
/// <param name="End">Dónde termina, del mismo modo.</param>
/// <param name="Min">Hasta dónde se puede arrastrar hacia la izquierda o hacia arriba.</param>
/// <param name="Max">Hasta dónde se puede arrastrar hacia la derecha o hacia abajo.</param>
/// <param name="Before">Lo que hay antes: el nombre de la columna o del panel.</param>
/// <param name="After">Lo que hay después.</param>
public sealed record LayoutSeparator(
    string Key, bool Vertical, int Position, int Start, int End, int Min, int Max, string Before, string After)
{
    /// <summary>El comando que deja el separador en <c>position</c> (se recorta a <see cref="Min"/>–<see cref="Max"/>).</summary>
    public required Func<int, Command> MoveTo { get; init; }

    /// <summary>El comando que vuelve al reparto de siempre (doble clic).</summary>
    public required Command Reset { get; init; }

    /// <summary>Qué parte del total queda antes, en porcentaje, si el separador estuviera en <paramref name="position"/>.</summary>
    public int PercentBefore(int position)
    {
        int total = TotalEnd - TotalStart;
        return total <= 0 ? 50 : (int)Math.Round(100.0 * (Math.Clamp(position, Min, Max) - TotalStart) / total, MidpointRounding.AwayFromZero);
    }

    /// <summary>Dónde empieza lo que se reparte (lo de antes).</summary>
    public int TotalStart { get; init; }

    /// <summary>Dónde termina lo que se reparte (lo de después).</summary>
    public int TotalEnd { get; init; }
}

/// <summary>Los separadores del layout de ahora.</summary>
public static class LayoutSeparators
{
    /// <summary>Ninguna columna queda más angosta que esto al arrastrar; el motor aplica después los mínimos reales.</summary>
    public const int MinColumnWidth = 160;

    /// <param name="principal">El layout del principal.</param>
    /// <param name="aux">El de cada auxiliar.</param>
    /// <param name="panels">Los paneles (para saber qué columna comparten y de qué lado está cada uno).</param>
    /// <param name="view">La disposición que se ve en el principal.</param>
    /// <param name="weights">Sus proporciones de ahora (una columna apagada conserva la suya).</param>
    /// <param name="names">Nombre de las columnas del principal: izquierda, foco, derecha.</param>
    public static IReadOnlyList<LayoutSeparator> Build(
        SceneLayoutResult principal,
        IReadOnlyList<AuxLayoutResult> aux,
        IReadOnlyList<Panel> panels,
        FocusPosition view,
        ViewWeights weights,
        (string Left, string Center, string Right) names)
    {
        ArgumentNullException.ThrowIfNull(principal);
        ArgumentNullException.ThrowIfNull(aux);
        ArgumentNullException.ThrowIfNull(panels);
        ArgumentNullException.ThrowIfNull(weights);
        var result = new List<LayoutSeparator>();
        MainColumns(principal, view, weights, names, result);
        Stacks(null, principal.Bands, principal.StripHeight, panels, result);
        foreach (var a in aux)
        {
            AuxColumns(a, panels, result);
            Stacks(a.Display, a.Bands, a.StripHeight, panels, result);
        }

        return result;
    }

    private static void MainColumns(
        SceneLayoutResult layout, FocusPosition view, ViewWeights weights, (string Left, string Center, string Right) names, List<LayoutSeparator> result)
    {
        var columns = new List<(char Id, PixelRect Rect, string Name)>
        {
            ('L', layout.LeftColumn, names.Left),
            ('C', layout.CenterColumn, names.Center),
            ('R', layout.RightColumn, names.Right),
        };
        columns.RemoveAll(c => c.Rect.Width <= 0); // una columna apagada no tiene separador
        columns.Sort((a, b) => a.Rect.Left.CompareTo(b.Rect.Left));
        for (int i = 0; i + 1 < columns.Count; i++)
        {
            var (before, after) = (columns[i], columns[i + 1]);
            int k = i;
            var snapshot = columns.ToList();
            ViewWeights At(int x)
            {
                x = Math.Clamp(x, snapshot[k].Rect.Left + MinColumnWidth, snapshot[k + 1].Rect.Right - MinColumnWidth);
                var widths = snapshot.ToDictionary(c => c.Id, c => (double)c.Rect.Width);
                widths[snapshot[k].Id] = x - snapshot[k].Rect.Left;
                widths[snapshot[k + 1].Id] = snapshot[k + 1].Rect.Right - x;
                double W(char id, double fallback) => widths.TryGetValue(id, out var w) ? w : fallback;

                // Las apagadas conservan su peso, en la escala de los píxeles de las prendidas.
                double scale = snapshot.Sum(c => c.Rect.Width) / snapshot.Sum(c => c.Id switch { 'L' => weights.Left, 'C' => weights.Center, _ => weights.Right });
                return new ViewWeights(W('L', weights.Left * scale), W('C', weights.Center * scale), W('R', weights.Right * scale));
            }

            int top = Math.Max(before.Rect.Top, after.Rect.Top), bottom = Math.Min(before.Rect.Bottom, after.Rect.Bottom);
            result.Add(new LayoutSeparator(
                $"main:{before.Id}{after.Id}", true, before.Rect.Right, top, bottom,
                before.Rect.Left + MinColumnWidth, after.Rect.Right - MinColumnWidth, before.Name, after.Name)
            {
                MoveTo = x => new SetProportions(view, At(x)),
                Reset = new SetProportions(view, null),
                TotalStart = before.Rect.Left,
                TotalEnd = after.Rect.Right,
            });
        }
    }

    private static void AuxColumns(AuxLayoutResult layout, IReadOnlyList<Panel> panels, List<LayoutSeparator> result)
    {
        var here = panels.Where(p => string.Equals(p.Display, layout.Display, StringComparison.OrdinalIgnoreCase)).ToList();

        // En Llenar, la ventana ocupa todo el monitor: no hay columnas que repartir.
        if (here.Any(p => layout.EffectiveTemplates.TryGetValue(p.Id, out var t) && t == PanelTemplate.Fill))
        {
            return;
        }

        PixelRect? Column(PanelSide side) =>
            here.Where(p => p.Side == side && layout.Columns.ContainsKey(p.Id)).Select(p => (PixelRect?)layout.Columns[p.Id]).FirstOrDefault();
        string Name(PanelSide side) =>
            here.Where(p => p.Side == side).OrderBy(p => p.Slot).Select(p => layout.Titles.TryGetValue(p.Id, out var t) ? t : p.Name).FirstOrDefault() ?? "";
        if (Column(PanelSide.Left) is not { } left || Column(PanelSide.Right) is not { } right || left.Right > right.Left)
        {
            return;
        }

        int min = left.Left + MinColumnWidth, max = right.Right - MinColumnWidth;
        result.Add(new LayoutSeparator(
            $"aux:{layout.Display}", true, left.Right, Math.Max(left.Top, right.Top), Math.Min(left.Bottom, right.Bottom),
            min, max, Name(PanelSide.Left), Name(PanelSide.Right))
        {
            MoveTo = x =>
            {
                x = Math.Clamp(x, min, max);
                return new SetColumnWidths(layout.Display, x - left.Left, right.Right - x);
            },
            Reset = new SetColumnWidths(layout.Display, 1, 1),
            TotalStart = left.Left,
            TotalEnd = right.Right,
        });
    }

    private static void Stacks(
        string? display, IReadOnlyDictionary<string, PixelRect> bands, int strip, IReadOnlyList<Panel> panels, List<LayoutSeparator> result)
    {
        var here = panels.Where(p => string.Equals(p.Display, display, StringComparison.OrdinalIgnoreCase)).ToList();
        foreach (var side in new[] { PanelSide.Left, PanelSide.Right })
        {
            var column = here.Where(p => p.Side == side && bands.ContainsKey(p.Id)).ToList();
            if (column.Count != 2)
            {
                continue; // un solo panel con ventanas: no hay nada que repartir
            }

            var (upper, lower) = bands[column[0].Id].Top <= bands[column[1].Id].Top ? (column[0], column[1]) : (column[1], column[0]);
            var (up, down) = (bands[upper.Id], bands[lower.Id]);
            int minBand = strip + StackSeparator.MinWindowHeight;
            int min = up.Top + minBand, max = down.Bottom - minBand;
            if (min >= max)
            {
                continue;
            }

            result.Add(new LayoutSeparator(
                $"stack:{display}:{side}", false, up.Bottom, Math.Max(up.Left, down.Left), Math.Min(up.Right, down.Right),
                min, max, upper.Name, lower.Name)
            {
                MoveTo = y =>
                {
                    y = Math.Clamp(y, min, max);
                    return new SplitColumn(upper.Id, y - up.Top, lower.Id, down.Bottom - y);
                },
                Reset = new SplitColumn(upper.Id, 1, lower.Id, 1),
                TotalStart = up.Top,
                TotalEnd = down.Bottom,
            });
        }
    }
}

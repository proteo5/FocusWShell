using FocusWShell.Core.Geometry;

namespace FocusWShell.Core.Layout;

/// <summary>
/// Cuánto sitio puede dar un panel a una ventana que se lleva a él, si fuera la única: para no ofrecer en
/// «Mover…» un panel donde no cabe. Cuenta con lo mismo que los motores: el foco cede hasta su piso, la otra
/// columna lo que le sobra y el panel con el que comparte columna, el alto que no necesita.
/// </summary>
public static class PanelRoom
{
    /// <summary>
    /// En el monitor principal. <c>null</c> si el tamaño no importa: el panel está en lista (la ventana se ve
    /// por su miniatura), su columna está apagada o no está en esta escena.
    /// </summary>
    /// <param name="moving">La ventana que se mueve: deja de contar donde está.</param>
    public static PixelSize? Of(SceneInput input, string panel, nint moving)
    {
        ArgumentNullException.ThrowIfNull(input);
        var all = new[] { input.Left, input.LeftLower, input.Right, input.RightLower }.OfType<PanelInput>().ToList();
        if (all.FirstOrDefault(p => p.Name == panel) is not { Template: not PanelTemplate.List } target)
        {
            return null;
        }

        bool left = target == input.Left || target == input.LeftLower;
        if (input.Focus == FocusPosition.FocusOnly || input.Focus == (left ? FocusPosition.WorkOnly : FocusPosition.ContextOnly))
        {
            return null;
        }

        PanelInput Rest(PanelInput p) => p with { Windows = p.Name == panel ? [] : Without(p.Windows, moving) };
        var rest = input with
        {
            Left = Rest(input.Left),
            LeftLower = input.LeftLower is { } ll ? Rest(ll) : null,
            Right = Rest(input.Right),
            RightLower = input.RightLower is { } rl ? Rest(rl) : null,
            Center = input.Center?.Handle == moving ? null : input.Center,
        };
        var result = SceneLayoutEngine.Compute(rest);
        var beside = new[] { rest.Left, rest.LeftLower, rest.Right, rest.RightLower }.OfType<PanelInput>()
            .Where(p => p.Side == target.Side && p.Name != panel);
        return new PixelSize(left ? result.LeftRoom : result.RightRoom, Height(target, beside, input.WorkArea, result.StripHeight, input.Gap));
    }

    /// <summary>En un monitor auxiliar. El panel puede no estar en <paramref name="input"/> (aún no tiene ventanas).</summary>
    public static PixelSize? Of(AuxInput input, PanelInput target, nint moving)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(target);
        if (target.Template == PanelTemplate.List)
        {
            return null;
        }

        var area = input.WorkArea;
        int inset = Math.Clamp(input.BarHeight, 0, area.Height / 2);
        if (target.Template == PanelTemplate.Fill)
        {
            return new PixelSize(area.Width, area.Height - (input.NoMaximize ? inset : 0));
        }

        var others = input.Panels.Where(p => p.Name != target.Name).Select(p => p with { Windows = Without(p.Windows, moving) }).ToList();
        var facing = PanelColumn.Build([.. others.Where(p => p.Side != target.Side)], area.Top, area.Bottom, inset, input.Gap, [], []);
        int taken = facing.HasVisible ? facing.RequiredWidth + input.Gap : 0;
        return new PixelSize(
            Math.Max(0, area.Width - (taken < area.Width ? taken : 0)),
            Height(target, others.Where(p => p.Side == target.Side), area, inset, input.Gap));
    }

    /// <summary>Por qué no cabe una ventana, para la UI, o <c>null</c> si cabe (o no se conoce su mínimo).</summary>
    public static string? WhyNot(PixelSize? min, PixelSize? room) =>
        min is not { } m || room is not { } r ? null
        : m.Width > r.Width ? Text.F(Strings.NoRoom_Width, m.Width, r.Width)
        : m.Height > r.Height ? Text.F(Strings.NoRoom_Height, m.Height, r.Height)
        : null;

    private static List<LayoutWindow> Without(IReadOnlyList<LayoutWindow> windows, nint moving) => [.. windows.Where(w => w.Handle != moving)];

    /// <summary>El alto que le queda bajo su franja, quitando lo que necesita el otro panel de su columna (como <see cref="PanelColumn"/>).</summary>
    private static int Height(PanelInput target, IEnumerable<PanelInput> beside, PixelRect area, int inset, int gap)
    {
        if (beside.FirstOrDefault(p => p.Windows.Count > 0 || p.Template == PanelTemplate.List) is not { } other)
        {
            return area.Height - inset;
        }

        static double Part(PanelInput p) => p.Height > 0 ? p.Height : 1;
        int share = (int)((area.Height - gap) * Part(target) / (Part(target) + Part(other)));
        int needed = inset + Math.Max(StackSeparator.MinWindowHeight, other.Windows.Count == 0 ? 0 : other.Windows.Max(w => w.MinSize?.Height ?? 0));
        return Math.Max(share, area.Height - gap - needed) - inset;
    }
}

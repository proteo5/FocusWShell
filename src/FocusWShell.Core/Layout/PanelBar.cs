using FocusWShell.Core.Geometry;

namespace FocusWShell.Core.Layout;

/// <summary>
/// La barra de un panel (o del foco) es una franja de su banda: arriba, como siempre, o abajo, junto a la barra
/// de tareas (ADR 0023). Las ventanas ocupan el resto.
/// </summary>
public static class PanelBar
{
    /// <summary>La franja de la barra.</summary>
    public static PixelRect Of(PixelRect band, int height, bool atBottom) =>
        atBottom ? band with { Top = band.Bottom - height } : band with { Bottom = band.Top + height };

    /// <summary>Lo que queda para las ventanas.</summary>
    public static PixelRect Rest(PixelRect band, int height, bool atBottom) =>
        atBottom ? band with { Bottom = band.Bottom - height } : band with { Top = band.Top + height };
}

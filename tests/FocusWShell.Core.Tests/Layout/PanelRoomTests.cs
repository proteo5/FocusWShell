using FocusWShell.Core.Domain;
using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;

namespace FocusWShell.Core.Tests.Layout;

/// <summary>Qué cabe en cada panel, para no ofrecer en «Mover…» uno donde la app no cabe.</summary>
public class PanelRoomTests
{
    private static readonly PixelRect Main = new(0, 0, 3440, 1392);

    // El segundo monitor del usuario: 1920 × 480, con franja de 28 px.
    private static readonly PixelRect Bar = new(234, 1440, 2154, 1920);

    private static LayoutWindow Win(int id, int minW = 0, int minH = 0) => new(id, "App " + id, new PixelSize(minW, minH));

    private static PanelInput Panel(string name, PanelSide side, double weight, params LayoutWindow[] windows) =>
        new(name, side, weight, PanelTemplate.Tiles, windows);

    private static SceneInput Scene(LayoutWindow[] context, LayoutWindow[] work, FocusPosition focus = FocusPosition.Center) =>
        new(Main, Panel("contexto", PanelSide.Left, 18, context), 54, Win(9, 602, 401), Panel("trabajo", PanelSide.Right, 28, work), PanelTopInset: 28)
        {
            Focus = focus,
        };

    private static AuxInput Aux(params PanelInput[] panels) => new("bar", Bar, panels, TopInset: 28);

    [Fact]
    public void SpotifyDoesNotFitInALowMonitorAndSaysWhy()
    {
        var target = Panel("mess1", PanelSide.Left, 1);
        var room = PanelRoom.Of(Aux(target, Panel("mess2", PanelSide.Right, 1, Win(2, 670, 401))), target, moving: 1);

        Assert.Equal(new PixelSize(1250, 452), room);
        Assert.Equal("pide 600 px de alto, hay 452", PanelRoom.WhyNot(new PixelSize(800, 600), room));
        Assert.Null(PanelRoom.WhyNot(new PixelSize(486, 393), room));
    }

    [Fact]
    public void AnUnknownMinimumNeverBlocksAPanel() => Assert.Null(PanelRoom.WhyNot(null, new PixelSize(10, 10)));

    [Fact]
    public void AFullPanelStillAcceptsWhatFitsAlone()
    {
        // GitHub Desktop con Edge y Spotify ya en Contexto: pasa a otra fila, pero cabe.
        var room = PanelRoom.Of(Scene([Win(1, 543, 155), Win(2, 800, 600)], [Win(4, 654, 81)]), "contexto", moving: 3);

        Assert.Null(PanelRoom.WhyNot(new PixelSize(962, 661), room));
    }

    [Fact]
    public void TheMovedWindowDoesNotCountWhereItWas()
    {
        // Enorme, viene de Trabajo: allí ya no necesita nada, así que Trabajo puede ceder hasta la mitad.
        var room = PanelRoom.Of(Scene([], [Win(1, 1200, 600)]), "contexto", moving: 1);

        Assert.Null(PanelRoom.WhyNot(new PixelSize(1200, 600), room));
    }

    [Fact]
    public void AListOrAPanelTurnedOffAcceptsEverything()
    {
        var scene = Scene([], []);

        Assert.Null(PanelRoom.Of(scene with { Left = scene.Left with { Template = PanelTemplate.List } }, "contexto", 1));
        Assert.Null(PanelRoom.Of(scene with { Focus = FocusPosition.WorkOnly }, "contexto", 1));
        Assert.NotNull(PanelRoom.Of(scene with { Focus = FocusPosition.WorkOnly }, "trabajo", 1));
    }

    [Fact]
    public void FillOffersTheWholeMonitor()
    {
        var target = Panel("mess1", PanelSide.Left, 1) with { Template = PanelTemplate.Fill };

        Assert.Equal(new PixelSize(1920, 480), PanelRoom.Of(Aux(), target, 1));
        Assert.Equal(new PixelSize(1920, 452), PanelRoom.Of(Aux() with { NoMaximize = true }, target, 1));
    }

    [Theory]
    [InlineData(FocusPosition.Center, false, false)]
    [InlineData(FocusPosition.Center, true, true)]
    [InlineData(FocusPosition.Left, false, false)]
    [InlineData(FocusPosition.Right, false, false)]
    [InlineData(FocusPosition.ContextOnly, false, false)]
    [InlineData(FocusPosition.WorkOnly, false, false)]
    public void WhatItSaysIsWhatTheEngineDoes(FocusPosition focus, bool leftShared, bool rightShared)
    {
        // Justo lo que dice que cabe, el motor lo coloca entero en el monitor; un píxel más, ya no, o echaría a
        // la del otro panel (por eso se le reserva lo que necesita).
        foreach (int otherMin in new[] { 0, 654, 1032, 1100 })
        {
            foreach (string panel in new[] { "contexto", "trabajo" })
            {
                bool left = panel == "contexto";
                var other = new[] { Win(5, otherMin, 81) };
                var scene = Scene(left ? [] : other, left ? other : [], focus);
                scene = scene with { Left = scene.Left with { OuterEdgeShared = leftShared }, Right = scene.Right with { OuterEdgeShared = rightShared } };
                if (PanelRoom.Of(scene, panel, 1) is not { } room)
                {
                    continue;
                }

                Assert.True(Placed(room.Width, room.Height, 1), $"{focus} {panel} {otherMin}: debería caber {room}");
                Assert.False(Placed(room.Width + 1, room.Height, 1, 5), $"{focus} {panel} {otherMin}: no debería caber más ancho que {room}");
                Assert.False(Placed(room.Width, room.Height + 1, 1), $"{focus} {panel} {otherMin}: no debería caber más alto que {room}");

                bool Placed(int w, int h, params nint[] windows)
                {
                    LayoutWindow[] mine = [Win(1, w, h)];
                    var result = SceneLayoutEngine.Compute(scene with
                    {
                        Left = left ? scene.Left with { Windows = mine } : scene.Left,
                        Right = left ? scene.Right : scene.Right with { Windows = mine },
                    });
                    return result.Targets.Where(t => windows.Contains(t.Handle))
                        .All(t => t.Kind == TargetKind.Visible && Main.Intersect(t.Rect) == t.Rect);
                }
            }
        }
    }

    [Fact]
    public void SharingAColumnItGetsTheHeightTheOtherDoesNotNeed()
    {
        var target = Panel("notas", PanelSide.Left, 18) with { Slot = PanelSlot.Lower };
        var scene = Scene([Win(1, 800, 600)], []) with { LeftLower = target };

        var room = PanelRoom.Of(scene, "notas", 2)!.Value;

        Assert.Equal(1392 - 28 - 600 - 28, room.Height);
        var placed = SceneLayoutEngine.Compute(scene with { LeftLower = target with { Windows = [Win(2, 500, room.Height)] } });
        Assert.All(placed.Targets.Where(t => t.Handle is 1 or 2), t => Assert.Equal(TargetKind.Visible, t.Kind));
    }
}

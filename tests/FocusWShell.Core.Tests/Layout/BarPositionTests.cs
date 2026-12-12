using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;

namespace FocusWShell.Core.Tests.Layout;

/// <summary>Las barras arriba, abajo u ocultas, y la barra del foco (ADR 0023).</summary>
public class BarPositionTests
{
    private const int Bar = 28;
    private static readonly PixelRect Area = new(0, 0, 3440, 1392);

    private static LayoutWindow Win(int handle) => new(handle, $"App {handle}", new PixelSize(200, 200));

    private static PanelInput Panel(string name, PanelSide side, PanelSlot slot, params LayoutWindow[] windows) =>
        new(name, side, 1, PanelTemplate.Stack, windows) { Slot = slot };

    private static SceneLayoutResult Scene(bool bottom, int bar = Bar, int focusBar = 0) => SceneLayoutEngine.Compute(
        new SceneInput(
            Area,
            Panel("contexto", PanelSide.Left, PanelSlot.Upper, Win(1)),
            2,
            Win(2),
            Panel("trabajo", PanelSide.Right, PanelSlot.Upper, Win(3)),
            BarHeight: bar)
        {
            BarAtBottom = bottom,
            FocusBarHeight = focusBar,
            LeftLower = Panel("notas", PanelSide.Left, PanelSlot.Lower, Win(4)),
        });

    private static PixelRect RectOf(SceneLayoutResult r, int handle) => r.Targets.Single(t => t.Handle == handle).Rect;

    [Fact]
    public void AtTheBottomTheWindowsReachTheTopOfTheScreen()
    {
        var r = Scene(bottom: true);

        Assert.Equal(0, RectOf(r, 3).Top);
        Assert.Equal(1392 - Bar, RectOf(r, 3).Bottom);
        Assert.Equal(RectOf(r, 2).Top, RectOf(r, 3).Top); // alineada con el foco
        Assert.Equal(1392, RectOf(r, 2).Bottom); // el foco, entero
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EachWindowAndItsBarFillItsBandExactly(bool bottom)
    {
        var r = Scene(bottom, focusBar: Bar);

        foreach (var (panel, handle) in new[] { ("contexto", 1), ("notas", 4), ("trabajo", 3) })
        {
            var bar = PanelBar.Of(r.Bands[panel], r.StripHeight, r.BarAtBottom);
            var window = RectOf(r, handle);
            Assert.Equal(Bar, bar.Height);
            Assert.True(bar.Intersect(window).IsEmpty);
            Assert.Equal(r.Bands[panel].Height, bar.Height + window.Height);
            Assert.Equal(bottom ? window.Bottom : window.Top, bottom ? bar.Top : bar.Bottom);
        }

        Assert.True(r.FocusBar.Intersect(RectOf(r, 2)).IsEmpty);
        Assert.Equal(1392, r.FocusBar.Height + RectOf(r, 2).Height);
        Assert.Equal(bottom ? 1392 - Bar : 0, r.FocusBar.Top);
    }

    [Fact]
    public void HiddenBarsLeaveTheWholeBandToTheWindows()
    {
        var r = Scene(bottom: false, bar: 0);

        Assert.Equal(0, r.StripHeight);
        Assert.Equal(r.Bands["contexto"], RectOf(r, 1));
        Assert.True(r.FocusBar.IsEmpty);
    }

    [Fact]
    public void OnAnotherMonitorTheBarAlsoGoesToTheBottom()
    {
        var area = new PixelRect(3440, 0, 5360, 1080);
        AuxInput Input(PanelTemplate template, bool noMaximize) =>
            new("aux", area, [new PanelInput("chat", PanelSide.Left, 1, template, [Win(1)])], BarHeight: Bar) { BarAtBottom = true, NoMaximize = noMaximize };

        var stack = AuxLayoutEngine.Compute(Input(PanelTemplate.Stack, false));
        var docked = AuxLayoutEngine.Compute(Input(PanelTemplate.Fill, true)); // comparte monitor con el deck

        Assert.Equal(area with { Bottom = 1080 - Bar }, stack.Targets[0].Rect);
        Assert.Equal(area with { Bottom = 1080 - Bar }, docked.Targets[0].Rect);
        Assert.True(stack.BarAtBottom && docked.BarAtBottom);
    }

    [Fact]
    public void DraggingTheUpperWindowsEdgeCountsTheBarUnderIt()
    {
        PixelRect upper = new(0, 0, 619, 696), lower = new(0, 696, 619, 1392);

        // La de arriba acaba sobre su barra; si baja 200, el límite baja 200.
        var fromAbove = StackSeparator.Detect(new(0, 0, 619, 696 - Bar), new(0, 0, 619, 896 - Bar), upper, lower, Bar, barAtBottom: true);
        // La de abajo empieza justo en el límite.
        var fromBelow = StackSeparator.Detect(new(0, 696, 619, 1392 - Bar), new(0, 500, 619, 1392 - Bar), upper, lower, Bar, barAtBottom: true);

        Assert.Equal((896, 496), fromAbove);
        Assert.Equal((500, 892), fromBelow);
    }
}

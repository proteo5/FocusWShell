using FocusWShell.Core.Domain;
using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;

namespace FocusWShell.Core.Tests.Layout;

/// <summary>Los tiradores de los separadores: dónde van y qué comando dejan al soltarlos.</summary>
public class LayoutSeparatorsTests
{
    private const string Aux = "HP";
    private static readonly (string, string, string) Names = ("Contexto", "Foco", "Trabajo");
    private static readonly ViewWeights Weights = new(18, 55, 27);

    private static SceneLayoutResult Principal(PixelRect left, PixelRect center, PixelRect right) =>
        new(left, center, right, new Dictionary<string, PanelTemplate>(), [], []);

    private static AuxLayoutResult AuxResult(Dictionary<string, PixelRect> columns, PanelTemplate template = PanelTemplate.Tiles) =>
        new(Aux, new PixelRect(1920, 0, 3840, 1080), columns, columns.Keys.ToDictionary(k => k, _ => template), [], []);

    private static readonly IReadOnlyList<Panel> Panels =
    [
        new(Workspace.ContextPanel, "Contexto", null, PanelSide.Left),
        new(Workspace.WorkPanel, "Trabajo", null, PanelSide.Right),
    ];

    private static IReadOnlyList<LayoutSeparator> Build(SceneLayoutResult main, IReadOnlyList<AuxLayoutResult>? aux = null, IReadOnlyList<Panel>? panels = null) =>
        LayoutSeparators.Build(main, aux ?? [], panels ?? Panels, FocusPosition.Center, Weights, Names);

    [Fact]
    public void TheMainScreenHasOneSeparatorBetweenEachPairOfColumns()
    {
        var seps = Build(Principal(new(0, 0, 500, 1000), new(500, 0, 1400, 1000), new(1400, 0, 1920, 1000)));

        Assert.Equal(2, seps.Count);
        Assert.All(seps, s => Assert.True(s.Vertical));
        Assert.Equal([500, 1400], seps.Select(s => s.Position));
        Assert.Equal(("Contexto", "Foco"), (seps[0].Before, seps[0].After));
        Assert.Equal((0, 1000), (seps[0].Start, seps[0].End));
    }

    [Fact]
    public void DroppingItSetsTheProportionsOfTheViewInPixels()
    {
        var sep = Build(Principal(new(0, 0, 500, 1000), new(500, 0, 1400, 1000), new(1400, 0, 1920, 1000)))[0];

        var command = Assert.IsType<SetProportions>(sep.MoveTo(600));

        Assert.Equal(FocusPosition.Center, command.View);
        Assert.Equal(new ViewWeights(600, 800, 520), command.Weights);
        Assert.Equal(new SetProportions(FocusPosition.Center, null), sep.Reset);
    }

    [Fact]
    public void NoColumnGetsNarrowerThanTheMinimum()
    {
        var sep = Build(Principal(new(0, 0, 500, 1000), new(500, 0, 1400, 1000), new(1400, 0, 1920, 1000)))[0];

        var command = Assert.IsType<SetProportions>(sep.MoveTo(5));

        Assert.Equal(LayoutSeparators.MinColumnWidth, command.Weights!.Left);
        Assert.Equal(LayoutSeparators.MinColumnWidth, sep.Min);
    }

    [Fact]
    public void AColumnThatIsOffHasNoSeparatorAndKeepsItsWeight()
    {
        var seps = Build(Principal(new PixelRect(0, 0, 0, 0), new(0, 0, 1400, 1000), new(1400, 0, 1920, 1000)));

        var sep = Assert.Single(seps);
        Assert.Equal(("Foco", "Trabajo"), (sep.Before, sep.After));
        var weights = Assert.IsType<SetProportions>(sep.MoveTo(1200)).Weights!;
        Assert.Equal(1200, weights.Center);
        Assert.Equal(720, weights.Right);

        // La izquierda conserva su parte respecto de las demás (18 de 55 + 27, en la escala de 1920 px).
        Assert.Equal(18 * 1920 / 82.0, weights.Left, 3);
    }

    [Fact]
    public void AnAuxiliaryMonitorWithTwoColumnsSplitsItsWidth()
    {
        var panels = Panels.Concat([new Panel("a", "Chat", Aux, PanelSide.Left), new Panel("b", "Logs", Aux, PanelSide.Right)]).ToList();
        var aux = AuxResult(new() { ["a"] = new(1920, 0, 2880, 1080), ["b"] = new(2880, 0, 3840, 1080) });

        var sep = Build(Principal(new PixelRect(0, 0, 0, 0), new(0, 0, 1920, 1000), new PixelRect(0, 0, 0, 0)), [aux], panels).Single(s => s.Key.StartsWith("aux", StringComparison.Ordinal));

        Assert.Equal(2880, sep.Position);
        Assert.Equal(("Chat", "Logs"), (sep.Before, sep.After));
        Assert.Equal(new SetColumnWidths(Aux, 1200, 720), sep.MoveTo(3120));
        Assert.Equal(new SetColumnWidths(Aux, 1, 1), sep.Reset);
        Assert.Equal(63, sep.PercentBefore(3120));
    }

    [Fact]
    public void AnAuxiliaryMonitorInFillHasNoColumnsToSplit()
    {
        var panels = Panels.Concat([new Panel("a", "Chat", Aux, PanelSide.Left), new Panel("b", "Logs", Aux, PanelSide.Right)]).ToList();
        var aux = AuxResult(new() { ["a"] = new(1920, 0, 2880, 1080), ["b"] = new(2880, 0, 3840, 1080) }, PanelTemplate.Fill);

        Assert.Empty(Build(Principal(new PixelRect(0, 0, 0, 0), new(0, 0, 1920, 1000), new PixelRect(0, 0, 0, 0)), [aux], panels));
    }

    [Fact]
    public void TwoStackedPanelsHaveAHorizontalSeparator()
    {
        var panels = Panels.Concat([new Panel("notas", "Notas", null, PanelSide.Left, PanelTemplate.Tiles, PanelSlot.Lower)]).ToList();
        var main = Principal(new(0, 0, 500, 1000), new(500, 0, 1920, 1000), new PixelRect(0, 0, 0, 0)) with
        {
            Bands = new Dictionary<string, PixelRect> { [Workspace.ContextPanel] = new(0, 0, 500, 600), ["notas"] = new(0, 600, 500, 1000) },
            StripHeight = 30,
        };

        var sep = Build(main, panels: panels).Single(s => !s.Vertical);

        Assert.Equal(600, sep.Position);
        Assert.Equal((0, 500), (sep.Start, sep.End));
        Assert.Equal(("Contexto", "Notas"), (sep.Before, sep.After));
        Assert.Equal(new SplitColumn(Workspace.ContextPanel, 500, "notas", 500), sep.MoveTo(500));
        Assert.Equal(30 + StackSeparator.MinWindowHeight, sep.Min);
    }

    [Fact]
    public void ASingleStackedPanelWithWindowsHasNoHorizontalSeparator()
    {
        var panels = Panels.Concat([new Panel("notas", "Notas", null, PanelSide.Left, PanelTemplate.Tiles, PanelSlot.Lower)]).ToList();
        var main = Principal(new(0, 0, 500, 1000), new(500, 0, 1920, 1000), new PixelRect(0, 0, 0, 0)) with
        {
            Bands = new Dictionary<string, PixelRect> { [Workspace.ContextPanel] = new(0, 0, 500, 1000) },
        };

        Assert.DoesNotContain(Build(main, panels: panels), s => !s.Vertical);
    }

    [Fact]
    public void SetColumnWidthsIsKeptByEveryPanelOfEachColumnOfThatMonitor()
    {
        var ws = new Workspace();
        ws.Execute(new CreatePanel(new Panel("a", "A", Aux, PanelSide.Left)));
        ws.Execute(new CreatePanel(new Panel("a2", "A2", Aux, PanelSide.Left, PanelTemplate.Tiles, PanelSlot.Lower)));
        ws.Execute(new CreatePanel(new Panel("b", "B", Aux, PanelSide.Right)));
        ws.Execute(new CreatePanel(new Panel("c", "C", "otro", PanelSide.Left)));

        var outcome = ws.Execute(new SetColumnWidths(Aux, 1200, 720));

        Assert.True(outcome.Accepted);
        Assert.Equal(1200, ws.Panels.Single(p => p.Id == "a").Width);
        Assert.Equal(1200, ws.Panels.Single(p => p.Id == "a2").Width);
        Assert.Equal(720, ws.Panels.Single(p => p.Id == "b").Width);
        Assert.Equal(1, ws.Panels.Single(p => p.Id == "c").Width);
        Assert.False(ws.Execute(new SetColumnWidths(Aux, 0, 1)).Accepted);
    }
}

/// <summary>Los botones −/+ del deck: ensanchan o angostan una columna a costa del foco.</summary>
public class NudgeTests
{
    [Fact]
    public void PlusWidensTheColumnByAShareOfTheVisibleWidthTakenFromTheFocus()
    {
        var w = new ViewWeights(20, 50, 30).Nudge(PanelSide.Left, 0.05, leftOn: true, rightOn: true);

        Assert.Equal(new ViewWeights(25, 45, 30), w);
        Assert.Equal(25, w.Share(PanelSide.Left, true, true));
    }

    [Fact]
    public void AColumnThatIsOffDoesNotCountInTheTotal()
    {
        var w = new ViewWeights(20, 60, 999).Nudge(PanelSide.Left, 0.05, leftOn: true, rightOn: false);

        Assert.Equal(24, w.Left);
        Assert.Equal(56, w.Center);
        Assert.Equal(999, w.Right);
    }

    [Fact]
    public void NeitherTheColumnNorTheFocusGoBelowTheirMinimum()
    {
        var narrow = new ViewWeights(10, 60, 30).Nudge(PanelSide.Left, -0.05, true, true);
        var wide = new ViewWeights(40, 28, 32).Nudge(PanelSide.Right, 0.05, true, true);

        Assert.Equal(8, narrow.Left, 6);
        Assert.Equal(25, wide.Center, 6);
        Assert.Equal(35, wide.Right, 6);
    }
}

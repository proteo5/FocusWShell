using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;
using FocusWShell.Core.Windows;

namespace FocusWShell.Core.Tests.Layout;

public class MinSizeCatalogTests
{
    [Fact]
    public void LearnsWidthWhenAppIsWiderThanRequested()
    {
        var catalog = new MinSizeCatalog();

        bool learned = catalog.Observe("slack.exe", new PixelSize(619, 696), new PixelSize(670, 696), 96);

        Assert.True(learned);
        Assert.Equal(new PixelSize(670, 0), catalog.Get("slack.exe", 96));
    }

    [Fact]
    public void ExactPlacementTeachesNothing()
    {
        var catalog = new MinSizeCatalog();

        Assert.False(catalog.Observe("msedge.exe", new PixelSize(1892, 1392), new PixelSize(1893, 1392), 96));
        Assert.Null(catalog.Get("msedge.exe", 96));
    }

    [Fact]
    public void KeepsLargestObservationPerDimension()
    {
        var catalog = new MinSizeCatalog();
        catalog.Observe("githubdesktop.exe", new PixelSize(929, 464), new PixelSize(962, 661), 96);

        bool learned = catalog.Observe("githubdesktop.exe", new PixelSize(500, 1000), new PixelSize(950, 1000), 96);

        Assert.False(learned);
        Assert.Equal(new PixelSize(962, 661), catalog.Get("githubdesktop.exe", 96));
    }

    [Fact]
    public void ScalesBetweenDpis()
    {
        var catalog = new MinSizeCatalog();
        catalog.Observe("slack.exe", new PixelSize(600, 700), new PixelSize(1005, 700), 144); // 150 %

        Assert.Equal(new PixelSize(670, 0), catalog.Get("slack.exe", 96));
        Assert.Equal(new PixelSize(1005, 0), catalog.Get("slack.exe", 144));
    }

    [Fact]
    public void AWindowThatDidNotReactTeachesNothing()
    {
        // Ocupada, se quedó con el alto que tenía: eso no es su mínimo.
        var catalog = new MinSizeCatalog();

        Assert.False(catalog.Observe("msedge.exe", new PixelSize(772, 682), new PixelSize(772, 1364), 96, before: new PixelSize(772, 1364)));
        Assert.Null(catalog.Get("msedge.exe", 96));
    }

    [Fact]
    public void WhatTheWindowDeclaresReplacesAFalseLearnedMinimum()
    {
        var catalog = new MinSizeCatalog();
        catalog.Entries["msedge.exe"] = new PixelSize(543, 1364);

        var min = catalog.Resolve("msedge.exe", new PixelSize(557, 162), new PixelSize(14, 7), 96);

        Assert.Equal(new PixelSize(543, 155), min);
        Assert.Equal(min, catalog.Entries["msedge.exe"]);
    }

    [Fact]
    public void MinimizedItKeepsTheVisibleMinimumAlreadyKnown()
    {
        // Minimizada no se pueden medir sus bordes: sin esto, el panel cambiaría 14 px al ocultarla.
        var catalog = new MinSizeCatalog();
        catalog.Entries["githubdesktop.exe"] = new PixelSize(962, 661);

        Assert.Equal(new PixelSize(962, 661), catalog.Resolve("githubdesktop.exe", new PixelSize(976, 668), null, 96));
        Assert.Equal(new PixelSize(800, 600), catalog.Resolve("spotify.exe", new PixelSize(800, 600), null, 96));
    }

    [Fact]
    public void ADimensionItDoesNotDeclareUsesWhatWasLearned()
    {
        var catalog = new MinSizeCatalog();
        catalog.Entries["calc.exe"] = new PixelSize(0, 501);

        Assert.Equal(new PixelSize(320, 501), catalog.Resolve("calc.exe", new PixelSize(320, 0), default(PixelSize), 96));
    }

    [Fact]
    public void AnAppThatImposesMoreThanItDeclaresKeepsItForTheSession()
    {
        var catalog = new MinSizeCatalog();
        catalog.Observe("app.exe", new PixelSize(500, 400), new PixelSize(700, 400), 96, before: new PixelSize(900, 400));

        Assert.Equal(new PixelSize(700, 300), catalog.Resolve("app.exe", new PixelSize(300, 300), default(PixelSize), 96));
    }

    [Fact]
    public void SeeingItSmallerDisprovesItsMinimum()
    {
        var catalog = new MinSizeCatalog();
        catalog.Observe("ssms.exe", new PixelSize(900, 1000), new PixelSize(900, 2084), 96);

        Assert.True(catalog.Disprove("ssms.exe", new PixelSize(900, 1000), 96));
        Assert.Equal(new PixelSize(0, 1000), catalog.Get("ssms.exe", 96));
        Assert.False(catalog.Disprove("ssms.exe", new PixelSize(900, 1200), 96));
    }

    [Fact]
    public void ADeclaredMinimumScalesWithTheDpiOfItsWindow()
    {
        var catalog = new MinSizeCatalog();

        Assert.Equal(new PixelSize(800, 600), catalog.Resolve("spotify.exe", new PixelSize(1200, 900), default(PixelSize), 144));
        Assert.Equal(new PixelSize(1200, 900), catalog.Get("spotify.exe", 144));
    }

    [Fact]
    public void KeyPrefersAppUserModelId()
    {
        var w = new WindowSnapshot { Handle = 1, Title = "t", ClassName = "c", ProcessId = 1, ProcessName = "Chrome.exe" };

        Assert.Equal("chrome.exe", MinSizeCatalog.KeyFor(w));
        Assert.Equal("Chrome.UserData.Profile1", MinSizeCatalog.KeyFor(w with { AppUserModelId = "Chrome.UserData.Profile1" }));
    }
}

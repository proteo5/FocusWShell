using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FocusWShell.Core.Domain;
using FocusWShell.Core.Geometry;
using FocusWShell.Core.Layout;

namespace FocusWShell.App;

/// <summary>
/// "FocusWShell.exe --bars-preview &lt;carpeta&gt; [es|en]": un escritorio de ejemplo con las barras arriba y abajo
/// (ADR 0023), sin tocar ninguna ventana. Las apps son rectángulos; las barras, las de verdad.
/// </summary>
internal static class BarsPreview
{
    private const int Width = 1900, Height = 620, Bar = ShellController.StripHeight;

    public static void Run(string folder, string? language)
    {
        if (language is not null)
        {
            Localization.Apply(language);
        }

        Directory.CreateDirectory(folder);
        var menus = new BarMenus(new ShellController(), new BarActions(_ => { }, (_, _) => { }, _ => Task.CompletedTask, (_, _) => { }, () => { }));
        foreach (bool bottom in new[] { false, true })
        {
            Render(Path.Combine(folder, bottom ? "barras-abajo.png" : "barras-arriba.png"), bottom, menus);
        }
    }

    private static void Render(string path, bool bottom, BarMenus menus)
    {
        string T(string spanish, string english) => App.SampleInSpanish ? spanish : english;
        var desk = new PixelRect(0, 0, Width, Height);
        PixelRect left = desk with { Right = 420 }, focus = desk with { Left = 420, Right = 1380 }, right = desk with { Left = 1380 };
        PixelRect upper = left with { Bottom = 310 }, lower = left with { Top = 310 };
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            void FakeApp(PixelRect band, string name, Color color)
            {
                var r = PanelBar.Rest(band, Bar, bottom);
                var rect = new Rect(r.Left, r.Top, r.Width, r.Height);
                dc.DrawRectangle(new SolidColorBrush(color), new Pen(Brushes.Gray, 1), rect);
                dc.DrawRectangle(new SolidColorBrush(Color.Multiply(color, 0.85f)), null, new Rect(r.Left, r.Top, r.Width, 30));
                dc.DrawText(new FormattedText(name, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 13, Brushes.Black, 1), new Point(r.Left + 10, r.Top + 6));
            }

            void Draw(Window window, PixelRect band)
            {
                var r = PanelBar.Of(band, Bar, bottom);
                window.Width = r.Width;
                window.Height = r.Height;
                window.UpdateLayout();
                var bitmap = new RenderTargetBitmap(r.Width, r.Height, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render((Visual)window.Content);
                dc.DrawRectangle(BarStyle.Background, null, new Rect(r.Left, r.Top, r.Width, r.Height));
                dc.DrawImage(bitmap, new Rect(r.Left, r.Top, r.Width, r.Height));
                window.Close();
            }

            // Fuera de la pantalla: las ventanas tienen que mostrarse para poder dibujarlas.
            PixelRect Off(PixelRect band) => PixelRect.FromSize(-20000, -20000, band.Width, Bar);
            void Panel(PixelRect band, string name, PanelTemplate template, TilePages? pages, params StripTab[] tabs)
            {
                var strip = new PanelStrip(name, name, Off(band), 96, tabs) { AtBottom = bottom, Template = template, Pages = pages };
                var window = new PanelStripWindow(strip, menus);
                window.Update(strip);
                Draw(window, band);
            }

            FakeApp(upper, T("Correo", "Mail"), Color.FromRgb(0xDD, 0xE7, 0xF5));
            FakeApp(lower, T("Notas", "Notes"), Color.FromRgb(0xF5, 0xEC, 0xD5));
            FakeApp(focus, T("Informe trimestral", "Quarterly report"), Color.FromRgb(0xFF, 0xFF, 0xFF));
            FakeApp(right, "Terminal", Color.FromRgb(0xDC, 0xEF, 0xE0));
            Panel(upper, T("Contexto", "Context"), PanelTemplate.Stack, null, new(1, T("Correo", "Mail"), TabState.Active), new(2, "Chat", TabState.Hidden));
            Panel(lower, T("Notas", "Notes"), PanelTemplate.Stack, null, new(3, T("Notas", "Notes"), TabState.Active), new(4, T("Agenda", "Calendar"), TabState.Parked));
            Panel(right, T("Trabajo", "Work"), PanelTemplate.Tiles, new TilePages(0, 1, 3), new(5, "Terminal", TabState.Active), new(6, T("Editor", "Editor"), TabState.InCenter));
            var view = new FocusBarView(Off(focus), 96, 6, T("Informe trimestral", "Quarterly report"), T("Trabajo", "Work"), null)
            {
                AtBottom = bottom,
                HasPrevious = true,
                View = FocusPosition.Center,
                LeftName = T("Contexto", "Context"),
                RightName = T("Trabajo", "Work"),
            };
            var bar = new FocusBarWindow(view, menus);
            bar.Update(view);
            Draw(bar, focus);
        }

        var image = new RenderTargetBitmap(Width, Height, 96, 96, PixelFormats.Pbgra32);
        image.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var file = File.Create(path);
        encoder.Save(file);
    }
}

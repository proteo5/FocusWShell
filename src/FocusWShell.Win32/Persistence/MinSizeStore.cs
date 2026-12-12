using System.Text.Json;
using FocusWShell.Core.Layout;

namespace FocusWShell.Win32.Persistence;

/// <summary>Persiste el catálogo de tamaños mínimos y recuerda, mientras dure la sesión, lo que contestó cada ventana.</summary>
public sealed class MinSizeStore(string filePath)
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary><c>%LOCALAPPDATA%\FocusWShell\min-sizes.json</c>, compartido por la app y el probe.</summary>
    public static string DefaultPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FocusWShell",
        "min-sizes.json");

    public string FilePath { get; } = filePath;

    private readonly Dictionary<string, Core.Geometry.PixelSize> _enforced = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Lo último que declaró cada ventana, por si la próxima vez está ocupada y no contesta.</summary>
    internal Dictionary<nint, Core.Geometry.PixelSize> Declared { get; } = [];

    public MinSizeCatalog Load()
    {
        var catalog = new MinSizeCatalog { Version = MinSizeCatalog.CurrentVersion, Enforced = _enforced };
        if (!File.Exists(FilePath))
        {
            return catalog;
        }

        var loaded = JsonSerializer.Deserialize<MinSizeCatalog>(File.ReadAllText(FilePath), Options);
        if (loaded is null || loaded.Version < MinSizeCatalog.CurrentVersion)
        {
            return catalog; // aprendido con las reglas de antes: se vuelve a empezar
        }

        foreach (var (key, size) in loaded.Entries)
        {
            catalog.Entries[key] = size;
        }

        return catalog;
    }

    public void Save(MinSizeCatalog catalog)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        var temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(catalog, Options));
        File.Move(temp, FilePath, overwrite: true);
    }
}

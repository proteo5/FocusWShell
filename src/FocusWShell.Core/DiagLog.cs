using System.Globalization;

namespace FocusWShell.Core;

/// <summary>
/// Registro de diagnóstico en <c>%LOCALAPPDATA%\FocusWShell\diag.log</c>: quién cambió el foco (un gesto de
/// Windows o el deck por la red) y cuándo se reinició el deck por la red. Sirve para explicar un cambio que el
/// usuario no hizo. Nunca falla; al pasar de 1 MB se guarda como <c>diag.old.log</c> y se empieza otro.
/// </summary>
public static class DiagLog
{
    private const long MaxBytes = 1024 * 1024;
    private static readonly Lock Gate = new();

    /// <summary>Dónde escribe; en las pruebas, otro sitio (o <c>null</c> para no escribir).</summary>
    public static string? Path { get; set; } = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FocusWShell", "diag.log");

    public static void Write(string area, string text)
    {
        if (Path is not { } path)
        {
            return;
        }

        try
        {
            lock (Gate)
            {
                var file = new FileInfo(path);
                if (file.Exists && file.Length > MaxBytes)
                {
                    File.Move(path, System.IO.Path.ChangeExtension(path, ".old.log"), overwrite: true);
                }

                File.AppendAllText(path, string.Create(CultureInfo.InvariantCulture, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {area}: {text}{Environment.NewLine}"));
            }
        }
#pragma warning disable CA1031 // Registrar nunca debe provocar un error.
        catch (Exception)
#pragma warning restore CA1031
        {
        }
    }
}

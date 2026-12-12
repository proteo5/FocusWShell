# Desarrollo

Cómo compilar FocusWShell, instalar una copia de uso diario mientras se desarrolla y publicar una versión. La documentación de ingeniería está en el [índice de docs](README.md); el manual de uso, en el [sitio](https://proteo5.github.io/FocusWShell/) (fuente en `site/`).

## Compilar y ejecutar

Hace falta el SDK de .NET 10 en Windows.

```powershell
dotnet run --project src/FocusWShell.App
dotnet test FocusWShell.slnx
```

`TreatWarningsAsErrors` está activado: una advertencia del analizador rompe la compilación.

## Copia de uso diario

Para usar FocusWShell mientras se sigue desarrollando, se instala una copia estable fuera del repositorio:

```powershell
powershell -File build\instalar.ps1 -Abrir
```

- Se instala en `%LOCALAPPDATA%\Programs\FocusWShell`.
- Al volver a ejecutarlo, actualiza la copia: cierra la que esté abierta devolviendo las ventanas a su sitio, y la vuelve a abrir.
- La abre a través del Explorador: si el script corre desde una app empaquetada (como la terminal de Claude Desktop), FocusWShell heredaría su contenedor y su configuración quedaría en la carpeta privada del paquete.
- En la bandeja, **Iniciar con Windows** hace que se abra al iniciar sesión.
- `FocusWShell.exe --salir` cierra la instancia abierta como lo haría **Salir**.

## Textos de la interfaz

Están en `Strings.resx` (español) y `Strings.en.resx` (inglés), en `FocusWShell.App` y en `FocusWShell.Core`. Para añadir uno en los dos idiomas:

```powershell
powershell -File build\textos.ps1 -Clave Deck_Hola -Es "Hola, {0}" -En "Hello, {0}"
```

## Vista previa del deck

Dibuja el deck con datos de ejemplo en sus tres tamaños y en cada modo, sin tocar ventanas:

```powershell
FocusWShell.exe --deck-preview <carpeta> [es|en]
```

Las capturas del README y del manual (`site/assets/img/`) salen de aquí. Los datos de ejemplo son inventados y salen en el idioma pedido. Dibuja el deck con todos los monitores a la vez (ADR 0020); con `--pestanas`, como antes, con una pestaña por monitor; con `--apilado`, sólo los casos que deciden ese diseño (dos y tres monitores, muchas apps, mover, páginas).

## Vista previa de la ventana principal

Dibuja cada sección de la ventana principal a un PNG, fuera de pantalla, en el idioma y el tema pedidos:

```powershell
FocusWShell.exe --main-preview <carpeta> [es|en] [dark|light] [sample]
```

Usa los paneles, las apps y las ventanas **de verdad** (sin mover nada). Con `sample`, los paneles (Contexto, Trabajo y uno en el primer monitor auxiliar) y la lista de Ventanas son de ejemplo, en el idioma pedido, y no se guarda nada: así salen las capturas del manual (`site/assets/img/<idioma>/main-*.png`, en oscuro). La sección Apps sigue mostrando las apps reales: no se publica. Corriendo desde la terminal de Claude Desktop, lee la configuración del contenedor del paquete, no la tuya.

Los diagramas del manual (`concept.svg`, `swap.svg`) son SVG hechos a mano, uno por idioma.

## Publicar una versión

1. Sube `<Version>` en `Directory.Build.props` y `version` en `site/_config.yml`, y el nombre del zip en los README y en el manual (`install.md`, `instalar.md`). Haz commit: un release se hace desde un commit, sin cambios pendientes.
2. Genera el paquete:

   ```powershell
   powershell -File build\release.ps1
   ```

   Deja en `artifacts\` el zip autocontenido para win-x64 (no necesita .NET instalado) y su SHA-256. El zip lleva la app, `install.cmd`/`install.ps1`, `uninstall.ps1` y un `README.txt` en inglés y español; las plantillas están en `build\paquete\`.
3. Escribe sus notas en `.github/release-notes/v<versión>.md` (inglés y español) y añade la versión a `CHANGELOG.md`.
4. Crea el release en GitHub con una etiqueta `v<versión>` y esas notas, adjunta el zip y su `.sha256`, y márcalo como *prerelease* mientras sea alfa o beta. Con `gh`:

   ```powershell
   gh release create v<versión> artifacts\FocusWShell-<versión>-win-x64.zip artifacts\FocusWShell-<versión>-win-x64.zip.sha256 --prerelease --title "FocusWShell <versión>" --notes-file .github\release-notes\v<versión>.md
   ```

## Diagnóstico

- `tools/FocusWShell.Probe` (`focus-probe`) es la consola de diagnóstico de los spikes.
- Los errores no controlados quedan en `%LOCALAPPDATA%\FocusWShell\errors.log`.
- Los gestos que llevan una app al foco, los comandos y conexiones del deck por la red y los mínimos aprendidos, en `diag.log`, al lado (`DiagLog`, 1 MB como mucho). Nunca títulos de ventanas ni de páginas: el manual lo promete.

## Principios

- Convive con Explorer y la barra de tareas; no reemplaza el shell.
- Las apps siguen siendo ventanas normales de Windows; el gestor no las incrusta.
- Siempre hay salida: un atajo global devuelve todas las ventanas a como estaban, incluso después de una caída.
- No pide permisos de administrador, no se conecta a la red y no envía telemetría.

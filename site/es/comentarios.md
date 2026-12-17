---
layout: default
lang: es
ref: feedback
title: Comentarios y privacidad
permalink: /es/comentarios/
---

# Comentarios y privacidad

## Reportar un problema

Abre un issue en [github.com/proteo5/FocusWShell/issues](https://github.com/proteo5/FocusWShell/issues). Ayuda mucho incluir:

- **La versión:** la primera línea del menú de la bandeja o General → Acerca de, por ejemplo *FocusWShell 0.10.0-alpha*.
- **Tus monitores:** cuántos, cuál es el principal, su resolución y su escala (Configuración → Sistema → Pantalla).
- **Qué hiciste y qué pasó,** paso a paso.
- **`errors.log`,** si existe, en `%LOCALAPPDATA%\FocusWShell`. Si una app se fue al foco sola o el deck en la red se desconecta, `diag.log`, en la misma carpeta, también ayuda. Revísalo antes de adjuntarlo: tiene nombres de apps, y los nombres y direcciones locales de tus dispositivos emparejados.

Si tus ventanas acaban en un lugar raro, <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Mayús</kbd>+<kbd>Retroceso</kbd> las devuelve todas.

Puedes escribir en español o en inglés.

## Ideas

Las ideas son igual de bienvenidas, en el mismo lugar. Lo que más ayuda es saber qué intentabas hacer y en qué te estorbó FocusWShell.

## Privacidad

- FocusWShell funciona **sólo en tu PC**. No se conecta a internet, no tiene cuenta y no envía telemetría. La única excepción la eliges tú: con el [deck en la red]({{ '/es/deck-red/' | relative_url }}) prendido, escucha en tu red local para los dispositivos que emparejaste.
- Lee los títulos de las ventanas y los nombres de las apps para mostrarlos en el deck y reconocer tus apps.
- Los títulos de las pestañas de los navegadores se leen sólo mientras la lista de *Páginas* está a la vista, y nunca se guardan.
- Todo lo que recuerda está en `%LOCALAPPDATA%\FocusWShell`, en archivos normales que puedes leer o borrar. `diag.log` (1 MB como mucho) anota cuándo una app va al foco desde la barra de tareas, Alt+Tab o la vista de tareas, lo que se toca en el deck en la red, sus conexiones y el tamaño mínimo de algunas apps. Tiene nombres de apps, no títulos de ventanas, y nunca se envía a ningún sitio.

FocusWShell es código abierto con la [licencia Apache 2.0](https://github.com/proteo5/FocusWShell/blob/main/LICENSE).

---
layout: default
lang: es
ref: main-window
title: Ventana principal y ajustes
permalink: /es/ventana-principal/
---

# Ventana principal y ajustes

En la ventana principal configuras FocusWShell y ves cómo está todo; el deck es para moverte entre apps durante el día. Ábrela con doble clic en el icono de la bandeja o con **Abrir FocusWShell** en su menú. Cerrarla no detiene FocusWShell: sigue funcionando en la bandeja.

Tiene el aspecto de Windows 11, en tema oscuro o claro, con sus secciones a la izquierda. ¿Empiezas con FocusWShell? [Primeros pasos]({{ '/es/primeros-pasos/' | relative_url }}) la recorre paso a paso.

![La ventana principal, Inicio]({{ '/assets/img/es/main-home.png' | relative_url }})

## Inicio

- **Tus monitores:** un mapa de cada monitor. El principal muestra sus columnas de paneles en el orden y el ancho de la disposición actual, y la app del foco; los demás, sus paneles. Cada panel dice cuántas apps tiene.
- **Disposición del principal:** los mismos interruptores de columnas que el deck, los anchos actuales y **Restablecer ancho**.
- **Acciones rápidas:** abrir el deck, volver a la anterior, foco al panel, liberar todas, reordenar todas.
- Un recordatorio del atajo de emergencia.

## Ventanas

Todas las ventanas que FocusWShell puede organizar, con el icono de su app, su título y su estado. **Elige un panel y se aplica al momento**: *libre*, *al foco* o cualquier panel. Un panel donde la app no cabe, ni estando sola, sale atenuado y dice por qué, como en **Mover…** del deck. Las demás acciones están en **…**, al final de la fila, o en el clic derecho:

- al foco, o pantalla completa en un monitor;
- minimizar o restaurar, reacomodar, liberarla;
- cómo se trata su tamaño (hay apps de tamaño fijo);
- excluir su app o su tipo de ventana.

También aparecen las ventanas que no se pueden organizar, con el motivo: por ejemplo, las apps que se ejecutan como administrador.

![La sección Ventanas]({{ '/assets/img/es/main-windows.png' | relative_url }})

Los botones de arriba: **Actualizar lista**, **Volver a la anterior**, **Foco al panel** y **Liberar todas**.

## Paneles

Crea, renombra, mueve y borra paneles. Cada uno tiene un sitio (monitor, a la izquierda o a la derecha del foco en el principal, arriba o abajo, hasta dos por columna) y una presentación. Los paneles de los otros monitores pueden ser de *Pantalla completa*.

![La sección Paneles]({{ '/assets/img/es/main-panels.png' | relative_url }})

- **Crear:** escribe un nombre en la última fila, elige su sitio y pulsa **Crear panel**.
- **Renombrar:** escribe el nombre nuevo y haz clic en otro lado.
- **Mover:** elige otro sitio. Un sitio ocupado muestra entre paréntesis el panel que lo tiene.
- **Borrar:** sus ventanas quedan libres, donde están.

## Barras

![La ventana principal, Barras]({{ '/assets/img/es/main-bars.png' | relative_url }})

- **Barras de los paneles:** arriba, abajo (junto a la barra de tareas) u ocultas.
- **Barra del foco:** una barra para la app del foco. Apagada de fábrica.

Se aplican al momento, en todos los monitores. También se llega desde una barra: clic derecho y **Ajustes de las barras…**. Lo que hacen las barras está en [Barras de los paneles]({{ '/es/conceptos/' | relative_url }}#barras-de-los-paneles).

## Apps

Todas las apps que FocusWShell ha visto, con su icono. Cambia cómo se muestra su nombre, ábrela en un panel, ocúltala del deck u olvídala.

## Atajos y gestos

Los atajos en uso, y **Cambiar atajos…** para poner otros. En *Gestos de Windows*, elige si Alt+Tab, la Vista de tareas, la barra de tareas o un clic llevan al foco la ventana de un panel. Ver [Atajos]({{ '/es/atajos/' | relative_url }}).

![La sección Atajos y gestos]({{ '/assets/img/es/main-shortcuts.png' | relative_url }})

## Escenas

Aplica, borra y guarda escenas: qué apps están en cada panel y en el foco. También se aplican con <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Mayús</kbd>+<kbd>1</kbd>…<kbd>9</kbd>. Ver [Guardar tu configuración como escena]({{ '/es/guias/#escenas' | relative_url }}).

## Actividad

Cuánto pasa cada app **en el foco** (a la vista, en el centro) y **en uso** (la que recibe el teclado y el ratón). **En paralelo** es el tiempo con el foco en una app y el uso en otra: por ejemplo, un documento a la vista mientras escribes en el chat.

Está apagada hasta que prendas **Medir la actividad**. Se guarda sólo en este equipo, sin títulos de ventanas, durante 90 días; **Borrar historial** lo borra todo. El tiempo deja de contar tras 3 minutos sin tocar el teclado ni el ratón, y al bloquear o suspender.

Para cada día: el tiempo activo, el tiempo en paralelo, cuántas veces llevaste una app al foco y la racha más larga con la misma app en el foco. Debajo, cada app con una barra azul (en el foco) y una verde (en uso).

**Medir también los sitios** agrega, debajo de Chrome y Edge, el tiempo de cada sitio (github.com); toca **▸ N sitios** para mostrarlos u ocultarlos. Sólo se guarda el sitio, nunca la página ni su título. Las ventanas privadas (incógnito, InPrivate) cuentan como **Navegación privada**, sin sitio, y lo que escribes en la barra de direcciones no se lee.

## Deck en la red

Sirve el deck en tu red local y empareja tablets o teléfonos con un código QR, para usar el deck sin Apollo. Ver [Deck en la red]({{ '/es/deck-red/' | relative_url }}).

## Excluidas

Apps que FocusWShell nunca debe tocar, por ejecutable, AUMID o clase de ventana. Ver [Dejar una app fuera de FocusWShell]({{ '/es/guias/#excluir' | relative_url }}).

## General

![La ventana principal, General]({{ '/assets/img/es/main-general.png' | relative_url }})

- **Idioma:** automático (el de Windows), inglés o español. Se aplica al reiniciar FocusWShell.
- **Tema:** automático (sigue a Windows), claro u oscuro. Se aplica al momento. El deck mantiene su propio aspecto.
- **Iniciar con Windows**, **Mantener la pantalla encendida** y **Deck: todos los monitores a la vez** (prendido: todos los monitores en el deck, uno arriba del otro; apagado: una pestaña por monitor).
- **Acerca de:** la versión y la compilación, enlaces a este manual, a las versiones, a reportar un problema, al código fuente y a la carpeta de configuración, la licencia y los componentes de código abierto que usa.

## Menú de la bandeja

- La versión, en la primera línea: menciónala cuando reportes un problema.
- **Abrir FocusWShell**, **Deck**.
- **Mantener la pantalla encendida.**
- **Liberar todas.**
- **Iniciar con Windows.**
- **Salir (devuelve las ventanas).**

## Avisos

Lo que acaba de pasar (o lo que no se pudo hacer) aparece en una franja arriba de la ventana, y se va sola.

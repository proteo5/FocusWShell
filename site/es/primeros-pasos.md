---
layout: default
lang: es
ref: first-steps
title: Primeros pasos
permalink: /es/primeros-pasos/
---

# Primeros pasos

FocusWShell cambia la forma de moverte entre ventanas, así que el primer día se siente distinto. Esta guía lo configura paso a paso en unos diez minutos. **Nada se mueve hasta que tú lo dices:** al principio todas las ventanas están *libres* y se quedan donde están.

Si aún no la leíste, [Cómo funciona]({{ '/es/conceptos/' | relative_url }}) explica la idea en un dibujo.

> **La salida, antes que nada.** <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Mayús</kbd>+<kbd>Retroceso</kbd> devuelve todas las ventanas a su sitio, en cualquier momento. **Salir**, en el menú de la bandeja, hace lo mismo y cierra FocusWShell. No puedes romper nada.

## Paso 1. Abre la ventana principal

Después de instalarlo, FocusWShell vive en la bandeja, junto al reloj (búscalo bajo **^** si no lo ves).

1. Haz **doble clic** en el icono de FocusWShell, o clic derecho y **Abrir FocusWShell**.
2. La ventana principal se abre en **Inicio**.

![La ventana principal, Inicio: un mapa de tus monitores, la disposición del principal y las acciones rápidas]({{ '/assets/img/es/main-home.png' | relative_url }})

**Tus monitores** es un mapa de tus pantallas. La zona azul es el **foco**, donde va la app en la que trabajas. Las grises son **paneles**: *Contexto* a la izquierda y *Trabajo* a la derecha de tu monitor principal. Los otros monitores aún no tienen paneles.

Cerrar esta ventana no detiene FocusWShell: sigue funcionando en la bandeja.

## Paso 2. Decide qué va dónde

Antes de mover nada, piensa en tus apps en tres grupos:

| Grupo | Apps típicas | Dónde |
| --- | --- | --- |
| En lo que trabajas | Tu editor, un documento, un diseño | El **foco**, una a la vez |
| Lo que miras de reojo | Chat, correo, calendario, música | El panel **Contexto** |
| Con lo que trabajas | Navegador, notas, terminal, explorador de archivos | El panel **Trabajo** |
| Todo lo demás | Configuración, una calculadora rápida, ventanas emergentes | Déjalo **libre** |

Puedes renombrar los paneles o crear más después. Está bien empezar sólo con dos o tres apps.

## Paso 3. Pon tus ventanas en paneles

1. En la ventana principal, abre **Ventanas**, a la izquierda.
2. Busca una ventana en la lista, por ejemplo tu chat.
3. En su columna **Panel**, elige **Contexto**. Se mueve al momento.
4. Repite con las demás: un navegador a **Trabajo**, tu correo a **Contexto**, y así.

![La sección Ventanas: cada ventana, su estado y su panel]({{ '/assets/img/es/main-windows.png' | relative_url }})

La columna **Estado** dice qué hace FocusWShell con cada ventana. Para soltar una ventana, elige **— libre**: vuelve a donde estaba.

El botón **…** al final de cada fila (o el clic derecho) tiene lo demás: llevarla al foco o a pantalla completa, minimizarla, liberarla, o excluir su app para que FocusWShell no la vuelva a tocar.

## Paso 4. Lleva una app al foco

Es lo que harás todo el día. Cualquiera de estas lleva una app de su panel al foco:

- **Alt+Tab** hasta ella, como siempre, o clic en la **barra de tareas**.
- En **Ventanas**, elige **Al foco** en su columna Panel.
- En el deck (paso 7), tócala.

La app que estaba en el foco **vuelve a su panel**: nada se pierde debajo de otras ventanas.

![Tocas Correo: va al foco, y el Editor vuelve a su panel]({{ '/assets/img/es/swap.svg' | relative_url }})

Para volver, usa **Volver a la anterior** (en **Inicio** o en el deck) o <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Mayús</kbd>+<kbd>←</kbd>. Otra vez, y regresas.

## Paso 5. Elige la disposición de tu monitor principal

En **Inicio**, en **Disposición del principal**, prende o apaga las columnas **Contexto** y **Trabajo**:

- **Las dos prendidas** (Contexto · foco · Trabajo): lo mejor en un ultrawide.
- **Una prendida**: el foco con un panel al lado. Lo mejor en un monitor normal.
- **Las dos apagadas**: el foco ocupa la pantalla. Lo mejor si tus paneles están en otros monitores.

Cuando una columna está apagada, sus apps esperan minimizadas en su panel. Para cambiar un ancho, arrastra el tirador (⋮) que está a la mitad de la línea entre dos columnas; doble clic en él vuelve al de siempre.

## Paso 6. Usa tus otros monitores

Si tienes más de un monitor, ponles paneles también:

1. Abre **Paneles**.
2. En la última fila, escribe un nombre, por ejemplo *Referencia*.
3. Elige dónde va: el monitor, izquierda o derecha, arriba o abajo.
4. Pulsa **Crear panel**.

![La sección Paneles: cada panel con su nombre, su sitio y su presentación]({{ '/assets/img/es/main-panels.png' | relative_url }})

El panel nuevo aparece en **Ventanas** y en el deck, listo para recibir apps. En la misma sección puedes renombrar un panel (escribe y haz clic en otro lado), moverlo, cambiar su [presentación]({{ '/es/conceptos/#presentaciones-de-un-panel' | relative_url }}) o borrarlo. Borrar un panel deja sus ventanas libres, donde están.

## Paso 7. Abre el deck

La ventana principal es para configurar. Para moverte entre apps todo el día, el **deck** es más rápido: botones grandes que nunca le quitan el teclado a la app en la que escribes.

1. Pulsa <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Mayús</kbd>+<kbd>D</kbd>, o **Abrir el deck** en **Inicio**.
2. Se abre en una esquina de tu monitor principal y se oculta solo después de elegir.
3. Toca una app para llevarla al foco. Usa **Mover…** para poner una app libre en un panel: toca **Mover…**, luego la app y luego el panel.

![El deck]({{ '/assets/img/es/deck.png' | relative_url }})

Con una tablet, el deck puede vivir ahí todo el tiempo: ver [Usar una tablet]({{ '/es/tablet/' | relative_url }}). Todo sobre el deck está en [El deck]({{ '/es/deck/' | relative_url }}).

## Paso 8. Déjalo listo

- **Iniciar con Windows:** en **General**, para que FocusWShell esté cada vez que inicias sesión. Recuerda qué app estaba en qué panel y las vuelve a poner conforme se abren.
- **Guarda una escena:** cuando tus paneles estén como te gusta, abre **Escenas**, escribe un nombre y pulsa **Guardar escena actual**. Aplicarla después devuelve cada app a su panel, y puede abrir las que falten. Ver [Guardar tu configuración como escena]({{ '/es/guias/#escenas' | relative_url }}).

## Tus primeros días

- **Sigue usando Alt+Tab y la barra de tareas.** Llevan las apps al foco en lugar de amontonarlas.
- **No arrastres ventanas para acomodarlas.** FocusWShell las mantiene en su sitio. Arrastra una ventana sobre otro panel o sobre el foco para llevarla ahí; en cualquier otro lugar, vuelve.
- **¿Perdido?** **Volver a la anterior** trae la app que usabas. Si todo se ve mal, el atajo de emergencia devuelve todas las ventanas y puedes empezar de nuevo.
- Después de unos días, mira las [guías paso a paso]({{ '/es/guias/' | relative_url }}) para más: otros monitores, páginas de los navegadores, atajos, escenas.

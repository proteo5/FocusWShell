# ADR 0023 — Barras arriba, abajo u ocultas, y una barra para el foco

- **Estado:** Aceptada (2026-12-11). Publicado en 0.10.0-alpha.
- **Fecha:** 2026-12-11

## Contexto

Cada panel lleva una barra (la «tira de pestañas») en una franja de 28 px lógicos encima de sus ventanas. Con el uso salieron cuatro cosas:

1. **La posición.** La barra de tareas de Windows está abajo y las nuestras, arriba: cambiar de app se reparte entre los dos extremos de la pantalla. Además, las ventanas de los paneles no llegan al borde superior, donde las pestañas de un navegador se aciertan sin apuntar, y sus títulos no quedan a la altura de los del foco.
2. **Quien tiene deck no siempre las necesita.** El deck ya cambia de pestaña y dice qué está oculto.
3. **La vista de un panel** (tiles, pestañas, lista) sólo se cambiaba en el deck y en la ventana principal. En la barra nunca estuvo.
4. **El menú de clic derecho** de las pestañas existía, pero nada lo anunciaba y ofrecía menos que el del deck. El foco no tenía nada en la pantalla: sin deck, dependía de los atajos.

## Decisión

**Un ajuste de la app, en su propia sección Barras de la ventana principal: arriba (de fábrica), abajo u ocultas.** Uno solo para todos los monitores, aplicado al momento. No es de los decks.

- La franja pasa de «arriba» a «un lado de la banda» (`PanelBar`, `BarAtBottom`): las ventanas ocupan el resto. El separador de dos paneles apilados descuenta la barra del lado que toque.
- Ocultas es una franja de alto cero: los motores ya sabían trabajar sin ella.
- La pestaña toca su ventana y deja aire en el lado contrario. Con dos paneles apilados y las barras abajo, la del panel de arriba queda junto al de abajo: así se ve de cuál es.

**Barra del foco, opcional y apagada de fábrica.** Muestra la app y el panel al que volverá, con Anterior, Al panel, pantalla completa y las columnas de los lados. Va en la misma posición que las demás, y no se ve si están ocultas. Apagada de fábrica porque el foco es lo único de la pantalla sin nada que distraiga. Quedan fuera Cerrar, Liberar todas y Energía: se usan poco y un clic equivocado cuesta caro.

**Botón de vista y menús** (`BarMenus`):

- Un solo botón con el icono de la vista actual, que abre las demás. Cuatro botones quitarían sitio a las pestañas en un panel angosto.
- Clic derecho en una app: foco, pantalla completa en un monitor, mover a otro panel (con la razón si no cabe), tamaño, minimizar, anclar, liberar y cerrar.
- Clic derecho en el resto de la barra: la vista, mover todas las apps del panel y los ajustes de las barras.
- El clic derecho no se ve, y ni los globos bastaban para descubrirlo. Una flecha **▾** abre el mismo menú con un clic normal: fija en la app que se ve, en el botón de vista y en la barra del foco; en las demás pestañas, sólo al pasar el ratón, con su sitio reservado.
- Salen del mismo `DeckState` que los decks, así que ofrecen lo mismo con las mismas razones. Los globos de las pestañas dicen que hay un menú.

## Alternativas

- **Un icono que muestra la barra al pasar el ratón.** Descartada: esconde lo que la barra cuenta de un vistazo (qué hay detrás), taparía parte de una ventana y en táctil no hay «pasar el ratón».
- **Barra oculta en el borde, como la de tareas.** Descartada: arriba se abriría sin querer al ir a las pestañas de un navegador, y un panel apilado no tiene borde propio.
- **Posición por monitor.** Aplazada hasta que alguien la eche en falta.

## Consecuencias

- Con las barras ocultas y sin deck, no se ve qué apps están detrás. El ajuste lo dice y no es el de fábrica.
- Con la barra de tareas oculta automáticamente, al aparecer taparía las barras de abajo. No se detecta: el ajuste lo advierte.
- Un panel en pantalla completa (Fill) conserva su barra: su app ocupa el monitor menos la franja, sin maximizarse. Antes se maximizaba y se quedaba sin barra: desde ella se entraba pero no se salía. Con las barras ocultas se sigue maximizando.
- Las barras no toman el primer plano, y Windows no les avisa de un clic en otra app. Mientras hay un menú abierto se mira cada 60 ms (`OwnWindows.ClickedOutside`) para cerrarlo.
- `FocusWShell.exe --bars-preview <carpeta> [es|en]` dibuja las dos posiciones con datos de ejemplo, sin mover nada.

# ADR 0022 — Separadores visibles, anchos con −/+ y mover varias apps

- **Estado:** Aceptada (2026-12-09). Publicado en 0.8.0-alpha; sin −/+ y con **Mover…** sólo donde la app cabe, en 0.9.0-alpha.
- **Fecha:** 2026-12-09

## Contexto

Dos pedidos de quienes usan FocusWShell:

1. **Mover varias apps de un panel a otro.** En **Mover…** se elegía una app y luego su destino, y el modo terminaba. Vaciar un panel de cinco apps eran cinco vueltas.
2. **Cambiar anchos con más facilidad,** en una pantalla de 32". El ancho de las columnas del principal se cambiaba arrastrando el borde que una ventana comparte con la columna vecina ([ADR 0012](0012-vistas-posicion-del-foco.md)); el alto de dos paneles apilados, igual ([ADR 0011](0011-paneles-y-catalogo.md)). Problemas:
   - Ese borde son pocos píxeles (no hay hueco entre ventanas: `Gap` = 0), y con escalado cuesta atinarle.
   - Nada dice que ahí hay un separador, ni muestra el reparto mientras se arrastra.
   - En un monitor auxiliar las dos columnas medían siempre lo mismo: no había forma de cambiarlas.
   - No se podía hacer desde el deck.

## Decisión

### Mover varias

- En **Mover…**, tocar una app la elige; tocar otra **del mismo panel** (o de Libres, si de ahí vienen) la suma, y tocar una elegida la quita. Las elegidas llevan borde y fondo ámbar (en la web, además, ✓).
- **Todas / Ninguna** en la cabecera del panel de origen (o en todos, si aún no hay ninguna): elige sus apps de un toque.
- Los demás paneles y Libres siguen siendo destino enteros, también sobre sus iconos (un panel lleno no deja hueco donde tocar). Por eso las elegidas son de un solo panel: tocar una app de otro panel es el destino, no sumarla.
- El foco sólo recibe una app: con varias elegidas no es destino.
- **Un panel donde la app no cabe no es destino** (2026-12-11). Los dos decks lo atenúan y dicen por qué: «Spotify no cabe aquí: pide 600 px de alto, hay 452». Con varias elegidas, basta con que una no quepa. Tampoco admite soltarla arrastrada, sale desactivado en el menú de la app y el servidor web no hace caso si llega el comando.
  - «No cabe» es que no cabría **ni siendo la única** del panel, con el foco y la otra columna cediendo lo que pueden (`PanelRoom`, con los mismos números que los motores). Si cabe pero el panel está lleno, se permite: pasa a otra fila.
  - No se limita si no se conoce su mínimo, ni en un panel en lista (se ve por su miniatura) ni en una columna apagada.
  - **Una app que ya está en un panel donde no cabe** (llegó por una escena, al arrastrar su ventana, o el panel se achicó) se queda en él y lleva ⚠ en los dos decks. La cabecera del panel muestra un botón ⚠: elige esas apps como en **Mover…**, dice por qué no caben y enciende los paneles donde sí. No se liberan solas: el problema puede ser pasajero, y libre taparía a las demás y perdería su panel. Tocar la app la sigue llevando al foco.
- Se mueven en una sola pasada (varios `SendTo`, `Adopt` o `Release` en un `Run`), en el orden en que se eligieron. El protocolo web acepta `move` con `ids` además de `id`.

### Separadores visibles

- Un **tirador** (pastilla de 12 × 76 px a 100 %, con ⋮ o ⋯) a la mitad de cada separador: entre columnas del principal, entre las dos columnas de un auxiliar y entre dos paneles apilados. Es `Topmost` y sin foco (`WS_EX_NOACTIVATE`), como las tiras; tapa unos pocos píxeles del borde de las dos ventanas sólo en ese tramo, no a lo largo de toda la línea (no estorba a las barras de desplazamiento).
- Al arrastrarlo, una línea a lo largo de todo el separador y el reparto («Contexto 30 % · Foco 70 %») en una ventana transparente a los clics. Al soltar, el mismo comando de siempre: `SetProportions` (principal), `SplitColumn` (apilados) o el nuevo `SetColumnWidths` (auxiliar). Doble clic: el reparto de siempre.
- Dónde va cada uno y qué comando deja lo calcula `LayoutSeparators` (Core, con pruebas) a partir del último layout. No hay en el monitor de una pantalla completa de una app, ni en un auxiliar en Llenar.
- Arrastrar el borde de una ventana sigue funcionando.

### Anchos en los auxiliares

- `Panel.Width` (relativo, 1 por defecto) es la parte del ancho del monitor de la columna del panel; la guardan todos los paneles de esa columna, y las escenas (`ScenePanel.Width`). `SetColumnWidths(display, izquierda, derecha)` la cambia.

### −/+ en los decks (retirado el 2026-12-11)

> **Enmienda (2026-12-11):** se quitaron de los dos decks, con el comando `nudge` y `ViewWeights.Nudge`. En el uso diario los tiradores del monitor bastan, y la fila ocupaba espacio en el deck. El deck web conserva la parte del ancho bajo el nombre de cada columna. Lo que sigue es lo que se publicó en 0.8.0-alpha.

- Debajo de los interruptores de la disposición, **−** y **+** por columna prendida, con su parte del ancho visible: 5 % por toque, a costa del foco (`ViewWeights.Nudge`). Ninguna columna baja del 8 % ni el foco del 25 %. En la web, el comando `nudge` (`side`, `step`).
- Los auxiliares no tienen −/+ en el deck: para ellos, el tirador.

### Columnas en el deck como en el monitor

- El deck web y el del PC (con varios monitores) ponen una columna por lado: dos paneles del mismo lado van uno arriba del otro, como en el monitor, en vez de una columna cada uno. El protocolo web manda `slot` (`Upper`/`Lower`) en cada panel.
- En una tablet pequeña, la cabecera de un panel angosto ya no se sale: sus botones bajan a otra línea, y las apps se achican para que quepan dos por fila (consulta de contenedor).

## Consecuencias

- Los tiradores están siempre a la vista, atenuados hasta pasar el ratón. Si molestan, la siguiente iteración puede ofrecer apagarlos.
- Con el deck acoplado sobre un monitor, el tirador de ese monitor puede quedar encima del deck; no se ha visto en la práctica.

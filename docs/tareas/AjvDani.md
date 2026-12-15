# Tareas de AjvDani (E2): rasterización y recorte

**Tu área:** `Render/Canvas.cs`, `Render/ColorUtil.cs`, `Render/Raster/`, `Render/Clipping/` y las escenas
**S4 Líneas y recorte** y **S5 Polígonos**.
**Reglas:** [`AGENTS.md`](../../AGENTS.md) · **Plan:** [`PLAN.md`](../PLAN.md) · **Decisiones:** [`DECISIONES.md`](../DECISIONES.md)

Haz las tareas **en orden**, de arriba hacia abajo. Marca `[x]` cuando la hayas **probado en la app**.
Cada tarea = una rama `feature/...` → PR → lo revisa **Luisdacas** → merge a `main`.

**Ya viene en el esqueleto:** `FrameBuffer` (completo: `Clear`, `SetPixel`, `AddPixel`, `GetPixel`, `CopyTo`). `Canvas`
y los algoritmos existen como stubs: compilan pero no dibujan.

**Lo que necesitas de otros:**
- `Mat3` (rotar y escalar en 2D) de **PauloRamos24** para S4 y S5: es su primera tarea.
- `AudioFrame` con datos reales de **Luisdacas** (tarea 3). Mientras tanto, las escenas reciben `AudioFrame.Silent`.

> ⚠️ **Tu tarea 1 es la que desbloquea a todos** (sin líneas nadie ve nada). Súbela a `main` lo antes posible, aunque
> sea sin recorte todavía.

---

## Núcleo

- [x] **0. Subir el esqueleto a GitHub** y avisar al grupo para que clonen.

- [x] **1. Líneas: DDA y Bresenham** (`Render/Raster/LineDDA.cs`, `Render/Raster/LineBresenham.cs`, `Canvas.DrawLine`, `Canvas.DrawPolyline`)
  Ambos algoritmos para todas las direcciones y pendientes; `Canvas.LineMode` elige cuál se usa; `Canvas.Additive` elige
  `AddPixel` o `SetPixel`.
  *Hecho cuando:* una escena de prueba dibuja líneas en todas las direcciones con ambos algoritmos, sin huecos. **→ PR urgente.**

- [x] **2. Colores** (`Render/ColorUtil.cs`)
  `FromRgb`, `Lerp` (mezclar dos colores), `Scale` (subir o bajar brillo), `FromHsv`.
  *Hecho cuando:* las escenas pueden mezclar y oscurecer colores.

- [x] **3. Círculo y elipse por punto medio** (`Render/Raster/CircleMidpoint.cs`, `Render/Raster/EllipseMidpoint.cs`, `Canvas.DrawCircle`, `Canvas.DrawEllipse`)
  Simetría de 8 octantes (círculo) y de 4 cuadrantes con 2 regiones (elipse).
  *Hecho cuando:* se dibujan círculos y elipses de varios tamaños, sin huecos.

- [x] **4. Área de recorte y Cohen-Sutherland** (`Render/Clipping/ClipRect.cs`, `Render/Clipping/CohenSutherland.cs`, `Canvas.DrawClipBorder`)
  `DrawLine` primero recorta con Cohen-Sutherland (códigos de región de 4 bits) contra `Canvas.Clip` y luego rasteriza.
  *Hecho cuando:* al achicar el área de recorte, las líneas se cortan exactamente en el borde.

- [x] **5. Flood Fill** (`Render/Raster/FloodFill.cs`, `Canvas.FillPolygon`, `Canvas.FillCircle`)
  Iterativo con pila explícita y líneas de barrido, sobre una máscara (`byte[]`): se dibuja el contorno en la máscara, se rellena
  desde una semilla interior y se pintan en el framebuffer los píxeles rellenados.
  *Hecho cuando:* polígonos y círculos se rellenan sin desbordarse ni colgar la app.

- [x] **6. Sutherland-Hodgman** (`Render/Clipping/SutherlandHodgman.cs`, `Canvas.DrawPolygon`, `Canvas.FillPolygon`)
  Recorta un polígono contra cada borde de un polígono **convexo** de recorte (el rectángulo del área visible u otro).
  *Hecho cuando:* un polígono que sale del área se ve cortado y su relleno no se sale.

## Escenas (la IA te propone opciones de diseño y tú eliges)

- [x] **7. S4 Líneas y recorte** (`Scenes/LinesClipScene.cs`)
  *Debe demostrar:* líneas que rotan (`Mat3`) y salen del área visible, recortadas con **Cohen-Sutherland**; el área de
  recorte se ve y se ajusta.
  *Hecho cuando:* reacciona a la música y su diseño está anotado en DECISIONES.

- [x] **8. S5 Polígonos** (`Scenes/PolygonsScene.cs`)
  *Debe demostrar:* polígonos rellenos con **Flood Fill**, recortados con **Sutherland-Hodgman**, que se transforman con el audio.
  *Hecho cuando:* reacciona a la música y su diseño está anotado en DECISIONES.

- [ ] **9. Rendimiento**
  Revisar que las 7 escenas corren fluidas (modo demo muestra FPS); optimizar los bucles de rasterización si hace falta.

## Cierre (todos)

- [ ] Revisar los PR de **PauloRamos24** y poder explicar su código (matrices, curvas, proyección).
- [ ] Prueba completa con un MP3 y un WAV (PLAN §8.1 c).
- [ ] Capturas de S4 y S5 para el README.
- [ ] Sección del informe sobre rasterización y recorte (cuando llegue el formato).
- [ ] Ensayo de la sustentación: explicar un módulo de otro integrante.

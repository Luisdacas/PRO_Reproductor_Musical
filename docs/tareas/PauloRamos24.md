# Tareas de PauloRamos24 (E3): geometría, curvas y 3D

**Tu área:** `Geometry/` y las escenas **S6 Curvas** y **S7 Wireframe 3D**.
**Reglas:** [`AGENTS.md`](../../AGENTS.md) · **Plan:** [`PLAN.md`](../PLAN.md) · **Decisiones:** [`DECISIONES.md`](../DECISIONES.md)

Haz las tareas **en orden**, de arriba hacia abajo. Marca `[x]` cuando la hayas **probado en la app**.
Cada tarea = una rama `feature/...` → PR → lo revisa **AjvDani** → merge a `main`.

**Ya viene en el esqueleto:** `Vec2` y `Vec3` (completos). `Mat3`, `Mat4`, `Projection`, `Bezier`, `BSpline` y `Mesh`
existen como stubs: compilan pero devuelven valores vacíos.

**Lo que necesitas de otros:**
- Líneas (`Canvas.DrawLine`) de **AjvDani** para ver tus escenas: es su primera tarea. Mientras tanto, tus tareas 1–5 no
  necesitan dibujar.
- `AudioFrame` con datos reales de **Luisdacas** (tarea 3).

> ⚠️ **Tu tarea 1 (`Mat3`) la necesita AjvDani para su escena S4.** Súbela a `main` pronto.

---

## Núcleo (no necesita dibujar: puedes empezar ya)

- [x] **1. Transformaciones 2D** (`Geometry/Mat3.cs`)
  Matriz homogénea 3×3: `Identity`, `Translation`, `Scale`, `Rotation`, `RotationAround(pivote)`, multiplicación
  (composición) y `Transform(Vec2)`.
  *Hecho cuando:* rotar 90° el punto (1, 0) da (0, 1); componer traslación·rotación da lo esperado. **→ PR pronto.**

- [x] **2. Transformaciones 3D y proyección** (`Geometry/Mat4.cs`, `Geometry/Projection.cs`)
  Matriz 4×4: traslación, escala, rotación en X/Y/Z, composición, `Transform(Vec3)`. Proyección en perspectiva
  x' = d·x/z, y' = d·y/z, trasladada al centro de la pantalla; descartar puntos detrás de la cámara.
  *Hecho cuando:* un punto más lejano se proyecta más cerca del centro.

- [x] **3. Bézier** (`Geometry/Bezier.cs`)
  Algoritmo de De Casteljau para cualquier número de puntos de control; `Sample` llena una lista de puntos.
  *Hecho cuando:* la curva empieza en el primer punto de control y termina en el último.

- [x] **4. B-Spline** (`Geometry/BSpline.cs`)
  Cúbica uniforme (matriz base 1/6·[−1 3 −3 1; 3 −6 3 0; −3 0 3 0; 1 4 1 0]); `Sample` recorre cada tramo.
  *Hecho cuando:* la curva es suave y mover un punto de control solo cambia la zona cercana.

- [ ] **5. Mallas 3D** (`Geometry/Mesh.cs`)
  Vértices + aristas para cubo, esfera (latitud/longitud), toro y malla plana (terreno).
  *Hecho cuando:* cada malla tiene sus vértices y aristas correctos (no hay aristas sueltas ni repetidas).

## Escenas (la IA te propone opciones de diseño y tú eliges)

- [ ] **6. S7 Wireframe 3D** (`Scenes/WireframeScene.cs`)
  *Debe demostrar:* modelos wireframe con **transformaciones 3D** y **proyección en perspectiva**, reaccionando al audio.
  *Hecho cuando:* reacciona a la música y su diseño está anotado en DECISIONES.

- [x] **7. S6 Curvas** (`Scenes/CurvesScene.cs`)
  *Debe demostrar:* curvas **Bézier y B-Spline** cuyos puntos de control se mueven con el audio; **rotación y escala 2D**.
  *Hecho cuando:* se ven las dos curvas reaccionando a la música y su diseño está anotado en DECISIONES.

- [ ] **8. Ayudar en la integración**
  Probar todas las escenas en `main`, reportar errores a su dueño.

## Cierre (todos)

- [ ] Revisar los PR de **Luisdacas** y poder explicar su código (audio, FFT, interfaz).
- [ ] Prueba completa con un MP3 y un WAV (PLAN §8.1 c).
- [ ] Capturas de S6 y S7 para el README.
- [ ] Sección del informe sobre geometría, curvas y 3D (cuando llegue el formato).
- [ ] Ensayo de la sustentación: explicar un módulo de otro integrante.

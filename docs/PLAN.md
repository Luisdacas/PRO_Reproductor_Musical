# Plan del equipo — Reproductor Musical con Visualizaciones

> Guía, no imposición. Si algo no funciona, se conversa y se ajusta **aquí** (con un commit) para que el plan
> siga reflejando la realidad. Las instrucciones para la IA están en [`AGENTS.md`](../AGENTS.md).

**Entrega:** miércoles 16 de diciembre de 2026 (código, repositorio GitHub, informe, sustentación).
**Tiempo disponible:** ~4 días. Por eso el plan prioriza: primero que todo funcione de forma básica, después que se vea espectacular.

---

## 1. Qué hay que entregar (resumen de los lineamientos)

| Módulo | Mínimo exigido |
|---|---|
| Reproductor | Cargar MP3/WAV, reproducir, pausar, detener, volumen |
| Procesamiento de audio | Amplitud y componentes de frecuencia (FFT) |
| Forma de onda | Amplitud vs. tiempo |
| Espectro | Barras dinámicas por bandas de frecuencia |
| Efectos geométricos | Círculos, elipses, líneas y polígonos sincronizados con el audio |
| Curvas paramétricas | Bézier y B-Spline |
| Transformaciones | Tamaño, posición, orientación y color según el audio |
| Recorte | Controlar los límites del área de visualización |
| Perspectiva | Al menos un efecto 3D con modelos wireframe |
| Personalización | Elegir efectos visuales y configuraciones de color |

**Algoritmos obligatorios:** DDA, Bresenham, punto medio (círculo y elipse), Flood Fill, Cohen-Sutherland,
Sutherland-Hodgman, Bézier, B-Spline, transformaciones 2D y 3D, proyección en perspectiva, FFT.

**Restricciones:** C# con POO. Algoritmos gráficos con **código propio**. Prohibidos motores gráficos y visualizadores
prefabricados. Permitido NAudio (u otra) para reproducir, decodificar y hacer la FFT.

---

## 2. Decisiones técnicas

| Tema | Decisión | Por qué |
|---|---|---|
| Lenguaje / plataforma | C# + **WinForms**, `net8.0-windows` con `RollForward=LatestMajor` | Funciona con .NET 8 o .NET 10 instalado; WinForms es lo más simple para una ventana con controles |
| IDE | **Visual Studio** (2022 o 2026) con la carga de trabajo *Desarrollo de escritorio de .NET*. Se abre `ReproductorMusical.sln` y se ejecuta con F5 | Es el IDE que usa el equipo. Ojo: es .NET moderno, no .NET Framework |
| Audio | **NAudio** (`AudioFileReader` + `WaveOutEvent`) y `NAudio.Dsp.FastFourierTransform` | Permitido explícitamente por los lineamientos |
| Dibujo | Un **framebuffer propio** (`uint[]` ARGB, 960×540). Todos los algoritmos escriben píxeles ahí. Al final del cuadro se copia a un `Bitmap` y se muestra escalado | Así todo el dibujo es código propio; Windows solo "muestra la foto" |
| Brillo (glow) | Post-proceso propio: extraer zonas brillantes → desenfoque por cajas separable → suma aditiva | Da el look "láser/neón" de los videos de referencia |
| Bucle | `System.Windows.Forms.Timer` ~60 FPS: `analizar audio → actualizar escena → dibujar → glow → mostrar` | Sencillo, en el hilo de la UI |
| Nombres en el código | Identificadores en **inglés** (convención de C#), comentarios, interfaz y documentación en **español** | Evita mezclar con las APIs de .NET; el código se explica en español para la sustentación |

**Permitido de Windows/.NET:** controles WinForms, `Bitmap` como lienzo final (`LockBits`), `Graphics.DrawImage` para mostrar
el framebuffer y `DrawString` solo para textos de la interfaz.
**Prohibido para la visualización:** `Graphics.DrawLine/DrawEllipse/DrawPolygon/Fill*`, `GraphicsPath`, `Region`,
`System.Drawing.Drawing2D.Matrix`, `System.Numerics` (Vector/Matrix), `Bitmap.SetPixel` en el bucle (lento),
SkiaSharp, OpenTK, MonoGame, Unity, Win2D, WPF 3D, cualquier librería de visualización musical.

---

## 3. Arquitectura

```
ReproductorMusical.sln
src/ReproductorMusical/
├── Program.cs
├── UI/            MainForm (ventana, bucle de render), PlaybackBar, SidePanel (lista y ajustes), controles propios → E1
├── Audio/         AudioPlayer, SampleTap, AudioAnalyzer, BeatDetector, AudioFrame                        → E1
├── Theme/         Palette, Palettes (paletas de color predefinidas)                                      → E1
├── Render/        FrameBuffer, Canvas, ColorUtil, Glow                                                    → E2 (Glow: E1)
│   ├── Raster/    LineDDA, LineBresenham, CircleMidpoint, EllipseMidpoint, FloodFill                      → E2
│   └── Clipping/  ClipRect, CohenSutherland, SutherlandHodgman                                            → E2
├── Geometry/      Vec2, Vec3, Mat3, Mat4, Bezier, BSpline, Projection, Mesh                               → E3
└── Scenes/        IScene, SceneContext, SceneRegistry + una clase por escena                              → cada dueño
```

Flujo de un cuadro:

```
AudioPlayer ──muestras──► SampleTap (buffer circular)
                               │
MainForm.Timer ──► AudioAnalyzer.GetFrame() ──► AudioFrame
                               │
                     escena.Update(audio, dt)
                     framebuffer.Clear(paleta.Fondo)
                     escena.Render(canvas)        ← usa Raster, Clipping, Geometry
                     Glow.Apply(framebuffer)      (si está activado)
                     framebuffer.CopyTo(bitmap) → se muestra en pantalla
```

### 3.1 Contratos entre capas (NO cambiar sin acuerdo del equipo)

> **Ya vienen hechos en el esqueleto** (son estructuras de datos o infraestructura, no algoritmos de la materia):
> `AudioFrame`, `FrameBuffer`, `Vec2`, `Vec3`, `IScene`, `SceneContext`, `SceneRegistry`, `Palette` (básica) y el bucle de
> render de `MainForm`. Todo lo demás existe como **stub**: compila, pero su cuerpo tiene `// TODO(E#)` y no hace nada.

Clases de las escenas: `WaveformScene` (S1), `SpectrumScene` (S2), `ShapesScene` (S3), `LinesClipScene` (S4),
`PolygonsScene` (S5), `CurvesScene` (S6), `WireframeScene` (S7).

Estos son los "enchufes" entre las partes. Si cada uno respeta su contrato, se puede trabajar en paralelo.
Si alguien necesita cambiar uno, lo propone en el grupo y se actualiza aquí.

```csharp
// ── Audio (E1) ───────────────────────────────────────────────
public sealed class AudioFrame
{
    public float[] Waveform { get; }   // últimas 1024 muestras mono, rango [-1, 1]
    public float[] Spectrum { get; }   // 512 magnitudes de la FFT, normalizadas [0, 1]
    public float[] Bands    { get; }   // 32 bandas logarítmicas suavizadas [0, 1]
    public float Rms    { get; }       // amplitud/intensidad global [0, 1]
    public float Bass   { get; }       // energía de graves [0, 1]
    public float Mid    { get; }       // energía de medios [0, 1]
    public float Treble { get; }       // energía de agudos [0, 1]
    public bool  IsBeat { get; }       // true en el cuadro en que se detecta un golpe
    public float BeatPulse { get; }    // 1 en el golpe y decae hasta 0 (útil para "latidos")
    public double Time  { get; }       // segundos de reproducción
    public static AudioFrame Silent { get; } // todo en cero, para cuando no hay música
}

// ── Render (E2) ──────────────────────────────────────────────
public enum LineAlgorithm { DDA, Bresenham }

public sealed class FrameBuffer
{
    public int Width { get; }  public int Height { get; }
    public uint[] Pixels { get; }                          // ARGB, fila por fila
    public void Clear(uint color);
    public void SetPixel(int x, int y, uint color);        // ignora píxeles fuera del buffer
    public void AddPixel(int x, int y, uint color, float intensity = 1f); // mezcla aditiva (look láser)
    public uint GetPixel(int x, int y);
    public void CopyTo(Bitmap bitmap);                      // LockBits + Marshal.Copy
}

public sealed class Canvas
{
    public FrameBuffer Buffer { get; }
    public ClipRect Clip { get; set; }                      // área de visualización (recorte)
    public LineAlgorithm LineMode { get; set; }
    public bool Additive { get; set; }                      // true = AddPixel, false = SetPixel

    public void DrawLine(Vec2 a, Vec2 b, uint color);       // Cohen-Sutherland y luego DDA/Bresenham
    public void DrawPolyline(IReadOnlyList<Vec2> points, uint color, bool closed = false);
    public void DrawPolygon(IReadOnlyList<Vec2> points, uint color);       // Sutherland-Hodgman y luego líneas
    public void FillPolygon(IReadOnlyList<Vec2> points, uint color);       // contorno en máscara + Flood Fill
    public void DrawCircle(Vec2 center, float radius, uint color);         // punto medio
    public void FillCircle(Vec2 center, float radius, uint color);         // punto medio + Flood Fill
    public void DrawEllipse(Vec2 center, float rx, float ry, uint color);  // punto medio (ejes alineados)
    public void DrawClipBorder(uint color);                                // muestra el área de recorte (modo demo)
}

// ── Geometry (E3) ────────────────────────────────────────────
public readonly struct Vec2 { public readonly float X, Y; /* +, -, * escalar, Length, Normalized */ }
public readonly struct Vec3 { public readonly float X, Y, Z; /* ídem */ }
public readonly struct Mat3   // 2D homogénea
{
    public static Mat3 Identity, Translation(float tx, float ty), Scale(float sx, float sy),
                       Rotation(float radians), RotationAround(Vec2 pivot, float radians);
    public static Mat3 operator *(Mat3 a, Mat3 b);
    public Vec2 Transform(Vec2 p);
}
public readonly struct Mat4   // 3D homogénea
{
    public static Mat4 Identity, Translation(...), Scale(...), RotationX(r), RotationY(r), RotationZ(r);
    public static Mat4 operator *(Mat4 a, Mat4 b);
    public Vec3 Transform(Vec3 p);
}
public static class Projection
{
    // Proyección en perspectiva: x' = d·x/z, y' = d·y/z, trasladada al centro de la pantalla.
    public static bool Perspective(Vec3 p, float focalDistance, Vec2 screenCenter, out Vec2 result); // false si z <= cerca
}
public static class Bezier  { public static Vec2 Point(IReadOnlyList<Vec2> ctrl, float t);           // De Casteljau
                              public static void Sample(IReadOnlyList<Vec2> ctrl, int segments, List<Vec2> output); }
public static class BSpline { public static void Sample(IReadOnlyList<Vec2> ctrl, int segmentsPerSpan, List<Vec2> output); } // cúbica uniforme
public sealed class Mesh    { public List<Vec3> Vertices; public List<(int A, int B)> Edges;
                              public static Mesh Cube(), Sphere(int lat, int lon), Torus(...), Grid(int cols, int rows); }

// ── Escenas (todos) ──────────────────────────────────────────
public interface IScene
{
    string Name { get; }              // nombre que aparece en el selector
    string Algorithms { get; }        // ej. "Bresenham · Cohen-Sutherland · Mat3" (se muestra en modo demo)
    void Initialize(SceneContext ctx);
    void Update(AudioFrame audio, float dt);
    void Render(Canvas canvas);
}
public sealed class SceneContext
{
    public int Width { get; }  public int Height { get; }
    public Palette Palette { get; set; }      // colores elegidos por el usuario
    public float Sensitivity { get; set; }    // multiplicador de reacción al audio
    public Random Random { get; }
}

// ── Theme (E1) ───────────────────────────────────────────────
public sealed class Palette
{
    public string Name { get; }  public uint Background { get; }  public uint[] Colors { get; }
    public uint Sample(float t);      // degradado continuo t ∈ [0, 1]
}
```

---

## 4. Reparto

> **E1 = Luisdacas · E2 = AjvDani · E3 = PauloRamos24.** En las tablas se usa E1/E2/E3 para abreviar.

Cada integrante es dueño de **una capa del núcleo** (que usan los demás) y de **escenas propias**.
"Dueño" significa: lo implementa, lo puede explicar en la sustentación y revisa los cambios que otros hagan ahí.

**¿Cómo sabe cada uno qué le toca?** Cada integrante tiene su lista de tareas, ordenada y con casillas, en
[`docs/tareas/`](tareas/): [`Luisdacas.md`](tareas/Luisdacas.md), [`AjvDani.md`](tareas/AjvDani.md),
[`PauloRamos24.md`](tareas/PauloRamos24.md). Se hace de arriba hacia abajo y se marca `[x]` al terminar cada tarea.
La IA lee ese archivo al empezar cada sesión y te dice qué sigue.

### E1 · Luisdacas — Audio, interfaz y personalización
- **Núcleo:** `AudioPlayer` (cargar MP3/WAV, reproducir, pausar, detener, volumen, posición), `SampleTap`,
  `AudioAnalyzer` (ventana de Hann → FFT de NAudio → magnitudes → 32 bandas logarítmicas → suavizado y auto-ganancia),
  `BeatDetector` (energía de graves vs. promedio del último segundo).
- **Interfaz:** `MainForm` (completar), `PlaybackBar` y `SidePanel`: abrir archivo, play/pausa/stop, volumen, barra de progreso,
  selector de escena, selector de paleta, sensibilidad, glow sí/no + intensidad, DDA/Bresenham, tamaño del área de recorte, modo demo.
- **Theme:** `Palette` y 5–6 paletas.
- **Render:** `Glow` (post-proceso de brillo).
- **Escenas:** S1 Forma de onda, S2 Espectro, S3 Figuras.

### E2 · AjvDani — Rasterización y recorte
- **Núcleo:** `Canvas`, `ColorUtil` (RGB/HSV, interpolación, escalar brillo), `LineDDA`, `LineBresenham`,
  `CircleMidpoint`, `EllipseMidpoint`, `FloodFill` (iterativo con pila explícita, por líneas de barrido, sobre una máscara),
  `ClipRect`, `CohenSutherland` (líneas), `SutherlandHodgman` (polígonos contra un polígono convexo de recorte).
- **Escenas:** S4 Líneas y recorte, S5 Polígonos.

### E3 · PauloRamos24 — Geometría, curvas y 3D
- **Núcleo:** `Mat3`, `Mat4` (traslación, escala, rotación, composición), `Projection` (perspectiva),
  `Bezier` (De Casteljau), `BSpline` (cúbica uniforme), `Mesh` (cubo, esfera, toro, malla/terreno).
- **Escenas:** S6 Curvas, S7 Wireframe 3D.

### 4.1 Lista mínima de escenas (fija)

Las **7 escenas son obligatorias** porque entre todas cubren cada requisito del enunciado. Lo que está fijo es **qué debe
demostrar** cada una. **Cómo se ve** lo decide su dueño junto con la IA: la IA propone 2–3 opciones, el estudiante elige
y la decisión se anota en [`docs/DECISIONES.md`](DECISIONES.md). Los videos de referencia son solo **inspiración**
(estilo láser/neón, brillo, simetría), no algo que copiar.

| # | Escena | Dueño | Debe demostrar (obligatorio) | Idea inicial (cambiable) |
|---|---|---|---|---|
| S1 | Forma de onda | E1 | Amplitud vs. tiempo dibujada con DDA/Bresenham; color según intensidad | Osciloscopio brillante; opción de suavizado con B-Spline |
| S2 | Espectro | E1 | Barras por banda de frecuencia, rellenas con **Flood Fill**, altura y color según la banda | Barras espejo arriba/abajo, o en semicírculo |
| S3 | Figuras | E1 | **Círculos y elipses** (punto medio) que cambian **tamaño, posición y color** con el audio | Anillo de puntos que late con el golpe; elipses que se estiran con los agudos |
| S4 | Líneas y recorte | E2 | **Líneas** que rotan (`Mat3`) y salen del área visible, recortadas con **Cohen-Sutherland**; el área de recorte se ve y se ajusta | Abanicos de haces tipo láser que giran con el ritmo |
| S5 | Polígonos | E2 | **Polígonos** rellenos con **Flood Fill**, recortados con **Sutherland-Hodgman**, que se transforman con el audio | Nodos conectados que forman polígonos, estelas con B-Spline |
| S6 | Curvas | E3 | Curvas **Bézier y B-Spline** cuyos puntos de control se mueven con el audio; **rotación y escala 2D** | Caleidoscopio: curvas y polígonos replicados con simetría radial |
| S7 | Wireframe 3D | E3 | Modelos wireframe con **transformaciones 3D** y **proyección en perspectiva**, reaccionando al audio | Figura que rota y late + terreno de malla deformado por el espectro |

### 4.2 Tareas compartidas
- **Revisión cruzada:** cada pull request lo aprueba otro integrante (E1 revisa a E2, E2 a E3, E3 a E1).
  Además de revisar, **la persona que revisa debe poder explicar ese código**: en la sustentación pueden preguntarle a cualquiera.
- **README:** cada uno aporta capturas de sus escenas.
- **Informe:** al final, con el formato que se compartirá; cada uno redacta la sección de lo suyo.

---

## 5. Trazabilidad: requisito → algoritmo → dónde se ve

Esta tabla es la que garantiza que **no falte nada**. Marcar ✅ cuando esté hecho **y probado en la app**.

| Requisito / algoritmo | Archivo(s) | Resp. | Se demuestra en | Estado |
|---|---|---|---|---|
| Cargar MP3/WAV, play, pausa, stop, volumen | `Audio/AudioPlayer.cs`, `UI/PlaybackBar.cs` | E1 | Barra de controles | ✅ |
| Amplitud (RMS) | `Audio/AudioAnalyzer.cs` | E1 | Todas las escenas | ✅ |
| FFT y bandas de frecuencia | `Audio/AudioAnalyzer.cs` | E1 | S2, S7 | ✅ |
| Forma de onda | `Scenes/WaveformScene.cs` | E1 | S1 | ✅ |
| Barras de espectro | `Scenes/SpectrumScene.cs` | E1 | S2 | ✅ |
| DDA | `Render/Raster/LineDDA.cs` | E2 | Selector DDA/Bresenham (todas las líneas) | ✅ |
| Bresenham | `Render/Raster/LineBresenham.cs` | E2 | Selector DDA/Bresenham | ✅ |
| Círculo punto medio | `Render/Raster/CircleMidpoint.cs` | E2 | S3 | ✅ |
| Elipse punto medio | `Render/Raster/EllipseMidpoint.cs` | E2 | S3 | ✅ |
| Flood Fill | `Render/Raster/FloodFill.cs` | E2 | S2, S5 | ✅ |
| Cohen-Sutherland | `Render/Clipping/CohenSutherland.cs` | E2 | S4 | ✅ |
| Sutherland-Hodgman | `Render/Clipping/SutherlandHodgman.cs` | E2 | S5 (y S6 si se usa en el caleidoscopio) | ✅ |
| Círculos, elipses, líneas y polígonos sincronizados | Escenas S3, S4, S5 | E1/E2 | S3, S4, S5 | ✅ |
| Bézier | `Geometry/Bezier.cs` | E3 | S6 | ✅ |
| B-Spline | `Geometry/BSpline.cs` | E3 | S6 | ✅ |
| Transformaciones 2D | `Geometry/Mat3.cs` | E3 | S4, S6 | ✅ |
| Transformaciones 3D | `Geometry/Mat4.cs` | E3 | S7 | ✅ |
| Proyección en perspectiva | `Geometry/Projection.cs` | E3 | S7 | ✅ |
| Wireframe 3D | `Geometry/Mesh.cs`, `Scenes/WireframeScene.cs` | E3 | S7 | ✅ |
| Tamaño, posición, orientación y color según el audio | Todas las escenas | Todos | Todas | ✅ |
| Recorte del área de visualización | `Render/Clipping/ClipRect.cs` + slider en la UI | E2/E1 | Slider "área de recorte" + modo demo | ✅ |
| Personalización (efectos y colores) | `UI/VisualSettings.cs`, `Theme/Palettes.cs` | E1 | Selectores de escena y paleta | ✅ |
| Brillo (glow) | `Render/Glow.cs` | E1 | Interruptor de glow | ✅ |

**Modo demo** (para la sustentación): muestra el borde del área de recorte, el nombre de la escena, sus algoritmos
(`IScene.Algorithms`), los FPS y permite cambiar DDA ↔ Bresenham en vivo.

---

## 6. Forma de trabajo

**Cada uno trabaja en su parte al mismo tiempo, y dentro de su parte va en orden.** No hace falta organizar más:
el esqueleto que compila, los contratos de §3.1 y las listas de tareas ya resuelven la coordinación.

- **En paralelo entre personas:** cada uno toca solo sus archivos, así que nadie bloquea a nadie.
- **En orden dentro de cada persona:** su lista de tareas va de arriba hacia abajo; primero lo que otros necesitan.
- **Única dependencia real:** para *ver* algo en pantalla hacen falta las líneas de E2. Por eso la **primera tarea de
  AjvDani es `Canvas.DrawLine`** (DDA + Bresenham) y se sube a `main` lo antes posible. Mientras tanto, los demás
  avanzan en lo que no necesita dibujar (audio, matrices, curvas).
- **Integrar seguido:** cada tarea terminada → PR pequeño → `main`. Mínimo una integración por persona al día.
  Así los problemas aparecen temprano y no el último día.

---

## 7. Cronograma

| Día | Meta del día | E1 · Luisdacas | E2 · AjvDani | E3 · PauloRamos24 |
|---|---|---|---|---|
| **Sáb 12 (noche)** | Esqueleto en GitHub. Todos clonan, abren la solución en Visual Studio y la ejecutan | Clonar y ejecutar | Subir el esqueleto | Clonar y ejecutar |
| **Dom 13** | **Hito 1:** suena la música y se ven la forma de onda y las barras dibujadas con nuestras líneas | AudioPlayer, AudioAnalyzer, controles básicos | **Primero (antes del mediodía): DrawLine con DDA/Bresenham.** Después círculo, elipse, Cohen-Sutherland | Mat3, Mat4, Projection, Bezier, BSpline, Mesh |
| **Lun 14** | **Hito 2:** las 7 escenas existen y reaccionan al audio (aunque sean simples) | S1, S2, S3, paletas | FloodFill, Sutherland-Hodgman, S4, S5 | S6, S7 |
| **Mar 15** | **Hito 3:** proyecto **terminado y funcional** (§8) → tag `v1.0-entregable`. Mejoras opcionales hasta las **20:00 (congelamiento)** | Glow, personalización completa, modo demo | Pulir S4/S5, rendimiento | Pulir S6/S7, ayudar en la integración |
| **Mié 16** | Entrega | Informe (formato compartido), README con capturas, ensayo de la sustentación: cada uno explica un módulo **de otro** | ídem | ídem |

Regla de oro con poco tiempo: **primero que funcione feo, luego que se vea bonito.**
Si alguien se atrasa: avisar en el grupo apenas pase. Las escenas se pueden simplificar; los requisitos no.

---

## 8. "Terminado y funcional" y mejoras opcionales

### 8.1 Lista de "terminado y funcional"

El proyecto está **terminado y funcional** solo cuando se cumple **todo** esto:

- [x] a) Todas las filas de la tabla de trazabilidad (§5) tienen ✅.
- [x] b) `main` compila sin errores y la app abre.
- [x] c) Probado con un MP3 y un WAV: reproducir, pausar, detener, volumen, todas las escenas, paletas y glow, sin errores.
- [x] d) Las ramas de los tres ya están mergeadas en `main`.
- [x] e) El README tiene capturas.

En ese momento se crea el tag **`v1.0-entregable`**: la versión segura a la que se vuelve si una mejora sale mal.

### 8.2 Mejoras opcionales

Las mejoras **solo se permiten cuando el proyecto ya está terminado y funcional** (§8.1 completa). Reglas para mejorar
sin romper el trabajo de otros:

- Solo se mejoran **escenas propias** (o se agrega una escena nueva propia, u opciones que solo use esa escena).
- **No se tocan** los contratos compartidos, los archivos de otro integrante, la UI general ni la paleta global.
  Si una mejora lo necesita, se propone en el grupo y se anota en decisiones.
- Cada mejora va en **su propia rama**, con PR revisado por otro integrante.
- Toda mejora debe poder **desactivarse sin romper nada**.
- Las mejoras se detienen con el **congelamiento de código (martes 15, 20:00)**.

---

## 9. Decisiones

- **Decisiones de una sola persona** (cómo se ve su escena, qué opción elige): la IA propone, el estudiante elige y se
  anota en [`docs/DECISIONES.md`](DECISIONES.md).
- **Decisiones que afectan a los tres** (contratos, UI general, paleta global, estilo común, cambiar el plan):
  **primero se deciden en el grupo de chat**, antes de cualquier cosa. Después alguien la anota en `DECISIONES.md`
  y, si cambia algo del plan, actualiza este archivo.

---

## 10. Git y GitHub

- Repositorio: <https://github.com/Luisdacas/PRO_Reproductor_Musical>
- Rama principal: `main`. Siempre debe compilar.
- Una rama por tarea: `feature/<area>-<descripcion>` → ej. `feature/render-bresenham`, `feature/scene-lineas`.
  Mejoras: `mejora/<escena>-<descripcion>`.
- Commits pequeños y frecuentes, en español: `feat(render): línea con Bresenham`, `fix(audio): volumen al pausar`.
  Prefijos: `feat`, `fix`, `refactor`, `docs`, `style`.
- **Cada uno hace commits con su propia cuenta** (se evalúa la contribución individual). Aunque la IA escriba el código,
  lo sube quien lo revisó y lo entiende.
- Pull request → lo aprueba otro integrante → merge a `main`. Antes de abrir el PR: compilar sin errores y probar la app.
- Archivos compartidos (`IScene`, `SceneContext`, `AudioFrame`, `Canvas`, `SceneRegistry`, `MainForm`): se cambian
  solo avisando al grupo. Registrar una escena nueva = una línea en `Scenes/SceneRegistry.cs`.

---

## 11. Trabajar con la IA

La guía paso a paso (cómo preparar Claude Code u OpenCode, qué decirle, ejemplos) está en
[`docs/GUIA_IA.md`](GUIA_IA.md). Las reglas que la IA sigue están en [`AGENTS.md`](../AGENTS.md).

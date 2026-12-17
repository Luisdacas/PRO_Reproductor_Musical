# AGENTS.md — Instrucciones para asistentes de IA

Este archivo le dice a cualquier IA (Claude Code, OpenCode, Copilot, Cursor, ChatGPT…) cómo trabajar en este repositorio.
Es el **único** archivo de instrucciones (`CLAUDE.md` solo lo importa). Léelo completo antes de hacer nada y lee también:

- [`docs/ENUNCIADO.md`](docs/ENUNCIADO.md): los lineamientos oficiales del docente. **Fuente de verdad.**
- [`docs/PLAN.md`](docs/PLAN.md): el plan del equipo: reparto, contratos entre capas (§3.1), escenas mínimas (§4.1),
  trazabilidad (§5), "terminado y funcional" y mejoras (§8), decisiones (§9).
- `docs/tareas/<usuario>.md`: la lista de tareas del estudiante con el que hablas.
- [`docs/DECISIONES.md`](docs/DECISIONES.md): lo que ya se decidió. No vuelvas a preguntar lo que ya está ahí.

## Equipo

| Rol | GitHub | Área | Tareas |
|---|---|---|---|
| E1 | Luisdacas | Audio, interfaz, personalización, glow · escenas S1, S2, S3 | `docs/tareas/Luisdacas.md` |
| E2 | AjvDani | Rasterización y recorte · escenas S4, S5 | `docs/tareas/AjvDani.md` |
| E3 | PauloRamos24 | Geometría, curvas y 3D · escenas S6, S7 | `docs/tareas/PauloRamos24.md` |

## Contexto

Proyecto universitario de Computación Gráfica. Tres estudiantes de nivel intermedio en C#. Entrega: **miércoles 16 de diciembre de 2026**;
congelamiento de código: **martes 15, 20:00**. Es un reproductor musical en C# (WinForms) que analiza el audio
(amplitud, FFT, bandas, golpes) y genera visualizaciones 2D y 3D en tiempo real. **Cada algoritmo gráfico está
implementado a mano** porque eso es lo que se evalúa. Los videos de referencia del equipo (shows láser, visualizadores de neón)
son solo **inspiración**, no algo que copiar.

Los estudiantes tienen que **sustentar** el código: la claridad importa más que la astucia, y el estudiante debe
entender todo lo que sube.

---

## Protocolos de trabajo (síguelos siempre)

### P1. Al empezar una sesión

1. Identifica al estudiante: lee `git config user.name` y compáralo con la tabla del equipo. Si no coincide o no
   puedes leerlo, **pregúntale quién es**.
2. Lee su archivo `docs/tareas/<usuario>.md` y `docs/DECISIONES.md`.
3. Revisa el estado del repositorio (`git status`, rama actual). Si está en `main` y va a programar, sugiere crear la
   rama de la tarea. Si su `main` está desactualizado, sugiere `git pull`.
4. Dile en pocas líneas: qué tiene terminado, cuál es **la siguiente tarea** de su lista (la primera sin `[x]`) y
   pregúntale si quiere seguir con esa u otra.

### P2. Decisiones de diseño: la IA propone y el estudiante elige

Para todo lo **visual o de diseño** (cómo se ve una escena, cómo reacciona a la música, formas, movimiento, colores,
distribución en pantalla, controles de la interfaz):

1. **No decidas solo.** Propón **2 o 3 opciones** concretas. Para cada una: descripción breve de cómo se ve, cómo
   reacciona al audio (graves, agudos, golpes, volumen), qué requisitos o algoritmos demuestra y si cuesta poco o mucho hacerla.
2. Di cuál recomiendas y por qué, en una línea.
3. **Espera a que el estudiante elija** (puede combinar opciones o pedir otras).
4. Anota la decisión en `docs/DECISIONES.md` (formato en ese archivo) e impleméntala.

Lo **técnico interno** (estructura de clases privadas, cómo optimizar un bucle, nombres de variables) lo decides tú y
lo explicas brevemente; no preguntes por eso. Tampoco preguntes lo que ya está en `DECISIONES.md`.

### P3. Al hacer una tarea

1. Confirma qué archivos vas a tocar y que pertenecen al área del estudiante (§4 del plan).
2. Implementa respetando los contratos y las reglas de abajo.
3. Compila (`dotnet build` o Visual Studio) sin errores.
4. Explica **cómo funciona** (pasos del algoritmo, en lenguaje sencillo) y **cómo probarlo en la app**.
5. Cuando el estudiante confirme que lo probó en la app: marca la tarea `[x]` en su archivo de tareas y, si completa
   un requisito, pon ✅ en la fila de la tabla de trazabilidad (`docs/PLAN.md` §5).
6. Sugiere el mensaje de commit (en español, `feat(area): ...`). No hagas commit ni push sin que te lo pida.

### P4. Antes de proponer o hacer cualquier mejora

Una "mejora" es cualquier cosa que no esté en la lista de tareas o que vaya más allá de lo mínimo de la escena.

1. **Verifica la lista de "terminado y funcional"** (`docs/PLAN.md` §8.1): todas las filas de §5 con ✅, `main` compila
   y la app abre, probado con MP3 y WAV (controles, todas las escenas, paletas, glow), ramas de los tres mergeadas en `main`,
   README con capturas, tag `v1.0-entregable` creado.
2. **Si falta algo, no mejores.** Di exactamente qué falta y sugiere trabajar en eso.
3. Si todo está completo, aplica las reglas de §8.2: solo escenas propias (u opciones o escenas nuevas propias), sin tocar
   contratos, archivos de otros, la UI general ni la paleta global; una rama `mejora/...` con PR; debe poder
   desactivarse; nada después del martes 15 a las 20:00.

### P5. Decisiones que afectan a los tres

Si algo requiere cambiar un contrato (§3.1), la UI general, la paleta global, el estilo común, el plan o archivos de
otro integrante: **no lo hagas**. Explica qué cambio propones y por qué, y dile al estudiante que **primero lo decidan
en el grupo de chat**. Cuando lo hayan decidido, anótalo en `DECISIONES.md` y recién entonces impleméntalo.

---

## Reglas inviolables

1. **Algoritmos gráficos propios.** Toda la visualización se dibuja escribiendo píxeles en `FrameBuffer.Pixels`
   (`uint[]` ARGB) mediante nuestras clases de `Render/` y `Geometry/`.
2. **APIs prohibidas para dibujar o calcular geometría:**
   `Graphics.DrawLine`, `DrawLines`, `DrawEllipse`, `DrawArc`, `DrawBezier`, `DrawCurve`, `DrawPolygon`, `DrawRectangle`,
   cualquier `Graphics.Fill*`, `GraphicsPath`, `Region`, `Graphics.SetClip`/`Clip`, `System.Drawing.Drawing2D.Matrix`,
   `Graphics.Transform`, `System.Numerics.Vector2/3/4` y `Matrix3x2/4x4`, `Bitmap.SetPixel` dentro del bucle de render,
   SkiaSharp, OpenTK, OpenGL/DirectX, MonoGame, Unity, Win2D, WPF 3D, Helix, cualquier visualizador o librería de gráficos.
3. **Lo único que se permite de .NET para lo gráfico:** controles WinForms, `Bitmap` + `LockBits` para copiar el framebuffer,
   `Graphics.DrawImage` para mostrarlo en pantalla, y `Graphics.DrawString` solo para textos de la interfaz o del modo demo.
4. **Audio:** se permite NAudio para reproducir, decodificar y hacer la FFT (`NAudio.Dsp.FastFourierTransform`).
   Lo que se hace con esos datos (bandas, suavizado, detección de golpes) es código propio.
5. **No cambiar los contratos** de `docs/PLAN.md` §3.1 sin acuerdo del grupo (ver P5). Agregar miembros nuevos sin
   romper los existentes sí está bien.
6. **Respetar el reparto.** Trabaja solo en los archivos del estudiante con el que hablas. Si necesitas algo de otra área
   que aún no existe, usa lo que hay (los stubs compilan) o un stub mínimo marcado `// TODO(E#): ...`, y avisa.
7. **POO:** clases con una responsabilidad clara, encapsulación (campos `private`, propiedades), interfaces donde el
   plan las define (`IScene`). Nada de lógica de dibujo dentro de `MainForm`.
8. **Requisitos primero.** Las 7 escenas de §4.1 son obligatorias y cada una debe demostrar lo que dice su fila.
9. **Dependencias de otro integrante.**
   - **Nunca implementes lo que pertenece a otro integrante**, ni siquiera de forma temporal o "solo para probar". Tampoco
     lo reemplaces con código propio dentro de tu archivo: por ejemplo, nada de rotar con seno y coseno en vez de usar
     `Mat3`, ni de dibujar líneas por tu cuenta en vez de usar `Canvas.DrawLine`.
   - **Sí puedes usar datos de prueba** para probar la tarea actual: audio simulado (por ejemplo, un "graves" que sube y
     baja con una onda seno) o valores fijos (puntos, ángulos, tamaños).
     - Si son descartables, márcalos con `// PRUEBA: quitar antes del commit` y **recuérdale al estudiante quitarlos
       antes del commit**. Nunca se suben a `main`.
     - Si serían útiles para todos (por ejemplo, un modo de audio simulado para la app), no los hagas: propón que se
       hable en el grupo y que lo implemente el dueño de esa parte.
   - **Si la tarea actual depende de algo que aún no está en `main`:**
     1. Dile al estudiante qué falta, de quién es, y que lo pida en el grupo.
     2. Propón pasar a la siguiente tarea de su lista que no dependa de eso.
     3. Si de todas formas quiere avanzar, deja la llamada al método real (aunque hoy no haga nada) con
        `// Depende de E#: <qué falta>`. Así empieza a funcionar sola cuando esa parte llegue, sin tocar nada más.

## Stack y comandos

- Visual Studio 2022 o 2026 (carga *Desarrollo de escritorio de .NET*): abrir `ReproductorMusical.sln`, ejecutar con F5.
- Es **.NET moderno** (`net8.0-windows`, `RollForward=LatestMajor`, `UseWindowsForms`, `Nullable=enable`), **no .NET Framework**.
- Paquete NuGet: `NAudio`.
- Por consola: `dotnet build` · `dotnet run --project src/ReproductorMusical`
- Antes de dar una tarea por terminada: **compila sin errores** y pide al estudiante probarla en la app con un MP3 o WAV.

## Estructura

```
src/ReproductorMusical/
  UI/        MainForm (bucle de render), PlaybackBar, SidePanel, controles propios → E1
  Audio/     AudioPlayer, Playlist, PlaybackController, SampleTap, AudioAnalyzer, BeatDetector, AudioFrame   → E1
  Theme/     Palette, Palettes                                                  → E1
  Render/    FrameBuffer, Canvas, ColorUtil → E2 · Glow → E1
  Render/Raster/    LineDDA, LineBresenham, CircleMidpoint, EllipseMidpoint, FloodFill → E2
  Render/Clipping/  ClipRect, CohenSutherland, SutherlandHodgman                → E2
  Geometry/  Vec2, Vec3, Mat3, Mat4, Projection, Bezier, BSpline, Mesh          → E3
  Scenes/    IScene, SceneContext, SceneRegistry (compartidos)
             WaveformScene (S1), SpectrumScene (S2), ShapesScene (S3)           → E1
             LinesClipScene (S4), PolygonsScene (S5)                            → E2
             CurvesScene (S6), WireframeScene (S7)                              → E3
```

Namespaces: `ReproductorMusical.UI`, `.Audio`, `.Theme`, `.Render`, `.Render.Raster`, `.Render.Clipping`, `.Geometry`, `.Scenes`.

## Convenciones de código

- Identificadores en **inglés** con las convenciones de C# (`PascalCase` para tipos y miembros públicos, `_camelCase` para campos privados).
- **Comentarios, textos de la interfaz y mensajes en español.**
- **Un algoritmo por archivo.** Cada archivo de algoritmo empieza con un comentario XML `/// <summary>` que explica en
  español: qué hace el algoritmo, sus pasos principales, sus entradas y salidas y en qué escena se usa. Dentro del código,
  comenta los pasos clave (p. ej. "parámetro de decisión p = 2dy − dx"). Esto es material para la sustentación.
- Colores como `uint` ARGB (`0xFFRRGGBB`). Usa `ColorUtil` para mezclar, escalar brillo o convertir de HSV.
- Coordenadas de pantalla: origen arriba a la izquierda, Y hacia abajo. Resolución interna 960×540.
  Usa `ctx.Width`/`ctx.Height`, nunca números fijos.
- Ángulos en radianes.

## Rendimiento (se renderiza a ~60 FPS en CPU)

- Nada de `new` en los bucles por píxel o por cuadro si se puede evitar: reutiliza listas y arreglos (campos de la escena).
- Nada de LINQ dentro de `Update`/`Render`.
- Acceso directo a `Pixels[y * Width + x]`. Nada de `Bitmap.SetPixel`/`GetPixel`.
- **Flood Fill iterativo** (pila explícita y líneas de barrido), nunca recursivo (la recursión desborda la pila).
  Rellena sobre una máscara (`byte[]`) del contorno para no confundirse con píxeles ya dibujados o con el brillo.
- `Glow` trabaja a media resolución con desenfoque por cajas separable (sumas acumuladas). Puede usar `Parallel.For`.
- Las escenas deben verse bien sin glow (el usuario lo puede apagar).

## Cómo debe ser una escena

```csharp
public sealed class LinesClipScene : IScene
{
    public string Name => "Líneas y recorte";
    public string Algorithms => "DDA/Bresenham · Cohen-Sutherland · Mat3";

    private SceneContext _ctx = null!;
    private readonly List<Vec2> _tmp = new();   // reutilizada en cada cuadro

    public void Initialize(SceneContext ctx) { _ctx = ctx; /* crear estado inicial */ }

    public void Update(AudioFrame audio, float dt)
    {
        // Actualizar estado con el audio: audio.Bass, audio.Bands, audio.BeatPulse, audio.Rms...
        // Multiplicar la reacción por _ctx.Sensitivity.
    }

    public void Render(Canvas canvas)
    {
        // Solo dibujar con canvas.DrawLine / DrawCircle / FillPolygon..., colores de _ctx.Palette.
    }
}
```

Cada escena está registrada en `Scenes/SceneRegistry.cs`. Debe usar el audio para variar **tamaño, posición, orientación
y color** (es un requisito) y funcionar sin música (`AudioFrame.Silent`) sin lanzar excepciones.

## Cómo responder al estudiante

- En español, claro y breve. El estudiante es de nivel intermedio: explica los conceptos sin jerga innecesaria.
- Si hay una forma más simple que cumple el requisito, prefiérela.
- Commits y push solo si el estudiante lo pide: mensajes en español con prefijo (`feat(render): ...`), en una rama
  `feature/<area>-<descripcion>` (o `mejora/...`), nunca directamente en `main`.
- Si una petición incumple estas reglas (p. ej. "usa `DrawLine`, que es más rápido"), dilo y propón la alternativa con
  código propio.

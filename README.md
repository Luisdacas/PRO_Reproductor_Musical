# Reproductor Musical con Visualizaciones

Aplicación de escritorio en **C#** que reproduce archivos **MP3/WAV** y transforma la señal de audio en
**visualizaciones 2D y 3D en tiempo real**. Toda la visualización se dibuja con **algoritmos de computación gráfica
implementados a mano**: rasterización de líneas, círculos y elipses, relleno, recorte, curvas paramétricas,
transformaciones geométricas y proyección en perspectiva.

Proyecto de la asignatura de Computación Gráfica, Universidad de las Fuerzas Armadas ESPE.

## Capturas

| | |
|---|---|
| ![S1 · Forma de onda](docs/capturas/s1-forma-de-onda.png)<br>S1 · Forma de onda | ![S2 · Espectro](docs/capturas/s2-espectro.png)<br>S2 · Espectro |
| ![S3 · Figuras](docs/capturas/s3-figuras.png)<br>S3 · Figuras | ![S4 · Líneas y recorte](docs/capturas/s4-lineas-y-recorte.png)<br>S4 · Líneas y recorte |
| ![S5 · Polígonos](docs/capturas/s5-poligonos.png)<br>S5 · Polígonos | ![S6 · Curvas](docs/capturas/s6-curvas.png)<br>S6 · Curvas |
| ![S7 · Wireframe 3D](docs/capturas/s7-wireframe-3d.png)<br>S7 · Wireframe 3D | |

## Funcionalidades

- **Reproductor:** cargar MP3/WAV, reproducir, pausar, detener, volumen y barra de progreso.
- **Análisis de audio:** amplitud (RMS), espectro por FFT, 32 bandas de frecuencia, graves/medios/agudos y detección de golpes.
- **Escenas visuales** (las 7 son obligatorias; su diseño final lo decide cada dueño):

| Escena | Qué demuestra | Algoritmos principales |
|---|---|---|
| S1 · Forma de onda | Amplitud de la señal en función del tiempo | DDA/Bresenham |
| S2 · Espectro | Barras dinámicas por banda de frecuencia | FFT, Flood Fill |
| S3 · Figuras | Círculos y elipses sincronizados con el audio | Punto medio (círculo y elipse), transformaciones 2D |
| S4 · Líneas y recorte | Líneas que rotan y se recortan al área visible | DDA/Bresenham, Cohen-Sutherland, transformaciones 2D |
| S5 · Polígonos | Polígonos rellenos y recortados | Flood Fill, Sutherland-Hodgman, transformaciones 2D |
| S6 · Curvas | Curvas paramétricas animadas | Bézier, B-Spline, transformaciones 2D |
| S7 · Wireframe 3D | Modelos 3D en alambre | Transformaciones 3D, proyección en perspectiva |

- **Personalización:** selección de escena, paleta de colores, sensibilidad, efecto de brillo (glow), algoritmo de línea
  (DDA o Bresenham) y tamaño del área de recorte.
- **Modo demo:** muestra el área de recorte, los algoritmos activos de cada escena y los FPS.

## Algoritmos implementados

| Algoritmo | Archivo |
|---|---|
| DDA | `src/ReproductorMusical/Render/Raster/LineDDA.cs` |
| Bresenham | `src/ReproductorMusical/Render/Raster/LineBresenham.cs` |
| Punto medio: círculo | `src/ReproductorMusical/Render/Raster/CircleMidpoint.cs` |
| Punto medio: elipse | `src/ReproductorMusical/Render/Raster/EllipseMidpoint.cs` |
| Flood Fill | `src/ReproductorMusical/Render/Raster/FloodFill.cs` |
| Cohen-Sutherland | `src/ReproductorMusical/Render/Clipping/CohenSutherland.cs` |
| Sutherland-Hodgman | `src/ReproductorMusical/Render/Clipping/SutherlandHodgman.cs` |
| Bézier (De Casteljau) | `src/ReproductorMusical/Geometry/Bezier.cs` |
| B-Spline cúbica uniforme | `src/ReproductorMusical/Geometry/BSpline.cs` |
| Transformaciones 2D (matrices 3×3) | `src/ReproductorMusical/Geometry/Mat3.cs` |
| Transformaciones 3D (matrices 4×4) | `src/ReproductorMusical/Geometry/Mat4.cs` |
| Proyección en perspectiva | `src/ReproductorMusical/Geometry/Projection.cs` |
| FFT (NAudio) + bandas y detección de golpes | `src/ReproductorMusical/Audio/AudioAnalyzer.cs` |
| Brillo (glow) | `src/ReproductorMusical/Render/Glow.cs` |

## Requisitos

- Windows 10/11
- Visual Studio 2022/2026 con *Desarrollo de escritorio de .NET* (abrir `ReproductorMusical.sln` y F5), o el [SDK de .NET 8](https://dotnet.microsoft.com/download) o superior

## Compilar y ejecutar

```powershell
git clone https://github.com/Luisdacas/PRO_Reproductor_Musical.git
cd PRO_Reproductor_Musical
dotnet run --project src/ReproductorMusical
```

## Arquitectura

```
src/ReproductorMusical/
├── UI/          Ventana principal, panel de controles y bucle de render
├── Audio/       Reproducción (NAudio) y análisis de la señal
├── Theme/       Paletas de color
├── Render/      Framebuffer propio, lienzo, brillo
│   ├── Raster/      Líneas, círculos, elipses, relleno
│   └── Clipping/    Recorte de líneas y polígonos
├── Geometry/    Vectores, matrices, curvas, proyección, mallas 3D
└── Scenes/      Una clase por visualización (interfaz IScene)
```

Las restricciones técnicas, los contratos entre capas y el reparto del trabajo están en [`docs/PLAN.md`](docs/PLAN.md).

## Equipo

| Integrante | Responsabilidad |
|---|---|
| [Luisdacas](https://github.com/Luisdacas) | Audio, interfaz, personalización, glow; escenas S1, S2 y S3 |
| [AjvDani](https://github.com/AjvDani) | Rasterización y recorte; escenas S4 y S5 |
| [PauloRamos24](https://github.com/PauloRamos24) | Geometría, curvas y 3D; escenas S6 y S7 |


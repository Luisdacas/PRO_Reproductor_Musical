# Tareas de Luisdacas (E1): audio, interfaz y personalización

**Tu área:** `Audio/`, `UI/`, `Theme/`, `Render/Glow.cs` y las escenas **S1 Forma de onda**, **S2 Espectro** y **S3 Figuras**.
**Reglas:** [`AGENTS.md`](../../AGENTS.md) · **Plan:** [`PLAN.md`](../PLAN.md) · **Decisiones:** [`DECISIONES.md`](../DECISIONES.md)

Haz las tareas **en orden**, de arriba hacia abajo. Marca `[x]` cuando la hayas **probado en la app**.
Cada tarea = una rama `feature/...` → PR → lo revisa **PauloRamos24** → merge a `main`.

**Ya viene en el esqueleto:** `AudioFrame`, `Palette` básica, `MainForm` con el bucle de render (ventana, framebuffer, timer
y selector de escena) y `ControlPanel` con los controles colocados pero sin funcionar.

**Lo que necesitas de otros:**
- Líneas (`Canvas.DrawLine`) de **AjvDani**: es su primera tarea. Hasta que esté en `main`, tus escenas no dibujarán nada,
  pero puedes avanzar con el audio.
- Círculos y elipses (S3) y Flood Fill (S2) de **AjvDani**: llegan en sus tareas 3 y 5.

---

## Núcleo (primero: los demás dependen de esto para que sus escenas reaccionen a la música)

- [ ] **1. Reproductor** (`Audio/AudioPlayer.cs`, `Audio/SampleTap.cs`)
  Cargar MP3/WAV, reproducir, pausar, detener, volumen, posición y duración, con NAudio (`AudioFileReader` + `WaveOutEvent`).
  `SampleTap` envuelve el audio y guarda una copia de las últimas muestras en un buffer circular.
  *Hecho cuando:* desde código se carga un MP3 y un WAV, suenan, y se pueden pausar, detener y cambiar de volumen.

- [ ] **2. Controles del reproductor** (`UI/ControlPanel.cs`)
  Botón abrir archivo (solo `.mp3` y `.wav`), play/pausa, stop, slider de volumen, barra de progreso con el tiempo.
  *Hecho cuando:* todo se controla desde la ventana, sin errores al pulsar botones sin archivo cargado.

- [ ] **3. Análisis de audio** (`Audio/AudioAnalyzer.cs`)
  RMS, ventana de Hann → FFT de NAudio (1024 muestras) → 512 magnitudes → 32 bandas logarítmicas → graves/medios/agudos,
  con suavizado (sube rápido, baja lento) y auto-ganancia para que todo quede en [0, 1].
  *Hecho cuando:* `GetFrame()` devuelve un `AudioFrame` cuyos valores se mueven con la música (verificar con el modo demo o
  imprimiendo valores).

- [ ] **4. Detección de golpes** (`Audio/BeatDetector.cs`)
  Compara la energía de graves con su promedio del último segundo; `IsBeat` y `BeatPulse` (1 en el golpe y decae a 0).
  *Hecho cuando:* `BeatPulse` salta al ritmo del bombo en una canción con ritmo marcado.

## Escenas (la IA te propone opciones de diseño y tú eliges)

- [ ] **5. S1 Forma de onda** (`Scenes/WaveformScene.cs`)
  *Debe demostrar:* amplitud vs. tiempo dibujada con DDA/Bresenham; color según la intensidad.
  *Hecho cuando:* la onda se mueve con la música, cambia al seleccionar DDA o Bresenham y su diseño está anotado en DECISIONES.

- [ ] **6. S2 Espectro** (`Scenes/SpectrumScene.cs`)
  *Debe demostrar:* barras por banda de frecuencia **rellenas con Flood Fill** (`Canvas.FillPolygon`), altura y color según la banda.
  *Hecho cuando:* las barras siguen la música y están rellenas.

- [ ] **7. Paletas** (`Theme/Palettes.cs`)
  5–6 paletas (fondo + colores + degradado con `Sample(t)`) y selector en la interfaz.
  *Hecho cuando:* al cambiar la paleta cambian los colores de todas las escenas.

- [ ] **8. S3 Figuras** (`Scenes/ShapesScene.cs`)
  *Debe demostrar:* **círculos y elipses** (punto medio) que cambian **tamaño, posición y color** con el audio.
  *Hecho cuando:* se ven círculos y elipses reaccionando a la música.

## Personalización y acabado

- [ ] **9. Panel de personalización** (`UI/ControlPanel.cs`)
  Sensibilidad, algoritmo de línea (DDA/Bresenham → `Canvas.LineMode`), tamaño del área de recorte (→ `Canvas.Clip`),
  glow sí/no + intensidad, modo demo.
  *Hecho cuando:* cada control cambia algo visible en la app.

- [ ] **10. Glow** (`Render/Glow.cs`)
  Post-proceso: extraer zonas brillantes → media resolución → desenfoque por cajas separable → sumar al framebuffer.
  *Hecho cuando:* activarlo da el efecto de neón sin bajar de unos 30 FPS.

- [ ] **11. Modo demo** (`UI/MainForm.cs`)
  Muestra borde del área de recorte (`Canvas.DrawClipBorder`), nombre de la escena, `IScene.Algorithms` y FPS.
  *Hecho cuando:* se activa y desactiva desde el panel.

## Cierre (todos)

- [ ] Revisar los PR de **AjvDani** y poder explicar su código (rasterización y recorte).
- [ ] Prueba completa con un MP3 y un WAV (PLAN §8.1 c).
- [ ] Capturas de S1, S2 y S3 para el README.
- [ ] Sección del informe sobre audio, interfaz y personalización (cuando llegue el formato).
- [ ] Ensayo de la sustentación: explicar un módulo de otro integrante.

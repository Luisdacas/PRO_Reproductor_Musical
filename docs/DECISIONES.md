# Registro de decisiones

Aquí se anota **todo lo que se decide**, para que los tres (y sus IAs) lo sepan y no se vuelva a discutir.

- Decisiones de **una persona** (diseño de su escena, opciones elegidas): las anota la IA o el estudiante al decidir.
- Decisiones que **afectan a los tres**: primero se acuerdan en el grupo de chat; después se anotan aquí.
- Agregar las nuevas **al final**, con el número siguiente. No borrar decisiones viejas: si cambian, se agrega una
  nueva que diga "reemplaza a D-00X".

**Formato:**

```
## D-00X · <título corto>
- Fecha: AAAA-MM-DD · Quién: <usuario o "grupo"> · Área: <escena o módulo>
- Decisión: <qué se eligió>
- Alternativas descartadas: <opciones que no se eligieron>
- Afecta a: <solo a mí / a todos>
```

---

## D-001 · Tecnología
- Fecha: 2026-12-12 · Quién: grupo · Área: todo el proyecto
- Decisión: C# con WinForms sobre .NET 8 (`net8.0-windows`, `RollForward=LatestMajor`), Visual Studio, NAudio para audio y FFT.
  Todo el dibujo se hace en un framebuffer propio (`uint[]`, 960×540); Windows solo muestra la imagen final.
- Alternativas descartadas: WPF; .NET Framework.
- Afecta a: todos

## D-002 · Reparto
- Fecha: 2026-12-12 · Quién: grupo · Área: todo el proyecto
- Decisión: cada integrante es dueño de una capa del núcleo y de escenas propias. Luisdacas (E1): audio, interfaz,
  personalización, glow, escenas S1–S3. AjvDani (E2): rasterización y recorte, escenas S4–S5. PauloRamos24 (E3):
  geometría, curvas y 3D, escenas S6–S7. Se trabaja en paralelo entre personas y en orden dentro de cada lista de tareas.
- Alternativas descartadas: cada uno solo hace animaciones; trabajo por turnos.
- Afecta a: todos

## D-003 · Escenas mínimas y diseño
- Fecha: 2026-12-12 · Quién: grupo · Área: escenas
- Decisión: 7 escenas obligatorias (PLAN §4.1) que cubren todos los requisitos. Cómo se ve cada una lo decide su dueño
  con la IA (2–3 opciones, el estudiante elige, se anota aquí). Los videos de referencia son solo inspiración.
- Alternativas descartadas: escenas totalmente libres.
- Afecta a: todos

## D-004 · Efecto de brillo (glow)
- Fecha: 2026-12-12 · Quién: grupo · Área: Render
- Decisión: sí habrá glow, como post-proceso propio que se puede activar y desactivar. Lo implementa E1.
- Alternativas descartadas: sin glow.
- Afecta a: todos

## D-005 · Mejoras solo con el proyecto terminado
- Fecha: 2026-12-12 · Quién: grupo · Área: todo el proyecto
- Decisión: las mejoras solo se permiten cuando se cumple la lista de "terminado y funcional" (PLAN §8.1) y existe el tag
  `v1.0-entregable`. Reglas de PLAN §8.2. Congelamiento de código: martes 15, 20:00.
- Afecta a: todos

## D-006 · Decisiones compartidas
- Fecha: 2026-12-12 · Quién: grupo · Área: organización
- Decisión: si algo afecta a los tres, primero se decide en el grupo de chat y luego se anota aquí.
- Afecta a: todos

---
<!-- Nuevas decisiones debajo de esta línea -->

## D-007 · Diseño de S1 Forma de onda: onda espejo
- Fecha: 2026-12-14 · Quién: Luisdacas · Área: S1
- Decisión: la onda y su reflejo, como alas simétricas. Cada tramo toma color según su amplitud, los graves separan
  las dos mitades y cada golpe da un destello.
- Alternativas descartadas: línea láser simple; onda circular.
- Afecta a: solo a mí

## D-008 · Diseño de S2 Espectro: barras con picos
- Fecha: 2026-12-14 · Quién: Luisdacas · Área: S2
- Decisión: 32 barras desde abajo rellenas con Flood Fill, color según la banda, un pico sobre cada barra que se queda
  un momento y cae despacio, y cada golpe aclara los colores.
- Alternativas descartadas: barras clásicas sin picos; espectro espejo desde el centro.
- Afecta a: solo a mí

## D-009 · Paletas de color: juego neón
- Fecha: 2026-12-14 · Quién: Luisdacas · Área: Theme
- Decisión: además de "Láser azul", las paletas Cyberpunk, Matrix, Fuego, Atardecer y Arcoíris, con fondo casi negro.
- Alternativas descartadas: juego "naturaleza" (Océano, Bosque, Aurora, Lava, Atardecer).
- Afecta a: todos

## D-010 · Diseño de S3 Figuras: burbujas
- Fecha: 2026-12-14 · Quién: Luisdacas · Área: S3
- Decisión: círculos y elipses que suben desde abajo balanceándose. Cada golpe crea un grupo, el tamaño y el color
  salen de una banda de frecuencia, los agudos estiran las elipses y cada golpe aclara los colores.
- Ajuste tras probarla: menos burbujas en pantalla y reacción más marcada (con cada golpe crecen y aceleran).
- Alternativas descartadas: latido central con órbitas; rejilla de anillos.
- Afecta a: solo a mí

## D-011 · Diseño de S4 Líneas y recorte: abanicos láser
- Fecha: 2026-12-14 · Quién: AjvDani · Área: S4 (`Scenes/LinesClipScene.cs`)
- Decisión: emisores en la parte de abajo lanzan abanicos de haces largos (salen de la pantalla) que barren de lado a
  lado, rotados con `Mat3.RotationAround` y recortados con Cohen-Sutherland (`DrawLine`) contra un área de recorte
  visible (`DrawClipBorder`). Graves → apertura del abanico (tamaño); medios → velocidad del barrido (orientación) y
  vaivén de los emisores (posición); agudos → más haces y más brillo; golpe → el barrido cambia de sentido y los colores
  rotan en la paleta (color); volumen → el área de recorte respira. El área de la escena siempre queda dentro del área
  que elige el usuario con el slider "Recorte".
- Alternativas descartadas: ventana escáner (lupa que recorre una telaraña de líneas); túnel de cuadros concéntricos.
- Afecta a: solo a mí

## D-012 · Diseño de S5 Polígonos: ventana hexagonal
- Fecha: 2026-12-14 · Quién: AjvDani · Área: S5 (`Scenes/PolygonsScene.cs`)
- Decisión: un hexágono grande gira en el centro como una ventana. Detrás flotan triángulos, cuadrados y pentágonos
  rellenos con Flood Fill, y solo se ve la parte que queda dentro del hexágono: cada uno se recorta con
  Sutherland-Hodgman contra el hexágono, y después contra el área del usuario (slider "Recorte"). Graves → la ventana
  crece (tamaño); medios → la ventana y los polígonos giran más rápido (orientación); agudos → los polígonos brillan
  más; golpe → los polígonos salen empujados hacia afuera (posición) y los colores avanzan en la paleta (color).
- Alternativas descartadas: polígono central con satélites; lluvia de polígonos (se parecía a las burbujas de S3).
- Afecta a: solo a mí

## D-013 · Diseño de S7 Malla 3D Wireframe: figura que rota y late
- Fecha: 2026-12-14 · Quién: PauloRamos24 · Área: S7 (`Scenes/WireframeScene.cs`)
- Decisión: Malla 3D en el centro que gira en X e Y continuamente. Graves → acercan o alejan la figura de la cámara (traslación en Z); agudos → aceleran el giro; golpes (beat) → agrandan la escala un instante (latido) y cada 4 golpes cambia de figura (cubo → esfera → toro); silencio → gira suavemente. El color sale de la paleta activa. Demuestra `Mat4` (escala, rotación, traslación) y perspectiva.
- Alternativas descartadas: túnel estático de wireframes; pirámide geométrica oscilante sin cambio de forma.
- Afecta a: solo a mí

## D-014 · Diseño de S6 Curvas: Caleidoscopio de curvas (Opción 1)
- Fecha: 2026-12-14 · Quién: PauloRamos24 · Área: S6 (`Scenes/CurvesScene.cs`)
- Decisión: un caleidoscopio simétrico con 8 pétalos de curva Bézier en el centro rodeados por un anillo cerrado de curva B-Spline. Los puntos de control de las curvas oscilan con las bandas de frecuencia (graves, medios, agudos) para que "respiren". La rotación global gira más rápido con los agudos y cada golpe (`BeatPulse`) expande momentáneamente la escala de toda la escena. Las líneas se dibujan usando `canvas.DrawPolyline` con los colores de la paleta activa.
- Alternativas descartadas: Opción 2 (Ondas armónicas superpuestas); Opción 3 (Túnel espiral de Béziers).
- Afecta a: solo a mí

## D-015 · Interfaz tipo reproductor musical (versión personal, sin integrar)
- Fecha: 2026-12-16 · Quién: AjvDani · Área: UI (rama `mejora/interfaz`)
- Decisión: barra inferior con la canción, controles centrados, progreso y volumen; panel derecho plegable con las pestañas
  Música (lista de canciones) y Visuales (escena, paleta, efecto, técnico); pantalla completa (F11) con controles que se
  ocultan solos. El color de acento sale de la paleta. Deslizadores, botón de reproducir, interruptores y muestras de
  paleta se dibujan con nuestro `Canvas`. Reemplaza a `ControlPanel`.
- Alternativas descartadas: barra ordenada (A); solo panel lateral (B); solo inmersiva (C).
- Estado: **no está acordada por el grupo** y se hizo después del congelamiento (D-005). No forma parte de la entrega; para
  llevarla a `main` deben aceptarla los tres (D-006), y habría que actualizar las menciones a `ControlPanel` en AGENTS y PLAN.
- Afecta a: solo a mí mientras siga en su rama; a todos si se integra

## D-016 · Se integra la interfaz tipo reproductor
- Fecha: 2026-12-16 · Quién: grupo (acuerdo comunicado por AjvDani) · Área: UI
- Decisión: la interfaz de D-015 pasa a `main`, aunque es posterior al congelamiento (D-005). Cambia el estado de D-015.
  La versión anterior queda en el tag `v1.0.1`.
- Alternativas descartadas: dejarla solo en la rama `mejora/interfaz`.
- Afecta a: todos

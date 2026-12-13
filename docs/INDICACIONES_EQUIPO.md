# Proyecto Reproductor Musical: cómo vamos a trabajar 🎵

Repositorio: https://github.com/Luisdacas/PRO_Reproductor_Musical
Entrega: **miércoles 16 de diciembre**. Congelamiento de código: **martes 15, 20:00**.

## Cómo trabajamos

- Cada uno tiene **su parte** y trabajamos **en paralelo**: cada uno toca solo sus archivos y **nadie tiene que esperar
  a otro para empezar**.
- Dentro de tu parte vas **en orden**, según tu lista de tareas.
- Cómo se ve cada escena lo decide su dueño junto con la IA (ella propone opciones y tú eliges). Lo único obligatorio
  es cubrir los requisitos del enunciado.
- **Las mejoras solo se hacen cuando el proyecto ya esté terminado y funcionando** (ver `docs/PLAN.md` §8).

| Integrante | Su parte | Escenas |
|---|---|---|
| **Luisdacas** | Audio (reproductor, FFT, golpes), interfaz, paletas, brillo (glow) | S1 Forma de onda · S2 Espectro · S3 Figuras |
| **AjvDani** | Líneas (DDA/Bresenham), círculos y elipses, Flood Fill, recorte (Cohen-Sutherland, Sutherland-Hodgman) | S4 Líneas y recorte · S5 Polígonos |
| **PauloRamos24** | Matrices 2D/3D, proyección en perspectiva, Bézier, B-Spline, mallas 3D | S6 Curvas · S7 Wireframe 3D |

## Qué hay en el repositorio

| Archivo | Para qué |
|---|---|
| `docs/tareas/<tu usuario de GitHub>.md` | **Tu lista de tareas**, en orden. Ahí está lo que te toca |
| `docs/GUIA_IA.md` | Cómo preparar todo y cómo trabajar con la IA (Claude Code u OpenCode) |
| `docs/PLAN.md` | Plan completo, reparto y tabla de requisitos |
| `docs/DECISIONES.md` | Lo que ya decidimos |
| `docs/ENUNCIADO.md` | Los lineamientos del profe |
| `AGENTS.md` | Las reglas que sigue la IA. **No modificar** |

## Dependencias entre integrantes

Nadie se queda parado: mientras falte algo de otro, sigues con otra tarea de tu lista o pruebas con datos falsos
(audio simulado, valores fijos), sin subirlos a `main`. **Nunca hagas tú la parte de otro, ni siquiera temporalmente.**

**Lo más urgente, porque desbloquea a otros:**
1. **AjvDani, tarea 1: líneas (`DrawLine`, `DrawPolyline`).** Sin esto **nadie ve nada en pantalla**.
2. **PauloRamos24, tarea 1: `Mat3` (rotar, escalar, trasladar en 2D).** Lo necesitan las escenas S3, S4 y S5.
3. **Luisdacas, tareas 1–4: reproductor y análisis de audio.** Sin esto las escenas se dibujan pero **no reaccionan a la música**.

**Detalle: quién necesita qué de quién**

| Quién necesita | De quién | Qué | Tarea de quien lo hace | Para qué |
|---|---|---|---|---|
| Luisdacas | AjvDani | Líneas (`DrawLine`, `DrawPolyline`) | AjvDani · 1 | S1 Forma de onda |
| Luisdacas | AjvDani | Mezclar colores (`ColorUtil.Lerp`) | AjvDani · 2 | Degradado de las paletas |
| Luisdacas | AjvDani | Círculos y elipses (`DrawCircle`, `DrawEllipse`) | AjvDani · 3 | S3 Figuras |
| Luisdacas | AjvDani | Borde del área de recorte (`DrawClipBorder`) | AjvDani · 4 | Modo demo |
| Luisdacas | AjvDani | Relleno (`FillPolygon`, `FillCircle`) | AjvDani · 5 | S2 Espectro (barras rellenas), S3 |
| Luisdacas | PauloRamos24 | `Mat3` | Paulo · 1 | Transformaciones en S3 |
| AjvDani | PauloRamos24 | `Mat3` | Paulo · 1 | S4 (líneas que rotan), S5 (polígonos que se transforman) |
| AjvDani | Luisdacas | Audio analizado (`AudioFrame` real) | Luisdacas · 3 y 4 | Que S4 y S5 reaccionen a la música |
| AjvDani | Luisdacas | Control de recorte y selector DDA/Bresenham en la interfaz | Luisdacas · 9 | Demostrar el recorte y el cambio de algoritmo en la app |
| PauloRamos24 | AjvDani | Líneas (`DrawLine`, `DrawPolyline`) | AjvDani · 1 | Ver S6 (curvas) y S7 (wireframe) |
| PauloRamos24 | AjvDani | Sutherland-Hodgman (opcional) | AjvDani · 6 | Solo si S6 usa recorte (p. ej. caleidoscopio) |
| PauloRamos24 | Luisdacas | Audio analizado (`AudioFrame` real) | Luisdacas · 3 y 4 | Que S6 y S7 reaccionen a la música |
| Todos | Luisdacas | Paletas y brillo (glow) | Luisdacas · 7 y 10 | Colores y acabado final de todas las escenas |

**Lo que se puede hacer sin esperar a nadie:**
- **Luisdacas:** tareas 1–4 (todo el audio y los controles del reproductor).
- **AjvDani:** tareas 1–6 (todos los algoritmos de dibujo y recorte).
- **PauloRamos24:** tareas 1–5 (matrices, proyección, curvas y mallas, que no necesitan dibujar).

Cuando alguien sube algo que otro necesita, **avisa en el grupo**. El otro hace `git pull` y su parte empieza a usarlo
sin cambiar nada más.

## Qué tienes que hacer ahora

1. Clonar el repo y abrir `ReproductorMusical.sln` en Visual Studio. Con **F5** debe abrir la ventana.
   Ojo: es .NET moderno; si Visual Studio pide instalar algo, acéptalo.
2. Configurar tu usuario de git con tu nombre de GitHub:
   `git config --global user.name "TuUsuarioDeGitHub"`
3. Abrir tu IA en la carpeta del repo y escribirle: **"Hola, soy `<tu usuario de GitHub>`. Empecemos."**
   Ella te dice tu siguiente tarea.
4. Cada tarea va en **una rama nueva**, luego un **pull request**, y otro integrante lo revisa antes del merge.
   **Nunca directo a `main`.**
   Quién revisa a quién: Luisdacas → AjvDani → PauloRamos24 → Luisdacas.

## Importante

- ❌ No subas código que no entiendas: en la sustentación pueden preguntarle a cualquiera sobre cualquier parte.
- ❌ No ejecutes `/init` en la IA, porque borra las reglas.
- ❌ No hagas la parte de otro integrante, ni siquiera "temporalmente".
- 💬 Si algo afecta a los tres (cambiar algo compartido o el estilo general), **primero lo hablamos en el grupo**.
- ⏰ Si te atrasas, avisa apenas pase.

**@Luisdacas:** agréganos como colaboradores del repo; sin eso no podemos subir nada 🙏

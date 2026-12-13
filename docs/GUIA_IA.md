# Guía para trabajar con la IA

Guía práctica para que cada integrante trabaje con su IA en este proyecto: cómo prepararla, qué decirle y qué no hacer.
La IA ya conoce las reglas del proyecto porque lee [`AGENTS.md`](../AGENTS.md) automáticamente. Tú solo tienes que
abrirla **en la carpeta del repositorio**.

---

## 1. Preparación (una sola vez)

1. **Visual Studio** con la carga de trabajo *Desarrollo de escritorio de .NET* (incluye el SDK de .NET 8 o superior).
   Ojo: este proyecto es **.NET moderno**, no .NET Framework. Si Visual Studio pide instalar algo al abrirlo, acéptalo.
2. **Clonar el repositorio:** en Visual Studio → *Clonar un repositorio* →
   `https://github.com/Luisdacas/PRO_Reproductor_Musical.git`. O por consola:
   ```powershell
   git clone https://github.com/Luisdacas/PRO_Reproductor_Musical.git
   ```
3. **Configura tu usuario de Git con tu nombre de GitHub.** La IA lo usa para saber quién eres y qué tareas te tocan:
   ```powershell
   git config --global user.name "TuUsuarioDeGitHub"
   ```
   (`Luisdacas`, `AjvDani` o `PauloRamos24`.)
4. Abre `ReproductorMusical.sln` y ejecuta con **F5**. Debe abrir la ventana del reproductor.

## 2. Abrir tu IA en el proyecto

| IA | Cómo abrirla | Lee las reglas solo |
|---|---|---|
| **Claude Code** (app de escritorio, pestaña *Code*) | Elegir la carpeta del repositorio como carpeta de trabajo | Sí (`CLAUDE.md` → `AGENTS.md`) |
| **Claude Code** (terminal) | En la carpeta del repositorio: `claude` | Sí |
| **OpenCode** | En la carpeta del repositorio: `opencode` | Sí (`AGENTS.md`) |
| **ChatGPT / Gemini web u otra** | Adjunta `AGENTS.md`, `docs/PLAN.md`, tu `docs/tareas/<tu usuario de GitHub>.md` y `docs/DECISIONES.md` al empezar | No: hay que adjuntarlos |

> ⚠️ **No ejecutes `/init`** ni en Claude Code ni en OpenCode: reescribe `AGENTS.md`/`CLAUDE.md` y se pierden las reglas del equipo.

## 3. Cómo empezar cada sesión

Escribe simplemente:

> **Hola, soy `<tu usuario de GitHub>`. Empecemos.**

La IA va a: revisar quién eres, leer tu lista de tareas y las decisiones, ver en qué rama estás y decirte **cuál es tu
siguiente tarea**. Tú confirmas o eliges otra.

## 4. Cómo trabaja contigo la IA

- **Te pregunta en lo visual.** Cuando toque decidir cómo se ve o cómo reacciona una escena, te propone 2–3 opciones
  con su recomendación. Tú eliges (o combinas, o pides otras). Lo que elijas se anota en `docs/DECISIONES.md`, y así las
  IAs de tus compañeros también lo saben.
- **Decide sola lo técnico interno** y te lo explica.
- **Te explica lo que hace**: el algoritmo paso a paso y cómo probarlo en la app.
- **No mejora antes de tiempo.** Si le pides una mejora y el proyecto aún no está "terminado y funcional"
  (PLAN §8.1), te dirá qué falta primero.
- **No toca lo de otros.** Si algo afecta a los tres, te dirá que lo consultes primero en el grupo de chat.

## 5. Frases útiles

| Para… | Dile |
|---|---|
| Seguir con lo tuyo | "Sigamos con mi siguiente tarea." |
| Una tarea concreta | "Hagamos la tarea 3 de mi lista." |
| Diseñar una escena | "Propónme 3 opciones de diseño para mi escena S4." |
| Entender | "Explícame paso a paso cómo funciona Bresenham en nuestro código, como si me lo preguntaran en la sustentación." |
| Algo que falla | "Al abrir un WAV se cierra la app. Este es el error: …" |
| Revisar tu trabajo | "Revisa mis cambios antes de subirlos: ¿cumplen AGENTS.md y el contrato?" |
| Subir tu trabajo | "Haz commit de esta tarea en una rama nueva y súbela." |
| Revisar el PR de un compañero | "Revisa el PR de AjvDani sobre Flood Fill y explícame cómo funciona." |
| Saber cómo vamos | "¿Qué falta para que el proyecto esté terminado y funcional?" |
| Prepararte para la sustentación | "Hazme 5 preguntas de sustentación sobre el módulo de PauloRamos24 y corrígeme." |

## 6. Flujo de cada tarea

```
1. Actualizar main         git checkout main  →  git pull
2. Crear la rama           git checkout -b feature/render-bresenham
3. Trabajar con la IA      (ella implementa, tú entiendes y pruebas con F5)
4. Probar en la app        con un MP3 y/o un WAV
5. Commit y push           (Visual Studio: ventana "Cambios de Git", o le pides a la IA)
6. Pull request en GitHub  → avisar al compañero que revisa
7. Revisión y merge        el compañero aprueba → merge a main
```

Quién revisa a quién: **Luisdacas → AjvDani → PauloRamos24 → Luisdacas** (cada uno revisa al siguiente).

## 7. Lo que NO hay que hacer

- ❌ Subir código que no entiendes: en la sustentación te pueden preguntar cualquier línea.
- ❌ Dejar que la IA use `Graphics.DrawLine`, `FillPolygon`, `System.Numerics` u otras APIs prohibidas (ver `AGENTS.md`).
- ❌ Hacer commit directo en `main`.
- ❌ Cambiar contratos (`docs/PLAN.md` §3.1) o archivos de otro integrante sin acordarlo en el grupo.
- ❌ Ejecutar `/init`.
- ❌ Hacer mejoras antes de que el proyecto esté terminado y funcional, o después del martes 15 a las 20:00.

## 8. Problemas comunes

- **No compila después de `git pull`:** en Visual Studio, *Compilar → Limpiar solución* y luego *Recompilar*. Si sigue
  fallando, pásale el error a la IA.
- **La IA no sabe quién eres:** revisa `git config user.name`, o díselo directamente.
- **La IA propone algo que contradice el plan:** recuérdale "lee AGENTS.md y docs/PLAN.md".
- **Conflicto de merge:** pídele a la IA que te ayude a resolverlo, y si el archivo es de otro integrante, consúltale a él.

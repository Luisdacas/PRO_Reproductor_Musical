using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// Una visualización. MainForm llama, en cada cuadro: Update(audio, dt) y luego Render(canvas).
/// Contrato compartido: no cambiar sin acuerdo del grupo (docs/PLAN.md §3.1).
/// </summary>
public interface IScene
{
    /// <summary>Nombre que aparece en el selector de escenas.</summary>
    string Name { get; }

    /// <summary>Algoritmos que usa, p. ej. "Bresenham · Cohen-Sutherland · Mat3". Se muestra en el modo demo.</summary>
    string Algorithms { get; }

    /// <summary>Se llama una vez al iniciar la app.</summary>
    void Initialize(SceneContext ctx);

    /// <summary>Actualiza el estado con el audio. <paramref name="dt"/> = segundos desde el cuadro anterior.</summary>
    void Update(AudioFrame audio, float dt);

    /// <summary>Dibuja con el canvas. El fondo ya viene limpio con el color de la paleta.</summary>
    void Render(Canvas canvas);
}

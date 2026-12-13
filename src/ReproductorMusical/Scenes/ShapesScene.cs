using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S3 · Figuras. Dueño: E1 · Luisdacas.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Círculos y elipses (punto medio) que cambian tamaño, posición y color con el audio.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: canvas.DrawCircle / FillCircle / DrawEllipse; reaccionar a audio.BeatPulse, audio.Bass y audio.Treble.
/// </remarks>
public sealed class ShapesScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S3 · Figuras";
    public string Algorithms => "Círculo y elipse (punto medio) · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        // TODO(E1): actualizar el estado con el audio (multiplicar la reacción por _ctx.Sensitivity).
    }

    public void Render(Canvas canvas)
    {
        // TODO(E1): dibujar solo con los métodos de canvas y los colores de _ctx.Palette.
    }
}

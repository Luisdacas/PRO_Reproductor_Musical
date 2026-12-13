using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S5 · Polígonos. Dueño: E2 · AjvDani.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Polígonos rellenos con Flood Fill, recortados con Sutherland-Hodgman, que se transforman con el audio.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: canvas.FillPolygon / DrawPolygon con vértices transformados por Mat3.
/// </remarks>
public sealed class PolygonsScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S5 · Polígonos";
    public string Algorithms => "Flood Fill · Sutherland-Hodgman · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        // TODO(E2): actualizar el estado con el audio (multiplicar la reacción por _ctx.Sensitivity).
    }

    public void Render(Canvas canvas)
    {
        // TODO(E2): dibujar solo con los métodos de canvas y los colores de _ctx.Palette.
    }
}

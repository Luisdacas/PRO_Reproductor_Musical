using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S4 · Líneas y recorte. Dueño: E2 · AjvDani.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Líneas que rotan (Mat3) y salen del área visible, recortadas con Cohen-Sutherland; el área de recorte se ve y se ajusta.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: canvas.DrawLine con puntos transformados por Mat3.Rotation; canvas.DrawClipBorder para mostrar el área.
/// </remarks>
public sealed class LinesClipScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S4 · Líneas y recorte";
    public string Algorithms => "DDA/Bresenham · Cohen-Sutherland · Mat3";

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

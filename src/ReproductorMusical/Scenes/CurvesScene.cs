using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S6 · Curvas. Dueño: E3 · PauloRamos24.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Curvas Bézier y B-Spline cuyos puntos de control se mueven con el audio; rotación y escala 2D.
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: Bezier.Sample / BSpline.Sample a una lista reutilizable y luego canvas.DrawPolyline.
/// </remarks>
public sealed class CurvesScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S6 · Curvas";
    public string Algorithms => "Bézier · B-Spline · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        // TODO(E3): actualizar el estado con el audio (multiplicar la reacción por _ctx.Sensitivity).
    }

    public void Render(Canvas canvas)
    {
        // TODO(E3): dibujar solo con los métodos de canvas y los colores de _ctx.Palette.
    }
}

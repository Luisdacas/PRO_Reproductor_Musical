using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S7 · Wireframe 3D. Dueño: E3 · PauloRamos24.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Modelos wireframe con transformaciones 3D y proyección en perspectiva, reaccionando al audio.
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: Mesh.Cube/Sphere/Grid → Mat4 (rotar, escalar, trasladar en Z) → Projection.Perspective → canvas.DrawLine por arista.
/// </remarks>
public sealed class WireframeScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S7 · Wireframe 3D";
    public string Algorithms => "Mat4 · Proyección en perspectiva";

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

using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S1 · Forma de onda. Dueño: E1 · Luisdacas.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Amplitud vs. tiempo dibujada con DDA/Bresenham; color según la intensidad.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: Usar audio.Waveform (1024 muestras en [-1, 1]) como polilínea (canvas.DrawPolyline).
/// </remarks>
public sealed class WaveformScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S1 · Forma de onda";
    public string Algorithms => "DDA/Bresenham";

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

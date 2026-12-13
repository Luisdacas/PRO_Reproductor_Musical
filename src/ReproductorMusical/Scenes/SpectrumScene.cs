using ReproductorMusical.Audio;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S2 · Espectro. Dueño: E1 · Luisdacas.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Barras por banda de frecuencia rellenas con Flood Fill (canvas.FillPolygon); altura y color según la banda.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar. El diseño visual lo decide el dueño con la IA (2–3 opciones) y se anota en docs/DECISIONES.md.
/// Pista: Usar audio.Bands (32 valores en [0, 1]); color con _ctx.Palette.Sample(valor).
/// </remarks>
public sealed class SpectrumScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S2 · Espectro";
    public string Algorithms => "FFT · Flood Fill";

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

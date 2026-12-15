using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S1 · Forma de onda "espejo". Dueño: E1 · Luisdacas.
/// Dibuja la amplitud de la señal en función del tiempo con DDA/Bresenham: arriba la onda y abajo su reflejo.
/// </summary>
/// <remarks>
/// Cómo se ve y reacciona (docs/DECISIONES.md, D-007):
///  - El eje X es el tiempo (las últimas 1024 muestras) y el eje Y la amplitud de cada muestra.
///  - El color de cada tramo sale de la paleta según su amplitud.
///  - Los graves separan las dos mitades.
///  - Cada golpe da un destello: la línea se aclara y se engrosa.
/// Se dibuja segmento por segmento con canvas.DrawLine porque cada uno lleva su propio color.
/// </remarks>
public sealed class WaveformScene : IScene
{
    private const int PointCount = 256;          // puntos de la onda (una muestra de cada 4)
    private const float AmplitudeHeight = 0.3f;  // fracción de la pantalla que sube una muestra de valor 1
    private const float MaxGap = 0.12f;          // separación máxima de cada mitad por los graves
    private const float Margin = 0.04f;          // espacio libre a los lados

    private SceneContext _ctx = null!;
    private readonly float[] _samples = new float[PointCount];
    private float _gap;
    private float _flash;

    public string Name => "S1 · Forma de onda";
    public string Algorithms => "DDA/Bresenham";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        int step = audio.Waveform.Length / PointCount;
        for (int i = 0; i < PointCount; i++)
            _samples[i] = Math.Clamp(audio.Waveform[i * step] * _ctx.Sensitivity, -1f, 1f);

        _gap = Math.Min(audio.Bass * _ctx.Sensitivity, 1f) * MaxGap * _ctx.Height;
        _flash = audio.BeatPulse;
    }

    public void Render(Canvas canvas)
    {
        float left = _ctx.Width * Margin;
        float spacing = (_ctx.Width - 2 * left) / (PointCount - 1);
        float center = _ctx.Height / 2f;
        float height = _ctx.Height * AmplitudeHeight;

        for (int i = 1; i < PointCount; i++)
        {
            float x0 = left + (i - 1) * spacing;
            float x1 = left + i * spacing;
            float y0 = _gap + _samples[i - 1] * height; // distancia al centro de cada extremo
            float y1 = _gap + _samples[i] * height;

            // Color según la intensidad del tramo; con un golpe se mezcla con blanco.
            float intensity = Math.Max(Math.Abs(_samples[i - 1]), Math.Abs(_samples[i]));
            uint color = _ctx.Palette.Sample(0.25f + intensity * 1.2f);
            color = ColorUtil.Lerp(color, 0xFFFFFFFF, _flash * 0.6f);

            DrawMirrored(canvas, x0, y0, x1, y1, center, color);

            // Destello: una segunda línea un píxel más afuera mientras dura el golpe.
            if (_flash > 0.3f)
                DrawMirrored(canvas, x0, y0 + 1f, x1, y1 + 1f, center, ColorUtil.Scale(color, _flash));
        }
    }

    /// <summary>Dibuja el segmento arriba del centro y su reflejo abajo.</summary>
    private static void DrawMirrored(Canvas canvas, float x0, float y0, float x1, float y1, float center, uint color)
    {
        canvas.DrawLine(new Vec2(x0, center - y0), new Vec2(x1, center - y1), color);
        canvas.DrawLine(new Vec2(x0, center + y0), new Vec2(x1, center + y1), color);
    }
}

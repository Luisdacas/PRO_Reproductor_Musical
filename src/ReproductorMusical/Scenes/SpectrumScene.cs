using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S2 · Espectro "barras con picos". Dueño: E1 · Luisdacas.
/// Una barra por cada banda de frecuencia (FFT), rellena con Flood Fill.
/// </summary>
/// <remarks>
/// Cómo se ve y reacciona (docs/DECISIONES.md, D-008):
///  - 32 barras: graves a la izquierda, agudos a la derecha. La altura es el valor de la banda.
///  - El color de cada barra sale de la paleta según su banda.
///  - Encima de cada barra hay un pico: sube con ella, se queda un momento y luego cae.
///  - Cada golpe aclara los colores.
/// Las barras se rellenan con canvas.FillPolygon (recorte Sutherland-Hodgman + Flood Fill).
/// </remarks>
public sealed class SpectrumScene : IScene
{
    private const int BarCount = AudioFrame.BandCount;
    private const float Margin = 0.04f;    // espacio libre a los lados (fracción del ancho)
    private const float Gap = 0.25f;       // parte de cada columna que queda como separación
    private const float BaseLine = 0.92f;  // altura de la base de las barras (fracción del alto)
    private const float MaxHeight = 0.78f; // altura de una barra con valor 1
    private const float HoldTime = 0.3f;   // segundos que el pico se queda quieto
    private const float FallSpeed = 0.5f;  // cuánto baja el pico por segundo (1 = toda la barra)

    private SceneContext _ctx = null!;
    private readonly float[] _bars = new float[BarCount];  // valores en [0, 1]
    private readonly float[] _peaks = new float[BarCount];
    private readonly float[] _hold = new float[BarCount];  // tiempo que le queda quieto a cada pico
    private readonly Vec2[] _rectangle = new Vec2[4];      // se reutiliza para todas las barras
    private float _flash;

    public string Name => "S2 · Espectro";
    public string Algorithms => "FFT · Flood Fill";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        for (int i = 0; i < BarCount; i++)
        {
            _bars[i] = Math.Min(audio.Bands[i] * _ctx.Sensitivity, 1f);

            if (_bars[i] >= _peaks[i])
            {
                _peaks[i] = _bars[i];
                _hold[i] = HoldTime;
            }
            else if (_hold[i] > 0f)
            {
                _hold[i] -= dt;
            }
            else
            {
                _peaks[i] = Math.Max(_bars[i], _peaks[i] - FallSpeed * dt);
            }
        }
        _flash = audio.BeatPulse;
    }

    public void Render(Canvas canvas)
    {
        float left = _ctx.Width * Margin;
        float column = (_ctx.Width - 2 * left) / BarCount;
        float width = column * (1f - Gap);
        float bottom = _ctx.Height * BaseLine;
        float maxHeight = _ctx.Height * MaxHeight;

        for (int i = 0; i < BarCount; i++)
        {
            float x0 = left + i * column + (column - width) / 2f;
            float x1 = x0 + width;
            float top = bottom - Math.Max(_bars[i] * maxHeight, 2f); // mínimo 2 px: en silencio se ve la base

            uint color = _ctx.Palette.Sample((float)i / (BarCount - 1));
            color = ColorUtil.Lerp(color, 0xFFFFFFFF, _flash * 0.5f);

            _rectangle[0] = new Vec2(x0, top);
            _rectangle[1] = new Vec2(x1, top);
            _rectangle[2] = new Vec2(x1, bottom);
            _rectangle[3] = new Vec2(x0, bottom);
            canvas.FillPolygon(_rectangle, color);

            // Pico: dos líneas blanquecinas un poco por encima de la altura máxima reciente.
            float peakY = bottom - Math.Max(_peaks[i] * maxHeight, 2f) - 5f;
            uint peakColor = ColorUtil.Lerp(color, 0xFFFFFFFF, 0.6f);
            canvas.DrawLine(new Vec2(x0, peakY), new Vec2(x1, peakY), peakColor);
            canvas.DrawLine(new Vec2(x0, peakY - 1f), new Vec2(x1, peakY - 1f), peakColor);
        }
    }
}

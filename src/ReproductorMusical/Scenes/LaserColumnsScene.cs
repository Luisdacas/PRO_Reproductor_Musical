using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S8 · Columnas de luz (escena adicional). Dueño: E1 · Luisdacas.
/// Haces verticales que suben desde abajo, con una punta brillante, como en un show de láser.
/// </summary>
/// <remarks>
/// Cómo se ve y reacciona (docs/DECISIONES.md, D-015):
///  - Cada haz sigue una banda de frecuencia: graves al centro y agudos hacia los lados (en espejo).
///  - La altura del haz es el valor de su banda y el color sale de la paleta.
///  - Los haces se abren en abanico y se balancean; con más volumen se balancean más rápido.
///  - Puntos de luz suben por cada haz y cada golpe los aclara y agranda las puntas.
/// Algoritmos: DDA/Bresenham (haces), círculo por punto medio y Flood Fill (puntas) y Mat3 (inclinación).
/// </remarks>
public sealed class LaserColumnsScene : IScene
{
    private const int ColumnCount = 24;     // debe ser par: la mitad es el reflejo de la otra
    private const float Margin = 0.08f;     // espacio libre a los lados (fracción del ancho)
    private const float BaseLine = 0.98f;   // altura de donde salen los haces (fracción del alto)
    private const float MinHeight = 0.08f;  // altura de un haz en silencio
    private const float MaxHeight = 0.85f;  // altura de un haz con su banda al máximo
    private const float Fan = 0.22f;        // inclinación de los haces de los extremos (radianes)
    private const float Sway = 0.07f;       // amplitud del balanceo (radianes)

    private SceneContext _ctx = null!;
    private readonly float[] _levels = new float[ColumnCount];
    private float _swayPhase;
    private float _sparkPhase;
    private float _flash;

    public string Name => "S8 · Columnas de luz";
    public string Algorithms => "DDA/Bresenham · Punto medio · Flood Fill · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        const int Half = ColumnCount / 2;
        for (int i = 0; i < ColumnCount; i++)
        {
            // Distancia al centro (0 = junto al centro): de ella sale la banda, para que la figura sea simétrica.
            int fromCenter = i < Half ? Half - 1 - i : i - Half;
            int band = fromCenter * (AudioFrame.BandCount - 1) / (Half - 1);
            _levels[i] = Math.Min(audio.Bands[band] * _ctx.Sensitivity, 1f);
        }

        float loudness = Math.Min(audio.Rms * _ctx.Sensitivity, 1f);
        _swayPhase = (_swayPhase + (0.6f + 2.5f * loudness) * dt) % MathF.Tau;
        _sparkPhase = (_sparkPhase + (0.2f + 1.2f * loudness) * dt) % 1f;
        _flash = audio.BeatPulse;
    }

    public void Render(Canvas canvas)
    {
        float left = _ctx.Width * Margin;
        float spacing = (_ctx.Width - 2 * left) / (ColumnCount - 1);
        float bottom = _ctx.Height * BaseLine;

        for (int i = 0; i < ColumnCount; i++)
        {
            float side = 2f * i / (ColumnCount - 1) - 1f; // −1 izquierda, 0 centro, 1 derecha
            var foot = new Vec2(left + i * spacing, bottom);
            float height = _ctx.Height * (MinHeight + (MaxHeight - MinHeight) * _levels[i]);

            // Inclinar el haz: rotación alrededor de su base (abanico + balanceo).
            float angle = side * Fan + Sway * MathF.Sin(_swayPhase + side * 3f);
            Mat3 tilt = Mat3.RotationAround(foot, angle);
            Vec2 tip = tilt.Transform(new Vec2(foot.X, foot.Y - height));
            Vec2 middle = Vec2.Lerp(foot, tip, 0.55f);

            uint color = _ctx.Palette.Sample((float)i / (ColumnCount - 1));
            color = ColorUtil.Lerp(color, 0xFFFFFFFF, _flash * 0.5f);
            uint dim = ColorUtil.Scale(color, 0.45f);

            // Haz: tenue abajo y brillante arriba, con un núcleo de 3 píxeles en la parte alta.
            canvas.DrawLine(foot, middle, dim);
            canvas.DrawLine(middle, tip, color);
            var offset = new Vec2(1f, 0f);
            canvas.DrawLine(middle - offset, tip - offset, dim);
            canvas.DrawLine(middle + offset, tip + offset, dim);

            // Chispa que sube por el haz.
            Vec2 spark = Vec2.Lerp(foot, tip, (_sparkPhase + i * 0.37f) % 1f);
            canvas.FillCircle(spark, 2f, color);

            // Punta brillante: crece con su banda y con el golpe.
            float radius = 2f + 4f * _levels[i] + 3f * _flash;
            canvas.FillCircle(tip, radius, ColorUtil.Lerp(color, 0xFFFFFFFF, 0.5f));
            canvas.DrawCircle(tip, radius + 3f, dim);
        }
    }
}

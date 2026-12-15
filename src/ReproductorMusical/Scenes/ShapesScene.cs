using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S3 · Figuras "burbujas". Dueño: E1 · Luisdacas.
/// Círculos y elipses (punto medio) que suben desde abajo y cambian tamaño, posición y color con la música.
/// </summary>
/// <remarks>
/// Cómo se ve y reacciona (docs/DECISIONES.md, D-010):
///  - Cada golpe crea un grupo de burbujas; además salen algunas sueltas según el volumen.
///  - Cada burbuja pertenece a una banda de frecuencia: de ella salen su color y su tamaño, que "respira" con la banda.
///  - Con cada golpe saltan: crecen y aceleran. Con la música fuerte suben y se balancean más rápido.
///  - Los agudos estiran las elipses y cada golpe aclara los colores.
/// Transformaciones 2D con Mat3: rotación para el balanceo, traslación para la posición y escala para las elipses.
/// </remarks>
public sealed class ShapesScene : IScene
{
    private const int MaxBubbles = 40;
    private const int BubblesPerBeat = 3;
    private const float QuietRate = 0.7f; // burbujas por segundo en silencio
    private const float LoudRate = 2.5f;  // burbujas extra por segundo a todo volumen

    /// <summary>Datos de una burbuja. Se guardan en un arreglo fijo y se reutilizan.</summary>
    private struct Bubble
    {
        public bool Alive;
        public bool IsEllipse;
        public int Band;
        public Vec2 Position;  // centro sin el balanceo
        public float Radius;   // radio base
        public float Speed;    // píxeles por segundo hacia arriba
        public float Phase;    // ángulo del balanceo

        // Calculados en Update a partir del audio.
        public Vec2 Center;
        public Vec2 Size;      // radios en X e Y
    }

    private SceneContext _ctx = null!;
    private readonly Bubble[] _bubbles = new Bubble[MaxBubbles];
    private readonly float[] _bands = new float[AudioFrame.BandCount];
    private float _pending; // burbujas sueltas acumuladas (fracción)
    private float _flash;

    public string Name => "S3 · Figuras";
    public string Algorithms => "Círculo y elipse (punto medio) · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
    }

    public void Update(AudioFrame audio, float dt)
    {
        for (int i = 0; i < _bands.Length; i++)
            _bands[i] = Math.Min(audio.Bands[i] * _ctx.Sensitivity, 1f);
        float loudness = Math.Min(audio.Rms * _ctx.Sensitivity, 1f);
        float treble = Math.Min(audio.Treble * _ctx.Sensitivity, 1f);
        _flash = audio.BeatPulse;

        // Crear burbujas: un grupo en cada golpe y algunas sueltas según el volumen.
        if (audio.IsBeat)
            for (int i = 0; i < BubblesPerBeat; i++) Spawn();

        _pending += (QuietRate + LoudRate * loudness) * dt;
        while (_pending >= 1f)
        {
            Spawn();
            _pending -= 1f;
        }

        for (int i = 0; i < _bubbles.Length; i++)
        {
            ref Bubble b = ref _bubbles[i];
            if (!b.Alive) continue;

            // Subir (traslación) y balancearse (rotación de un vector: se usa solo su X).
            b.Position = Mat3.Translation(0f, -b.Speed * (0.3f + 1.7f * loudness + _flash) * dt).Transform(b.Position);
            b.Phase += (1f + 4f * loudness) * dt;
            Vec2 sway = Mat3.Rotation(b.Phase).Transform(new Vec2(b.Radius * 0.6f, 0f));
            b.Center = Mat3.Translation(sway.X, 0f).Transform(b.Position);

            // Tamaño según su banda, con un salto en cada golpe; las elipses además se estiran con los agudos (escala no uniforme).
            float radius = b.Radius * (0.4f + 1.3f * _bands[b.Band]) * (1f + 0.6f * _flash);
            var size = new Vec2(radius, radius);
            if (b.IsEllipse) size = Mat3.Scale(1.3f + treble, 0.7f).Transform(size);
            b.Size = size;

            if (b.Center.Y + b.Size.Y < 0f) b.Alive = false; // salió por arriba
        }
    }

    public void Render(Canvas canvas)
    {
        for (int i = 0; i < _bubbles.Length; i++)
        {
            ref Bubble b = ref _bubbles[i];
            if (!b.Alive) continue;

            uint color = _ctx.Palette.Sample((float)b.Band / (AudioFrame.BandCount - 1));
            color = ColorUtil.Lerp(color, 0xFFFFFFFF, _flash * 0.7f);

            // Dos contornos separados un píxel para que la burbuja se vea más gruesa.
            if (b.IsEllipse)
            {
                canvas.DrawEllipse(b.Center, b.Size.X, b.Size.Y, color);
                canvas.DrawEllipse(b.Center, b.Size.X - 1f, b.Size.Y - 1f, color);
            }
            else
            {
                canvas.DrawCircle(b.Center, b.Size.X, color);
                canvas.DrawCircle(b.Center, b.Size.X - 1f, color);

                // Brillo de la burbuja: un punto relleno arriba a la izquierda.
                var shine = new Vec2(b.Center.X - b.Size.X * 0.35f, b.Center.Y - b.Size.X * 0.35f);
                canvas.FillCircle(shine, b.Size.X * 0.18f, color);
            }
        }
    }

    /// <summary>Crea una burbuja debajo de la pantalla en el primer hueco libre (si no hay, no hace nada).</summary>
    private void Spawn()
    {
        for (int i = 0; i < _bubbles.Length; i++)
        {
            if (_bubbles[i].Alive) continue;

            Random random = _ctx.Random;
            int band = random.Next(AudioFrame.BandCount);

            // Las bandas graves dan burbujas grandes y las agudas, pequeñas.
            float radius = 9f + 22f * (1f - (float)band / AudioFrame.BandCount) + 6f * random.NextSingle();
            var position = new Vec2(random.NextSingle() * _ctx.Width, _ctx.Height + radius);

            _bubbles[i] = new Bubble
            {
                Alive = true,
                IsEllipse = random.Next(3) == 0, // una de cada tres es elipse
                Band = band,
                Position = position,
                Center = position,
                Size = new Vec2(radius, radius),
                Radius = radius,
                Speed = 60f + 90f * random.NextSingle(),
                Phase = random.NextSingle() * MathF.Tau,
            };
            return;
        }
    }
}

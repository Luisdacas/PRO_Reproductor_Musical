using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;
using ReproductorMusical.Render.Clipping;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S4 · Líneas y recorte. Dueño: E2 · AjvDani.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Líneas que rotan (Mat3) y salen del área visible, recortadas con Cohen-Sutherland; el área de recorte se ve y se ajusta.
/// </summary>
/// <remarks>
/// <para><b>Diseño (D-007, "abanicos láser"):</b> tres emisores debajo de la pantalla lanzan abanicos de haces muy largos
/// que barren de lado a lado. Cada haz es una línea que sale del área visible; Cohen-Sutherland la corta justo en el
/// borde del área (que se dibuja con <see cref="Canvas.DrawClipBorder"/>), y DDA o Bresenham la rasterizan.</para>
///
/// <para><b>Cómo se construye un haz:</b> se parte de un segmento vertical que sube desde el emisor y se rota alrededor
/// del emisor con <see cref="Mat3.RotationAround"/>. El ángulo es el del centro del abanico (que barre) más la posición
/// del haz dentro del abanico.</para>
///
/// <para><b>Reacción al audio</b> (todo multiplicado por la sensibilidad y suavizado para que no tiemble):</para>
/// <list type="bullet">
///   <item>Graves → apertura del abanico (<b>tamaño</b>).</item>
///   <item>Medios → velocidad del barrido (<b>orientación</b>) y vaivén de los emisores (<b>posición</b>).</item>
///   <item>Agudos → más haces y más brillo (se amplifican ×2.5 porque casi siempre llegan más débiles que los graves).</item>
///   <item>Golpe → el barrido cambia de sentido y los colores avanzan en la paleta (<b>color</b>); el borde destella.</item>
///   <item>Volumen → el área de recorte respira: con más volumen se agranda. Siempre queda dentro del área que
///   elige el usuario con el slider "Recorte".</item>
/// </list>
/// </remarks>
public sealed class LinesClipScene : IScene
{
    private const int EmitterCount = 3;
    private const int MinBeams = 3;          // haces por abanico sin agudos
    private const int MaxBeams = 9;          // haces por abanico con agudos al máximo
    private const float BeamLength = 2000f;  // mucho más largo que la pantalla: los haces siempre salen del área
    private const float Smoothing = 8f;      // qué tan rápido siguen los valores suavizados al audio (por segundo)
    private const float TrebleGain = 2.5f;   // los agudos casi siempre llegan más débiles que los graves: se amplifican

    private SceneContext _ctx = null!;

    // Audio suavizado, entre 0 y 1.
    private float _bass, _mid, _treble, _rms, _pulse;

    private float _time;            // segundos desde que empezó la escena
    private float _sweepPhase;      // fase del barrido de los abanicos
    private float _direction = 1f;  // +1 o −1: sentido del barrido (cambia con cada golpe)
    private float _colorShift;      // cuánto avanzaron los colores en la paleta (cambia con cada golpe)

    public string Name => "S4 · Líneas y recorte";
    public string Algorithms => "DDA/Bresenham · Cohen-Sutherland · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
        _bass = _mid = _treble = _rms = _pulse = 0f;
        _time = _sweepPhase = _colorShift = 0f;
        _direction = 1f;
    }

    public void Update(AudioFrame audio, float dt)
    {
        float s = _ctx.Sensitivity;

        // Suavizar el audio: cada valor se acerca al nuevo una fracción por cuadro.
        float k = 1f - MathF.Exp(-Smoothing * dt);
        _bass += (Math.Clamp(audio.Bass * s, 0f, 1f) - _bass) * k;
        _mid += (Math.Clamp(audio.Mid * s, 0f, 1f) - _mid) * k;
        _treble += (Math.Clamp(audio.Treble * TrebleGain * s, 0f, 1f) - _treble) * k;
        _rms += (Math.Clamp(audio.Rms * s, 0f, 1f) - _rms) * k;
        _pulse = Math.Clamp(audio.BeatPulse, 0f, 1f);   // ya baja solo después de cada golpe

        // Con cada golpe el barrido cambia de sentido y los colores avanzan.
        if (audio.IsBeat)
        {
            _direction = -_direction;
            _colorShift += 0.25f;
        }

        // El barrido avanza más rápido con los medios (sin música sigue moviéndose despacio).
        _sweepPhase += dt * (0.5f + 3f * _mid) * _direction;
        _time += dt;
    }

    public void Render(Canvas canvas)
    {
        // 1) Área de recorte de la escena: el área del usuario achicada; con más volumen se agranda.
        ClipRect userClip = canvas.Clip;
        float inset = 0.16f - 0.12f * _rms;   // fracción que se quita por cada lado
        float ix = userClip.Width * inset;
        float iy = userClip.Height * inset;
        canvas.Clip = new ClipRect(userClip.XMin + ix, userClip.YMin + iy, userClip.XMax - ix, userClip.YMax - iy);

        // El borde del área se ve siempre, y destella con cada golpe.
        canvas.DrawClipBorder(ColorUtil.Scale(_ctx.Palette.Sample(PingPong(_colorShift)), 0.35f + 0.5f * _pulse));

        // 2) Abanicos de haces.
        int beams = MinBeams + (int)MathF.Round((MaxBeams - MinBeams) * _treble);
        float spread = 0.25f + 1.1f * _bass;                         // ángulo total del abanico (radianes)
        float brightness = 0.55f + 0.35f * _treble + 0.3f * _pulse;  // ColorUtil.Scale limita a 255
        float w = _ctx.Width;
        float h = _ctx.Height;

        for (int e = 0; e < EmitterCount; e++)
        {
            // Posición del emisor: repartidos a lo ancho, un poco debajo de la pantalla, con un vaivén lateral.
            float sway = MathF.Sin(_time * 0.6f + e * 2f) * w * (0.02f + 0.06f * _mid);
            var origin = new Vec2(w * (0.2f + 0.6f * e / (EmitterCount - 1)) + sway, h + 20f);

            // Haz "base": vertical hacia arriba, antes de rotar.
            var straightUp = new Vec2(origin.X, origin.Y - BeamLength);

            // Ángulo del centro del abanico: barre de lado a lado; cada emisor va desfasado.
            float center = 0.55f * MathF.Sin(_sweepPhase + e * 2.1f);

            for (int b = 0; b < beams; b++)
            {
                float f = b / (float)(beams - 1);            // 0 = haz de un extremo, 1 = el del otro
                float angle = center + spread * (f - 0.5f);

                // Rotar el haz alrededor del emisor con la matriz homogénea: T(emisor) · R(ángulo) · T(−emisor).
                // Como en pantalla la Y crece hacia abajo, un ángulo positivo gira en sentido horario.
                Vec2 end = Mat3.RotationAround(origin, angle).Transform(straightUp);

                uint color = _ctx.Palette.Sample(PingPong(_colorShift + e * 0.3f + f * 0.25f));
                // DrawLine recorta con Cohen-Sutherland contra canvas.Clip y rasteriza con DDA o Bresenham.
                canvas.DrawLine(origin, end, ColorUtil.Scale(color, brightness));
            }
        }

        // 3) Devolver el área de recorte del usuario.
        canvas.Clip = userClip;
    }

    /// <summary>Lleva cualquier valor a [0, 1] yendo y volviendo (0 → 1 → 0 → 1...), para recorrer la paleta sin saltos.</summary>
    private static float PingPong(float v)
    {
        float t = v - MathF.Floor(v * 0.5f) * 2f;   // en [0, 2)
        return t <= 1f ? t : 2f - t;
    }
}

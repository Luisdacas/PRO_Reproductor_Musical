using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;
using ReproductorMusical.Render.Clipping;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S5 · Polígonos. Dueño: E2 · AjvDani.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Polígonos rellenos con Flood Fill, recortados con Sutherland-Hodgman, que se transforman con el audio.
/// </summary>
/// <remarks>
/// <para><b>Diseño (D-012, "ventana hexagonal"):</b> un hexágono gira en el centro como si fuera una ventana. Detrás flotan
/// triángulos, cuadrados y pentágonos, y solo se ve la parte que queda dentro del hexágono.</para>
///
/// <para><b>Pasos para dibujar cada polígono:</b></para>
/// <list type="number">
///   <item>Se parte de un polígono regular de radio 1 centrado en el origen.</item>
///   <item>Se lleva a su lugar con una sola matriz compuesta (<see cref="Mat3"/>): escala, giro propio, distancia al centro,
///   órbita y traslación al centro de la pantalla.</item>
///   <item>Se recorta con <see cref="SutherlandHodgman"/> contra el hexágono, que es convexo y está girado.</item>
///   <item><see cref="Canvas.FillPolygon"/> lo vuelve a recortar contra el área del usuario (slider "Recorte") y lo rellena con
///   Flood Fill; <see cref="Canvas.DrawPolygon"/> dibuja su contorno.</item>
/// </list>
///
/// <para><b>Reacción al audio</b> (multiplicado por la sensibilidad y suavizado para que no tiemble):</para>
/// <list type="bullet">
///   <item>Graves → la ventana crece (<b>tamaño</b>).</item>
///   <item>Medios → la ventana y los polígonos giran más rápido (<b>orientación</b>).</item>
///   <item>Agudos → los polígonos brillan más (se amplifican ×2.5 porque casi siempre llegan más débiles que los graves).</item>
///   <item>Golpe → los polígonos salen empujados hacia afuera (<b>posición</b>) y los colores avanzan en la paleta (<b>color</b>).</item>
/// </list>
///
/// <para>Todos los polígonos son convexos, así que cada recorte deja siempre un solo pedazo.</para>
/// </remarks>
public sealed class PolygonsScene : IScene
{
    private const int WindowSides = 6;
    private const int ShapeCount = 18;
    private const int MinSides = 3;              // triángulos, cuadrados y pentágonos
    private const int SideKinds = 3;
    private const float GoldenAngle = 2.39996f;  // girar este ángulo entre uno y otro los reparte parejo, como las semillas de un girasol
    private const float Smoothing = 8f;          // qué tan rápido siguen los valores suavizados al audio (por segundo)
    private const float PushSmoothing = 25f;     // el empujón del golpe responde más rápido
    private const float TrebleGain = 2.5f;       // los agudos casi siempre llegan más débiles que los graves

    private SceneContext _ctx = null!;

    // Polígonos regulares de radio 1 centrados en el origen: se calculan una vez y luego solo se transforman.
    private readonly Vec2[] _unitWindow = RegularPolygon(WindowSides);
    private readonly Vec2[][] _unitShapes = { RegularPolygon(MinSides), RegularPolygon(MinSides + 1), RegularPolygon(MinSides + 2) };

    // Listas reutilizadas en cada cuadro.
    private readonly List<Vec2> _window = new(WindowSides);
    private readonly List<Vec2> _shape = new();
    private readonly List<Vec2> _visible = new();

    // Audio suavizado, entre 0 y 1.
    private float _bass, _mid, _treble, _push;

    private float _windowAngle;   // giro de la ventana
    private float _orbit;         // giro de los polígonos alrededor del centro
    private float _spin;          // giro de cada polígono sobre sí mismo
    private float _colorShift;    // cuánto avanzaron los colores en la paleta (cambia con cada golpe)

    public string Name => "S5 · Polígonos";
    public string Algorithms => "Flood Fill · Sutherland-Hodgman · Mat3";

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
        _bass = _mid = _treble = _push = 0f;
        _windowAngle = _orbit = _spin = _colorShift = 0f;
    }

    public void Update(AudioFrame audio, float dt)
    {
        float s = _ctx.Sensitivity;

        // Suavizar el audio: cada valor se acerca al nuevo una fracción por cuadro.
        float k = 1f - MathF.Exp(-Smoothing * dt);
        _bass += (Math.Clamp(audio.Bass * s, 0f, 1f) - _bass) * k;
        _mid += (Math.Clamp(audio.Mid * s, 0f, 1f) - _mid) * k;
        _treble += (Math.Clamp(audio.Treble * TrebleGain * s, 0f, 1f) - _treble) * k;

        // BeatPulse salta a 1 con el golpe y baja solo: los polígonos salen empujados y regresan.
        _push += (Math.Clamp(audio.BeatPulse * s, 0f, 1f) - _push) * (1f - MathF.Exp(-PushSmoothing * dt));
        if (audio.IsBeat) _colorShift += 0.25f;

        // Los giros avanzan más rápido con los medios (sin música siguen despacio).
        _windowAngle += dt * (0.15f + 1.2f * _mid);
        _orbit -= dt * (0.12f + 0.9f * _mid);   // al revés que la ventana, para que el corte se note más
        _spin += dt * (0.4f + 2.5f * _mid);
    }

    public void Render(Canvas canvas)
    {
        float h = _ctx.Height;
        Mat3 toCenter = Mat3.Translation(_ctx.Width * 0.5f, h * 0.5f);

        // 1) La ventana: hexágono escalado por los graves, girado y llevado al centro.
        float windowRadius = h * (0.30f + 0.16f * _bass);
        Mat3 windowTurn = toCenter * Mat3.Rotation(_windowAngle);
        Transform(_unitWindow, windowTurn * Mat3.Scale(windowRadius, windowRadius), _window);

        // 2) Los polígonos que flotan detrás, cortados por la ventana.
        float fillLight = 0.22f + 0.33f * _treble;
        float edgeLight = 0.60f + 0.40f * _treble;
        for (int i = 0; i < ShapeCount; i++)
        {
            float f = (i + 0.5f) / ShapeCount;   // 0 = cerca del centro, 1 = lejos

            // La raíz cuadrada los reparte parejo en el círculo (si no, se amontonan en el centro).
            float distance = h * (0.46f * MathF.Sqrt(f) + 0.16f * _push);
            float size = h * (0.07f + 0.012f * (i % 5));
            // Todos orbitan a la misma velocidad para que sigan bien repartidos; cada uno suma un vaivén pequeño.
            float orbitAngle = i * GoldenAngle + _orbit + 0.15f * MathF.Sin(_spin * 0.7f + i * 2f);
            float spinAngle = i + (i % 2 == 0 ? _spin : -_spin);               // unos giran a un lado y otros al otro

            // Las matrices se aplican de derecha a izquierda: escala, giro propio, alejarse del centro, órbita, centro de la pantalla.
            Mat3 place = toCenter * Mat3.Rotation(orbitAngle) * Mat3.Translation(distance, 0f)
                       * Mat3.Rotation(spinAngle) * Mat3.Scale(size, size);
            Transform(_unitShapes[i % SideKinds], place, _shape);

            // Recortar contra el hexágono girado. Si quedan menos de 3 vértices, no hay nada que ver.
            SutherlandHodgman.Clip(_shape, _window, _visible);
            if (_visible.Count < 3) continue;

            uint color = _ctx.Palette.Sample(PingPong(_colorShift + f));
            canvas.FillPolygon(_visible, ColorUtil.Scale(color, fillLight));
            canvas.DrawPolygon(_visible, ColorUtil.Scale(color, edgeLight));
        }

        // 3) El marco de la ventana, de dos píxeles de grueso; destella con cada golpe.
        uint frame = ColorUtil.Scale(_ctx.Palette.Sample(PingPong(_colorShift)), 0.6f + 0.4f * _push);
        canvas.DrawPolygon(_window, frame);
        Transform(_unitWindow, windowTurn * Mat3.Scale(windowRadius + 1f, windowRadius + 1f), _window);
        canvas.DrawPolygon(_window, frame);
    }

    /// <summary>Vértices de un polígono regular de radio 1 centrado en el origen: puntos repartidos en ángulos iguales.</summary>
    private static Vec2[] RegularPolygon(int sides)
    {
        var points = new Vec2[sides];
        for (int i = 0; i < sides; i++) points[i] = Vec2.FromAngle(i * MathF.Tau / sides);
        return points;
    }

    /// <summary>Aplica la matriz a cada vértice y deja el resultado en <paramref name="output"/>.</summary>
    private static void Transform(Vec2[] points, Mat3 matrix, List<Vec2> output)
    {
        output.Clear();
        for (int i = 0; i < points.Length; i++) output.Add(matrix.Transform(points[i]));
    }

    /// <summary>Lleva cualquier valor a [0, 1] yendo y volviendo (0 → 1 → 0 → 1...), para recorrer la paleta sin saltos.</summary>
    private static float PingPong(float v)
    {
        float t = v - MathF.Floor(v * 0.5f) * 2f;   // en [0, 2)
        return t <= 1f ? t : 2f - t;
    }
}

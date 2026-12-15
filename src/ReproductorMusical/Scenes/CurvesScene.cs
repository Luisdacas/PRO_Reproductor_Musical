using ReproductorMusical.Audio;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.Scenes;

/// <summary>
/// S6 · Curvas. Dueño: E3 · PauloRamos24.
/// Debe demostrar (obligatorio, docs/PLAN.md §4.1): Curvas Bézier y B-Spline cuyos puntos de control se mueven con el audio; rotación y escala 2D.
/// El color reacciona a los agudos y a los golpes.
/// </summary>
/// <remarks>
/// Diseño: Caleidoscopio de curvas (Opción 1).
/// - Un pétalo central hecho con una curva Bézier que se repite 8 veces con simetría radial (Mat3.Rotation).
/// - Un anillo cerrado exterior hecho con una B-Spline.
/// - Los puntos de control reaccionan a las bandas de audio (graves, medios, agudos).
/// - La rotación global acelera con los agudos y cada golpe (BeatPulse) agranda la escala.
/// </remarks>
public sealed class CurvesScene : IScene
{
    private SceneContext _ctx = null!;

    public string Name => "S6 · Curvas";
    public string Algorithms => "Bézier · B-Spline · Mat3";

    // Estado de animación y audio
    private float _rotationAngle;
    private float _scaleAnim;
    private float _bassVal;
    private float _midVal;
    private float _colorLevel;
    private float _flash;

    // Listas reutilizables para evitar asignaciones en bucles
    private readonly List<Vec2> _bezierBaseCtrl = new();
    private readonly List<Vec2> _bezierSample = new();
    private readonly List<Vec2> _transformedBezier = new();

    private readonly List<Vec2> _bsplineBaseCtrl = new();
    private readonly List<Vec2> _bsplineSample = new();

    private readonly List<Vec2> _currentBezierCtrl = new();
    private readonly List<Vec2> _currentBSplineCtrl = new();
    private readonly List<Vec2> _transformedBSpline = new();

    public void Initialize(SceneContext ctx)
    {
        _ctx = ctx;
        _rotationAngle = 0f;
        _scaleAnim = 1f;
        _bassVal = 0f;
        _midVal = 0f;
        _colorLevel = 0f;
        _flash = 0f;

        // Definir puntos de control iniciales para el pétalo Bézier (4 puntos)
        _bezierBaseCtrl.Add(new Vec2(0f, 0f));
        _bezierBaseCtrl.Add(new Vec2(30f, -80f));
        _bezierBaseCtrl.Add(new Vec2(80f, -50f));
        _bezierBaseCtrl.Add(new Vec2(0f, 0f));

        // Inicializar _currentBezierCtrl con los puntos base una sola vez
        _currentBezierCtrl.AddRange(_bezierBaseCtrl);

        // Definir puntos de control iniciales para la B-Spline cerrada (necesita al menos 4, idealmente ciclada)
        float ringRadius = 120f;
        int ringPoints = 8;
        for (int i = 0; i < ringPoints + 3; i++)
        {
            float angle = (i % ringPoints) * (2f * MathF.PI / ringPoints);
            float x = MathF.Cos(angle) * ringRadius;
            float y = MathF.Sin(angle) * ringRadius;
            _bsplineBaseCtrl.Add(new Vec2(x, y));
        }
    }

    public void Update(AudioFrame audio, float dt)
    {
        float sens = _ctx.Sensitivity;

        _bassVal = audio.Bass * sens;
        _midVal = audio.Mid * sens;

        _colorLevel = Math.Clamp(audio.Treble * sens * 0.5f + audio.BeatPulse * 0.5f, 0f, 1f);
        _flash = audio.BeatPulse;

        // Velocidad de rotación aumenta con los agudos y medios
        float treble = audio.Treble * sens;
        float speed = 0.5f + treble * 2.0f;
        _rotationAngle += speed * dt;

        // Escala responde al golpe (BeatPulse) y RMS
        float targetScale = 1.0f + audio.BeatPulse * 0.4f * sens + audio.Rms * 0.2f * sens;
        _scaleAnim += (targetScale - _scaleAnim) * 10f * dt; // Suavizado
    }

    public void Render(Canvas canvas)
    {
        float cx = _ctx.Width / 2f;
        float cy = _ctx.Height / 2f;

        // Colores de la paleta actual con reacción al audio
        uint primaryBase = _ctx.Palette.Sample(0.1f + 0.4f * _colorLevel);
        uint secondaryBase = _ctx.Palette.Sample(0.4f + 0.4f * _colorLevel);
        uint accentBase = _ctx.Palette.Sample(0.7f + 0.3f * _colorLevel);

        uint primaryColor = ColorUtil.Lerp(primaryBase, 0xFFFFFFFF, _flash * 0.5f);
        uint secondaryColor = ColorUtil.Lerp(secondaryBase, 0xFFFFFFFF, _flash * 0.5f);
        uint accentColor = ColorUtil.Lerp(accentBase, 0xFFFFFFFF, _flash * 0.5f);

        float bass = _bassVal;
        float mid = _midVal;

        // 1. Muestrear curva Bézier base con deformación por graves (reasignando índices 1 y 2)
        _currentBezierCtrl[1] = new Vec2(30f + bass * 40f, -80f - bass * 30f);
        _currentBezierCtrl[2] = new Vec2(80f + mid * 30f, -50f + bass * 20f);

        Bezier.Sample(_currentBezierCtrl, 25, _bezierSample);

        // Matriz de escala global por pulso de golpe y traslación al centro
        Mat3 globalTransform = Mat3.Translation(cx, cy) *
                               Mat3.Scale(_scaleAnim, _scaleAnim) *
                               Mat3.Rotation(_rotationAngle);

        // 2. Dibujar pétalos con simetría radial (8 repeticiones)
        int petalCount = 8;
        for (int i = 0; i < petalCount; i++)
        {
            float petalAngle = i * (2f * MathF.PI / petalCount);
            Mat3 petalMatrix = globalTransform * Mat3.Rotation(petalAngle);

            // Transformar puntos del pétalo
            _transformedBezier.Clear();
            foreach (var p in _bezierSample)
            {
                _transformedBezier.Add(petalMatrix.Transform(p));
            }

            uint color = (i % 2 == 0) ? primaryColor : secondaryColor;
            canvas.DrawPolyline(_transformedBezier, color);
        }

        // 3. Muestrear B-Spline exterior deformada por medios y agudos
        _currentBSplineCtrl.Clear();
        float ringRadius = 130f + mid * 35f;
        int ringPoints = _bsplineBaseCtrl.Count - 3;
        for (int i = 0; i < _bsplineBaseCtrl.Count; i++)
        {
            float angle = (i % ringPoints) * (2f * MathF.PI / ringPoints);
            float rOffset = MathF.Sin((i % ringPoints) * 3f + _rotationAngle * 2f) * (bass * 15f);
            float currentR = ringRadius + rOffset;
            _currentBSplineCtrl.Add(new Vec2(MathF.Cos(angle) * currentR, MathF.Sin(angle) * currentR));
        }

        BSpline.Sample(_currentBSplineCtrl, 10, _bsplineSample);

        Mat3 bsplineMatrix = Mat3.Translation(cx, cy) *
                             Mat3.Scale(_scaleAnim * 1.05f, _scaleAnim * 1.05f) *
                             Mat3.Rotation(-_rotationAngle * 0.5f);

        _transformedBSpline.Clear();
        foreach (var p in _bsplineSample)
        {
            _transformedBSpline.Add(bsplineMatrix.Transform(p));
        }

        canvas.DrawPolyline(_transformedBSpline, accentColor);
    }
}

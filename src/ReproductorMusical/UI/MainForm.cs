using System.Diagnostics;
using System.Drawing.Imaging;
using ReproductorMusical.Audio;
using ReproductorMusical.Render;
using ReproductorMusical.Render.Clipping;
using ReproductorMusical.Scenes;
using ReproductorMusical.Theme;

namespace ReproductorMusical.UI;

/// <summary>
/// Ventana principal y bucle de render. En cada cuadro:
/// analizar audio → actualizar escena → limpiar → dibujar escena → glow → copiar al Bitmap → mostrar.
/// Aquí no se dibuja ninguna figura: eso lo hacen las escenas a través del Canvas.
/// </summary>
/// <remarks>Dueño: E1 · Luisdacas. Archivo compartido: avisar al grupo antes de cambios grandes.</remarks>
public sealed class MainForm : Form
{
    public const int RenderWidth = 960;
    public const int RenderHeight = 540;

    private readonly FrameBuffer _buffer = new(RenderWidth, RenderHeight);
    private readonly Bitmap _bitmap = new(RenderWidth, RenderHeight, PixelFormat.Format32bppArgb);
    private readonly Canvas _canvas;
    private readonly Glow _glow = new();

    private readonly AudioPlayer _player = new();
    private readonly AudioAnalyzer _analyzer;

    private readonly SceneContext _context = new(RenderWidth, RenderHeight, Palettes.Default);
    private readonly IReadOnlyList<IScene> _scenes;
    private IScene _currentScene;

    private readonly RenderView _view = new() { Dock = DockStyle.Fill };
    private readonly ControlPanel _controls = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private double _lastFrameTime;
    private float _fps;

    public MainForm()
    {
        Text = "Reproductor Musical — Computación Gráfica";
        ClientSize = new Size(1280, 820);
        MinimumSize = new Size(900, 600);
        BackColor = Color.Black;

        _canvas = new Canvas(_buffer);
        _analyzer = new AudioAnalyzer(_player);

        // Orden importante: el panel de controles se agrega al final para que se acomode abajo primero.
        Controls.Add(_view);
        Controls.Add(_controls);

        _scenes = SceneRegistry.CreateAll();
        foreach (var scene in _scenes) scene.Initialize(_context);
        _currentScene = _scenes[0];

        _controls.SceneIndexChanged += index =>
        {
            if (index >= 0 && index < _scenes.Count) _currentScene = _scenes[index];
        };
        _controls.SetScenes(_scenes.Select(s => s.Name));

        _controls.BindPlayer(_player);

        _timer.Tick += (_, _) => RenderFrame();
        _timer.Start();
    }

    private void RenderFrame()
    {
        double now = _clock.Elapsed.TotalSeconds;
        float dt = (float)Math.Min(now - _lastFrameTime, 0.1);
        _lastFrameTime = now;
        if (dt > 0) _fps = _fps * 0.9f + (1f / dt) * 0.1f;

        try
        {
            ApplySettings();
            AudioFrame audio = _analyzer.GetFrame();
            _currentScene.Update(audio, dt);

            _buffer.Clear(_context.Palette.Background);
            _currentScene.Render(_canvas);

            if (_controls.DemoMode) _canvas.DrawClipBorder(0xFF808080);
            if (_controls.GlowEnabled) _glow.Apply(_buffer, _controls.GlowIntensity);

            _buffer.CopyTo(_bitmap);
            _view.Image = _bitmap;
            _view.Overlay = _controls.DemoMode
                ? $"{_currentScene.Name}\n{_currentScene.Algorithms}\nLínea: {_canvas.LineMode} · {_fps:0} FPS"
                : null;
        }
        catch (Exception ex)
        {
            // Un error en una escena no debe cerrar la app: se muestra en pantalla para poder corregirlo.
            _view.Overlay = $"Error en «{_currentScene.Name}»: {ex.GetType().Name}: {ex.Message}";
        }

        _controls.UpdatePlayback();
        _view.Invalidate();
    }

    /// <summary>Pasa lo elegido en el panel a las escenas (contexto) y al lienzo.</summary>
    private void ApplySettings()
    {
        _context.Palette = _controls.SelectedPalette;
        _context.Sensitivity = _controls.Sensitivity;
        _canvas.LineMode = _controls.LineMode;
        _canvas.Clip = ClipRect.FromMargin(RenderWidth, RenderHeight, _controls.ClipMargin);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _player.Dispose();
        _bitmap.Dispose();
        base.OnFormClosed(e);
    }
}

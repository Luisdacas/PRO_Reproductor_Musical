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
    private readonly Bitmap _bitmap = new(RenderWidth, RenderHeight, PixelFormat.Format32bppPArgb);
    private readonly Canvas _canvas;
    private readonly Glow _glow = new();

    private readonly AudioPlayer _player = new();
    private readonly AudioAnalyzer _analyzer;
    private readonly PlaybackController _playback;

    private readonly SceneContext _context = new(RenderWidth, RenderHeight, Palettes.Default);
    private readonly IReadOnlyList<IScene> _scenes;
    private IScene _currentScene;

    private readonly RenderView _view = new() { Dock = DockStyle.Fill };
    private readonly PlaybackBar _bar;
    private readonly VisualSettings _settings;
    private readonly FullScreenMode _fullScreen;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private double _lastFrameTime;
    private float _fps;

    public MainForm()
    {
        Text = "Reproductor Musical — Computación Gráfica";
        ClientSize = new Size(UiTheme.Px(1280), UiTheme.Px(820));
        MinimumSize = new Size(UiTheme.Px(960), UiTheme.Px(600));
        // Con escalas altas de Windows la ventana podría no caber: se limita al área libre del escritorio.
        Rectangle desktop = Screen.PrimaryScreen?.WorkingArea ?? Bounds;
        Size = new Size(Math.Min(Width, desktop.Width), Math.Min(Height, desktop.Height));
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.Black;

        _canvas = new Canvas(_buffer);
        _analyzer = new AudioAnalyzer(_player);
        _playback = new PlaybackController(_player);

        _scenes = SceneRegistry.CreateAll();
        foreach (var scene in _scenes) scene.Initialize(_context);
        _currentScene = _scenes[0];

        _bar = new PlaybackBar(_player, _playback) { Dock = DockStyle.Bottom };
        _settings = new VisualSettings(_scenes.Select(s => s.Name));
        var playlist = new PlaylistView(_playback);
        var panel = new SidePanel(playlist, _settings) { Dock = DockStyle.Right };

        // Orden importante: el último que se agrega se acomoda primero (barra abajo, panel a la derecha, vista en el resto).
        Controls.Add(_view);
        Controls.Add(panel);
        Controls.Add(_bar);
        _fullScreen = new FullScreenMode(this, _bar, panel);

        _settings.SceneChanged += index =>
        {
            _currentScene = _scenes[index];
            _bar.SceneName = _currentScene.Name;
        };
        _settings.PaletteChanged += palette =>
        {
            Color accent = UiTheme.AccentOf(palette);
            _bar.SetAccent(accent);
            panel.SetAccent(accent);
            _view.BackColor = Color.FromArgb(unchecked((int)palette.Background));   // franjas del mismo color que la escena
        };
        _settings.SelectScene(0);
        _settings.SelectPalette(Palettes.Default);

        playlist.AddRequested += OpenFiles;
        _bar.PanelToggled += TogglePanel;
        _bar.FullScreenToggled += ToggleFullScreen;
        _bar.ShowPanelState(_fullScreen.PanelOpen);
        _view.DoubleClick += (_, _) => ToggleFullScreen();

        // Arrastrar archivos desde el Explorador a cualquier parte de la ventana.
        AllowDrop = true;
        DragEnter += (_, e) =>
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true) e.Effect = DragDropEffects.Copy;
        };
        DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files) _playback.AddFiles(files);
        };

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

            if (_settings.DemoMode) _canvas.DrawClipBorder(0xFF808080);
            if (_settings.GlowEnabled) _glow.Apply(_buffer, _settings.GlowIntensity);

            _buffer.CopyTo(_bitmap);
            _view.Image = _bitmap;
            _view.Overlay = _settings.DemoMode
                ? $"{_currentScene.Name}\n{_currentScene.Algorithms}\nLínea: {_canvas.LineMode} · {_fps:0} FPS"
                : null;
        }
        catch (Exception ex)
        {
            // Un error en una escena no debe cerrar la app: se muestra en pantalla para poder corregirlo.
            _view.Overlay = $"Error en «{_currentScene.Name}»: {ex.GetType().Name}: {ex.Message}";
        }

        _view.Message = _playback.Playlist.Current == null ? "Arrastra tu música aquí o pulsa Ctrl+O" : null;
        _playback.Update();
        _bar.UpdatePlayback();
        _fullScreen.Update(now);
        _view.Invalidate();
    }

    /// <summary>Pasa lo elegido en el panel a las escenas (contexto) y al lienzo.</summary>
    private void ApplySettings()
    {
        _context.Palette = _settings.SelectedPalette;
        _context.Sensitivity = _settings.Sensitivity;
        _canvas.LineMode = _settings.LineMode;
        _canvas.Clip = ClipRect.FromMargin(RenderWidth, RenderHeight, _settings.ClipMargin);
    }

    private void OpenFiles()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Agregar música",
            Filter = "Audio (*.mp3;*.wav)|*.mp3;*.wav",
            Multiselect = true,
        };
        if (dialog.ShowDialog(this) == DialogResult.OK) _playback.AddFiles(dialog.FileNames);
    }

    private void TogglePanel()
    {
        _fullScreen.TogglePanel();
        _bar.ShowPanelState(_fullScreen.PanelOpen);
    }

    private void ToggleFullScreen()
    {
        _fullScreen.Toggle();
        _bar.ShowFullScreenState(_fullScreen.Active);
        _bar.ShowPanelState(_fullScreen.PanelOpen);
    }

    /// <summary>Atajos de teclado. Devuelve true si la tecla ya se atendió.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Si el foco está en un deslizador o en la lista, las flechas son para ese control.
        bool isArrow = keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down;
        if (isArrow && ActiveControl is (Slider or ListBox)) return base.ProcessCmdKey(ref msg, keyData);

        // El bit 30 indica que la tecla ya estaba presionada: mantenerla no debe alternar una y otra vez.
        bool held = (msg.LParam.ToInt64() & (1L << 30)) != 0;

        switch (keyData)
        {
            case Keys.Space: if (!held) _playback.TogglePlay(); return true;
            case Keys.Left: SeekBy(-5); return true;
            case Keys.Right: SeekBy(5); return true;
            case Keys.Up: _bar.ChangeVolume(5); return true;
            case Keys.Down: _bar.ChangeVolume(-5); return true;
            case Keys.Control | Keys.Left: if (!held) _playback.Previous(); return true;
            case Keys.Control | Keys.Right: if (!held) _playback.Next(); return true;
            case Keys.Control | Keys.O: OpenFiles(); return true;
            case Keys.M: if (!held) _bar.ToggleMute(); return true;
            case Keys.P: if (!held) TogglePanel(); return true;
            case Keys.F11: if (!held) ToggleFullScreen(); return true;
            case Keys.Escape when _fullScreen.Active: ToggleFullScreen(); return true;
            case >= Keys.D1 and <= Keys.D9: _settings.SelectScene(keyData - Keys.D1); return true;
            case >= Keys.NumPad1 and <= Keys.NumPad9: _settings.SelectScene(keyData - Keys.NumPad1); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void SeekBy(double seconds) => _playback.Seek(_playback.Position + TimeSpan.FromSeconds(seconds));

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UiTheme.UseDarkTitleBar(this);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _player.Dispose();
        _bitmap.Dispose();
        base.OnFormClosed(e);
    }
}

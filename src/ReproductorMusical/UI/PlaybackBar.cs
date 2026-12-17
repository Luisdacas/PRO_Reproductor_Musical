using ReproductorMusical.Audio;

namespace ReproductorMusical.UI;

/// <summary>
/// Barra inferior del reproductor, en tres zonas: canción (izquierda), controles y progreso (centro), volumen (derecha).
/// </summary>
internal sealed class PlaybackBar : Panel
{
    private const double NoticeSeconds = 5;

    private readonly AudioPlayer _player;
    private readonly PlaybackController _controller;

    private readonly Label _title = new() { Font = UiTheme.Bold, ForeColor = UiTheme.TextColor, AutoEllipsis = true, UseMnemonic = false };
    private readonly Label _subtitle = new() { Font = UiTheme.Small, ForeColor = UiTheme.Muted, AutoEllipsis = true, UseMnemonic = false };
    private readonly FlatButton _stop = FlatButton.ForIcon(Icons.Stop, "Detener");
    private readonly FlatButton _previous = FlatButton.ForIcon(Icons.Previous, "Anterior");
    private readonly PlayButton _play = new();
    private readonly FlatButton _next = FlatButton.ForIcon(Icons.Next, "Siguiente");
    private readonly FlatButton _repeat = FlatButton.ForIcon(Icons.Repeat, "Repetir la lista");
    private readonly Label _elapsed = NewTimeLabel(ContentAlignment.MiddleRight);
    private readonly Slider _progress = new() { Maximum = 10000, Step = 100, AccessibleName = "Progreso" };
    private readonly Label _total = NewTimeLabel(ContentAlignment.MiddleLeft);
    private readonly FlatButton _mute = FlatButton.ForIcon(Icons.Volume, "Silenciar");
    private readonly Slider _volume = new() { Step = 5, Value = 80, AccessibleName = "Volumen" };
    private readonly FlatButton _panel = FlatButton.ForIcon(Icons.Panel, "Mostrar u ocultar el panel");
    private readonly FlatButton _fullScreen = FlatButton.ForIcon(Icons.FullScreen, "Pantalla completa");
    private readonly ToolTip _toolTip = new();

    private int _volumeBeforeMute = 80;
    private string _notice = "";
    private DateTime _noticeUntil;

    public event Action? PanelToggled;
    public event Action? FullScreenToggled;

    /// <summary>Texto secundario: la escena que se está viendo.</summary>
    public string SceneName { get; set; } = "";

    public PlaybackBar(AudioPlayer player, PlaybackController controller)
    {
        _player = player;
        _controller = controller;
        BackColor = UiTheme.Surface;
        Height = UiTheme.Px(92);

        Controls.AddRange(new Control[]
        {
            _title, _subtitle, _stop, _previous, _play, _next, _repeat, _elapsed, _progress, _total,
            _mute, _volume, _panel, _fullScreen,
        });

        _toolTip.SetToolTip(_stop, "Detener");
        _toolTip.SetToolTip(_previous, "Anterior (Ctrl+←)");
        _toolTip.SetToolTip(_play, "Reproducir o pausar (Espacio)");
        _toolTip.SetToolTip(_next, "Siguiente (Ctrl+→)");
        _toolTip.SetToolTip(_repeat, "Repetir la lista");
        _toolTip.SetToolTip(_mute, "Silenciar (M)");
        _toolTip.SetToolTip(_panel, "Mostrar u ocultar el panel (P)");
        _toolTip.SetToolTip(_fullScreen, "Pantalla completa (F11)");

        _stop.Click += (_, _) => controller.Stop();
        _previous.Click += (_, _) => controller.Previous();
        _play.Click += (_, _) => controller.TogglePlay();
        _next.Click += (_, _) => controller.Next();
        _repeat.Click += (_, _) =>
        {
            controller.Playlist.Repeat = !controller.Playlist.Repeat;
            _repeat.Selected = controller.Playlist.Repeat;
        };
        _mute.Click += (_, _) => ToggleMute();
        _panel.Click += (_, _) => PanelToggled?.Invoke();
        _fullScreen.Click += (_, _) => FullScreenToggled?.Invoke();

        // La canción salta cuando se suelta la perilla; mientras se arrastra solo se ve el tiempo elegido.
        _progress.Committed += () => controller.Seek(SelectedTime);

        _volume.ValueChanged += ApplyVolume;
        ApplyVolume();

        controller.Notice += message =>
        {
            _notice = message;
            _noticeUntil = DateTime.Now.AddSeconds(NoticeSeconds);
        };
    }

    private TimeSpan SelectedTime => _controller.Duration * ((double)_progress.Value / _progress.Maximum);

    public void SetAccent(Color accent)
    {
        _play.Accent = accent;
        _progress.Accent = accent;
        _volume.Accent = accent;
        _repeat.Accent = accent;
        _panel.Accent = accent;
    }

    public void ShowPanelState(bool open) => _panel.Selected = open;

    public void ShowFullScreenState(bool active) => _fullScreen.Text = active ? Icons.ExitFullScreen : Icons.FullScreen;

    public void ChangeVolume(int delta) => _volume.Value += delta;

    public void ToggleMute()
    {
        if (_volume.Value > 0)
        {
            _volumeBeforeMute = _volume.Value;
            _volume.Value = 0;
        }
        else
        {
            _volume.Value = _volumeBeforeMute;
        }
    }

    /// <summary>Se llama en cada cuadro para refrescar los textos, el botón y el progreso.</summary>
    public void UpdatePlayback()
    {
        _play.IsPlaying = _controller.IsPlaying;
        _title.Text = _controller.Playlist.Current?.Title ?? "Sin música";

        bool showNotice = DateTime.Now < _noticeUntil;
        _subtitle.Text = showNotice ? _notice : SceneName;
        _subtitle.ForeColor = showNotice ? UiTheme.Error : UiTheme.Muted;

        TimeSpan duration = _controller.Duration;
        _total.Text = UiTheme.FormatTime(duration);
        if (_progress.IsDragging)
        {
            _elapsed.Text = UiTheme.FormatTime(SelectedTime);
            return;
        }
        TimeSpan position = _controller.Position;
        _elapsed.Text = UiTheme.FormatTime(position);
        _progress.Value = duration > TimeSpan.Zero ? (int)(position / duration * _progress.Maximum) : 0;
    }

    private void ApplyVolume()
    {
        _player.Volume = _volume.Value / 100f;
        _mute.Text = _volume.Value == 0 ? Icons.Mute : Icons.Volume;
        _toolTip.SetToolTip(_volume, $"Volumen: {_volume.Value} %");
    }

    // La rueda del mouse sobre la barra cambia el volumen.
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        ChangeVolume(Math.Sign(e.Delta) * _volume.Step);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);

        int pad = UiTheme.Px(20), gap = UiTheme.Px(8), side = UiTheme.Px(230);
        int middle = Height / 2;

        // Izquierda: canción y escena.
        _title.SetBounds(pad, middle - UiTheme.Px(22), side, UiTheme.Px(22));
        _subtitle.SetBounds(pad, middle + UiTheme.Px(2), side, UiTheme.Px(20));

        // Centro: botones arriba y progreso abajo.
        int centerX = Width / 2;
        int rowY = UiTheme.Px(8) + _play.Height / 2;
        _play.Location = new Point(centerX - _play.Width / 2, rowY - _play.Height / 2);
        PlaceLeftOf(_play.Left - gap, rowY, gap, _previous, _stop);
        _next.Location = new Point(_play.Right + gap, rowY - _next.Height / 2);
        _repeat.Location = new Point(_next.Right + gap, rowY - _repeat.Height / 2);

        int timeWidth = UiTheme.Px(56);
        int rowTop = _play.Bottom + UiTheme.Px(6);
        int left = pad + side + gap, right = Width - left;
        _elapsed.SetBounds(left, rowTop, timeWidth, _progress.Height);
        _total.SetBounds(right - timeWidth, rowTop, timeWidth, _progress.Height);
        _progress.SetBounds(_elapsed.Right + gap, rowTop, Math.Max(1, _total.Left - _elapsed.Right - 2 * gap), _progress.Height);

        // Derecha: volumen, panel y pantalla completa.
        _volume.Width = UiTheme.Px(90);
        PlaceLeftOf(Width - pad, middle, UiTheme.Px(4), _fullScreen, _panel, _volume, _mute);
    }

    // Coloca los controles uno tras otro hacia la izquierda, empezando en "right" y centrados en "centerY".
    private static void PlaceLeftOf(int right, int centerY, int gap, params Control[] controls)
    {
        foreach (Control control in controls)
        {
            control.Location = new Point(right - control.Width, centerY - control.Height / 2);
            right = control.Left - gap;
        }
    }

    private static Label NewTimeLabel(ContentAlignment alignment) => new()
    {
        Text = "00:00",
        Font = UiTheme.Small,
        ForeColor = UiTheme.TextColor,
        TextAlign = alignment,
    };

    protected override void Dispose(bool disposing)
    {
        if (disposing) _toolTip.Dispose();
        base.Dispose(disposing);
    }
}

using ReproductorMusical.Audio;
using ReproductorMusical.Render;
using ReproductorMusical.Theme;

namespace ReproductorMusical.UI;

/// <summary>
/// Panel inferior con los controles del reproductor y de personalización.
/// </summary>
/// <remarks>
/// Los controles del reproductor se conectan con <see cref="BindPlayer"/>.
/// Los de personalización se exponen como propiedades y MainForm las lee en cada cuadro.
/// </remarks>
internal sealed class ControlPanel : UserControl
{
    private const string PlayText = "▶ Reproducir";
    private const string PauseText = "⏸ Pausa";

    private AudioPlayer? _player;

    // ── Reproductor ──
    public Button OpenButton { get; } = new() { Text = "Abrir…", AutoSize = true };
    public Button PlayPauseButton { get; } = new() { Text = PlayText, AutoSize = true, MinimumSize = new Size(105, 0) };
    public Button StopButton { get; } = new() { Text = "■ Detener", AutoSize = true };
    public TrackBar VolumeBar { get; } = new() { Minimum = 0, Maximum = 100, Value = 80, TickStyle = TickStyle.None, Width = 110 };
    public TrackBar ProgressBar { get; } = new() { Minimum = 0, Maximum = 1000, TickStyle = TickStyle.None, Width = 320 };
    public Label TimeLabel { get; } = new() { Text = "00:00 / 00:00", AutoSize = true, Padding = new Padding(0, 6, 0, 0) };

    // ── Visualización ──
    public ComboBox SceneSelector { get; } = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    public ComboBox PaletteSelector { get; } = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    public ComboBox LineAlgorithmSelector { get; } = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    public TrackBar SensitivityBar { get; } = new() { Minimum = 1, Maximum = 30, Value = 10, TickStyle = TickStyle.None, Width = 90 };
    public TrackBar ClipBar { get; } = new() { Minimum = 0, Maximum = 40, Value = 0, TickStyle = TickStyle.None, Width = 90 };
    public CheckBox GlowCheck { get; } = new() { Text = "Brillo", AutoSize = true, Checked = true, Padding = new Padding(0, 4, 0, 0) };
    public TrackBar GlowBar { get; } = new() { Minimum = 0, Maximum = 20, Value = 10, TickStyle = TickStyle.None, Width = 80 };
    public CheckBox DemoCheck { get; } = new() { Text = "Modo demo", AutoSize = true, Padding = new Padding(0, 4, 0, 0) };

    public bool GlowEnabled => GlowCheck.Checked;
    public float GlowIntensity => GlowBar.Value / 10f;
    public bool DemoMode => DemoCheck.Checked;
    public Palette SelectedPalette => (Palette)PaletteSelector.SelectedItem!;
    public LineAlgorithm LineMode => (LineAlgorithm)LineAlgorithmSelector.SelectedItem!;
    public float Sensitivity => SensitivityBar.Value / 10f;          // 0.1 a 3 (1 = normal)
    public float ClipMargin => ClipBar.Value / 100f;                  // 0 = toda la pantalla, 0.4 = 40 % por lado

    /// <summary>Se dispara al elegir otra escena; el argumento es el índice en SceneRegistry.</summary>
    public event Action<int>? SceneIndexChanged;

    public ControlPanel()
    {
        Dock = DockStyle.Bottom;
        // La altura se ajusta sola: si los controles no caben a lo ancho (ventana angosta o escala de Windows
        // mayor a 100 %), pasan a otra línea en lugar de quedar cortados.
        BackColor = Color.FromArgb(24, 24, 30);
        ForeColor = Color.Gainsboro;

        var playbackRow = NewRow();
        playbackRow.Controls.AddRange(new Control[]
        {
            OpenButton, PlayPauseButton, StopButton,
            Caption("Volumen"), VolumeBar,
            Caption("Progreso"), ProgressBar, TimeLabel,
        });

        var visualRow = NewRow();
        visualRow.Controls.AddRange(new Control[]
        {
            Caption("Escena"), SceneSelector,
            Caption("Paleta"), PaletteSelector,
            Caption("Línea"), LineAlgorithmSelector,
            Caption("Sensibilidad"), SensitivityBar,
            Caption("Recorte"), ClipBar,
            GlowCheck, GlowBar, DemoCheck,
        });

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            RowCount = 2,
            ColumnCount = 1,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(playbackRow, 0, 0);
        layout.Controls.Add(visualRow, 0, 1);
        // El panel mide lo que ocupan sus filas. El cambio se aplaza con BeginInvoke porque este evento llega mientras
        // la ventana todavía está acomodando sus controles: cambiar la altura en ese momento deja el panel mal colocado.
        layout.SizeChanged += (_, _) =>
        {
            if (IsHandleCreated) BeginInvoke(() => Height = layout.Height);
            else Height = layout.Height; // la ventana aún no se muestra: no hay nada que aplazar
        };
        Controls.Add(layout);

        foreach (var palette in Palettes.All) PaletteSelector.Items.Add(palette);
        PaletteSelector.SelectedIndex = 0;

        LineAlgorithmSelector.Items.AddRange(new object[] { LineAlgorithm.Bresenham, LineAlgorithm.DDA });
        LineAlgorithmSelector.SelectedIndex = 0;

        SceneSelector.SelectedIndexChanged += (_, _) => SceneIndexChanged?.Invoke(SceneSelector.SelectedIndex);
    }

    public void SetScenes(IEnumerable<string> names)
    {
        SceneSelector.Items.Clear();
        foreach (var name in names) SceneSelector.Items.Add(name);
        if (SceneSelector.Items.Count > 0) SceneSelector.SelectedIndex = 0;
    }

    /// <summary>Conecta los botones, el volumen y la barra de progreso con el reproductor.</summary>
    public void BindPlayer(AudioPlayer player)
    {
        _player = player;
        player.Volume = VolumeBar.Value / 100f;

        OpenButton.Click += (_, _) => OpenFile();
        PlayPauseButton.Click += (_, _) =>
        {
            if (player.IsPlaying) player.Pause();
            else TryAudio(player.Play, "No se pudo reproducir el audio.");
        };
        StopButton.Click += (_, _) => player.Stop();
        VolumeBar.ValueChanged += (_, _) => player.Volume = VolumeBar.Value / 100f;

        // Scroll solo se dispara cuando el usuario mueve la barra, no cuando la movemos desde el código.
        ProgressBar.Scroll += (_, _) =>
            player.Position = player.Duration * ((double)ProgressBar.Value / ProgressBar.Maximum);
    }

    /// <summary>Se llama en cada cuadro para refrescar botón, progreso y tiempo.</summary>
    public void UpdatePlayback()
    {
        if (_player == null) return;

        PlayPauseButton.Text = _player.IsPlaying ? PauseText : PlayText;

        TimeSpan position = _player.Position;
        TimeSpan duration = _player.Duration;
        TimeLabel.Text = $"{position:mm\\:ss} / {duration:mm\\:ss}";

        // Capture es true mientras el usuario arrastra la barra: en ese momento no se la movemos.
        if (ProgressBar.Capture) return;
        double fraction = duration > TimeSpan.Zero ? position / duration : 0;
        ProgressBar.Value = (int)(fraction * ProgressBar.Maximum);
    }

    private void OpenFile()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Abrir música",
            Filter = "Audio (*.mp3;*.wav)|*.mp3;*.wav",
        };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        TryAudio(() => _player!.Load(dialog.FileName), "No se pudo abrir el archivo.");
    }

    // Un archivo dañado o la falta de dispositivo de sonido no deben cerrar la app: se avisa con un mensaje.
    private void TryAudio(Action action, string message)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(FindForm(), $"{message}\n{ex.Message}", "Reproductor",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static FlowLayoutPanel NewRow() => new()
    {
        Dock = DockStyle.Fill,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        WrapContents = true,
        Padding = new Padding(6, 4, 6, 0),
    };

    private static Label Caption(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Padding = new Padding(4, 6, 0, 0),
    };
}

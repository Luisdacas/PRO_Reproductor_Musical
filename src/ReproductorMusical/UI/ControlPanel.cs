using ReproductorMusical.Render;
using ReproductorMusical.Theme;

namespace ReproductorMusical.UI;

/// <summary>
/// Panel inferior con los controles del reproductor y de personalización.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): los controles ya están colocados. Falta conectarlos:
///  - Abrir: OpenFileDialog con filtro "Audio (*.mp3;*.wav)|*.mp3;*.wav" → player.Load(...).
///  - Play/Pausa, Stop, Volumen, barra de progreso + etiqueta de tiempo (actualizar en UpdatePlayback).
///  - Paleta, sensibilidad, algoritmo de línea, área de recorte, glow e intensidad (ver propiedades de abajo).
/// Lo que ya funciona: selector de escena, casillas de glow y modo demo (se leen desde MainForm).
/// </remarks>
internal sealed class ControlPanel : UserControl
{
    // ── Reproductor ──
    public Button OpenButton { get; } = new() { Text = "Abrir…", AutoSize = true };
    public Button PlayPauseButton { get; } = new() { Text = "▶ Reproducir", AutoSize = true };
    public Button StopButton { get; } = new() { Text = "■ Detener", AutoSize = true };
    public TrackBar VolumeBar { get; } = new() { Minimum = 0, Maximum = 100, Value = 80, TickStyle = TickStyle.None, Width = 110 };
    public TrackBar ProgressBar { get; } = new() { Minimum = 0, Maximum = 1000, TickStyle = TickStyle.None, Width = 320 };
    public Label TimeLabel { get; } = new() { Text = "00:00 / 00:00", AutoSize = true, Padding = new Padding(0, 6, 0, 0) };

    // ── Visualización ──
    public ComboBox SceneSelector { get; } = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    public ComboBox PaletteSelector { get; } = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    public ComboBox LineAlgorithmSelector { get; } = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 95 };
    public TrackBar SensitivityBar { get; } = new() { Minimum = 1, Maximum = 30, Value = 10, TickStyle = TickStyle.None, Width = 100 };
    public TrackBar ClipBar { get; } = new() { Minimum = 0, Maximum = 40, Value = 0, TickStyle = TickStyle.None, Width = 100 };
    public CheckBox GlowCheck { get; } = new() { Text = "Brillo", AutoSize = true, Checked = true, Padding = new Padding(0, 4, 0, 0) };
    public TrackBar GlowBar { get; } = new() { Minimum = 0, Maximum = 20, Value = 10, TickStyle = TickStyle.None, Width = 90 };
    public CheckBox DemoCheck { get; } = new() { Text = "Modo demo", AutoSize = true, Padding = new Padding(0, 4, 0, 0) };

    public bool GlowEnabled => GlowCheck.Checked;
    public float GlowIntensity => GlowBar.Value / 10f;
    public bool DemoMode => DemoCheck.Checked;

    /// <summary>Se dispara al elegir otra escena; el argumento es el índice en SceneRegistry.</summary>
    public event Action<int>? SceneIndexChanged;

    public ControlPanel()
    {
        Dock = DockStyle.Bottom;
        Height = 96;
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

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        layout.Controls.Add(playbackRow, 0, 0);
        layout.Controls.Add(visualRow, 0, 1);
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

    /// <summary>Se llama en cada cuadro para refrescar progreso y tiempo.</summary>
    public void UpdatePlayback()
    {
        // TODO(E1): mover ProgressBar y actualizar TimeLabel con player.Position / player.Duration.
    }

    private static FlowLayoutPanel NewRow() => new()
    {
        Dock = DockStyle.Fill,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(6, 4, 6, 0),
    };

    private static Label Caption(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Padding = new Padding(8, 6, 0, 0),
    };
}

using System.Globalization;
using ReproductorMusical.Render;
using ReproductorMusical.Theme;

namespace ReproductorMusical.UI;

/// <summary>
/// Pestaña "Visuales": escena, paleta, efecto y opciones técnicas. MainForm lee las propiedades en cada cuadro.
/// </summary>
internal sealed class VisualSettings : FlowLayoutPanel
{
    private static readonly int ContentWidth = UiTheme.Px(252);

    private readonly List<FlatButton> _sceneButtons = new();
    private readonly List<PaletteSwatch> _swatches = new();
    private readonly Slider _sensitivity = new() { Minimum = 1, Maximum = 30, Value = 10, AccessibleName = "Sensibilidad" };
    private readonly ToggleSwitch _glow = new("Brillo") { Checked = true };
    private readonly Slider _glowIntensity = new() { Maximum = 20, Value = 10, AccessibleName = "Intensidad del brillo" };
    private readonly Slider _clip = new() { Maximum = 40, AccessibleName = "Área de recorte" };
    private readonly FlatButton _bresenham = new("Bresenham", true, UiTheme.Field) { Selected = true };
    private readonly FlatButton _dda = new("DDA", true, UiTheme.Field);
    private readonly ToggleSwitch _demo = new("Modo demo");

    public Palette SelectedPalette { get; private set; } = Palettes.Default;
    public LineAlgorithm LineMode { get; private set; } = LineAlgorithm.Bresenham;
    public float Sensitivity => _sensitivity.Value / 10f;    // 0.1 a 3 (1 = normal)
    public float ClipMargin => _clip.Value / 100f;           // 0 = toda la pantalla, 0.4 = 40 % por lado
    public bool GlowEnabled => _glow.Checked;
    public float GlowIntensity => _glowIntensity.Value / 10f;
    public bool DemoMode => _demo.Checked;

    /// <summary>Se dispara al elegir otra escena; el argumento es el índice en SceneRegistry.</summary>
    public event Action<int>? SceneChanged;

    public event Action<Palette>? PaletteChanged;

    public VisualSettings(IEnumerable<string> sceneNames)
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;     // en ventanas bajas aparece una barra de desplazamiento
        BackColor = UiTheme.Surface;
        UiTheme.UseDarkScrollBars(this);

        AddHeader("Escena");
        foreach (string name in sceneNames) AddScene(name);

        AddHeader("Paleta");
        AddPalettes();

        AddHeader("Efecto");
        AddSlider("Sensibilidad", _sensitivity, value => (value / 10f).ToString("0.0", CultureInfo.InvariantCulture) + "×");
        AddRow(_glow, _glow.Height, 2);
        AddRow(_glowIntensity, _glowIntensity.Height, 2);

        AddHeader("Técnico");
        AddSlider("Área de recorte", _clip, value => value + " %");
        AddLineModes();
        AddRow(_demo, _demo.Height, 6);
    }

    public void SelectScene(int index)
    {
        if (index < 0 || index >= _sceneButtons.Count) return;
        for (int i = 0; i < _sceneButtons.Count; i++) _sceneButtons[i].Selected = i == index;
        SceneChanged?.Invoke(index);
    }

    public void SelectPalette(Palette palette)
    {
        SelectedPalette = palette;
        Color accent = UiTheme.AccentOf(palette);
        foreach (PaletteSwatch swatch in _swatches) swatch.Selected = swatch.Palette == palette;
        foreach (FlatButton button in _sceneButtons) button.Accent = accent;
        _bresenham.Accent = _dda.Accent = accent;
        _sensitivity.Accent = _glowIntensity.Accent = _clip.Accent = accent;
        _glow.Accent = _demo.Accent = accent;
        PaletteChanged?.Invoke(palette);
    }

    private void SelectLineMode(LineAlgorithm mode)
    {
        LineMode = mode;
        _bresenham.Selected = mode == LineAlgorithm.Bresenham;
        _dda.Selected = mode == LineAlgorithm.DDA;
    }

    private void AddScene(string name)
    {
        int index = _sceneButtons.Count;
        var button = new FlatButton(name, true, UiTheme.Field)
        {
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(UiTheme.Px(6), 0, 0, 0),
        };
        button.Click += (_, _) => SelectScene(index);
        _sceneButtons.Add(button);
        AddRow(button, UiTheme.Px(27), 3);
    }

    private void AddPalettes()
    {
        const int Columns = 3;
        int gap = UiTheme.Px(6), height = UiTheme.Px(40);
        int width = (ContentWidth - (Columns - 1) * gap) / Columns;
        int rows = (Palettes.All.Count + Columns - 1) / Columns;

        var grid = new Panel();
        for (int i = 0; i < Palettes.All.Count; i++)
        {
            var swatch = new PaletteSwatch(Palettes.All[i]);
            swatch.SetBounds(i % Columns * (width + gap), i / Columns * (height + gap), width, height);
            swatch.Click += (_, _) => SelectPalette(swatch.Palette);
            _swatches.Add(swatch);
            grid.Controls.Add(swatch);
        }
        AddRow(grid, rows * height + (rows - 1) * gap, 0);
    }

    private void AddLineModes()
    {
        int gap = UiTheme.Px(4), height = UiTheme.Px(30);
        int width = (ContentWidth - gap) / 2;
        var row = new Panel();
        _bresenham.SetBounds(0, 0, width, height);
        _dda.SetBounds(width + gap, 0, width, height);
        _bresenham.Click += (_, _) => SelectLineMode(LineAlgorithm.Bresenham);
        _dda.Click += (_, _) => SelectLineMode(LineAlgorithm.DDA);
        row.Controls.AddRange(new Control[] { _bresenham, _dda });
        AddRow(row, height, 6);
    }

    private void AddHeader(string text)
    {
        var header = new Label { Text = text, Font = UiTheme.Bold, ForeColor = UiTheme.TextColor };
        AddRow(header, UiTheme.Px(22), Controls.Count == 0 ? 0 : 8);
    }

    /// <summary>Fila con el nombre del ajuste a la izquierda, su valor a la derecha y el deslizador debajo.</summary>
    private void AddSlider(string caption, Slider slider, Func<int, string> format)
    {
        int textHeight = UiTheme.Px(20), nameWidth = ContentWidth * 2 / 3;
        var name = new Label { Text = caption, Font = UiTheme.Normal, ForeColor = UiTheme.TextColor };
        var value = new Label
        {
            Text = format(slider.Value),
            Font = UiTheme.Small,
            ForeColor = UiTheme.Muted,
            TextAlign = ContentAlignment.TopRight,
        };
        name.SetBounds(0, 0, nameWidth, textHeight);
        value.SetBounds(nameWidth, 0, ContentWidth - nameWidth, textHeight);
        slider.SetBounds(0, textHeight, ContentWidth, slider.Height);
        slider.ValueChanged += () => value.Text = format(slider.Value);

        var row = new Panel();
        row.Controls.AddRange(new Control[] { name, value, slider });
        AddRow(row, textHeight + slider.Height, 2);
    }

    private void AddRow(Control control, int height, int marginTop)
    {
        control.Size = new Size(ContentWidth, height);
        control.Margin = new Padding(0, UiTheme.Px(marginTop), 0, 0);
        Controls.Add(control);
    }
}

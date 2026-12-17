namespace ReproductorMusical.UI;

/// <summary>Botón plano del tema oscuro. Puede quedar marcado (escena elegida, repetir activado…).</summary>
internal sealed class FlatButton : Button
{
    private bool _selected;
    private Color _accent = Color.DeepSkyBlue;
    private readonly bool _fillWhenSelected;
    private readonly Color _normalBack;

    /// <param name="fillWhenSelected">true: marcado = fondo de acento; false: marcado = texto o icono de acento.</param>
    public FlatButton(string text, bool fillWhenSelected, Color normalBack)
    {
        _fillWhenSelected = fillWhenSelected;
        _normalBack = normalBack;
        Text = text;
        Font = UiTheme.Normal;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Margin = Padding.Empty;
        ApplyColors();
    }

    /// <summary>Botón cuadrado con un icono.</summary>
    public static FlatButton ForIcon(string icon, string name) => new(icon, false, UiTheme.Surface)
    {
        Font = UiTheme.IconFont,
        Size = new Size(UiTheme.Px(38), UiTheme.Px(38)),
        AccessibleName = name,
    };

    public bool Selected
    {
        get => _selected;
        set
        {
            if (_selected == value) return;
            _selected = value;
            ApplyColors();
        }
    }

    public Color Accent
    {
        get => _accent;
        set
        {
            if (_accent == value) return;
            _accent = value;
            ApplyColors();
        }
    }

    private void ApplyColors()
    {
        bool filled = _selected && _fillWhenSelected;
        BackColor = filled ? _accent : _selected ? UiTheme.Field : _normalBack;
        ForeColor = filled ? UiTheme.OnAccent : _selected ? _accent : UiTheme.TextColor;
        FlatAppearance.MouseOverBackColor = filled ? _accent : UiTheme.FieldHover;
        FlatAppearance.MouseDownBackColor = filled ? _accent : UiTheme.Field;
    }
}

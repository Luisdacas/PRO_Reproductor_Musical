using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.UI;

/// <summary>Interruptor con texto (brillo, modo demo), dibujado con círculos y polígonos propios.</summary>
internal sealed class ToggleSwitch : CanvasControl
{
    private bool _checked;

    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            Invalidate();
        }
    }

    public ToggleSwitch(string text)
    {
        Text = text;
        Font = UiTheme.Normal;
        Height = UiTheme.Px(26);
        AccessibleRole = AccessibleRole.CheckButton;
    }

    protected override void OnClick(EventArgs e)
    {
        Checked = !Checked;
        base.OnClick(e);
    }

    protected override void Draw(Canvas canvas)
    {
        // La pastilla va a la derecha: dos círculos unidos por un rectángulo.
        float radius = UiTheme.Px(9) * Detail;
        float centerY = Height * Detail / 2f;
        float right = Width * Detail - radius - 2;
        float left = right - UiTheme.Px(18) * Detail;
        Color back = _checked ? Accent : UiTheme.Track;

        canvas.FillCircle(new Vec2(left, centerY), radius, UiTheme.ToArgb(back));
        canvas.FillCircle(new Vec2(right, centerY), radius, UiTheme.ToArgb(back));
        FillRect(canvas, left, centerY - radius, right - left, 2 * radius + 1, back);

        Color knob = _checked ? UiTheme.OnAccent : UiTheme.TextColor;
        canvas.FillCircle(new Vec2(_checked ? right : left, centerY), radius - UiTheme.Px(3) * Detail, UiTheme.ToArgb(knob));
    }

    protected override void DrawTexts(Graphics graphics) =>
        TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, Focused || Hovered ? Color.White : ForeColor,
                              TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
}

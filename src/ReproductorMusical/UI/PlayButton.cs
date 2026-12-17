using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.UI;

/// <summary>
/// Botón redondo de reproducir/pausar: círculo con punto medio + Flood Fill y símbolo con polígonos rellenos.
/// </summary>
internal sealed class PlayButton : CanvasControl
{
    private bool _isPlaying;
    private readonly Vec2[] _triangle = new Vec2[3];

    public bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            if (_isPlaying == value) return;
            _isPlaying = value;
            AccessibleName = value ? "Pausar" : "Reproducir";
            Invalidate();
        }
    }

    public PlayButton()
    {
        Size = new Size(UiTheme.Px(46), UiTheme.Px(46));
        AccessibleName = "Reproducir";
        AccessibleRole = AccessibleRole.PushButton;
    }

    protected override void Draw(Canvas canvas)
    {
        float size = Width * Detail;
        var center = new Vec2(size / 2, size / 2);
        float radius = size / 2 - 2;

        if (Focused)
        {
            canvas.FillCircle(center, radius, UiTheme.ToArgb(Color.White));
            radius -= UiTheme.Px(2) * Detail;
        }
        uint fill = UiTheme.ToArgb(Accent);
        if (Hovered) fill = ColorUtil.Lerp(fill, 0xFFFFFFFF, 0.25f);
        canvas.FillCircle(center, radius, fill);

        if (_isPlaying)
        {
            float barWidth = size * 0.10f, barHeight = size * 0.34f, gap = size * 0.05f;
            FillRect(canvas, center.X - gap - barWidth, center.Y - barHeight / 2, barWidth, barHeight, UiTheme.OnAccent);
            FillRect(canvas, center.X + gap, center.Y - barHeight / 2, barWidth, barHeight, UiTheme.OnAccent);
        }
        else
        {
            // Un poco a la derecha: el centro de masa del triángulo queda en el centro del círculo.
            _triangle[0] = new Vec2(center.X - size * 0.11f, center.Y - size * 0.18f);
            _triangle[1] = new Vec2(center.X + size * 0.20f, center.Y);
            _triangle[2] = new Vec2(center.X - size * 0.11f, center.Y + size * 0.18f);
            canvas.FillPolygon(_triangle, UiTheme.ToArgb(UiTheme.OnAccent));
        }
    }
}

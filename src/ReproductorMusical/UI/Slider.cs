using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.UI;

/// <summary>
/// Deslizador propio (progreso, volumen y ajustes): riel y parte recorrida con FillPolygon, perilla con FillCircle.
/// </summary>
internal sealed class Slider : CanvasControl
{
    private int _value;

    public int Minimum { get; init; }
    public int Maximum { get; init; } = 100;

    /// <summary>Cuánto cambia con cada flecha del teclado.</summary>
    public int Step { get; init; } = 1;

    /// <summary>true mientras el usuario arrastra la perilla.</summary>
    public bool IsDragging { get; private set; }

    public int Value
    {
        get => _value;
        set
        {
            value = Math.Clamp(value, Minimum, Maximum);
            if (value == _value) return;
            int before = ThumbX;
            _value = value;
            if (ThumbX != before) Invalidate();   // solo se redibuja si la perilla cambia de píxel
            ValueChanged?.Invoke();
        }
    }

    /// <summary>El valor cambió, por el usuario o desde el código.</summary>
    public event Action? ValueChanged;

    /// <summary>El usuario terminó de elegir un valor (soltó el mouse o usó el teclado).</summary>
    public event Action? Committed;

    private int Radius => UiTheme.Px(6);
    private int TravelWidth => Math.Max(1, Width - 2 * Radius - 2);
    private int ThumbX => Radius + 1 + (int)((long)TravelWidth * (_value - Minimum) / Math.Max(1, Maximum - Minimum));

    public Slider()
    {
        Height = UiTheme.Px(18);
    }

    protected override void Draw(Canvas canvas)
    {
        float thickness = UiTheme.Px(4) * Detail;
        float centerY = Height * Detail / 2f;
        float left = (Radius + 1) * Detail;
        float thumb = ThumbX * Detail;

        FillRect(canvas, left, centerY - thickness / 2, TravelWidth * Detail, thickness, UiTheme.Track);
        FillRect(canvas, left, centerY - thickness / 2, thumb - left, thickness, Accent);

        // La perilla crece al pasar el mouse y se rodea con el acento si se llega a ella con Tab.
        float radius = (Hovered || IsDragging || Focused ? Radius : Radius - UiTheme.Px(1)) * Detail;
        var center = new Vec2(thumb, centerY);
        if (Focused)
        {
            canvas.FillCircle(center, radius, UiTheme.ToArgb(Accent));
            radius -= UiTheme.Px(2) * Detail;
        }
        canvas.FillCircle(center, radius, UiTheme.ToArgb(Color.White));
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        IsDragging = true;
        MoveTo(e.X);
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (IsDragging) MoveTo(e.X);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (!IsDragging || e.Button != MouseButtons.Left) return;
        IsDragging = false;
        Invalidate();
        Committed?.Invoke();
    }

    // Windows puede quitar el mouse a mitad del arrastre (por ejemplo, con Alt+Tab).
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture && IsDragging)
        {
            IsDragging = false;
            Invalidate();
        }
    }

    private void MoveTo(int x)
    {
        double fraction = Math.Clamp((x - Radius - 1) / (double)TravelWidth, 0, 1);
        Value = Minimum + (int)Math.Round(fraction * (Maximum - Minimum));
    }

    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        int direction = e.KeyCode switch
        {
            Keys.Left or Keys.Down => -1,
            Keys.Right or Keys.Up => 1,
            _ => 0,
        };
        if (direction == 0) return;
        Value += direction * Step;
        Committed?.Invoke();
    }
}

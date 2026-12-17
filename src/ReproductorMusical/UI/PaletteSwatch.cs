using ReproductorMusical.Geometry;
using ReproductorMusical.Render;
using ReproductorMusical.Theme;

namespace ReproductorMusical.UI;

/// <summary>
/// Muestra de una paleta: su degradado (una línea vertical por columna, con <see cref="Palette.Sample"/>) y su nombre.
/// </summary>
internal sealed class PaletteSwatch : CanvasControl
{
    private bool _selected;

    public Palette Palette { get; }

    public bool Selected
    {
        get => _selected;
        set
        {
            if (_selected == value) return;
            _selected = value;
            Invalidate();
        }
    }

    private int StripHeight => UiTheme.Px(22);

    public PaletteSwatch(Palette palette)
    {
        Palette = palette;
        Font = UiTheme.Small;
        AccessibleName = "Paleta " + palette.Name;
        AccessibleRole = AccessibleRole.RadioButton;
    }

    protected override void Draw(Canvas canvas)
    {
        int width = Width * Detail;
        int height = StripHeight * Detail;

        // Marco: blanco si es la paleta elegida, gris si el mouse o el teclado están encima.
        if (_selected || Hovered || Focused)
            FillRect(canvas, 0, 0, width, height, _selected ? Color.White : UiTheme.Muted);

        int inset = UiTheme.Px(3) * Detail;
        for (int x = inset; x < width - inset; x++)
        {
            float t = (x - inset) / (float)(width - 2 * inset - 1);
            canvas.DrawLine(new Vec2(x, inset), new Vec2(x, height - inset - 1), Palette.Sample(t));
        }
    }

    protected override void DrawTexts(Graphics graphics)
    {
        var area = new Rectangle(0, StripHeight, Width, Height - StripHeight);
        TextRenderer.DrawText(graphics, Palette.Name, Font, area, _selected ? Color.White : UiTheme.Muted,
                              TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

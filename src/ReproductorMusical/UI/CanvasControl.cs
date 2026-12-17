using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using ReproductorMusical.Geometry;
using ReproductorMusical.Render;

namespace ReproductorMusical.UI;

/// <summary>
/// Base de los controles que se dibujan con NUESTROS algoritmos (los mismos de las escenas) en lugar de GDI+.
/// </summary>
/// <remarks>
/// Pasos: 1) cada control tiene su propio <see cref="FrameBuffer"/>, 3 veces más grande que él; 2) la clase hija dibuja
/// en un <see cref="Canvas"/>; 3) el resultado se copia a un Bitmap y se muestra reducido con DrawImage. Al reducir,
/// cada píxel promedia varios del buffer y los bordes de los círculos se ven suaves (sobremuestreo).
/// </remarks>
internal abstract class CanvasControl : Control
{
    /// <summary>Cuántas veces más grande es el buffer que el control.</summary>
    protected const int Detail = 3;

    private FrameBuffer? _buffer;
    private Canvas? _canvas;
    private Bitmap? _bitmap;
    private Color _accent = Color.DeepSkyBlue;
    private readonly Vec2[] _corners = new Vec2[4];

    protected bool Hovered { get; private set; }

    /// <summary>Color de acento (sale de la paleta elegida).</summary>
    public Color Accent
    {
        get => _accent;
        set
        {
            if (_accent == value) return;
            _accent = value;
            Invalidate();
        }
    }

    protected CanvasControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = UiTheme.Surface;
        ForeColor = UiTheme.TextColor;
        Cursor = Cursors.Hand;
    }

    /// <summary>Dibuja el control. Las coordenadas están en píxeles del buffer: tamaño del control × <see cref="Detail"/>.</summary>
    protected abstract void Draw(Canvas canvas);

    /// <summary>Textos que van encima del dibujo (opcional).</summary>
    protected virtual void DrawTexts(Graphics graphics) { }

    /// <summary>Rectángulo relleno con nuestro FillPolygon (contorno con líneas + Flood Fill).</summary>
    protected void FillRect(Canvas canvas, float x, float y, float width, float height, Color color)
    {
        if (width < 1f || height < 1f) return;
        _corners[0] = new Vec2(x, y);
        _corners[1] = new Vec2(x + width - 1, y);
        _corners[2] = new Vec2(x + width - 1, y + height - 1);
        _corners[3] = new Vec2(x, y + height - 1);
        canvas.FillPolygon(_corners, UiTheme.ToArgb(color));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;
        EnsureBuffer();

        _buffer!.Clear(UiTheme.ToArgb(BackColor));
        Draw(_canvas!);
        _buffer.CopyTo(_bitmap!);

        e.Graphics.Clear(BackColor);
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        e.Graphics.DrawImage(_bitmap!, ClientRectangle);
        DrawTexts(e.Graphics);
    }

    // El buffer solo se vuelve a crear cuando cambia el tamaño del control.
    private void EnsureBuffer()
    {
        int width = Width * Detail, height = Height * Detail;
        if (_buffer != null && _buffer.Width == width && _buffer.Height == height) return;

        _bitmap?.Dispose();
        _buffer = new FrameBuffer(width, height);
        _canvas = new Canvas(_buffer) { Additive = false };
        _bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        Hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        Hovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        Invalidate();
        base.OnLostFocus(e);
    }

    // Enter equivale a un clic cuando se llega al control con Tab.
    protected override bool IsInputKey(Keys keyData) => keyData == Keys.Enter || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) OnClick(EventArgs.Empty);
        base.OnKeyDown(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _bitmap?.Dispose();
        base.Dispose(disposing);
    }
}

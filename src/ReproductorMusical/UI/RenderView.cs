using System.Drawing.Drawing2D;

namespace ReproductorMusical.UI;

/// <summary>
/// Control que solo MUESTRA la imagen ya dibujada por nuestros algoritmos, escalada a la ventana y manteniendo
/// la proporción 16:9. Aquí no se dibuja ninguna figura: solo DrawImage y textos (permitido por AGENTS.md).
/// </summary>
internal sealed class RenderView : Control
{
    /// <summary>Imagen del cuadro actual (la copia del FrameBuffer).</summary>
    public Bitmap? Image { get; set; }

    /// <summary>Texto opcional arriba a la izquierda (modo demo, mensajes de error).</summary>
    public string? Overlay { get; set; }

    /// <summary>Invitación centrada cuando no hay música (null = no se muestra).</summary>
    public string? Message { get; set; }

    private readonly Font _messageFont = new("Segoe UI", 15f);

    public RenderView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Black;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10f);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackColor);
        if (Image is null) return;

        // Rectángulo destino con la misma proporción que la imagen (bandas negras si sobra espacio).
        float scale = Math.Min((float)ClientSize.Width / Image.Width, (float)ClientSize.Height / Image.Height);
        int w = (int)(Image.Width * scale), h = (int)(Image.Height * scale);
        var dest = new Rectangle((ClientSize.Width - w) / 2, (ClientSize.Height - h) / 2, w, h);

        // SourceCopy reemplaza en vez de mezclar: la imagen es opaca y así cuesta menos en pantalla completa.
        e.Graphics.CompositingMode = CompositingMode.SourceCopy;
        e.Graphics.InterpolationMode = InterpolationMode.Bilinear;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        e.Graphics.DrawImage(Image, dest);
        e.Graphics.CompositingMode = CompositingMode.SourceOver;

        if (!string.IsNullOrEmpty(Overlay))
            TextRenderer.DrawText(e.Graphics, Overlay, Font, new Point(dest.X + 10, dest.Y + 10), ForeColor);

        if (!string.IsNullOrEmpty(Message))
        {
            // En el tercio inferior, para no tapar el centro de la escena.
            var area = new Rectangle(dest.X, dest.Y + dest.Height * 2 / 3, dest.Width, dest.Height / 6);
            TextRenderer.DrawText(e.Graphics, Message, _messageFont, area, UiTheme.TextColor,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }
}

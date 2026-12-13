using ReproductorMusical.Geometry;
using ReproductorMusical.Render.Clipping;
using ReproductorMusical.Render.Raster;

namespace ReproductorMusical.Render;

/// <summary>Algoritmo de rasterización de líneas que usa el <see cref="Canvas"/>.</summary>
public enum LineAlgorithm
{
    DDA,
    Bresenham,
}

/// <summary>
/// Fachada de dibujo que usan las escenas: recorta y luego rasteriza con nuestros algoritmos sobre el <see cref="FrameBuffer"/>.
/// Las escenas nunca escriben píxeles directamente: siempre pasan por aquí.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar los métodos. Hoy son stubs que no dibujan nada.
/// Idea general: cada algoritmo de <c>Render/Raster</c> recibe una función <c>plot(x, y)</c>; el Canvas le pasa
/// <see cref="Plot"/>, que escribe en el FrameBuffer con SetPixel o AddPixel según <see cref="Additive"/>.
/// </remarks>
public sealed class Canvas
{
    private uint _currentColor;
    private readonly Action<int, int> _plot;

    public FrameBuffer Buffer { get; }

    /// <summary>Área de visualización: nada se dibuja fuera de ella.</summary>
    public ClipRect Clip { get; set; }

    public LineAlgorithm LineMode { get; set; } = LineAlgorithm.Bresenham;

    /// <summary>true = mezcla aditiva (AddPixel, look láser); false = reemplazar (SetPixel).</summary>
    public bool Additive { get; set; } = true;

    public Canvas(FrameBuffer buffer)
    {
        Buffer = buffer;
        Clip = ClipRect.FullScreen(buffer.Width, buffer.Height);
        _plot = Plot;
    }

    /// <summary>Escribe un píxel con el color actual, respetando el área de recorte y el modo aditivo.</summary>
    private void Plot(int x, int y)
    {
        if (!Clip.Contains(x, y)) return;
        if (Additive) Buffer.AddPixel(x, y, _currentColor);
        else Buffer.SetPixel(x, y, _currentColor);
    }

    /// <summary>Línea recortada con Cohen-Sutherland y rasterizada con DDA o Bresenham.</summary>
    public void DrawLine(Vec2 a, Vec2 b, uint color)
    {
        _currentColor = color;
        // TODO(E2):
        // 1. Recortar el segmento con CohenSutherland.Clip(...) contra Clip; si queda fuera, salir.
        // 2. Según LineMode, llamar a LineDDA.Draw(...) o LineBresenham.Draw(...) pasando _plot.
    }

    public void DrawPolyline(IReadOnlyList<Vec2> points, uint color, bool closed = false)
    {
        // TODO(E2): DrawLine entre cada par de puntos consecutivos (y del último al primero si closed).
    }

    /// <summary>Contorno de polígono recortado con Sutherland-Hodgman.</summary>
    public void DrawPolygon(IReadOnlyList<Vec2> points, uint color)
    {
        // TODO(E2): recortar con SutherlandHodgman contra el rectángulo de Clip y dibujar el resultado cerrado.
    }

    /// <summary>Polígono relleno: contorno en una máscara + Flood Fill desde un punto interior.</summary>
    public void FillPolygon(IReadOnlyList<Vec2> points, uint color)
    {
        // TODO(E2): recortar (Sutherland-Hodgman), dibujar el contorno en una máscara byte[], FloodFill.Fill y
        // pintar en el FrameBuffer los píxeles marcados como rellenos.
    }

    /// <summary>Circunferencia por el algoritmo del punto medio.</summary>
    public void DrawCircle(Vec2 center, float radius, uint color)
    {
        _currentColor = color;
        // TODO(E2): CircleMidpoint.Draw(..., _plot);
    }

    public void FillCircle(Vec2 center, float radius, uint color)
    {
        // TODO(E2): contorno con punto medio en la máscara + FloodFill desde el centro.
    }

    /// <summary>Elipse con ejes alineados por el algoritmo del punto medio.</summary>
    public void DrawEllipse(Vec2 center, float rx, float ry, uint color)
    {
        _currentColor = color;
        // TODO(E2): EllipseMidpoint.Draw(..., _plot);
    }

    /// <summary>Dibuja el borde del área de recorte (modo demo).</summary>
    public void DrawClipBorder(uint color)
    {
        // TODO(E2): cuatro líneas sobre el borde de Clip (sin recortarlas a sí mismas).
    }
}

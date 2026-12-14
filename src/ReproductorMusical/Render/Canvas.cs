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
/// TODO(E2 · AjvDani): ya funcionan DrawLine, DrawPolyline, DrawCircle y DrawEllipse; el resto de métodos todavía son stubs que no dibujan nada.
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
    /// <remarks>
    /// Pasos: 1) recortar el segmento contra <see cref="Clip"/> (tarea 4, Cohen-Sutherland); 2) redondear los
    /// extremos a píxeles enteros; 3) rasterizar con el algoritmo elegido en <see cref="LineMode"/>.
    /// Mientras no exista el recorte, <see cref="Plot"/> descarta los píxeles que caen fuera de Clip.
    /// </remarks>
    public void DrawLine(Vec2 a, Vec2 b, uint color)
    {
        // Puntos inválidos (NaN o infinito) no se pueden convertir a píxeles: no se dibuja nada.
        if (!float.IsFinite(a.X) || !float.IsFinite(a.Y) || !float.IsFinite(b.X) || !float.IsFinite(b.Y)) return;

        _currentColor = color;

        // TODO(E2 · tarea 4): recortar el segmento con CohenSutherland.Clip(...) contra Clip; si queda fuera, salir.

        // Redondear los extremos al píxel más cercano.
        int x0 = RoundToPixel(a.X);
        int y0 = RoundToPixel(a.Y);
        int x1 = RoundToPixel(b.X);
        int y1 = RoundToPixel(b.Y);

        // Rasterizar con el algoritmo elegido en la interfaz.
        if (LineMode == LineAlgorithm.DDA)
            LineDDA.Draw(x0, y0, x1, y1, _plot);
        else
            LineBresenham.Draw(x0, y0, x1, y1, _plot);
    }

    /// <summary>Une con líneas cada punto con el siguiente; si <paramref name="closed"/> es true, también el último con el primero.</summary>
    public void DrawPolyline(IReadOnlyList<Vec2> points, uint color, bool closed = false)
    {
        int count = points.Count;
        if (count == 0) return;
        if (count == 1)
        {
            DrawLine(points[0], points[0], color);   // un solo punto
            return;
        }

        for (int i = 0; i < count - 1; i++)
            DrawLine(points[i], points[i + 1], color);

        // Cerrar la figura (con 2 puntos no hace falta: sería la misma línea repetida).
        if (closed && count > 2)
            DrawLine(points[count - 1], points[0], color);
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
    /// <remarks>Redondea el centro y el radio a píxeles enteros. Radio negativo o valores inválidos: no dibuja nada.</remarks>
    public void DrawCircle(Vec2 center, float radius, uint color)
    {
        if (!float.IsFinite(center.X) || !float.IsFinite(center.Y) || !float.IsFinite(radius) || radius < 0f) return;

        _currentColor = color;
        CircleMidpoint.Draw(RoundToPixel(center.X), RoundToPixel(center.Y), RoundToPixel(radius), _plot);
    }

    public void FillCircle(Vec2 center, float radius, uint color)
    {
        // TODO(E2): contorno con punto medio en la máscara + FloodFill desde el centro.
    }

    /// <summary>Elipse con ejes alineados por el algoritmo del punto medio.</summary>
    /// <remarks>Redondea el centro y los radios a píxeles enteros. Radios negativos o valores inválidos: no dibuja nada.</remarks>
    public void DrawEllipse(Vec2 center, float rx, float ry, uint color)
    {
        if (!float.IsFinite(center.X) || !float.IsFinite(center.Y) || !float.IsFinite(rx) || !float.IsFinite(ry)) return;
        if (rx < 0f || ry < 0f) return;

        _currentColor = color;
        EllipseMidpoint.Draw(RoundToPixel(center.X), RoundToPixel(center.Y), RoundToPixel(rx), RoundToPixel(ry), _plot);
    }

    /// <summary>Redondea una coordenada al píxel más cercano (floor(v + 0.5)).</summary>
    private static int RoundToPixel(float value) => (int)MathF.Floor(value + 0.5f);

    /// <summary>Dibuja el borde del área de recorte (modo demo).</summary>
    public void DrawClipBorder(uint color)
    {
        // TODO(E2): cuatro líneas sobre el borde de Clip (sin recortarlas a sí mismas).
    }
}

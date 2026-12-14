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
/// Todos los métodos de dibujo están implementados con nuestros algoritmos (tareas 1 a 6 de E2).
/// Idea general: cada algoritmo de <c>Render/Raster</c> recibe una función <c>plot(x, y)</c>; el Canvas le pasa
/// <see cref="Plot"/>, que escribe en el FrameBuffer con SetPixel o AddPixel según <see cref="Additive"/>.
/// </remarks>
public sealed class Canvas
{
    private uint _currentColor;
    private readonly Action<int, int> _plot;

    // Relleno: máscara del tamaño de la pantalla (0 = vacío, 1 = borde, 2 = relleno; ver FloodFill) y la función
    // que dibuja contornos en ella. Se reutilizan en cada relleno; después de usarla se limpia solo la zona tocada.
    private readonly byte[] _mask;
    private readonly Action<int, int> _plotMask;
    private int[] _polyX = new int[16];   // vértices redondeados del polígono que se está rellenando
    private int[] _polyY = new int[16];
    private float[] _crossings = new float[16];   // cruces de una fila con los lados del polígono

    // Recorte de polígonos (Sutherland-Hodgman): el rectángulo de Clip como polígono y el resultado del recorte.
    private readonly List<Vec2> _clipPolygon = new(4);
    private readonly List<Vec2> _clipped = new();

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
        _mask = new byte[buffer.Width * buffer.Height];
        _plotMask = PlotMask;
    }

    /// <summary>Marca un píxel del contorno en la máscara de relleno (ignora lo que cae fuera de la pantalla).</summary>
    private void PlotMask(int x, int y)
    {
        if ((uint)x >= (uint)Buffer.Width || (uint)y >= (uint)Buffer.Height) return;
        _mask[y * Buffer.Width + x] = FloodFill.Border;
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
    /// Pasos: 1) recortar el segmento contra <see cref="Clip"/> con Cohen-Sutherland (si no queda nada visible, no se
    /// dibuja); 2) redondear los extremos a píxeles enteros; 3) rasterizar con el algoritmo elegido en <see cref="LineMode"/>.
    /// Gracias al recorte, una línea que sale mucho de la pantalla no recorre píxeles invisibles.
    /// </remarks>
    public void DrawLine(Vec2 a, Vec2 b, uint color)
    {
        // Puntos inválidos (NaN o infinito) no se pueden convertir a píxeles: no se dibuja nada.
        if (!float.IsFinite(a.X) || !float.IsFinite(a.Y) || !float.IsFinite(b.X) || !float.IsFinite(b.Y)) return;

        _currentColor = color;

        // Recortar el segmento contra el área visible (Cohen-Sutherland); si queda totalmente fuera, salir.
        float ax = a.X, ay = a.Y, bx = b.X, by = b.Y;
        if (!CohenSutherland.Clip(ref ax, ref ay, ref bx, ref by, Clip)) return;
        a = new Vec2(ax, ay);
        b = new Vec2(bx, by);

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
    /// <remarks>
    /// Pasos: 1) recortar el polígono contra el rectángulo de <see cref="Clip"/> con Sutherland-Hodgman;
    /// 2) dibujar el polígono recortado cerrado, con líneas (DDA o Bresenham). Donde el polígono salía del área,
    /// el resultado tiene una arista nueva sobre el borde del área: así se ve "cortado".
    /// </remarks>
    public void DrawPolygon(IReadOnlyList<Vec2> points, uint color)
    {
        if (!AllFinite(points)) return;
        if (!BuildClipPolygon()) return;   // área de recorte vacía

        SutherlandHodgman.Clip(points, _clipPolygon, _clipped);
        DrawPolyline(_clipped, color, closed: true);
    }

    /// <summary>Polígono relleno: recorte con Sutherland-Hodgman, contorno en una máscara + Flood Fill desde puntos interiores.</summary>
    /// <remarks>
    /// Pasos: 1) recortar el polígono contra el rectángulo de <see cref="Clip"/> con Sutherland-Hodgman;
    /// 2) redondear los vértices a píxeles; 3) dibujar el contorno (líneas entre vértices seguidos y del
    /// último al primero) en la máscara; 4) buscar semillas dentro del polígono y rellenar desde cada una con
    /// <see cref="FloodFill.Fill"/>; 5) pintar en el FrameBuffer el borde y lo rellenado, y limpiar la máscara.
    /// Funciona con polígonos convexos y cóncavos. Si el contorno parte el interior en varias zonas (por ejemplo,
    /// una punta muy angosta cuyos lados se tocan), cada zona recibe su propia semilla.
    /// </remarks>
    public void FillPolygon(IReadOnlyList<Vec2> points, uint color)
    {
        if (!AllFinite(points)) return;

        // 1) Recortar con Sutherland-Hodgman. Desde aquí se trabaja con el polígono recortado, que ya está
        //    dentro del área visible: el relleno no puede salirse y no se recorren píxeles invisibles.
        if (!BuildClipPolygon()) return;   // área de recorte vacía
        SutherlandHodgman.Clip(points, _clipPolygon, _clipped);
        points = _clipped;
        int count = points.Count;
        if (count == 0) return;   // el polígono estaba totalmente fuera

        // 2) Vértices redondeados (en arreglos reutilizados) y rectángulo que encierra al polígono.
        if (_polyX.Length < count)
        {
            _polyX = new int[count * 2];
            _polyY = new int[count * 2];
            _crossings = new float[count * 2];
        }
        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
        for (int i = 0; i < count; i++)
        {
            int x = RoundToPixel(points[i].X);
            int y = RoundToPixel(points[i].Y);
            _polyX[i] = x;
            _polyY[i] = y;
            if (x < minX) minX = x;
            if (x > maxX) maxX = x;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }
        if (!ClampToScreen(ref minX, ref minY, ref maxX, ref maxY)) return;   // por seguridad (tras el recorte siempre queda dentro)

        // 3) Contorno en la máscara.
        for (int i = 0; i < count; i++)
        {
            int j = (i + 1) % count;
            MaskLine(_polyX[i], _polyY[i], _polyX[j], _polyY[j]);
        }

        // 4) Semillas interiores y relleno.
        FillPolygonRegions(count, minX, minY, maxX, maxY);

        // 5) Pintar y limpiar.
        PaintMask(minX, minY, maxX, maxY, color);
    }

    /// <summary>true si todos los puntos son números válidos (ni NaN ni infinito).</summary>
    private static bool AllFinite(IReadOnlyList<Vec2> points)
    {
        for (int i = 0; i < points.Count; i++)
            if (!float.IsFinite(points[i].X) || !float.IsFinite(points[i].Y)) return false;
        return true;
    }

    /// <summary>
    /// Arma en <c>_clipPolygon</c> el rectángulo de recorte para Sutherland-Hodgman. Devuelve false si el área está vacía.
    /// </summary>
    /// <remarks>
    /// Se usan los mismos píxeles que <see cref="DrawClipBorder"/> (la primera y la última fila/columna que están
    /// DENTRO de <see cref="Clip"/>, y nunca fuera de la pantalla). Así los vértices que el recorte pone sobre el
    /// borde caen en píxeles enteros visibles, y el corte coincide con el borde dibujado.
    /// </remarks>
    private bool BuildClipPolygon()
    {
        float left = MathF.Max(MathF.Ceiling(Clip.XMin), 0f);
        float top = MathF.Max(MathF.Ceiling(Clip.YMin), 0f);
        float right = MathF.Min(MathF.Floor(Clip.XMax), Buffer.Width - 1);
        float bottom = MathF.Min(MathF.Floor(Clip.YMax), Buffer.Height - 1);
        if (left > right || top > bottom) return false;

        new ClipRect(left, top, right, bottom).ToPolygon(_clipPolygon);
        return true;
    }

    /// <summary>Circunferencia por el algoritmo del punto medio.</summary>
    /// <remarks>Redondea el centro y el radio a píxeles enteros. Radio negativo o valores inválidos: no dibuja nada.</remarks>
    public void DrawCircle(Vec2 center, float radius, uint color)
    {
        if (!float.IsFinite(center.X) || !float.IsFinite(center.Y) || !float.IsFinite(radius) || radius < 0f) return;

        _currentColor = color;
        CircleMidpoint.Draw(RoundToPixel(center.X), RoundToPixel(center.Y), RoundToPixel(radius), _plot);
    }

    /// <summary>Círculo relleno: contorno con punto medio en la máscara + Flood Fill desde el centro.</summary>
    /// <remarks>
    /// Si el centro queda fuera de la pantalla (círculo asomándose por un borde), la semilla es el primer píxel
    /// vacío de la máscara que esté dentro del círculo.
    /// </remarks>
    public void FillCircle(Vec2 center, float radius, uint color)
    {
        if (!float.IsFinite(center.X) || !float.IsFinite(center.Y) || !float.IsFinite(radius) || radius < 0f) return;

        int cx = RoundToPixel(center.X);
        int cy = RoundToPixel(center.Y);
        int r = RoundToPixel(radius);
        int minX = cx - r, minY = cy - r, maxX = cx + r, maxY = cy + r;
        if (!ClampToScreen(ref minX, ref minY, ref maxX, ref maxY)) return;

        // Contorno en la máscara con el algoritmo del punto medio.
        CircleMidpoint.Draw(cx, cy, r, _plotMask);

        // Semilla: el centro, o si no se puede, el primer píxel vacío dentro del círculo.
        if (FindCircleSeed(cx, cy, r, minX, minY, maxX, maxY, out int seedX, out int seedY))
            FloodFill.Fill(_mask, Buffer.Width, Buffer.Height, seedX, seedY);

        PaintMask(minX, minY, maxX, maxY, color);
    }

    /// <summary>Línea entre dos píxeles dibujada en la máscara de relleno, con el algoritmo de <see cref="LineMode"/>.</summary>
    private void MaskLine(int x0, int y0, int x1, int y1)
    {
        if (LineMode == LineAlgorithm.DDA)
            LineDDA.Draw(x0, y0, x1, y1, _plotMask);
        else
            LineBresenham.Draw(x0, y0, x1, y1, _plotMask);
    }

    /// <summary>Recorta un rectángulo a la pantalla. Devuelve false si queda vacío.</summary>
    private bool ClampToScreen(ref int minX, ref int minY, ref int maxX, ref int maxY)
    {
        if (minX < 0) minX = 0;
        if (minY < 0) minY = 0;
        if (maxX > Buffer.Width - 1) maxX = Buffer.Width - 1;
        if (maxY > Buffer.Height - 1) maxY = Buffer.Height - 1;
        return minX <= maxX && minY <= maxY;
    }

    /// <summary>
    /// Busca semillas dentro del polígono y rellena desde cada una con Flood Fill.
    /// </summary>
    /// <remarks>
    /// Para cada fila del rectángulo: se calculan los puntos donde la fila cruza los lados del polígono y se ordenan.
    /// Por la regla par-impar, los tramos entre el cruce 1 y el 2, entre el 3 y el 4, etc. están dentro.
    /// Cada celda vacía de esos tramos es una semilla: Flood Fill rellena toda su zona, así que las siguientes celdas
    /// de esa misma zona ya aparecen rellenas y no se vuelven a usar. Normalmente hay una sola zona; si el contorno
    /// parte el interior en varias, cada una recibe su semilla.
    /// </remarks>
    private void FillPolygonRegions(int count, int minX, int minY, int maxX, int maxY)
    {
        int width = Buffer.Width;
        for (int y = minY; y <= maxY; y++)
        {
            // Cruces de la fila y con cada lado (j → i). La regla "uno arriba y otro abajo" cuenta cada vértice una vez.
            int n = 0;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                int xi = _polyX[i], yi = _polyY[i], xj = _polyX[j], yj = _polyY[j];
                if ((yi > y) != (yj > y))
                    _crossings[n++] = xi + (float)(y - yi) * (xj - xi) / (yj - yi);
            }

            // Ordenar los cruces de izquierda a derecha (inserción: son pocos).
            for (int a = 1; a < n; a++)
            {
                float value = _crossings[a];
                int b = a - 1;
                while (b >= 0 && _crossings[b] > value)
                {
                    _crossings[b + 1] = _crossings[b];
                    b--;
                }
                _crossings[b + 1] = value;
            }

            // Tramos interiores: [cruce 0, cruce 1], [cruce 2, cruce 3], ...
            int row = y * width;
            for (int k = 0; k + 1 < n; k += 2)
            {
                int from = Math.Max(minX, (int)MathF.Ceiling(_crossings[k]));
                int to = Math.Min(maxX, (int)MathF.Floor(_crossings[k + 1]));
                for (int x = from; x <= to; x++)
                {
                    if (_mask[row + x] == FloodFill.Empty)
                        FloodFill.Fill(_mask, width, Buffer.Height, x, y);
                }
            }
        }
    }

    /// <summary>Semilla para un círculo: el centro si está en pantalla y vacío; si no, el primer píxel vacío dentro.</summary>
    private bool FindCircleSeed(int cx, int cy, int r, int minX, int minY, int maxX, int maxY, out int seedX, out int seedY)
    {
        int width = Buffer.Width;
        if (cx >= minX && cx <= maxX && cy >= minY && cy <= maxY && _mask[cy * width + cx] == FloodFill.Empty)
        {
            seedX = cx;
            seedY = cy;
            return true;
        }

        long r2 = (long)r * r;
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                long dx = x - cx, dy = y - cy;
                if (dx * dx + dy * dy < r2 && _mask[y * width + x] == FloodFill.Empty)
                {
                    seedX = x;
                    seedY = y;
                    return true;
                }
            }
        }

        seedX = seedY = 0;
        return false;
    }

    /// <summary>Pinta con el color dado las celdas de borde y relleno del rectángulo, y deja la máscara en 0.</summary>
    /// <remarks>
    /// Escribe directo en <c>Pixels[y · Width + x]</c> (sin pasar por Plot en cada píxel) porque una figura grande
    /// tiene cientos de miles de píxeles. Respeta igual el área de recorte y el modo aditivo.
    /// </remarks>
    private void PaintMask(int minX, int minY, int maxX, int maxY, uint color)
    {
        int width = Buffer.Width;
        uint[] pixels = Buffer.Pixels;
        uint opaque = color | 0xFF000000;

        // Píxeles enteros dentro del área de recorte (se calcula una vez por figura).
        ClipRect clip = Clip;
        int clipLeft = (int)MathF.Ceiling(clip.XMin), clipRight = (int)MathF.Floor(clip.XMax);
        int clipTop = (int)MathF.Ceiling(clip.YMin), clipBottom = (int)MathF.Floor(clip.YMax);

        for (int y = minY; y <= maxY; y++)
        {
            int row = y * width;
            bool rowVisible = y >= clipTop && y <= clipBottom;
            for (int x = minX; x <= maxX; x++)
            {
                int i = row + x;
                if (_mask[i] == FloodFill.Empty) continue;
                _mask[i] = FloodFill.Empty;   // limpiar para el próximo relleno

                if (!rowVisible || x < clipLeft || x > clipRight) continue;
                pixels[i] = Additive ? ColorAddSaturate(pixels[i], color) : opaque;
            }
        }
    }

    /// <summary>Suma dos colores canal por canal con tope en 255 (mezcla aditiva, igual que FrameBuffer.AddPixel).</summary>
    private static uint ColorAddSaturate(uint dst, uint src)
    {
        uint r = ((dst >> 16) & 0xFF) + ((src >> 16) & 0xFF);
        uint g = ((dst >> 8) & 0xFF) + ((src >> 8) & 0xFF);
        uint b = (dst & 0xFF) + (src & 0xFF);
        if (r > 255) r = 255;
        if (g > 255) g = 255;
        if (b > 255) b = 255;
        return 0xFF000000 | (r << 16) | (g << 8) | b;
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
        // El borde se dibuja en la primera y la última fila/columna de píxeles que están DENTRO de Clip,
        // así que no hace falta recortarlo (y no se recorta a sí mismo aunque Clip tenga decimales).
        int left = (int)MathF.Ceiling(Clip.XMin);
        int top = (int)MathF.Ceiling(Clip.YMin);
        int right = (int)MathF.Floor(Clip.XMax);
        int bottom = (int)MathF.Floor(Clip.YMax);
        if (left > right || top > bottom) return;   // área vacía

        _currentColor = color;

        // Arriba y abajo de esquina a esquina; los lados sin las esquinas, para no pintarlas dos veces
        // (en modo aditivo se verían más brillantes).
        RasterLine(left, top, right, top);
        if (bottom > top) RasterLine(left, bottom, right, bottom);
        if (bottom - top >= 2)
        {
            RasterLine(left, top + 1, left, bottom - 1);
            if (right > left) RasterLine(right, top + 1, right, bottom - 1);
        }
    }

    /// <summary>Rasteriza un segmento entre píxeles enteros con el algoritmo de <see cref="LineMode"/> (sin recortar).</summary>
    private void RasterLine(int x0, int y0, int x1, int y1)
    {
        if (LineMode == LineAlgorithm.DDA)
            LineDDA.Draw(x0, y0, x1, y1, _plot);
        else
            LineBresenham.Draw(x0, y0, x1, y1, _plot);
    }
}

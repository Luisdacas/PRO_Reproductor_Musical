namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Elipse con ejes alineados mediante el algoritmo del punto medio.
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> la elipse es simétrica en sus 4 cuadrantes, así que se calcula solo el primero, desde arriba
/// (0, ry) hasta la derecha (rx, 0), y cada punto se refleja en los otros 3. A diferencia del círculo, la pendiente
/// cambia mucho a lo largo del cuadrante, por eso se divide en <b>dos regiones</b>:</para>
/// <list type="bullet">
///   <item><b>Región 1</b> (parte de arriba, pendiente suave |m| &lt; 1): x avanza siempre de a 1 y se decide si y baja.</item>
///   <item><b>Región 2</b> (parte del costado, pendiente empinada |m| &gt; 1): y baja siempre de a 1 y se decide si x avanza.</item>
/// </list>
/// <para>Se cambia de región cuando la pendiente llega a −1, es decir, cuando 2·ry²·x ≥ 2·rx²·y.
/// En cada región se usa un parámetro de decisión p: el valor de f(x, y) = ry²x² + rx²y² − rx²ry² en el punto medio
/// entre los dos píxeles candidatos (negativo = el punto medio está dentro de la elipse).</para>
/// <para><b>Pasos:</b></para>
/// <list type="number">
///   <item>Empezar en (0, ry). Región 1: p1 = ry² − rx²·ry + rx²/4.</item>
///   <item>Mientras 2ry²x &lt; 2rx²y: dibujar los 4 reflejos; x += 1; si p1 &lt; 0, p1 += 2ry²x + ry²;
///         si no, y −= 1 y p1 += 2ry²x − 2rx²y + ry².</item>
///   <item>Región 2: p2 = ry²(x + ½)² + rx²(y − 1)² − rx²ry².</item>
///   <item>Mientras y ≥ 0: dibujar los 4 reflejos; y −= 1; si p2 &gt; 0, p2 += rx² − 2rx²y;
///         si no, x += 1 y p2 += 2ry²x − 2rx²y + rx².</item>
/// </list>
/// <para>Los términos 2ry²x y 2rx²y se van actualizando con sumas (no se recalculan con multiplicaciones en cada paso).
/// En los ejes (x = 0 o y = 0) los reflejos coinciden; se dibuja cada píxel una sola vez.</para>
/// <para><b>Entradas:</b> centro (cx, cy), radios rx, ry ≥ 0 en píxeles y la función plot(x, y).
/// <b>Salida:</b> llama a plot una vez por cada píxel del contorno.</para>
/// <para><b>Se usa en:</b> <see cref="Canvas.DrawEllipse"/> (escena S3 Figuras y las demás que dibujan elipses).</para>
/// </remarks>
public static class EllipseMidpoint
{
    public static void Draw(int cx, int cy, int rx, int ry, Action<int, int> plot)
    {
        if (rx < 0 || ry < 0) return;

        // Caso degenerado: con ry = 0 la elipse es un segmento horizontal (la región 2 no lo cubriría).
        if (ry == 0)
        {
            for (int x = -rx; x <= rx; x++) plot(cx + x, cy);
            return;
        }

        double rx2 = (double)rx * rx;
        double ry2 = (double)ry * ry;

        int px = 0;               // posición actual en el primer cuadrante, relativa al centro
        int py = ry;
        double dx = 0;            // 2·ry²·x (crece con x)
        double dy = 2 * rx2 * py; // 2·rx²·y (baja con y)

        // ── Región 1: pendiente suave, x avanza siempre ──
        double p1 = ry2 - rx2 * ry + rx2 / 4;
        while (dx < dy)
        {
            PlotQuadrants(cx, cy, px, py, plot);
            px++;
            dx += 2 * ry2;
            if (p1 < 0)
            {
                p1 += dx + ry2;                  // el punto medio está dentro: y se queda
            }
            else
            {
                py--;                            // el punto medio está fuera: y baja 1
                dy -= 2 * rx2;
                p1 += dx - dy + ry2;
            }
        }

        // ── Región 2: pendiente empinada, y baja siempre ──
        double p2 = ry2 * (px + 0.5) * (px + 0.5) + rx2 * (py - 1) * (py - 1) - rx2 * ry2;
        while (py >= 0)
        {
            PlotQuadrants(cx, cy, px, py, plot);
            py--;
            dy -= 2 * rx2;
            if (p2 > 0)
            {
                p2 += rx2 - dy;                  // el punto medio está fuera: x se queda
            }
            else
            {
                px++;                            // el punto medio está dentro: x avanza 1
                dx += 2 * ry2;
                p2 += dx - dy + rx2;
            }
        }
    }

    /// <summary>Dibuja los reflejos de (x, y) en los 4 cuadrantes, sin repetir píxeles.</summary>
    private static void PlotQuadrants(int cx, int cy, int x, int y, Action<int, int> plot)
    {
        if (x == 0 && y == 0)
        {
            plot(cx, cy);
        }
        else if (x == 0)
        {
            plot(cx, cy + y);      // arriba y abajo
            plot(cx, cy - y);
        }
        else if (y == 0)
        {
            plot(cx + x, cy);      // derecha e izquierda
            plot(cx - x, cy);
        }
        else
        {
            plot(cx + x, cy + y);
            plot(cx - x, cy + y);
            plot(cx + x, cy - y);
            plot(cx - x, cy - y);
        }
    }
}

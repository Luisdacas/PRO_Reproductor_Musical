namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Circunferencia con el algoritmo del punto medio (solo aritmética entera).
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> la circunferencia es simétrica en 8 octantes, así que basta calcular uno solo, el que va
/// desde arriba (0, r) hasta la diagonal (x = y), y reflejar cada punto en los otros 7. En ese octante x siempre
/// avanza de a 1 y solo hay que decidir si y se queda igual o baja 1. Para decidir se evalúa la función
/// f(x, y) = x² + y² − r² en el <b>punto medio</b> entre los dos píxeles candidatos: si es negativa, el punto medio
/// está dentro del círculo y el píxel de arriba es el más cercano; si no, se baja.</para>
/// <para><b>Pasos:</b></para>
/// <list type="number">
///   <item>Empezar en (x, y) = (0, r) con el parámetro de decisión p = 1 − r (es f en el primer punto medio, redondeado).</item>
///   <item>Mientras x ≤ y: dibujar los 8 puntos simétricos (±x, ±y) y (±y, ±x) alrededor del centro.</item>
///   <item>Avanzar x en 1. Si p &lt; 0, y se queda: p += 2x + 1. Si no, y baja 1: p += 2(x − y) + 1.</item>
/// </list>
/// <para>En los bordes de los octantes (x = 0 o x = y) varios reflejos caen en el mismo píxel; se dibuja cada píxel
/// una sola vez para que en modo aditivo no aparezcan puntos más brillantes.</para>
/// <para><b>Entradas:</b> centro (cx, cy), radio r ≥ 0 en píxeles y la función plot(x, y).
/// <b>Salida:</b> llama a plot una vez por cada píxel del contorno.</para>
/// <para><b>Se usa en:</b> <see cref="Canvas.DrawCircle"/> (escena S3 Figuras y las demás que dibujan círculos).</para>
/// </remarks>
public static class CircleMidpoint
{
    public static void Draw(int cx, int cy, int radius, Action<int, int> plot)
    {
        if (radius < 0) return;
        if (radius == 0)
        {
            plot(cx, cy);   // un círculo de radio 0 es un solo punto
            return;
        }

        int x = 0;
        int y = radius;
        int p = 1 - radius;                  // parámetro de decisión inicial p = 1 − r

        while (x <= y)
        {
            PlotOctants(cx, cy, x, y, plot);
            x++;
            if (p < 0)
            {
                p += 2 * x + 1;              // el punto medio está dentro: y se queda igual
            }
            else
            {
                y--;                         // el punto medio está fuera (o en el borde): y baja 1
                p += 2 * (x - y) + 1;
            }
        }
    }

    /// <summary>Dibuja los reflejos de (x, y) en los 8 octantes, sin repetir píxeles.</summary>
    private static void PlotOctants(int cx, int cy, int x, int y, Action<int, int> plot)
    {
        if (x == 0)
        {
            // Puntos sobre los ejes: arriba, abajo, derecha e izquierda (solo 4 distintos).
            plot(cx, cy + y);
            plot(cx, cy - y);
            plot(cx + y, cy);
            plot(cx - y, cy);
        }
        else if (x == y)
        {
            // Puntos sobre las diagonales (solo 4 distintos).
            plot(cx + x, cy + y);
            plot(cx - x, cy + y);
            plot(cx + x, cy - y);
            plot(cx - x, cy - y);
        }
        else
        {
            // Caso general: 8 puntos distintos.
            plot(cx + x, cy + y);
            plot(cx - x, cy + y);
            plot(cx + x, cy - y);
            plot(cx - x, cy - y);
            plot(cx + y, cy + x);
            plot(cx - y, cy + x);
            plot(cx + y, cy - x);
            plot(cx - y, cy - x);
        }
    }
}

namespace ReproductorMusical.Render.Clipping;

/// <summary>
/// Recorte de segmentos de línea contra un rectángulo con el algoritmo de Cohen-Sutherland.
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> las rectas del borde del rectángulo dividen el plano en 9 regiones. A cada extremo del segmento
/// se le asigna un <b>código de región de 4 bits</b> que dice de qué lados está afuera:</para>
/// <code>
///   1001 | 1000 | 1010        bit 1 (0001) = izquierda  (x &lt; XMin)
///   -----+------+-----        bit 2 (0010) = derecha    (x &gt; XMax)
///   0001 | 0000 | 0010        bit 3 (0100) = abajo      (y &gt; YMax)  ← en pantalla Y crece hacia abajo
///   -----+------+-----        bit 4 (1000) = arriba     (y &lt; YMin)
///   0101 | 0100 | 0110
/// </code>
/// <para><b>Pasos:</b></para>
/// <list type="number">
///   <item>Calcular el código de cada extremo.</item>
///   <item>Si código0 OR código1 = 0: los dos extremos están dentro → el segmento es totalmente visible (aceptar).</item>
///   <item>Si código0 AND código1 ≠ 0: los dos están fuera del mismo lado → totalmente invisible (rechazar).</item>
///   <item>Si no, tomar un extremo que esté fuera, calcular dónde el segmento cruza el borde de ese lado
///         (con la ecuación de la recta) y mover el extremo a ese punto. Recalcular su código y volver al paso 2.</item>
/// </list>
/// <para>Intersecciones con la recta que pasa por (x0, y0) y (x1, y1):
/// con un borde horizontal y = yb: x = x0 + (x1 − x0)·(yb − y0)/(y1 − y0);
/// con un borde vertical x = xb: y = y0 + (y1 − y0)·(xb − x0)/(x1 − x0).</para>
/// <para><b>Entradas:</b> los extremos del segmento (se modifican) y el rectángulo de recorte.
/// <b>Salida:</b> true si queda una parte visible, con los extremos ya ajustados al rectángulo; false si no queda nada.</para>
/// <para><b>Se usa en:</b> <see cref="Canvas.DrawLine"/> (todas las líneas de todas las escenas; se ve en S4 Líneas y recorte).</para>
/// </remarks>
public static class CohenSutherland
{
    // Bits del código de región.
    private const int Inside = 0;   // 0000
    private const int Left = 1;     // 0001
    private const int Right = 2;    // 0010
    private const int Bottom = 4;   // 0100
    private const int Top = 8;      // 1000

    /// <returns>true si queda alguna parte visible; en ese caso los extremos quedan ajustados al rectángulo.</returns>
    public static bool Clip(ref float x0, ref float y0, ref float x1, ref float y1, ClipRect rect)
    {
        int code0 = ComputeCode(x0, y0, rect);
        int code1 = ComputeCode(x1, y1, rect);

        // Cada vuelta deja un extremo sobre un borde. Con 4 bordes por extremo bastan 8 vueltas;
        // el tope evita un ciclo infinito por errores de redondeo de punto flotante.
        for (int iteration = 0; iteration < 8; iteration++)
        {
            if ((code0 | code1) == 0) return true;     // los dos dentro: aceptar
            if ((code0 & code1) != 0) return false;    // los dos fuera del mismo lado: rechazar

            // Elegir un extremo que esté fuera.
            int codeOut = code0 != 0 ? code0 : code1;
            float x, y;

            if ((codeOut & Top) != 0)
            {
                // Cruce con el borde de arriba (y = YMin).
                x = x0 + (x1 - x0) * (rect.YMin - y0) / (y1 - y0);
                y = rect.YMin;
            }
            else if ((codeOut & Bottom) != 0)
            {
                // Cruce con el borde de abajo (y = YMax).
                x = x0 + (x1 - x0) * (rect.YMax - y0) / (y1 - y0);
                y = rect.YMax;
            }
            else if ((codeOut & Right) != 0)
            {
                // Cruce con el borde derecho (x = XMax).
                y = y0 + (y1 - y0) * (rect.XMax - x0) / (x1 - x0);
                x = rect.XMax;
            }
            else
            {
                // Cruce con el borde izquierdo (x = XMin).
                y = y0 + (y1 - y0) * (rect.XMin - x0) / (x1 - x0);
                x = rect.XMin;
            }

            // Mover el extremo que estaba fuera al punto de cruce y recalcular su código.
            if (codeOut == code0)
            {
                x0 = x;
                y0 = y;
                code0 = ComputeCode(x0, y0, rect);
            }
            else
            {
                x1 = x;
                y1 = y;
                code1 = ComputeCode(x1, y1, rect);
            }
        }

        // Solo se llega aquí si el redondeo impidió decidir: el segmento roza una esquina y no aporta píxeles.
        return false;
    }

    /// <summary>Código de región de 4 bits de un punto respecto al rectángulo.</summary>
    private static int ComputeCode(float x, float y, ClipRect rect)
    {
        int code = Inside;
        if (x < rect.XMin) code |= Left;
        else if (x > rect.XMax) code |= Right;
        if (y < rect.YMin) code |= Top;
        else if (y > rect.YMax) code |= Bottom;
        return code;
    }
}

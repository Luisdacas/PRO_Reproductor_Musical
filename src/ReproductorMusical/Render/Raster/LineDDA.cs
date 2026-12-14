namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Rasterización de líneas con el algoritmo DDA (Digital Differential Analyzer, "analizador diferencial digital").
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> avanzar desde el punto inicial en pasos iguales, sumando cada vez un incremento fijo en X y en Y
/// (aritmética de punto flotante), y redondear la posición para saber qué píxel encender.</para>
/// <para><b>Pasos:</b></para>
/// <list type="number">
///   <item>dx = x1 − x0, dy = y1 − y0.</item>
///   <item>pasos = max(|dx|, |dy|): se avanza de a un píxel en el eje que más cambia (el eje principal),
///         así la línea no queda con huecos en ninguna pendiente.</item>
///   <item>incremento = (dx / pasos, dy / pasos): uno de los dos vale ±1 y el otro está entre −1 y 1.</item>
///   <item>Desde (x0, y0), repetir pasos + 1 veces: plot(redondeo(x), redondeo(y)) y sumar el incremento.</item>
/// </list>
/// <para>Los signos de dx y dy hacen que funcione en los 8 octantes (todas las direcciones) sin casos especiales.</para>
/// <para><b>Entradas:</b> extremos enteros (x0, y0) y (x1, y1), y la función plot(x, y) que enciende un píxel.
/// <b>Salida:</b> llama a plot una vez por cada píxel de la línea, extremos incluidos.</para>
/// <para><b>Se usa en:</b> <see cref="Canvas.DrawLine"/> cuando LineMode = DDA (selector de la interfaz; todas las escenas).</para>
/// </remarks>
public static class LineDDA
{
    public static void Draw(int x0, int y0, int x1, int y1, Action<int, int> plot)
    {
        int dx = x1 - x0;
        int dy = y1 - y0;

        // Número de pasos = cambio en el eje principal (el más largo).
        int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

        // Línea de un solo punto: los dos extremos coinciden.
        if (steps == 0)
        {
            plot(x0, y0);
            return;
        }

        // Incremento por paso: en el eje principal vale ±1; en el otro, la pendiente (entre −1 y 1).
        float xIncrement = dx / (float)steps;
        float yIncrement = dy / (float)steps;

        float x = x0;
        float y = y0;
        for (int i = 0; i <= steps; i++)
        {
            // Redondeo al píxel más cercano (floor(v + 0.5)).
            plot((int)MathF.Floor(x + 0.5f), (int)MathF.Floor(y + 0.5f));
            x += xIncrement;
            y += yIncrement;
        }
    }
}

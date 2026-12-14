namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Rasterización de líneas con el algoritmo de Bresenham (solo aritmética entera).
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> se avanza siempre un píxel en el eje principal (el que más cambia). En cada paso hay que decidir
/// si el eje secundario también avanza o no. Esa decisión se toma con un <b>parámetro de decisión p</b> entero que
/// mide hacia qué lado del punto medio entre los dos píxeles candidatos pasa la línea real. No hay divisiones ni
/// decimales: solo sumas y restas, por eso es más rápido y exacto que DDA.</para>
/// <para><b>Pasos (caso |dx| ≥ |dy|, eje principal X):</b></para>
/// <list type="number">
///   <item>dx = |x1 − x0|, dy = |y1 − y0|; sx y sy = dirección del avance (+1 o −1) en cada eje.</item>
///   <item>Parámetro de decisión inicial: p = 2·dy − dx.</item>
///   <item>Repetir dx + 1 veces: plot(x, y); si p ≥ 0, avanzar también en Y (y += sy) y hacer p += 2·dy − 2·dx;
///         si no, p += 2·dy. Luego avanzar en X (x += sx).</item>
/// </list>
/// <para>Si |dy| &gt; |dx| (línea "empinada") se hace lo mismo intercambiando los papeles de X e Y.
/// Con los signos sx, sy y estos dos casos se cubren los 8 octantes (todas las direcciones y pendientes).</para>
/// <para><b>Entradas:</b> extremos enteros (x0, y0) y (x1, y1), y la función plot(x, y) que enciende un píxel.
/// <b>Salida:</b> llama a plot una vez por cada píxel de la línea, extremos incluidos.</para>
/// <para><b>Se usa en:</b> <see cref="Canvas.DrawLine"/> cuando LineMode = Bresenham (selector de la interfaz; todas las escenas).</para>
/// </remarks>
public static class LineBresenham
{
    public static void Draw(int x0, int y0, int x1, int y1, Action<int, int> plot)
    {
        // Distancias absolutas y dirección de avance en cada eje.
        int dx = Math.Abs(x1 - x0);
        int dy = Math.Abs(y1 - y0);
        int sx = x1 >= x0 ? 1 : -1;
        int sy = y1 >= y0 ? 1 : -1;

        int x = x0;
        int y = y0;

        if (dx >= dy)
        {
            // Pendiente suave (|m| ≤ 1): el eje principal es X.
            int p = 2 * dy - dx;                 // parámetro de decisión p = 2dy − dx
            for (int i = 0; i <= dx; i++)
            {
                plot(x, y);
                if (p >= 0)
                {
                    y += sy;                     // la línea pasó del punto medio: subir/bajar un píxel en Y
                    p += 2 * dy - 2 * dx;
                }
                else
                {
                    p += 2 * dy;                 // Y se queda igual
                }
                x += sx;
            }
        }
        else
        {
            // Pendiente empinada (|m| > 1): el eje principal es Y (mismo algoritmo con X e Y intercambiados).
            int p = 2 * dx - dy;                 // parámetro de decisión p = 2dx − dy
            for (int i = 0; i <= dy; i++)
            {
                plot(x, y);
                if (p >= 0)
                {
                    x += sx;
                    p += 2 * dx - 2 * dy;
                }
                else
                {
                    p += 2 * dx;
                }
                y += sy;
            }
        }
    }
}

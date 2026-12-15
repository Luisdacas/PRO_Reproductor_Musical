namespace ReproductorMusical.Geometry;

/// <summary>
/// Curvas de Bézier de cualquier grado mediante el algoritmo de De Casteljau.
/// Permite calcular puntos individuales sobre la curva y generar una muestra discretizada (Sample)
/// para su renderizado en la escena S6 (Curvas).
/// </summary>
/// <remarks>
/// Algoritmo de De Casteljau:
/// 1. Se parte de los puntos de control originales copiados a un búfer temporal.
/// 2. En cada nivel (desde n-1 hasta 1), se reemplaza cada par de puntos vecinos por su interpolación lineal (Vec2.Lerp) en función de t (entre 0 y 1).
/// 3. El último punto restante en el búfer corresponde a B(t).
/// Entradas: Lista de puntos de control (ctrl), parámetro t en [0, 1] o número de segmentos (segments), y lista de salida (output).
/// Salidas: Vec2 para Point() o lista de Vec2 poblada en output para Sample().
/// Usado en: Escena S6 (CurvesScene).
/// </remarks>
public static class Bezier
{
    /// <summary>
    /// Calcula un punto sobre la curva de Bézier en el parámetro t [0, 1] usando el algoritmo de De Casteljau.
    /// </summary>
    /// <param name="ctrl">Lista de puntos de control.</param>
    /// <param name="t">Parámetro de interpolación entre 0 y 1.</param>
    /// <returns>El punto Vec2 evaluado en t.</returns>
    public static Vec2 Point(IReadOnlyList<Vec2> ctrl, float t)
    {
        if (ctrl == null || ctrl.Count == 0)
            return Vec2.Zero;
        if (ctrl.Count == 1)
            return ctrl[0];

        int n = ctrl.Count;
        // Búfer temporal en pila (stackalloc) para evitar asignaciones en el heap por cuadro
        Span<Vec2> buffer = n <= 64 ? stackalloc Vec2[n] : new Vec2[n];
        for (int i = 0; i < n; i++)
        {
            buffer[i] = ctrl[i];
        }

        // Aplicar De Casteljau: n-1 niveles de interpolación lineal sucesiva
        for (int level = n - 1; level > 0; level--)
        {
            for (int i = 0; i < level; i++)
            {
                // Interpolar cada par de puntos vecinos con Vec2.Lerp
                buffer[i] = Vec2.Lerp(buffer[i], buffer[i + 1], t);
            }
        }

        return buffer[0];
    }

    /// <summary>Limpia <paramref name="output"/> y lo llena con segments + 1 puntos de la curva.</summary>
    public static void Sample(IReadOnlyList<Vec2> ctrl, int segments, List<Vec2> output)
    {
        output.Clear();
        if (ctrl == null || ctrl.Count == 0 || segments <= 0)
            return;

        output.EnsureCapacity(segments + 1);
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            output.Add(Point(ctrl, t));
        }
    }
}

namespace ReproductorMusical.Geometry;

/// <summary>
/// Curvas de Bézier de cualquier grado mediante el algoritmo de De Casteljau.
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. Hoy es un stub.
/// De Casteljau: copiar los puntos de control y, n−1 veces, reemplazar cada par vecino por su interpolación lineal
/// en t. El último punto que queda es B(t). Sample: evaluar t = 0, 1/segments, …, 1 y agregar a <c>output</c>.
/// </remarks>
public static class Bezier
{
    public static Vec2 Point(IReadOnlyList<Vec2> ctrl, float t)
    {
        return ctrl.Count > 0 ? ctrl[0] : Vec2.Zero; // TODO(E3)
    }

    /// <summary>Limpia <paramref name="output"/> y lo llena con segments + 1 puntos de la curva.</summary>
    public static void Sample(IReadOnlyList<Vec2> ctrl, int segments, List<Vec2> output)
    {
        output.Clear(); // TODO(E3)
    }
}

namespace ReproductorMusical.Geometry;

/// <summary>
/// B-Spline cúbica uniforme.
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. Hoy es un stub.
/// Cada tramo i usa los puntos P(i), P(i+1), P(i+2), P(i+3) y la matriz base
///   1/6 · [ −1  3 −3  1 ;  3 −6  3  0 ; −3  0  3  0 ;  1  4  1  0 ]
/// con t de 0 a 1. Con n puntos de control hay n − 3 tramos.
/// </remarks>
public static class BSpline
{
    /// <summary>Limpia <paramref name="output"/> y lo llena con los puntos de todos los tramos.</summary>
    public static void Sample(IReadOnlyList<Vec2> ctrl, int segmentsPerSpan, List<Vec2> output)
    {
        output.Clear(); // TODO(E3)
    }
}

namespace ReproductorMusical.Geometry;

/// <summary>
/// Curva B-Spline cúbica uniforme.
/// </summary>
/// <remarks>
/// Qué hace: Genera una curva suave B-Spline cúbica uniforme a partir de una lista de puntos de control.
/// Pasos principales:
/// 1. Valida que haya al menos 4 puntos de control y segmentsPerSpan >= 1; de lo contrario, deja output vacío.
/// 2. Divide los puntos de control en tramos consecutivos (n puntos generan n - 3 tramos).
/// 3. Para cada tramo, evalúa las funciones de base cúbica uniforme (derivadas de la matriz base 1/6 * [-1 3 -3 1; 3 -6 3 0; -3 0 3 0; 1 4 1 0]) en t en [0, 1].
/// 4. Evita duplicar los puntos de unión entre tramos consecutivos para que el total sea tramos * segmentsPerSpan + 1 puntos.
/// Entradas: ctrl (lista de puntos de control), segmentsPerSpan (número de segmentos por tramo), output (lista donde se agregan los puntos muestreados).
/// Salidas: output se llena con los puntos muestreados de la curva B-Spline.
/// Uso: Se utiliza en la escena S6 (CurvesScene).
/// </remarks>
public static class BSpline
{
    /// <summary>
    /// Limpia <paramref name="output"/> y lo llena con los puntos muestreados de la B-Spline cúbica uniforme tramo por tramo.
    /// </summary>
    /// <param name="ctrl">Puntos de control (requiere al menos 4).</param>
    /// <param name="segmentsPerSpan">Número de segmentos por tramo (debe ser >= 1).</param>
    /// <param name="output">Lista donde se almacenarán los puntos calculados de la curva.</param>
    public static void Sample(IReadOnlyList<Vec2> ctrl, int segmentsPerSpan, List<Vec2> output)
    {
        output.Clear();
        if (ctrl == null || ctrl.Count < 4 || segmentsPerSpan < 1)
        {
            return;
        }

        int spans = ctrl.Count - 3;
        for (int i = 0; i < spans; i++)
        {
            Vec2 p0 = ctrl[i];
            Vec2 p1 = ctrl[i + 1];
            Vec2 p2 = ctrl[i + 2];
            Vec2 p3 = ctrl[i + 3];

            int startK = (i == 0) ? 0 : 1;
            for (int k = startK; k <= segmentsPerSpan; k++)
            {
                float t = (float)k / segmentsPerSpan;
                float t2 = t * t;
                float t3 = t2 * t;

                // Funciones de base B-Spline cúbica uniforme (multiplicadas por 1/6)
                float b0 = (-t3 + 3f * t2 - 3f * t + 1f) / 6f;
                float b1 = (3f * t3 - 6f * t2 + 4f) / 6f;
                float b2 = (-3f * t3 + 3f * t2 + 3f * t + 1f) / 6f;
                float b3 = t3 / 6f;

                float x = b0 * p0.X + b1 * p1.X + b2 * p2.X + b3 * p3.X;
                float y = b0 * p0.Y + b1 * p1.Y + b2 * p2.Y + b3 * p3.Y;

                output.Add(new Vec2(x, y));
            }
        }
    }
}

namespace ReproductorMusical.Geometry;

/// <summary>
/// Proyección en perspectiva de puntos 3D a la pantalla 2D.
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. Hoy es un stub que siempre devuelve false (no se dibuja nada).
/// Pasos:
///  1. Si p.Z &lt;= NearPlane, el punto está detrás o muy cerca de la cámara → devolver false.
///  2. x' = d · x / z,  y' = d · y / z   (d = distancia focal).
///  3. Pasar a pantalla: X = centro.X + x',  Y = centro.Y − y'  (en pantalla la Y crece hacia abajo).
/// </remarks>
public static class Projection
{
    public const float NearPlane = 0.1f;

    public static bool Perspective(Vec3 p, float focalDistance, Vec2 screenCenter, out Vec2 result)
    {
        result = Vec2.Zero; // TODO(E3)
        return false;
    }
}

namespace ReproductorMusical.Geometry;

/// <summary>
/// Proyección en perspectiva de puntos 3D a la pantalla 2D.
/// - Qué hace: simula una cámara con distancia focal para convertir coordenadas tridimensionales (X, Y, Z) 
///   en coordenadas bidimensionales de pantalla (X, Y).
/// - Pasos del algoritmo:
///   1. Verificación del plano cercano (Near Plane): si p.Z &lt;= NearPlane, el punto está detrás o demasiado 
///      cerca de la cámara, por lo que se descarta retornando false.
///   2. División perspectiva: se calcula la posición proyectada normalizada dividiendo por Z:
///      x' = focalDistance · p.X / p.Z
///      y' = focalDistance · p.Y / p.Z
///   3. Mapeo a coordenadas de pantalla: considerando que en el espacio 3D Y va hacia arriba y en la pantalla 
///      Y va hacia abajo:
///      X = screenCenter.X + x'
///      Y = screenCenter.Y − y'
/// - Escena donde se usa: S7 (Wireframe 3D).
/// </summary>
public static class Projection
{
    public const float NearPlane = 0.1f;

    public static bool Perspective(Vec3 p, float focalDistance, Vec2 screenCenter, out Vec2 result)
    {
        if (p.Z <= NearPlane)
        {
            result = Vec2.Zero;
            return false;
        }

        float invZ = focalDistance / p.Z;
        float xPrime = p.X * invZ;
        float yPrime = p.Y * invZ;

        result = new Vec2(screenCenter.X + xPrime, screenCenter.Y - yPrime);
        return true;
    }
}

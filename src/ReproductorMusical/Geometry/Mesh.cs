namespace ReproductorMusical.Geometry;

/// <summary>
/// Modelo wireframe: lista de vértices 3D y aristas (pares de índices de vértices).
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar las fábricas. Hoy devuelven mallas vacías.
///  - Cube: 8 vértices, 12 aristas.
///  - Sphere: anillos de latitud y meridianos de longitud.
///  - Torus: radio mayor y radio menor.
///  - Grid: malla plana cols × rows (útil para un terreno deformado por el espectro).
/// Todas centradas en el origen y de tamaño aproximado 1.
/// </remarks>
public sealed class Mesh
{
    public List<Vec3> Vertices { get; } = new();
    public List<(int A, int B)> Edges { get; } = new();

    public static Mesh Cube() => new();                                            // TODO(E3)
    public static Mesh Sphere(int latitudes, int longitudes) => new();             // TODO(E3)
    public static Mesh Torus(float majorRadius, float minorRadius, int rings, int sides) => new(); // TODO(E3)
    public static Mesh Grid(int cols, int rows) => new();                          // TODO(E3)
}

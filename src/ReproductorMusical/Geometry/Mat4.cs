namespace ReproductorMusical.Geometry;

/// <summary>
/// Matriz homogénea 4×4 para transformaciones 3D (traslación, escala, rotación en X/Y/Z y su composición).
/// Un punto (x, y, z) se trata como el vector columna [x, y, z, 1].
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. Hoy es un stub: todas las fábricas devuelven la identidad y Transform no mueve el punto.
/// Rotaciones:
///  RotationX(θ): [1 0 0 0; 0 cos −sin 0; 0 sin cos 0; 0 0 0 1]
///  RotationY(θ): [cos 0 sin 0; 0 1 0 0; −sin 0 cos 0; 0 0 0 1]
///  RotationZ(θ): [cos −sin 0 0; sin cos 0 0; 0 0 1 0; 0 0 0 1]
/// </remarks>
public readonly struct Mat4
{
    // Fila por fila: M[fila * 4 + columna]. Se usa un arreglo de 16 valores para no escribir 16 campos.
    private readonly float[]? _m;

    public Mat4(float[] values)
    {
        if (values.Length != 16) throw new ArgumentException("Se necesitan 16 valores.", nameof(values));
        _m = values;
    }

    /// <summary>Valor en (fila, columna). Una Mat4 sin inicializar se comporta como la identidad.</summary>
    public float this[int row, int col] => _m is null ? (row == col ? 1f : 0f) : _m[row * 4 + col];

    public static Mat4 Identity => new(new float[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 });

    public static Mat4 Translation(float tx, float ty, float tz) => Identity; // TODO(E3)
    public static Mat4 Scale(float sx, float sy, float sz) => Identity;       // TODO(E3)
    public static Mat4 RotationX(float radians) => Identity;                  // TODO(E3)
    public static Mat4 RotationY(float radians) => Identity;                  // TODO(E3)
    public static Mat4 RotationZ(float radians) => Identity;                  // TODO(E3)

    public static Mat4 operator *(Mat4 a, Mat4 b) => a;                       // TODO(E3): producto de matrices

    public Vec3 Transform(Vec3 p) => p;                                       // TODO(E3): M · [x, y, z, 1]
}

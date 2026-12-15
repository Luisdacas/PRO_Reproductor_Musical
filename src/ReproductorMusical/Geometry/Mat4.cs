namespace ReproductorMusical.Geometry;

/// <summary>
/// Matriz homogénea 4×4 para transformaciones 3D (traslación, escala, rotación en X/Y/Z y su composición).
/// - Qué hace: representa transformaciones espaciales tridimensionales usando coordenadas homogéneas [x, y, z, 1].
/// - Convención: Y hacia arriba, Z hacia adentro (sistema de coordenadas mano derecha).
/// - Matrices:
///   - Translation(tx, ty, tz): [1 0 0 tx; 0 1 0 ty; 0 0 1 tz; 0 0 0 1]
///   - Scale(sx, sy, sz): [sx 0 0 0; 0 sy 0 0; 0 0 sz 0; 0 0 0 1]
///   - RotationX(θ): [1 0 0 0; 0 cos −sin 0; 0 sin cos 0; 0 0 0 1]
///   - RotationY(θ): [cos 0 sin 0; 0 1 0 0; −sin 0 cos 0; 0 0 0 1]
///   - RotationZ(θ): [cos −sin 0 0; sin cos 0 0; 0 0 1 0; 0 0 0 1]
/// - Operaciones:
///   - Multiplicación (operator *): producto matricial C = A · B donde C[i,j] = Σ(A[i,k] * B[k,j]).
///   - Transformación (Transform): multiplica la matriz por el vector columna [x, y, z, 1]^T para obtener un nuevo Vec3.
/// - Escena donde se usa: S7 (Wireframe 3D).
/// </summary>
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

    public static Mat4 Translation(float tx, float ty, float tz) => new(new float[] {
        1, 0, 0, tx,
        0, 1, 0, ty,
        0, 0, 1, tz,
        0, 0, 0, 1
    });

    public static Mat4 Scale(float sx, float sy, float sz) => new(new float[] {
        sx, 0,  0,  0,
        0,  sy, 0,  0,
        0,  0,  sz, 0,
        0,  0,  0,  1
    });

    public static Mat4 RotationX(float radians)
    {
        float c = MathF.Cos(radians);
        float s = MathF.Sin(radians);
        return new(new float[] {
            1, 0,  0, 0,
            0, c, -s, 0,
            0, s,  c, 0,
            0, 0,  0, 1
        });
    }

    public static Mat4 RotationY(float radians)
    {
        float c = MathF.Cos(radians);
        float s = MathF.Sin(radians);
        return new(new float[] {
             c, 0, s, 0,
             0, 1, 0, 0,
            -s, 0, c, 0,
             0, 0, 0, 1
        });
    }

    public static Mat4 RotationZ(float radians)
    {
        float c = MathF.Cos(radians);
        float s = MathF.Sin(radians);
        return new(new float[] {
            c, -s, 0, 0,
            s,  c, 0, 0,
            0,  0, 1, 0,
            0,  0, 0, 1
        });
    }

    public static Mat4 operator *(Mat4 a, Mat4 b)
    {
        float[] res = new float[16];
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                res[r * 4 + c] = 
                    a[r, 0] * b[0, c] +
                    a[r, 1] * b[1, c] +
                    a[r, 2] * b[2, c] +
                    a[r, 3] * b[3, c];
            }
        }
        return new Mat4(res);
    }

    public Vec3 Transform(Vec3 p)
    {
        float x = this[0, 0] * p.X + this[0, 1] * p.Y + this[0, 2] * p.Z + this[0, 3];
        float y = this[1, 0] * p.X + this[1, 1] * p.Y + this[1, 2] * p.Z + this[1, 3];
        float z = this[2, 0] * p.X + this[2, 1] * p.Y + this[2, 2] * p.Z + this[2, 3];
        return new Vec3(x, y, z);
    }
}

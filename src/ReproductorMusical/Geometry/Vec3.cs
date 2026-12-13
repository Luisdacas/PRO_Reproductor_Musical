namespace ReproductorMusical.Geometry;

/// <summary>
/// Vector o punto 3D (estructura de datos del esqueleto; no es un algoritmo evaluado).
/// Convención: X a la derecha, Y hacia arriba, Z hacia adentro de la pantalla (lejos de la cámara).
/// </summary>
public readonly struct Vec3
{
    public readonly float X;
    public readonly float Y;
    public readonly float Z;

    public Vec3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static Vec3 Zero => new(0f, 0f, 0f);

    public float Length => MathF.Sqrt(X * X + Y * Y + Z * Z);

    public Vec3 Normalized
    {
        get
        {
            float length = Length;
            return length > 1e-6f ? new Vec3(X / length, Y / length, Z / length) : Zero;
        }
    }

    public static Vec3 Lerp(Vec3 a, Vec3 b, float t) =>
        new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);

    public static Vec3 operator +(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vec3 operator -(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vec3 operator -(Vec3 a) => new(-a.X, -a.Y, -a.Z);
    public static Vec3 operator *(Vec3 a, float s) => new(a.X * s, a.Y * s, a.Z * s);
    public static Vec3 operator *(float s, Vec3 a) => new(a.X * s, a.Y * s, a.Z * s);
    public static Vec3 operator /(Vec3 a, float s) => new(a.X / s, a.Y / s, a.Z / s);

    public override string ToString() => $"({X:0.##}, {Y:0.##}, {Z:0.##})";
}

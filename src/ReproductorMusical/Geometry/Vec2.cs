namespace ReproductorMusical.Geometry;

/// <summary>
/// Vector o punto 2D (estructura de datos del esqueleto; no es un algoritmo evaluado).
/// Coordenadas de pantalla: origen arriba a la izquierda, Y hacia abajo.
/// </summary>
public readonly struct Vec2
{
    public readonly float X;
    public readonly float Y;

    public Vec2(float x, float y)
    {
        X = x;
        Y = y;
    }

    public static Vec2 Zero => new(0f, 0f);

    public float Length => MathF.Sqrt(X * X + Y * Y);

    public Vec2 Normalized
    {
        get
        {
            float length = Length;
            return length > 1e-6f ? new Vec2(X / length, Y / length) : Zero;
        }
    }

    /// <summary>Punto a una distancia <paramref name="length"/> en la dirección <paramref name="radians"/>.</summary>
    public static Vec2 FromAngle(float radians, float length = 1f) =>
        new(MathF.Cos(radians) * length, MathF.Sin(radians) * length);

    /// <summary>Interpolación lineal: t = 0 devuelve a, t = 1 devuelve b.</summary>
    public static Vec2 Lerp(Vec2 a, Vec2 b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vec2 operator -(Vec2 a) => new(-a.X, -a.Y);
    public static Vec2 operator *(Vec2 a, float s) => new(a.X * s, a.Y * s);
    public static Vec2 operator *(float s, Vec2 a) => new(a.X * s, a.Y * s);
    public static Vec2 operator /(Vec2 a, float s) => new(a.X / s, a.Y / s);

    public override string ToString() => $"({X:0.##}, {Y:0.##})";
}

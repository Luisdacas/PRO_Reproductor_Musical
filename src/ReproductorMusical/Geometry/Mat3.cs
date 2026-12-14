namespace ReproductorMusical.Geometry;

/// <summary>
/// Matriz homogénea 3×3 para transformaciones afines 2D.
/// - Qué hace: representa transformaciones geométricas bidimensionales (traslación, escala, rotación) 
///   usando coordenadas homogéneas [x, y, 1].
/// - Translation(tx, ty): desplaza un punto en los ejes X e Y.
/// - Scale(sx, sy): escala el tamaño de un punto o figura multiplicando por factores sx y sy.
/// - Rotation(radians): rota un punto alrededor del origen un ángulo en radianes.
/// - RotationAround(pivot, radians): rota alrededor de un pivote arbitrario combinando traslación al origen, rotación y traslación inversa.
/// - Composición (operator *): al multiplicar a * b, la transformación b se aplica primero y luego a.
/// - Escenas donde se usa: S3 (Shapes), S4 (Líneas y recorte), S5 (Polígonos y relleno) y S6 (Curvas).
/// </summary>
public readonly struct Mat3
{
    public readonly float M00, M01, M02;
    public readonly float M10, M11, M12;
    public readonly float M20, M21, M22;

    public Mat3(float m00, float m01, float m02,
                float m10, float m11, float m12,
                float m20, float m21, float m22)
    {
        M00 = m00; M01 = m01; M02 = m02;
        M10 = m10; M11 = m11; M12 = m12;
        M20 = m20; M21 = m21; M22 = m22;
    }

    public static Mat3 Identity => new(1, 0, 0, 0, 1, 0, 0, 0, 1);

    public static Mat3 Translation(float tx, float ty) => new(
        1, 0, tx,
        0, 1, ty,
        0, 0, 1
    );

    public static Mat3 Scale(float sx, float sy) => new(
        sx, 0,  0,
        0,  sy, 0,
        0,  0,  1
    );

    public static Mat3 Rotation(float radians)
    {
        float c = MathF.Cos(radians);
        float s = MathF.Sin(radians);
        return new(
             c, -s, 0,
             s,  c, 0,
             0,  0, 1
        );
    }

    public static Mat3 RotationAround(Vec2 pivot, float radians) =>
        Translation(pivot.X, pivot.Y) * Rotation(radians) * Translation(-pivot.X, -pivot.Y);

    public static Mat3 operator *(Mat3 a, Mat3 b) => new(
        a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20,
        a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21,
        a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22,

        a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20,
        a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21,
        a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22,

        a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20,
        a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21,
        a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22
    );

    public Vec2 Transform(Vec2 p)
    {
        float x = M00 * p.X + M01 * p.Y + M02;
        float y = M10 * p.X + M11 * p.Y + M12;
        return new Vec2(x, y);
    }
}

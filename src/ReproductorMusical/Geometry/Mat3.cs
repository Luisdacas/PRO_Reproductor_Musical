namespace ReproductorMusical.Geometry;

/// <summary>
/// Matriz homogénea 3×3 para transformaciones 2D (traslación, escala, rotación y su composición).
/// Un punto (x, y) se trata como el vector columna [x, y, 1].
/// </summary>
/// <remarks>
/// TODO(E3 · PauloRamos24): implementar. Hoy es un stub: todas las fábricas devuelven la identidad y Transform no mueve el punto.
/// Pasos:
///  1. Guardar los 9 valores (M00..M22).
///  2. Translation: [1 0 tx; 0 1 ty; 0 0 1].  Scale: [sx 0 0; 0 sy 0; 0 0 1].
///  3. Rotation(θ): [cos −sin 0; sin cos 0; 0 0 1].
///  4. RotationAround(p, θ) = Translation(p) · Rotation(θ) · Translation(−p).
///  5. operator * = producto de matrices (a · b aplica primero b y luego a).
///  6. Transform(p) = M · [x, y, 1].
/// </remarks>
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

    public static Mat3 Translation(float tx, float ty) => Identity;          // TODO(E3)
    public static Mat3 Scale(float sx, float sy) => Identity;                // TODO(E3)
    public static Mat3 Rotation(float radians) => Identity;                  // TODO(E3)
    public static Mat3 RotationAround(Vec2 pivot, float radians) => Identity; // TODO(E3)

    public static Mat3 operator *(Mat3 a, Mat3 b) => a;                      // TODO(E3): producto de matrices

    public Vec2 Transform(Vec2 p) => p;                                      // TODO(E3): M · [x, y, 1]
}

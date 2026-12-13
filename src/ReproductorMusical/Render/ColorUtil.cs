namespace ReproductorMusical.Render;

/// <summary>
/// Utilidades de color. Los colores son <c>uint</c> ARGB: 0xAARRGGBB.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar Lerp, Scale y FromHsv. FromRgb ya funciona.
/// </remarks>
public static class ColorUtil
{
    public static uint FromRgb(int r, int g, int b) =>
        0xFF000000 | ((uint)Math.Clamp(r, 0, 255) << 16) | ((uint)Math.Clamp(g, 0, 255) << 8) | (uint)Math.Clamp(b, 0, 255);

    /// <summary>Mezcla dos colores: t = 0 devuelve a, t = 1 devuelve b.</summary>
    public static uint Lerp(uint a, uint b, float t) => a; // TODO(E2): interpolar canal por canal

    /// <summary>Multiplica el brillo: factor 0 = negro, 1 = igual, &gt;1 = más brillante (con tope en 255).</summary>
    public static uint Scale(uint color, float factor) => color; // TODO(E2)

    /// <summary>Convierte HSV a ARGB. h en grados [0, 360), s y v en [0, 1].</summary>
    public static uint FromHsv(float h, float s, float v) => 0xFFFFFFFF; // TODO(E2)
}

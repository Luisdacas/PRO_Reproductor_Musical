namespace ReproductorMusical.Render;

/// <summary>
/// Utilidades de color. Los colores son <c>uint</c> ARGB: 0xAARRGGBB
/// (8 bits por canal: alfa en los bits 24–31, rojo en 16–23, verde en 8–15 y azul en 0–7).
/// </summary>
/// <remarks>
/// <para>Para leer un canal se desplaza y se enmascara: rojo = (color &gt;&gt; 16) &amp; 0xFF.
/// Para armar un color se desplaza cada canal a su lugar y se combinan con OR.</para>
/// <para><b>Se usa en:</b> <see cref="Theme.Palette.Sample"/> (degradados de la paleta) y en todas las escenas
/// para mezclar colores, oscurecerlos o aclararlos según el audio, y generar colores por tono (HSV).</para>
/// </remarks>
public static class ColorUtil
{
    /// <summary>Arma un color opaco a partir de rojo, verde y azul (cada uno entre 0 y 255; se recortan si se pasan).</summary>
    public static uint FromRgb(int r, int g, int b) =>
        0xFF000000 | ((uint)Math.Clamp(r, 0, 255) << 16) | ((uint)Math.Clamp(g, 0, 255) << 8) | (uint)Math.Clamp(b, 0, 255);

    /// <summary>Mezcla dos colores: t = 0 devuelve a, t = 1 devuelve b.</summary>
    /// <remarks>
    /// Interpolación lineal canal por canal: c = ca + (cb − ca)·t, para alfa, rojo, verde y azul.
    /// t se limita a [0, 1] para no salirse de los dos colores.
    /// </remarks>
    public static uint Lerp(uint a, uint b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        uint alpha = LerpChannel(a >> 24, b >> 24, t);
        uint red = LerpChannel((a >> 16) & 0xFF, (b >> 16) & 0xFF, t);
        uint green = LerpChannel((a >> 8) & 0xFF, (b >> 8) & 0xFF, t);
        uint blue = LerpChannel(a & 0xFF, b & 0xFF, t);
        return (alpha << 24) | (red << 16) | (green << 8) | blue;
    }

    /// <summary>Multiplica el brillo: factor 0 = negro, 1 = igual, &gt;1 = más brillante (con tope en 255).</summary>
    /// <remarks>
    /// Cada canal de color (rojo, verde, azul) se multiplica por el factor y se recorta a [0, 255].
    /// El alfa no cambia.
    /// </remarks>
    public static uint Scale(uint color, float factor)
    {
        if (factor < 0f) factor = 0f;
        uint alpha = color & 0xFF000000;
        uint red = ScaleChannel((color >> 16) & 0xFF, factor);
        uint green = ScaleChannel((color >> 8) & 0xFF, factor);
        uint blue = ScaleChannel(color & 0xFF, factor);
        return alpha | (red << 16) | (green << 8) | blue;
    }

    /// <summary>Convierte HSV a ARGB. h en grados [0, 360), s y v en [0, 1].</summary>
    /// <remarks>
    /// <para>HSV describe el color como Tono (h: la posición en el círculo de colores, 0 = rojo, 120 = verde,
    /// 240 = azul), Saturación (s: 0 = gris, 1 = color puro) y Valor (v: 0 = negro, 1 = brillo máximo).
    /// Es cómodo para animar: basta con mover h para recorrer el arcoíris.</para>
    /// <para><b>Pasos:</b></para>
    /// <list type="number">
    ///   <item>Croma c = v·s: cuánto color puro hay.</item>
    ///   <item>El círculo de 360° se divide en 6 sectores de 60°; h' = h / 60 dice en qué sector estamos.</item>
    ///   <item>x = c·(1 − |h' mod 2 − 1|): valor del canal intermedio, que sube o baja dentro del sector.</item>
    ///   <item>Según el sector, (r, g, b) es una permutación de (c, x, 0).</item>
    ///   <item>Se suma m = v − c a los tres canales para llegar al brillo pedido, y se pasa de [0, 1] a [0, 255].</item>
    /// </list>
    /// </remarks>
    public static uint FromHsv(float h, float s, float v)
    {
        // Normalizar entradas: h a [0, 360) (acepta ángulos negativos o mayores), s y v a [0, 1].
        h %= 360f;
        if (h < 0f) h += 360f;
        s = Math.Clamp(s, 0f, 1f);
        v = Math.Clamp(v, 0f, 1f);

        float c = v * s;                                    // croma
        float hPrime = h / 60f;                             // sector 0..5 (con decimales)
        float x = c * (1f - MathF.Abs(hPrime % 2f - 1f));   // canal intermedio
        float m = v - c;                                    // brillo que se suma a todos

        float r, g, b;
        int sector = (int)hPrime;
        switch (sector)
        {
            case 0: r = c; g = x; b = 0; break;    // rojo → amarillo
            case 1: r = x; g = c; b = 0; break;    // amarillo → verde
            case 2: r = 0; g = c; b = x; break;    // verde → cian
            case 3: r = 0; g = x; b = c; break;    // cian → azul
            case 4: r = x; g = 0; b = c; break;    // azul → magenta
            default: r = c; g = 0; b = x; break;   // magenta → rojo
        }

        return FromRgb(
            (int)MathF.Round((r + m) * 255f),
            (int)MathF.Round((g + m) * 255f),
            (int)MathF.Round((b + m) * 255f));
    }

    /// <summary>Interpola un canal (0..255) y redondea al entero más cercano.</summary>
    private static uint LerpChannel(uint from, uint to, float t) =>
        (uint)MathF.Round(from + ((float)to - from) * t);

    /// <summary>Multiplica un canal (0..255) por el factor, con tope en 255.</summary>
    private static uint ScaleChannel(uint channel, float factor)
    {
        float value = MathF.Round(channel * factor);
        return value >= 255f ? 255u : (uint)value;
    }
}

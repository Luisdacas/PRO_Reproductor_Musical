namespace ReproductorMusical.Render;

/// <summary>
/// Post-proceso de brillo (glow): hace que las zonas brillantes "irradien" luz, como un láser o un neón.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar. Hoy no hace nada.
/// Pasos:
///  1. Reducir el FrameBuffer a media resolución quedándose solo con lo brillante (umbral de luminosidad).
///  2. Desenfocar con un filtro de caja separable (horizontal y luego vertical) usando sumas acumuladas; 2–3 pasadas.
///  3. Sumar el resultado (escalado por la intensidad) al FrameBuffer original, con tope en 255.
/// Reutilizar los arreglos entre cuadros (no crear arreglos nuevos en cada llamada). Puede usar Parallel.For.
/// </remarks>
public sealed class Glow
{
    /// <param name="intensity">0 = sin efecto, 1 = normal, 2 = muy intenso.</param>
    public void Apply(FrameBuffer buffer, float intensity)
    {
        // TODO(E1)
    }
}

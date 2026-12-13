namespace ReproductorMusical.Audio;

/// <summary>
/// Detecta golpes (bombo) comparando la energía de graves actual con su promedio reciente.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar.
/// Guardar la energía de graves del último segundo (~60 cuadros). Hay golpe si la energía actual &gt; promedio · umbral
/// (≈ 1.3–1.5) y pasó un tiempo mínimo desde el último golpe. Pulse vale 1 en el golpe y decae exponencialmente.
/// </remarks>
public sealed class BeatDetector
{
    public bool IsBeat { get; private set; }
    public float Pulse { get; private set; }

    /// <param name="bassEnergy">Energía de graves del cuadro actual.</param>
    /// <param name="dt">Segundos desde el cuadro anterior.</param>
    public void Update(float bassEnergy, float dt)
    {
        // TODO(E1)
    }
}

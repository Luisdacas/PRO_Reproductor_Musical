namespace ReproductorMusical.Theme;

/// <summary>
/// Paletas predefinidas que el usuario puede elegir en la interfaz.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): agregar 4–5 paletas más (la IA propone opciones y el estudiante elige; anotar en DECISIONES).
/// </remarks>
public static class Palettes
{
    public static IReadOnlyList<Palette> All { get; } = new[]
    {
        new Palette("Láser azul", 0xFF02030A, 0xFF1A3CFF, 0xFF00B4FF, 0xFF8CF6FF, 0xFFFFFFFF),
    };

    public static Palette Default => All[0];
}

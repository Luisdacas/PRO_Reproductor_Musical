namespace ReproductorMusical.Theme;

/// <summary>
/// Paletas predefinidas que el usuario puede elegir en la interfaz.
/// </summary>
/// <remarks>
/// Juego "neón" (docs/DECISIONES.md, D-009). Cada paleta tiene un fondo casi negro, para que resalte el brillo, y
/// una lista de colores que forman un degradado.
/// </remarks>
public static class Palettes
{
    public static IReadOnlyList<Palette> All { get; } = new[]
    {
        new Palette("Láser azul", 0xFF02030A, 0xFF1A3CFF, 0xFF00B4FF, 0xFF8CF6FF, 0xFFFFFFFF),
        new Palette("Cyberpunk", 0xFF07020E, 0xFFB000FF, 0xFFFF2BD6, 0xFF7A6BFF, 0xFF00F0FF),
        new Palette("Matrix", 0xFF010802, 0xFF0A7A20, 0xFF17D63C, 0xFF7CFF6B, 0xFFE8FFE0),
        new Palette("Fuego", 0xFF0A0201, 0xFFC81400, 0xFFFF5A00, 0xFFFFB000, 0xFFFFF27A),
        new Palette("Atardecer", 0xFF0B0312, 0xFF5B2A9D, 0xFFD6336C, 0xFFFF7A3D, 0xFFFFD166),
        new Palette("Arcoíris", 0xFF030305, 0xFFFF2D55, 0xFFFF9500, 0xFFFFE600, 0xFF32E35A, 0xFF00B4FF, 0xFF8A4DFF),
    };

    public static Palette Default => All[0];
}

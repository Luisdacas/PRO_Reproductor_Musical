using ReproductorMusical.Render;

namespace ReproductorMusical.Theme;

/// <summary>
/// Paleta de colores elegida por el usuario: color de fondo y una lista de colores que forman un degradado.
/// </summary>
public sealed class Palette
{
    public string Name { get; }
    public uint Background { get; }
    public uint[] Colors { get; }

    public Palette(string name, uint background, params uint[] colors)
    {
        if (colors.Length == 0) throw new ArgumentException("La paleta necesita al menos un color.", nameof(colors));
        Name = name;
        Background = background;
        Colors = colors;
    }

    /// <summary>Color del degradado en la posición t ∈ [0, 1] (0 = primer color, 1 = último).</summary>
    public uint Sample(float t)
    {
        if (Colors.Length == 1) return Colors[0];
        t = Math.Clamp(t, 0f, 1f) * (Colors.Length - 1);
        int i = Math.Min((int)t, Colors.Length - 2);
        return ColorUtil.Lerp(Colors[i], Colors[i + 1], t - i);
    }

    public override string ToString() => Name;
}

using ReproductorMusical.Theme;

namespace ReproductorMusical.Scenes;

/// <summary>
/// Datos compartidos con todas las escenas: tamaño del lienzo y configuración elegida por el usuario.
/// Contrato compartido: no cambiar sin acuerdo del grupo (docs/PLAN.md §3.1).
/// </summary>
public sealed class SceneContext
{
    public int Width { get; }
    public int Height { get; }

    /// <summary>Colores elegidos por el usuario.</summary>
    public Palette Palette { get; set; }

    /// <summary>Multiplicador de reacción al audio (1 = normal).</summary>
    public float Sensitivity { get; set; } = 1f;

    public Random Random { get; } = new();

    public SceneContext(int width, int height, Palette palette)
    {
        Width = width;
        Height = height;
        Palette = palette;
    }
}

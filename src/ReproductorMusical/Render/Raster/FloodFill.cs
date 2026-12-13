namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Relleno por inundación (Flood Fill) sobre una máscara.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar de forma ITERATIVA (pila explícita, por líneas de barrido). Nunca recursivo:
/// desborda la pila con figuras grandes.
/// Convención de la máscara (tamaño width × height): 0 = vacío, 1 = borde, 2 = relleno.
/// Desde la semilla, rellenar con 2 todas las celdas 0 conectadas (4-vecindad) sin cruzar los bordes (1).
/// El <see cref="Canvas"/> dibuja el contorno en la máscara, llama a Fill y luego pinta las celdas 1 y 2.
/// </remarks>
public static class FloodFill
{
    public const byte Empty = 0;
    public const byte Border = 1;
    public const byte Filled = 2;

    public static void Fill(byte[] mask, int width, int height, int seedX, int seedY)
    {
        // TODO(E2)
    }
}

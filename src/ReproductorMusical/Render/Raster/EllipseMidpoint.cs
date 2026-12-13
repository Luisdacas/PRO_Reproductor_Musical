namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Elipse con ejes alineados mediante el algoritmo del punto medio.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar.
/// Dos regiones: en la región 1 la pendiente es &lt; 1 (avanza x), en la región 2 es &gt; 1 (avanza y).
/// Calcular un cuadrante y reflejar en los 4: (±x, ±y) alrededor del centro.
/// </remarks>
public static class EllipseMidpoint
{
    public static void Draw(int cx, int cy, int rx, int ry, Action<int, int> plot)
    {
        // TODO(E2)
    }
}

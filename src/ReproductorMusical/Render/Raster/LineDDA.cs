namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Rasterización de líneas con el algoritmo DDA (Digital Differential Analyzer).
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar.
/// Pasos: dx = x1 − x0, dy = y1 − y0; pasos = max(|dx|, |dy|); incremento = (dx/pasos, dy/pasos);
/// avanzar desde (x0, y0) sumando el incremento y llamar plot(redondeo(x), redondeo(y)) en cada paso.
/// Usado por <see cref="Canvas.DrawLine"/> cuando LineMode = DDA.
/// </remarks>
public static class LineDDA
{
    public static void Draw(int x0, int y0, int x1, int y1, Action<int, int> plot)
    {
        // TODO(E2)
    }
}

namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Rasterización de líneas con el algoritmo de Bresenham (solo aritmética entera).
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar para todas las pendientes y direcciones (los 8 octantes).
/// Idea: parámetro de decisión p = 2·dy − dx; en cada paso avanzar en el eje principal y, si p ≥ 0,
/// también en el secundario, actualizando p. Llamar plot(x, y) en cada píxel.
/// Usado por <see cref="Canvas.DrawLine"/> cuando LineMode = Bresenham.
/// </remarks>
public static class LineBresenham
{
    public static void Draw(int x0, int y0, int x1, int y1, Action<int, int> plot)
    {
        // TODO(E2)
    }
}

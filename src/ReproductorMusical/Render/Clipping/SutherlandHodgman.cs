using ReproductorMusical.Geometry;

namespace ReproductorMusical.Render.Clipping;

/// <summary>
/// Recorte de polígonos contra un polígono convexo con el algoritmo de Sutherland-Hodgman.
/// </summary>
/// <remarks>
/// TODO(E2 · AjvDani): implementar. Hoy es un stub que copia el polígono sin recortarlo.
/// Para cada borde del polígono de recorte, recorrer las aristas del polígono actual (S → P):
///  - S dentro, P dentro  → agregar P.
///  - S dentro, P fuera   → agregar la intersección.
///  - S fuera,  P dentro  → agregar la intersección y P.
///  - S fuera,  P fuera   → nada.
/// El resultado de un borde es la entrada del siguiente.
/// </remarks>
public static class SutherlandHodgman
{
    /// <param name="subject">Polígono a recortar.</param>
    /// <param name="clipPolygon">Polígono convexo de recorte, en sentido horario (ver <see cref="ClipRect.ToPolygon"/>).</param>
    /// <param name="output">Se limpia y se llena con el polígono recortado (puede quedar vacío).</param>
    public static void Clip(IReadOnlyList<Vec2> subject, IReadOnlyList<Vec2> clipPolygon, List<Vec2> output)
    {
        output.Clear(); // TODO(E2)
        for (int i = 0; i < subject.Count; i++) output.Add(subject[i]);
    }
}

namespace ReproductorMusical.Scenes;

/// <summary>
/// Lista de escenas disponibles, en el orden en que aparecen en el selector.
/// Agregar una escena = agregar una línea aquí (avisar al grupo: archivo compartido).
/// </summary>
public static class SceneRegistry
{
    public static IReadOnlyList<IScene> CreateAll() => new IScene[]
    {
        new WaveformScene(),   // S1 · Luisdacas
        new SpectrumScene(),   // S2 · Luisdacas
        new ShapesScene(),     // S3 · Luisdacas
        new LinesClipScene(),  // S4 · AjvDani
        new PolygonsScene(),   // S5 · AjvDani
        new CurvesScene(),     // S6 · PauloRamos24
        new WireframeScene(),  // S7 · PauloRamos24
        new LaserColumnsScene(), // S8 · Luisdacas (mejora)
    };
}

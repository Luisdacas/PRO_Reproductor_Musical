using ReproductorMusical.Geometry;

namespace ReproductorMusical.Render.Clipping;

/// <summary>
/// Rectángulo del área de visualización (ventana de recorte). Estructura de datos del esqueleto.
/// Los límites son inclusivos: un píxel (x, y) es visible si XMin ≤ x ≤ XMax y YMin ≤ y ≤ YMax.
/// </summary>
public readonly struct ClipRect
{
    public readonly float XMin, YMin, XMax, YMax;

    public ClipRect(float xMin, float yMin, float xMax, float yMax)
    {
        XMin = xMin;
        YMin = yMin;
        XMax = xMax;
        YMax = yMax;
    }

    public float Width => XMax - XMin;
    public float Height => YMax - YMin;

    /// <summary>Toda la pantalla.</summary>
    public static ClipRect FullScreen(int width, int height) => new(0, 0, width - 1, height - 1);

    /// <summary>Rectángulo centrado que deja un margen; <paramref name="marginFraction"/> = 0 es pantalla completa, 0.4 deja 40 % de margen por lado.</summary>
    public static ClipRect FromMargin(int width, int height, float marginFraction)
    {
        float m = Math.Clamp(marginFraction, 0f, 0.45f);
        float mx = width * m, my = height * m;
        return new ClipRect(mx, my, width - 1 - mx, height - 1 - my);
    }

    public bool Contains(int x, int y) => x >= XMin && x <= XMax && y >= YMin && y <= YMax;

    /// <summary>Esquinas en sentido horario, útil como polígono de recorte para Sutherland-Hodgman.</summary>
    public void ToPolygon(List<Vec2> output)
    {
        output.Clear();
        output.Add(new Vec2(XMin, YMin));
        output.Add(new Vec2(XMax, YMin));
        output.Add(new Vec2(XMax, YMax));
        output.Add(new Vec2(XMin, YMax));
    }
}

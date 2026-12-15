using ReproductorMusical.Geometry;

namespace ReproductorMusical.Render.Clipping;

/// <summary>
/// Recorte de polígonos contra un polígono convexo con el algoritmo de Sutherland-Hodgman.
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> en vez de recortar contra todo el polígono de recorte a la vez, se recorta contra <b>un borde
/// cada vez</b>. Cada borde define una recta que parte el plano en dos lados: "dentro" (donde está el área visible)
/// y "fuera". El polígono que sale de un borde es la entrada del siguiente; después del último borde queda
/// el polígono recortado.</para>
///
/// <para><b>Pasos para un borde A→B:</b> se recorren las aristas del polígono actual, de S (vértice anterior)
/// a P (vértice actual), y según de qué lado queda cada uno:</para>
/// <code>
///   S dentro, P dentro  → agregar P
///   S dentro, P fuera   → agregar la intersección de S→P con el borde   (la arista sale)
///   S fuera,  P dentro  → agregar la intersección y luego P              (la arista entra)
///   S fuera,  P fuera   → no agregar nada
/// </code>
///
/// <para><b>¿De qué lado está un punto?</b> Con el producto cruz d = (B − A) × (P − A). Su signo dice si P queda a un
/// lado u otro de la recta A→B, y su valor es proporcional a la distancia a ella. Con Y hacia abajo (pantalla) y el
/// polígono de recorte en sentido horario, "dentro" es d ≥ 0. Si el polígono viene en sentido contrario, se
/// detecta con el signo de su área y se invierte el signo de d.</para>
///
/// <para><b>Intersección:</b> como d es proporcional a la distancia al borde, el punto donde S→P cruza el borde está
/// en la fracción t = dS / (dS − dP) del camino de S a P: I = S + (P − S)·t.</para>
///
/// <para><b>Entradas:</b> el polígono a recortar (convexo o cóncavo) y el polígono de recorte (debe ser
/// <b>convexo</b>, por ejemplo el rectángulo del área visible con <see cref="ClipRect.ToPolygon"/>).
/// <b>Salida:</b> la lista de vértices del polígono recortado; queda vacía si nada está dentro.</para>
///
/// <para><b>Limitación conocida:</b> si el polígono a recortar es cóncavo y el recorte lo parte en varios pedazos, el
/// resultado sigue siendo <i>un solo</i> polígono: los pedazos quedan unidos por aristas que van y vuelven sobre el
/// borde de recorte. En pantalla esas aristas caen justo sobre el borde del área visible.</para>
///
/// <para><b>Se usa en:</b> <c>Canvas.DrawPolygon</c> y <c>Canvas.FillPolygon</c> (escena S5 · Polígonos y las
/// barras de S2), contra el rectángulo de <c>Canvas.Clip</c>; y directamente en S5, contra un hexágono que gira.</para>
/// </remarks>
public static class SutherlandHodgman
{
    // Dos listas de trabajo que se alternan: la salida de un borde es la entrada del siguiente.
    // Se reutilizan en cada llamada para no crear listas nuevas en cada cuadro.
    private static readonly List<Vec2> _bufferA = new();
    private static readonly List<Vec2> _bufferB = new();

    /// <param name="subject">Polígono a recortar.</param>
    /// <param name="clipPolygon">Polígono convexo de recorte, en sentido horario (ver <see cref="ClipRect.ToPolygon"/>); también acepta antihorario.</param>
    /// <param name="output">Se limpia y se llena con el polígono recortado (puede quedar vacío).</param>
    public static void Clip(IReadOnlyList<Vec2> subject, IReadOnlyList<Vec2> clipPolygon, List<Vec2> output)
    {
        // Copiar el polígono antes de limpiar la salida (así funciona aunque subject y output sean la misma lista).
        List<Vec2> input = _bufferA;
        List<Vec2> result = _bufferB;
        input.Clear();
        for (int i = 0; i < subject.Count; i++) input.Add(subject[i]);
        output.Clear();

        int clipCount = clipPolygon.Count;
        if (input.Count == 0 || clipCount < 3) return;   // sin polígono o sin área de recorte: no queda nada

        // Orientación del polígono de recorte: +1 si es horario en pantalla (área con signo positiva), −1 si no.
        float orientation = SignedArea(clipPolygon) >= 0f ? 1f : -1f;

        // Recortar contra cada borde A→B del polígono de recorte.
        for (int e = 0; e < clipCount && input.Count > 0; e++)
        {
            Vec2 a = clipPolygon[e];
            Vec2 b = clipPolygon[(e + 1) % clipCount];
            result.Clear();

            // S empieza en el último vértice, para que la primera arista sea la que cierra el polígono (último → primero).
            Vec2 s = input[input.Count - 1];
            float ds = orientation * Side(a, b, s);

            for (int i = 0; i < input.Count; i++)
            {
                Vec2 p = input[i];
                float dp = orientation * Side(a, b, p);
                bool sInside = ds >= 0f;
                bool pInside = dp >= 0f;

                if (pInside)
                {
                    if (!sInside) result.Add(Intersect(s, p, ds, dp));   // la arista entra: intersección
                    result.Add(p);                                       // y P, que está dentro
                }
                else if (sInside)
                {
                    result.Add(Intersect(s, p, ds, dp));                 // la arista sale: solo la intersección
                }
                // Los dos fuera: no se agrega nada.

                s = p;
                ds = dp;
            }

            // La salida de este borde es la entrada del siguiente.
            (input, result) = (result, input);
        }

        output.AddRange(input);
    }

    /// <summary>Producto cruz (B − A) × (P − A): su signo dice de qué lado de la recta A→B está P.</summary>
    private static float Side(Vec2 a, Vec2 b, Vec2 p) =>
        (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

    /// <summary>Punto donde la arista S→P cruza el borde: t = dS / (dS − dP), I = S + (P − S)·t.</summary>
    private static Vec2 Intersect(Vec2 s, Vec2 p, float ds, float dp)
    {
        float t = ds / (ds - dp);   // dS y dP tienen signos distintos, así que nunca se divide entre 0
        return Vec2.Lerp(s, p, t);
    }

    /// <summary>Área con signo (fórmula del cordón de zapato): positiva si el polígono es horario en pantalla (Y hacia abajo).</summary>
    private static float SignedArea(IReadOnlyList<Vec2> polygon)
    {
        float sum = 0f;
        for (int i = 0; i < polygon.Count; i++)
        {
            Vec2 a = polygon[i];
            Vec2 b = polygon[(i + 1) % polygon.Count];
            sum += a.X * b.Y - b.X * a.Y;
        }
        return sum * 0.5f;
    }
}

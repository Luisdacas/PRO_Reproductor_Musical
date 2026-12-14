namespace ReproductorMusical.Render.Raster;

/// <summary>
/// Relleno por inundación (Flood Fill) sobre una máscara, iterativo y por líneas de barrido.
/// </summary>
/// <remarks>
/// <para><b>Idea:</b> desde un píxel semilla dentro de la figura, "inundar" todos los píxeles vacíos conectados a él
/// sin cruzar el contorno. Se trabaja sobre una <b>máscara</b> (un <c>byte</c> por píxel) y no sobre el framebuffer,
/// para no confundir el contorno con otros dibujos o con el brillo que ya hay en pantalla.</para>
/// <para>Convención de la máscara (tamaño width × height, fila por fila): 0 = vacío, 1 = borde, 2 = relleno.</para>
/// <para><b>¿Por qué iterativo y por líneas de barrido?</b> La versión recursiva (rellenar un píxel y llamarse a sí
/// misma en los 4 vecinos) hace una llamada por píxel: con una figura grande son cientos de miles de llamadas
/// anidadas y el programa se cae por desbordamiento de pila. Aquí se usa una <b>pila explícita</b> (una lista propia)
/// y, en vez de apilar píxeles sueltos, se rellenan <b>tramos horizontales</b> completos de una vez.</para>
/// <para><b>Pasos:</b></para>
/// <list type="number">
///   <item>Apilar la semilla.</item>
///   <item>Sacar un punto de la pila. Si ya no está vacío, ignorarlo.</item>
///   <item>Desde ese punto, avanzar a la izquierda y a la derecha mientras las celdas estén vacías: eso da el tramo
///         [xIzq, xDer] de la fila. Marcar todo el tramo como relleno.</item>
///   <item>Recorrer la fila de arriba y la de abajo entre xIzq y xDer: por cada grupo seguido de celdas vacías,
///         apilar una sola semilla (la primera del grupo).</item>
///   <item>Repetir desde el paso 2 hasta que la pila quede vacía.</item>
/// </list>
/// <para>La conexión es de 4 vecinos (arriba, abajo, izquierda, derecha). Así el relleno no se escapa por las
/// "esquinas" de una línea diagonal, cuyos píxeles solo se tocan en diagonal.</para>
/// <para><b>Entradas:</b> la máscara con el contorno ya dibujado (celdas en 1), su ancho y alto, y la semilla.
/// <b>Salida:</b> la máscara con las celdas alcanzadas en 2.</para>
/// <para><b>Se usa en:</b> <see cref="Canvas.FillPolygon"/> y <see cref="Canvas.FillCircle"/>
/// (escenas S2 Espectro y S5 Polígonos).</para>
/// </remarks>
public static class FloodFill
{
    public const byte Empty = 0;
    public const byte Border = 1;
    public const byte Filled = 2;

    // Pila explícita reutilizada entre llamadas (no se crea una nueva en cada cuadro).
    // Guarda índices de celda: i = y·width + x. Solo se usa desde el hilo de dibujo.
    private static readonly Stack<int> _stack = new();

    public static void Fill(byte[] mask, int width, int height, int seedX, int seedY)
    {
        if ((uint)seedX >= (uint)width || (uint)seedY >= (uint)height) return;   // semilla fuera de la máscara
        if (mask[seedY * width + seedX] != Empty) return;                       // semilla sobre el borde o ya rellena

        _stack.Clear();
        _stack.Push(seedY * width + seedX);

        while (_stack.Count > 0)
        {
            int index = _stack.Pop();
            if (mask[index] != Empty) continue;   // otro tramo ya lo rellenó

            int y = index / width;
            int x = index - y * width;
            int row = y * width;

            // Paso 3: extender el tramo a la izquierda y a la derecha hasta topar con un borde.
            int left = x;
            while (left > 0 && mask[row + left - 1] == Empty) left--;
            int right = x;
            while (right < width - 1 && mask[row + right + 1] == Empty) right++;

            for (int i = left; i <= right; i++) mask[row + i] = Filled;

            // Paso 4: buscar tramos vacíos en la fila de arriba y en la de abajo.
            if (y > 0) PushSpans(mask, row - width, left, right);
            if (y < height - 1) PushSpans(mask, row + width, left, right);
        }
    }

    /// <summary>Apila una semilla por cada grupo seguido de celdas vacías de la fila, entre left y right.</summary>
    private static void PushSpans(byte[] mask, int row, int left, int right)
    {
        bool inSpan = false;
        for (int x = left; x <= right; x++)
        {
            if (mask[row + x] == Empty)
            {
                if (!inSpan)
                {
                    _stack.Push(row + x);   // primera celda vacía del grupo
                    inSpan = true;
                }
            }
            else
            {
                inSpan = false;             // un borde o relleno corta el grupo
            }
        }
    }
}

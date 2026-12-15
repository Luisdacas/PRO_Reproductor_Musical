namespace ReproductorMusical.Render;

/// <summary>
/// Post-proceso de brillo (glow): hace que las zonas brillantes "irradien" luz, como un láser o un neón.
/// </summary>
/// <remarks>
/// Pasos:
///  1. Reduce la imagen a media resolución quedándose solo con lo brillante (así el fondo no se ilumina y hay
///     4 veces menos píxeles que procesar).
///  2. Desenfoca con un filtro de caja separable: primero por filas y luego por columnas, dos veces. Cada píxel
///     pasa a ser el promedio de sus vecinos, y se calcula con una suma acumulada: al avanzar se suma el vecino
///     que entra y se resta el que sale.
///  3. Suma ese desenfoque, multiplicado por la intensidad, a los píxeles oscuros de la imagen original (con tope
///     en 255): queda un halo alrededor de las figuras y ellas conservan el color de la paleta.
/// Entrada: el FrameBuffer ya dibujado y la intensidad. Salida: el mismo FrameBuffer con brillo.
/// Se usa en todas las escenas.
/// </remarks>
public sealed class Glow
{
    private const int Threshold = 70; // canal más fuerte mínimo para que un píxel brille
    private const int Radius = 3;     // vecinos a cada lado en el desenfoque (a media resolución)
    private const int Passes = 2;     // dos pasadas dan un desenfoque más suave
    private const float Gain = 0.8f;  // fuerza del brillo con intensidad 1

    // Imagen reducida, un color (0xRRGGBB) por píxel. Se crean una vez y se reutilizan.
    private uint[] _small = Array.Empty<uint>();
    private uint[] _temp = Array.Empty<uint>();
    private int _width, _height;

    /// <param name="intensity">0 = sin efecto, 1 = normal, 2 = muy intenso.</param>
    public void Apply(FrameBuffer buffer, float intensity)
    {
        if (intensity <= 0f) return;
        Prepare(buffer);

        Extract(buffer);
        for (int pass = 0; pass < Passes; pass++)
        {
            // Filas: de _small a _temp. Columnas: de _temp a _small.
            Parallel.For(0, _height, y => BlurLine(_small, _temp, y * _width, 1, _width));
            Parallel.For(0, _width, x => BlurLine(_temp, _small, x, _width, _height));
        }
        Add(buffer, (int)(intensity * Gain * 256f));
    }

    private void Prepare(FrameBuffer buffer)
    {
        int width = (buffer.Width + 1) / 2, height = (buffer.Height + 1) / 2;
        if (width == _width && height == _height) return;

        _width = width;
        _height = height;
        _small = new uint[width * height];
        _temp = new uint[width * height];
    }

    /// <summary>Paso 1: de cada bloque de 2×2 toma el píxel más brillante, si supera el umbral.</summary>
    private void Extract(FrameBuffer buffer)
    {
        uint[] pixels = buffer.Pixels;
        Parallel.For(0, _height, y =>
        {
            for (int x = 0; x < _width; x++)
            {
                uint best = 0;
                int bestLight = Threshold;

                for (int dy = 0; dy < 2; dy++)
                {
                    int sy = Math.Min(y * 2 + dy, buffer.Height - 1);
                    for (int dx = 0; dx < 2; dx++)
                    {
                        uint color = pixels[sy * buffer.Width + Math.Min(x * 2 + dx, buffer.Width - 1)];
                        int light = Brightness(color);
                        if (light > bestLight)
                        {
                            bestLight = light;
                            best = color & 0x00FFFFFF;
                        }
                    }
                }
                _small[y * _width + x] = best;
            }
        });
    }

    /// <summary>Luminosidad de un color: su canal más fuerte.</summary>
    private static int Brightness(uint color) =>
        (int)Math.Max((color >> 16) & 0xFF, Math.Max((color >> 8) & 0xFF, color & 0xFF));

    /// <summary>
    /// Paso 2: desenfoque de caja de una fila (step = 1) o una columna (step = ancho) con suma acumulada.
    /// Fuera de la imagen se considera negro.
    /// </summary>
    private static void BlurLine(uint[] source, uint[] target, int start, int step, int length)
    {
        const int Size = 2 * Radius + 1;
        int r = 0, g = 0, b = 0;

        // Suma inicial: los primeros vecinos a la derecha del píxel 0.
        for (int i = 0; i < Radius && i < length; i++)
            Accumulate(source[start + i * step], 1, ref r, ref g, ref b);

        for (int i = 0; i < length; i++)
        {
            int entering = i + Radius, leaving = i - Radius - 1;
            if (entering < length) Accumulate(source[start + entering * step], 1, ref r, ref g, ref b);
            if (leaving >= 0) Accumulate(source[start + leaving * step], -1, ref r, ref g, ref b);

            target[start + i * step] = (uint)(((r / Size) << 16) | ((g / Size) << 8) | (b / Size));
        }
    }

    /// <summary>Suma (sign = 1) o resta (sign = −1) los canales de un color.</summary>
    private static void Accumulate(uint color, int sign, ref int r, ref int g, ref int b)
    {
        r += sign * (int)((color >> 16) & 0xFF);
        g += sign * (int)((color >> 8) & 0xFF);
        b += sign * (int)(color & 0xFF);
    }

    /// <summary>Paso 3: mezcla aditiva del desenfoque sobre la imagen. gain está multiplicada por 256.</summary>
    private void Add(FrameBuffer buffer, int gain)
    {
        uint[] pixels = buffer.Pixels;
        Parallel.For(0, buffer.Height, y =>
        {
            int row = y * buffer.Width;
            int smallRow = (y / 2) * _width;
            for (int x = 0; x < buffer.Width; x++)
            {
                uint light = _small[smallRow + x / 2];
                if (light == 0) continue;

                // Los píxeles que ya brillan se dejan igual: si se les sumara luz, se volverían blancos.
                uint color = pixels[row + x];
                if (Brightness(color) > Threshold) continue;

                int r =(int)((color >> 16) & 0xFF) + (((int)((light >> 16) & 0xFF) * gain) >> 8);
                int g = (int)((color >> 8) & 0xFF) + (((int)((light >> 8) & 0xFF) * gain) >> 8);
                int b = (int)(color & 0xFF) + (((int)(light & 0xFF) * gain) >> 8);

                pixels[row + x] = 0xFF000000
                    | ((uint)Math.Min(r, 255) << 16) | ((uint)Math.Min(g, 255) << 8) | (uint)Math.Min(b, 255);
            }
        });
    }
}

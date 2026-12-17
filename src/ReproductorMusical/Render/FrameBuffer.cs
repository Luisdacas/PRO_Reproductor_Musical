using System.Drawing.Imaging;

namespace ReproductorMusical.Render;

/// <summary>
/// Lienzo propio: un arreglo de píxeles ARGB (0xAARRGGBB) donde escriben todos los algoritmos de dibujo.
/// Al final de cada cuadro se copia a un <see cref="Bitmap"/> solo para mostrarlo en la ventana.
/// (Infraestructura del esqueleto; no es un algoritmo evaluado.)
/// </summary>
public sealed class FrameBuffer
{
    public int Width { get; }
    public int Height { get; }

    /// <summary>Píxeles fila por fila: el píxel (x, y) está en Pixels[y * Width + x].</summary>
    public uint[] Pixels { get; }

    public FrameBuffer(int width, int height)
    {
        Width = width;
        Height = height;
        Pixels = new uint[width * height];
    }

    public void Clear(uint color) => Array.Fill(Pixels, color);

    /// <summary>Escribe un píxel reemplazando el anterior. Ignora coordenadas fuera del buffer.</summary>
    public void SetPixel(int x, int y, uint color)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return;
        Pixels[y * Width + x] = color | 0xFF000000;
    }

    /// <summary>
    /// Suma el color al píxel existente (mezcla aditiva, canal por canal, con tope en 255).
    /// Donde se cruzan varias líneas el color se vuelve más brillante: es el "look" de láser/neón.
    /// </summary>
    public void AddPixel(int x, int y, uint color, float intensity = 1f)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return;
        int i = y * Width + x;
        uint dst = Pixels[i];

        int r = (int)((dst >> 16) & 0xFF) + (int)(((color >> 16) & 0xFF) * intensity);
        int g = (int)((dst >> 8) & 0xFF) + (int)(((color >> 8) & 0xFF) * intensity);
        int b = (int)(dst & 0xFF) + (int)((color & 0xFF) * intensity);

        if (r > 255) r = 255;
        if (g > 255) g = 255;
        if (b > 255) b = 255;

        Pixels[i] = 0xFF000000 | ((uint)r << 16) | ((uint)g << 8) | (uint)b;
    }

    /// <summary>Lee un píxel. Fuera del buffer devuelve 0 (transparente).</summary>
    public uint GetPixel(int x, int y)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return 0;
        return Pixels[y * Width + x];
    }

    /// <summary>Copia los píxeles a un Bitmap de 32 bits del mismo tamaño (LockBits + copia de memoria por filas).</summary>
    public unsafe void CopyTo(Bitmap bitmap)
    {
        if (bitmap.Width != Width || bitmap.Height != Height)
            throw new ArgumentException("El Bitmap debe tener el mismo tamaño que el FrameBuffer.", nameof(bitmap));

        var rect = new Rectangle(0, 0, Width, Height);
        // Con alfa premultiplicado (PArgb) los bytes son los mismos, porque nuestros píxeles son siempre opacos,
        // y Windows muestra la imagen más rápido.
        PixelFormat format = bitmap.PixelFormat == PixelFormat.Format32bppPArgb
            ? PixelFormat.Format32bppPArgb : PixelFormat.Format32bppArgb;
        BitmapData data = bitmap.LockBits(rect, ImageLockMode.WriteOnly, format);
        try
        {
            long rowBytes = Width * 4L;
            fixed (uint* src = Pixels)
            {
                for (int y = 0; y < Height; y++)
                {
                    byte* dst = (byte*)data.Scan0 + (long)y * data.Stride;
                    Buffer.MemoryCopy(src + (long)y * Width, dst, rowBytes, rowBytes);
                }
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }
}

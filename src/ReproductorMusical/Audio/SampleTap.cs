using NAudio.Wave;

namespace ReproductorMusical.Audio;

/// <summary>
/// "Grifo" de muestras: se coloca entre el archivo y la salida de audio. Deja pasar el sonido sin cambiarlo y guarda
/// una copia mono de las últimas muestras en un buffer circular para que el <see cref="AudioAnalyzer"/> las lea.
/// </summary>
/// <remarks>
/// Buffer circular: un arreglo fijo y un índice de escritura que, al llegar al final, vuelve a 0. Así las muestras
/// nuevas pisan a las más viejas y no hace falta crear memoria mientras suena la música.
/// Read se llama desde el hilo de audio de NAudio y CopyLatest desde el hilo de la interfaz, por eso se usa lock.
/// </remarks>
public sealed class SampleTap : ISampleProvider
{
    private const int Capacity = 4096;

    private readonly ISampleProvider _source;
    private readonly float[] _ring = new float[Capacity];
    private readonly object _lock = new();
    private int _writeIndex; // posición donde se escribirá la próxima muestra
    private volatile bool _reachedEnd;

    public SampleTap(ISampleProvider source)
    {
        _source = source;
    }

    public WaveFormat WaveFormat => _source.WaveFormat;

    /// <summary>true cuando el archivo ya no tiene más muestras (la canción terminó).</summary>
    public bool ReachedEnd => _reachedEnd;

    public int Read(float[] buffer, int offset, int count)
    {
        int read = _source.Read(buffer, offset, count);
        if (read == 0 && count > 0) _reachedEnd = true;

        // Las muestras vienen intercaladas (izq, der, izq, der…): se promedian los canales para obtener mono.
        int channels = WaveFormat.Channels;
        lock (_lock)
        {
            for (int i = 0; i + channels <= read; i += channels)
            {
                float sum = 0f;
                for (int c = 0; c < channels; c++) sum += buffer[offset + i + c];

                _ring[_writeIndex] = sum / channels;
                _writeIndex = (_writeIndex + 1) % Capacity;
            }
        }
        return read;
    }

    /// <summary>
    /// Copia en <paramref name="destination"/> las últimas destination.Length muestras mono, de la más vieja a la
    /// más nueva. Si se piden más de las que caben en el buffer, el principio queda en cero.
    /// </summary>
    public void CopyLatest(float[] destination)
    {
        int count = Math.Min(destination.Length, Capacity);
        int first = destination.Length - count;
        Array.Clear(destination, 0, first);

        lock (_lock)
        {
            int start = (_writeIndex - count + Capacity) % Capacity;
            for (int i = 0; i < count; i++)
                destination[first + i] = _ring[(start + i) % Capacity];
        }
    }

    /// <summary>Borra el buffer (al detener o saltar a otra parte de la canción).</summary>
    public void Reset()
    {
        lock (_lock)
        {
            Array.Clear(_ring);
            _writeIndex = 0;
        }
        _reachedEnd = false;
    }
}

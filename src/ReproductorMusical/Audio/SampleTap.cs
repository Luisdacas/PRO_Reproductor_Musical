using NAudio.Wave;

namespace ReproductorMusical.Audio;

/// <summary>
/// "Grifo" de muestras: se coloca entre el archivo y la salida de audio. Deja pasar el sonido sin cambiarlo y guarda
/// una copia mono de las últimas muestras en un buffer circular para que el <see cref="AudioAnalyzer"/> las lea.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar el buffer circular.
/// Ojo: Read se llama desde el hilo de audio de NAudio y CopyLatest desde el hilo de la interfaz → proteger con lock.
/// </remarks>
public sealed class SampleTap : ISampleProvider
{
    private readonly ISampleProvider _source;

    public SampleTap(ISampleProvider source)
    {
        _source = source;
    }

    public WaveFormat WaveFormat => _source.WaveFormat;

    public int Read(float[] buffer, int offset, int count)
    {
        int read = _source.Read(buffer, offset, count);
        // TODO(E1): mezclar los canales a mono y copiar las muestras al buffer circular.
        return read;
    }

    /// <summary>Copia en <paramref name="destination"/> las últimas destination.Length muestras mono.</summary>
    public void CopyLatest(float[] destination)
    {
        Array.Clear(destination); // TODO(E1)
    }
}

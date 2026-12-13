namespace ReproductorMusical.Audio;

/// <summary>
/// Reproductor de MP3/WAV con NAudio: cargar, reproducir, pausar, detener, volumen y posición.
/// </summary>
/// <remarks>
/// TODO(E1 · Luisdacas): implementar con <c>NAudio.Wave.AudioFileReader</c> (lee MP3 y WAV, y tiene Volume)
/// y <c>NAudio.Wave.WaveOutEvent</c>. Envolver el lector en un <see cref="SampleTap"/> antes de pasarlo a la salida,
/// para que el analizador reciba las muestras. Liberar los recursos en Stop/Load/Dispose.
/// </remarks>
public sealed class AudioPlayer : IDisposable
{
    /// <summary>Grifo de muestras del archivo actual (null si no hay archivo cargado).</summary>
    public SampleTap? Tap { get; private set; }

    public bool IsLoaded => false;          // TODO(E1)
    public bool IsPlaying => false;         // TODO(E1)
    public string? FileName => null;        // TODO(E1)
    public TimeSpan Position { get => TimeSpan.Zero; set { } } // TODO(E1)
    public TimeSpan Duration => TimeSpan.Zero;                 // TODO(E1)

    /// <summary>Volumen [0, 1].</summary>
    public float Volume { get; set; } = 0.8f; // TODO(E1): aplicarlo al lector de audio

    /// <summary>Carga un archivo .mp3 o .wav (detiene el anterior).</summary>
    public void Load(string path)
    {
        // TODO(E1)
    }

    public void Play()
    {
        // TODO(E1)
    }

    public void Pause()
    {
        // TODO(E1)
    }

    /// <summary>Detiene y vuelve al inicio.</summary>
    public void Stop()
    {
        // TODO(E1)
    }

    public void Dispose()
    {
        // TODO(E1): liberar la salida y el lector.
    }
}

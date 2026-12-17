using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace ReproductorMusical.Audio;

/// <summary>
/// Reproductor de MP3/WAV con NAudio: cargar, reproducir, pausar, detener, volumen y posición.
/// </summary>
/// <remarks>
/// Cadena de audio: archivo (<c>AudioFileReader</c>) → <see cref="SampleTap"/> → volumen → altavoces (<c>WaveOutEvent</c>).
/// El grifo va ANTES del volumen: así las visualizaciones no cambian al subir o bajar el volumen.
/// </remarks>
public sealed class AudioPlayer : IDisposable
{
    // Poca latencia para que las visualizaciones vayan sincronizadas con lo que se oye, repartida en bloques cortos
    // (25 ms) para que el grifo se actualice seguido y el análisis no se salte golpes.
    private const int LatencyMs = 100;
    private const int BufferCount = 4;

    private AudioFileReader? _reader;
    private VolumeSampleProvider? _volumeProvider;
    private WaveOutEvent? _output; // se crea al reproducir y se libera al detener
    private float _volume = 0.8f;

    /// <summary>Grifo de muestras del archivo actual (null si no hay archivo cargado).</summary>
    public SampleTap? Tap { get; private set; }

    public bool IsLoaded => _reader != null;
    public bool IsPlaying => _output?.PlaybackState == PlaybackState.Playing;
    public string? FileName { get; private set; }
    public TimeSpan Duration => _reader?.TotalTime ?? TimeSpan.Zero;

    /// <summary>Tiempo actual de la canción. Asignarlo salta a ese punto.</summary>
    public TimeSpan Position
    {
        get
        {
            if (_reader == null) return TimeSpan.Zero;
            TimeSpan current = _reader.CurrentTime;
            return current < Duration ? current : Duration;
        }
        set
        {
            if (_reader == null) return;
            if (value < TimeSpan.Zero) value = TimeSpan.Zero;
            if (value > Duration) value = Duration;
            _reader.CurrentTime = value;
            Tap?.Reset();
        }
    }

    /// <summary>Volumen [0, 1].</summary>
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0f, 1f);
            if (_volumeProvider != null) _volumeProvider.Volume = _volume;
        }
    }

    /// <summary>Carga un archivo .mp3 o .wav (detiene el anterior). Lanza una excepción si no se puede leer.</summary>
    public void Load(string path)
    {
        // Se abre primero el nuevo: si el archivo está dañado, el anterior sigue cargado.
        var reader = new AudioFileReader(path);

        Release();
        _reader = reader;
        Tap = new SampleTap(reader);
        _volumeProvider = new VolumeSampleProvider(Tap) { Volume = _volume };
        FileName = Path.GetFileName(path);
    }

    /// <summary>Reproduce o continúa. Si la canción había terminado, empieza de nuevo.</summary>
    public void Play()
    {
        if (_volumeProvider == null || IsPlaying) return;

        if (Tap!.ReachedEnd)
        {
            CloseOutput();
            Position = TimeSpan.Zero;
        }

        if (_output == null)
        {
            _output = new WaveOutEvent { DesiredLatency = LatencyMs, NumberOfBuffers = BufferCount };
            _output.Init(_volumeProvider);
        }
        _output.Play();
    }

    public void Pause()
    {
        if (IsPlaying) _output!.Pause();
    }

    /// <summary>Detiene y vuelve al inicio.</summary>
    public void Stop()
    {
        CloseOutput();
        Position = TimeSpan.Zero;
    }

    /// <summary>Detiene y descarga el archivo actual (por ejemplo, al quitarlo de la lista).</summary>
    public void Unload() => Release();

    public void Dispose() => Release();

    private void CloseOutput()
    {
        _output?.Dispose();
        _output = null;
    }

    private void Release()
    {
        CloseOutput();
        _reader?.Dispose();
        _reader = null;
        _volumeProvider = null;
        Tap = null;
        FileName = null;
    }
}

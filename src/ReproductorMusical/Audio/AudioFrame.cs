namespace ReproductorMusical.Audio;

/// <summary>
/// Foto del audio en un instante: lo que el <see cref="AudioAnalyzer"/> entrega a las escenas en cada cuadro.
/// Todos los valores están normalizados para que las escenas no tengan que preocuparse por escalas.
/// (Estructura de datos del esqueleto; el cálculo de los valores lo hace E1 en AudioAnalyzer.)
/// </summary>
public sealed class AudioFrame
{
    public const int WaveformSize = 1024;
    public const int SpectrumSize = 512;
    public const int BandCount = 32;

    /// <summary>Últimas 1024 muestras mono, rango [-1, 1].</summary>
    public float[] Waveform { get; }

    /// <summary>512 magnitudes de la FFT, normalizadas [0, 1] (índice bajo = graves).</summary>
    public float[] Spectrum { get; }

    /// <summary>32 bandas de frecuencia en escala logarítmica, suavizadas [0, 1].</summary>
    public float[] Bands { get; }

    /// <summary>Amplitud/intensidad global (RMS) [0, 1].</summary>
    public float Rms { get; }

    public float Bass { get; }
    public float Mid { get; }
    public float Treble { get; }

    /// <summary>true solo en el cuadro en que se detecta un golpe (bombo).</summary>
    public bool IsBeat { get; }

    /// <summary>1 en el golpe y decae hasta 0: útil para "latidos".</summary>
    public float BeatPulse { get; }

    /// <summary>Segundos de reproducción.</summary>
    public double Time { get; }

    public AudioFrame(float[] waveform, float[] spectrum, float[] bands,
                      float rms, float bass, float mid, float treble,
                      bool isBeat, float beatPulse, double time)
    {
        Waveform = waveform;
        Spectrum = spectrum;
        Bands = bands;
        Rms = rms;
        Bass = bass;
        Mid = mid;
        Treble = treble;
        IsBeat = isBeat;
        BeatPulse = beatPulse;
        Time = time;
    }

    /// <summary>Todo en cero: se usa cuando no hay música. Las escenas deben funcionar con esto sin errores.</summary>
    public static AudioFrame Silent { get; } = new(
        new float[WaveformSize], new float[SpectrumSize], new float[BandCount],
        0f, 0f, 0f, 0f, false, 0f, 0d);
}

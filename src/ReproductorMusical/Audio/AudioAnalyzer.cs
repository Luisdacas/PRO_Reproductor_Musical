using System.Diagnostics;
using NAudio.Dsp;

namespace ReproductorMusical.Audio;

/// <summary>
/// Analiza las últimas muestras del <see cref="AudioPlayer"/> y produce un <see cref="AudioFrame"/> por cuadro:
/// amplitud (RMS), espectro (FFT), bandas, graves/medios/agudos y golpes.
/// </summary>
/// <remarks>
/// Pasos en cada cuadro:
///  1. Toma las últimas 1024 muestras (la forma de onda).
///  2. Calcula el RMS = raíz del promedio de muestra² (la intensidad).
///  3. Multiplica por la ventana de Hann y aplica la FFT: obtiene 512 magnitudes, una por cada frecuencia.
///  4. Agrupa esas magnitudes en 32 bandas logarítmicas (pocas frecuencias en los graves, muchas en los agudos,
///     parecido a como oye el oído).
///  5. Auto-ganancia (dividir para el máximo reciente) y suavizado (sube rápido, baja lento).
/// Entrada: las muestras del reproductor. Salida: un AudioFrame con todos los valores en [0, 1].
/// </remarks>
public sealed class AudioAnalyzer
{
    private const int FftSize = AudioFrame.WaveformSize; // 1024 = 2^10
    private const int FftPower = 10;

    private const float MinFrequency = 40f;
    private const float MaxFrequency = 16000f;
    private const float BassLimit = 250f;    // graves: menos de 250 Hz
    private const float TrebleLimit = 4000f; // agudos: desde 4000 Hz
    private const float KickLimit = 150f;    // el bombo está por debajo de 150 Hz

    // Máximos mínimos de la auto-ganancia: evitan que el silencio o el ruido se amplifiquen hasta 1.
    private const float MinSpectrumPeak = 0.02f;
    private const float MinRmsPeak = 0.05f;
    private const float PeakMemory = 5f; // segundos que tarda en "olvidar" un máximo

    private const float RiseTime = 0.02f; // suavizado al subir (segundos)
    private const float FallTime = 0.15f; // suavizado al bajar (segundos)

    private readonly AudioPlayer _player;
    private readonly BeatDetector _beatDetector = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    // Arreglos reutilizados en cada cuadro.
    private readonly Complex[] _fft = new Complex[FftSize];
    private readonly float[] _window = new float[FftSize];
    private readonly float[] _magnitudes = new float[AudioFrame.SpectrumSize];
    private readonly float[] _bands = new float[AudioFrame.BandCount];
    private readonly int[] _bandStart = new int[AudioFrame.BandCount];
    private readonly int[] _bandEnd = new int[AudioFrame.BandCount];

    private int _sampleRate;
    private float _spectrumPeak = MinSpectrumPeak;
    private float _rmsPeak = MinRmsPeak;
    private float _rms, _bass, _mid, _treble;
    private double _lastTime;

    public AudioAnalyzer(AudioPlayer player)
    {
        _player = player;

        // Ventana de Hann: lleva suavemente a cero los extremos del bloque para que la FFT no invente frecuencias.
        for (int i = 0; i < FftSize; i++)
            _window[i] = (float)(0.5 * (1 - Math.Cos(2 * Math.PI * i / (FftSize - 1))));
    }

    public AudioFrame GetFrame()
    {
        double now = _clock.Elapsed.TotalSeconds;
        float dt = (float)Math.Min(now - _lastTime, 0.1);
        _lastTime = now;

        SampleTap? tap = _player.Tap;
        if (tap == null || !_player.IsPlaying)
        {
            ResetLevels();
            return AudioFrame.Silent;
        }

        if (tap.WaveFormat.SampleRate != _sampleRate) ComputeBandLimits(tap.WaveFormat.SampleRate);

        // Estos dos arreglos sí son nuevos: se entregan dentro del AudioFrame.
        var waveform = new float[AudioFrame.WaveformSize];
        var spectrum = new float[AudioFrame.SpectrumSize];
        tap.CopyLatest(waveform);

        float rms = ComputeRms(waveform);
        ComputeMagnitudes(waveform);
        float kickEnergy = ComputeKickEnergy();

        // Auto-ganancia: el máximo reciente vale 1, así una canción suave también se ve.
        float forget = MathF.Exp(-dt / PeakMemory);
        float loudest = 0f;
        foreach (float m in _magnitudes) loudest = Math.Max(loudest, m);
        _spectrumPeak = Math.Max(MinSpectrumPeak, Math.Max(loudest, _spectrumPeak * forget));
        _rmsPeak = Math.Max(MinRmsPeak, Math.Max(rms, _rmsPeak * forget));

        // La raíz cuadrada levanta los valores pequeños (los agudos suelen ser mucho más débiles que los graves).
        for (int i = 0; i < spectrum.Length; i++)
            spectrum[i] = MathF.Sqrt(_magnitudes[i] / _spectrumPeak);

        UpdateBands(spectrum, dt);
        _rms = Smooth(_rms, rms / _rmsPeak, dt);

        _beatDetector.Update(kickEnergy, dt);

        return new AudioFrame(
            waveform, spectrum, (float[])_bands.Clone(),
            _rms, _bass, _mid, _treble,
            _beatDetector.IsBeat, _beatDetector.Pulse,
            _player.Position.TotalSeconds);
    }

    private static float ComputeRms(float[] samples)
    {
        float sum = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            samples[i] = Math.Clamp(samples[i], -1f, 1f); // algunos MP3 se pasan un poco de 1
            sum += samples[i] * samples[i];
        }
        return MathF.Sqrt(sum / samples.Length);
    }

    private void ComputeMagnitudes(float[] waveform)
    {
        for (int i = 0; i < FftSize; i++)
        {
            _fft[i].X = waveform[i] * _window[i]; // parte real
            _fft[i].Y = 0f;                       // parte imaginaria
        }

        FastFourierTransform.FFT(true, FftPower, _fft);

        // Magnitud de cada número complejo. El ×4 compensa la escala de la FFT y de la ventana:
        // un tono puro a máximo volumen da aproximadamente 1.
        for (int i = 0; i < _magnitudes.Length; i++)
            _magnitudes[i] = 4f * MathF.Sqrt(_fft[i].X * _fft[i].X + _fft[i].Y * _fft[i].Y);
    }

    /// <summary>Energía de las frecuencias del bombo, sin auto-ganancia: es lo que compara el detector de golpes.</summary>
    private float ComputeKickEnergy()
    {
        int last = Math.Max(1, (int)(KickLimit * FftSize / _sampleRate));
        float energy = 0f;
        for (int i = 1; i <= last; i++) energy += _magnitudes[i] * _magnitudes[i];
        return energy;
    }

    /// <summary>Decide qué posiciones del espectro forman cada banda (depende de la frecuencia de muestreo).</summary>
    private void ComputeBandLimits(int sampleRate)
    {
        _sampleRate = sampleRate;
        float hzPerBin = (float)sampleRate / FftSize;
        float max = Math.Min(MaxFrequency, sampleRate / 2f);

        int start = 1; // la posición 0 es la componente continua, no es sonido
        for (int b = 0; b < AudioFrame.BandCount; b++)
        {
            // Escala logarítmica: cada banda termina en una frecuencia proporcionalmente mayor que la anterior.
            float upper = MinFrequency * MathF.Pow(max / MinFrequency, (b + 1f) / AudioFrame.BandCount);
            int end = Math.Max(start + 1, (int)(upper / hzPerBin)); // al menos una posición por banda

            _bandStart[b] = Math.Min(start, AudioFrame.SpectrumSize - 1);
            _bandEnd[b] = Math.Min(end, AudioFrame.SpectrumSize);
            start = end;
        }
    }

    private void UpdateBands(float[] spectrum, float dt)
    {
        float hzPerBin = (float)_sampleRate / FftSize;
        float bass = 0f, mid = 0f, treble = 0f;
        int bassCount = 0, midCount = 0, trebleCount = 0;

        for (int b = 0; b < AudioFrame.BandCount; b++)
        {
            // Se toma el valor más alto de la banda: con el promedio, las bandas anchas (agudos) casi no se verían.
            float value = 0f;
            for (int i = _bandStart[b]; i < _bandEnd[b]; i++) value = Math.Max(value, spectrum[i]);
            _bands[b] = Smooth(_bands[b], value, dt);

            float frequency = _bandStart[b] * hzPerBin;
            if (frequency < BassLimit) { bass += _bands[b]; bassCount++; }
            else if (frequency < TrebleLimit) { mid += _bands[b]; midCount++; }
            else { treble += _bands[b]; trebleCount++; }
        }

        // Las bandas ya están suavizadas, así que sus promedios también lo están.
        _bass = bassCount > 0 ? bass / bassCount : 0f;
        _mid = midCount > 0 ? mid / midCount : 0f;
        _treble = trebleCount > 0 ? treble / trebleCount : 0f;
    }

    /// <summary>Acerca el valor actual al nuevo: rápido si sube, lento si baja.</summary>
    private static float Smooth(float current, float target, float dt)
    {
        float time = target > current ? RiseTime : FallTime;
        return current + (target - current) * (1f - MathF.Exp(-dt / time));
    }

    private void ResetLevels()
    {
        Array.Clear(_bands);
        _beatDetector.Reset();
        _rms = _bass = _mid = _treble = 0f;
        _spectrumPeak = MinSpectrumPeak;
        _rmsPeak = MinRmsPeak;
    }
}

namespace ReproductorMusical.Audio;

/// <summary>
/// Detecta golpes (bombo) comparando la energía de graves actual con su promedio reciente.
/// </summary>
/// <remarks>
/// Pasos en cada cuadro:
///  1. Calcula el promedio de la energía de graves del último segundo.
///  2. Hay golpe si la energía actual supera ese promedio por un 40 %, no es casi silencio y ya pasó un tiempo
///     mínimo desde el golpe anterior (para no contar dos veces el mismo).
///  3. Pulse vale 1 en el golpe y luego decae exponencialmente hasta 0.
///  4. Guarda la energía actual en el historial y descarta lo que tenga más de un segundo.
/// Entrada: energía de graves y segundos transcurridos. Salida: IsBeat y Pulse.
/// </remarks>
public sealed class BeatDetector
{
    private const float HistorySeconds = 1f;
    private const float Threshold = 1.4f;     // cuánto más que el promedio debe tener un golpe
    private const float MinEnergy = 0.005f;   // por debajo de esto es silencio o ruido
    private const float MinInterval = 0.25f;  // como mucho 4 golpes por segundo
    private const float PulseDecay = 0.15f;   // segundos; cuanto menor, más corto el "latido"

    // Cola: entra la energía nueva por un lado y salen las más viejas por el otro.
    private readonly Queue<(double Time, float Energy)> _history = new();
    private float _sum; // suma de las energías del historial, para no recorrerlo en cada cuadro
    private double _time;
    private double _lastBeatTime = double.NegativeInfinity;

    public bool IsBeat { get; private set; }
    public float Pulse { get; private set; }

    /// <param name="bassEnergy">Energía de graves del cuadro actual.</param>
    /// <param name="dt">Segundos desde el cuadro anterior.</param>
    public void Update(float bassEnergy, float dt)
    {
        _time += dt;
        float average = _history.Count > 0 ? _sum / _history.Count : 0f;

        IsBeat = bassEnergy > average * Threshold
                 && bassEnergy > MinEnergy
                 && _time - _lastBeatTime >= MinInterval;

        if (IsBeat)
        {
            Pulse = 1f;
            _lastBeatTime = _time;
        }
        else
        {
            Pulse *= MathF.Exp(-dt / PulseDecay);
        }

        _history.Enqueue((_time, bassEnergy));
        _sum += bassEnergy;
        while (_time - _history.Peek().Time > HistorySeconds) _sum -= _history.Dequeue().Energy;
    }

    /// <summary>Olvida el historial (al pausar, detener o cambiar de canción).</summary>
    public void Reset()
    {
        _history.Clear();
        _sum = 0f;
        _lastBeatTime = double.NegativeInfinity;
        IsBeat = false;
        Pulse = 0f;
    }
}

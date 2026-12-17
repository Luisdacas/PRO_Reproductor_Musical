using NAudio.Wave;

namespace ReproductorMusical.Audio;

/// <summary>
/// Une el reproductor con la lista: agregar archivos, pasar de canción y seguir con la siguiente al terminar.
/// La interfaz solo llama a estos métodos y se entera de los cambios por los eventos.
/// </summary>
public sealed class PlaybackController
{
    private static readonly TimeSpan RestartThreshold = TimeSpan.FromSeconds(3);

    private readonly AudioPlayer _player;
    private bool _shouldPlay;   // el usuario quiere que suene: distingue "terminó la canción" de "está en pausa"

    public Playlist Playlist { get; } = new();

    public bool IsPlaying => _player.IsPlaying;
    public TimeSpan Position => _player.Position;
    public TimeSpan Duration => _player.Duration;

    /// <summary>Cambió la lista, la canción actual o una duración.</summary>
    public event Action? Changed;

    /// <summary>Aviso para el usuario (archivo dañado, sin dispositivo de sonido…).</summary>
    public event Action<string>? Notice;

    public PlaybackController(AudioPlayer player)
    {
        _player = player;
    }

    /// <summary>Agrega archivos al final de la lista. Si no había ninguna canción cargada, empieza a sonar la primera.</summary>
    public void AddFiles(IEnumerable<string> paths)
    {
        int first = Playlist.Tracks.Count;
        var added = new List<Track>();
        foreach (string path in paths)
        {
            if (Path.GetExtension(path).ToLowerInvariant() is not (".mp3" or ".wav"))
            {
                Notice?.Invoke("Solo se admiten archivos MP3 y WAV");
                continue;
            }
            var track = new Track(path);
            added.Add(track);
            Playlist.Add(track);
        }
        if (added.Count == 0) return;

        Changed?.Invoke();
        if (Playlist.Current == null) MoveFrom(first - 1, 1);
        LoadDurationsAsync(added);
    }

    /// <summary>Carga y reproduce la canción de esa posición. Devuelve false si el archivo no se pudo abrir.</summary>
    public bool PlayAt(int index)
    {
        if (!LoadAt(index)) return false;
        Play();
        return true;
    }

    public void TogglePlay()
    {
        if (_player.IsPlaying)
        {
            _shouldPlay = false;
            _player.Pause();
        }
        else
        {
            Play();
        }
    }

    public void Stop()
    {
        _shouldPlay = false;
        _player.Stop();
    }

    public void Next() => MoveFrom(Playlist.CurrentIndex, 1);

    /// <summary>Canción anterior; si la actual ya avanzó unos segundos, primero vuelve a su inicio.</summary>
    public void Previous()
    {
        if (Playlist.Current == null) return;
        if (_player.Position > RestartThreshold || !MoveFrom(Playlist.CurrentIndex, -1))
            _player.Position = TimeSpan.Zero;
    }

    public void Seek(TimeSpan position) => _player.Position = position;

    public void Remove(int index)
    {
        bool wasCurrent = index == Playlist.CurrentIndex;
        bool wasPlaying = _player.IsPlaying;
        Playlist.RemoveAt(index);

        if (wasCurrent)
        {
            // Ocupa su lugar la siguiente; si no queda ninguna, se descarga el archivo.
            _shouldPlay = false;
            _player.Unload();
            int next = Playlist.Neighbor(index - 1, 1);
            if (next < 0) next = Playlist.Neighbor(index, -1);   // se quitó la última: queda la anterior
            if (next >= 0 && LoadAt(next) && wasPlaying) Play();
        }
        Changed?.Invoke();
    }

    /// <summary>Se llama en cada cuadro: cuando la canción termina sola, pasa a la siguiente.</summary>
    public void Update()
    {
        if (!_shouldPlay || _player.IsPlaying || _player.Tap is not { ReachedEnd: true }) return;
        if (!MoveFrom(Playlist.CurrentIndex, 1)) _shouldPlay = false;   // era la última
    }

    // Avanza o retrocede hasta encontrar una canción que se pueda abrir (LoadAt marca las dañadas y Neighbor las salta).
    private bool MoveFrom(int index, int step)
    {
        for (int next = Playlist.Neighbor(index, step); next >= 0; next = Playlist.Neighbor(next, step))
            if (PlayAt(next)) return true;
        return false;
    }

    private bool LoadAt(int index)
    {
        Track track = Playlist.Tracks[index];
        try
        {
            _player.Load(track.Path);
        }
        catch (Exception)
        {
            track.Failed = true;
            Notice?.Invoke($"No se pudo abrir «{track.Title}»");
            Changed?.Invoke();
            return false;
        }

        track.Failed = false;
        track.Duration = _player.Duration;
        Playlist.Select(index);
        Changed?.Invoke();
        return true;
    }

    private void Play()
    {
        if (!_player.IsLoaded) return;
        try
        {
            _player.Play();
            _shouldPlay = true;
        }
        catch (Exception)
        {
            _shouldPlay = false;
            Notice?.Invoke("No se pudo reproducir: revisa el dispositivo de sonido");
        }
    }

    // Leer la duración obliga a recorrer el MP3: se hace en segundo plano para no congelar la ventana.
    private async void LoadDurationsAsync(List<Track> tracks)
    {
        foreach (Track track in tracks)
        {
            if (track.Duration != null || track.Failed) continue;
            TimeSpan? duration = await Task.Run(() => ReadDuration(track.Path));
            track.Duration ??= duration;
            if (track.Duration == null) track.Failed = true;
            Changed?.Invoke();
        }
    }

    private static TimeSpan? ReadDuration(string path)
    {
        try
        {
            using var reader = new AudioFileReader(path);
            return reader.TotalTime;
        }
        catch (Exception)
        {
            return null;   // archivo dañado o ilegible
        }
    }
}

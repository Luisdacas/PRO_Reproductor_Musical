namespace ReproductorMusical.Audio;

/// <summary>Una canción de la lista.</summary>
public sealed class Track
{
    public string Path { get; }
    public string Title { get; }

    /// <summary>Duración, o null mientras no se conoce (se lee en segundo plano).</summary>
    public TimeSpan? Duration { get; internal set; }

    /// <summary>true si el archivo no se pudo abrir: la lista lo salta al avanzar.</summary>
    public bool Failed { get; internal set; }

    public Track(string path)
    {
        Path = path;
        Title = System.IO.Path.GetFileNameWithoutExtension(path);
    }
}

/// <summary>
/// Lista de canciones en orden y cuál es la actual. Solo guarda datos: quien reproduce es <see cref="PlaybackController"/>.
/// </summary>
public sealed class Playlist
{
    private readonly List<Track> _tracks = new();

    public IReadOnlyList<Track> Tracks => _tracks;

    /// <summary>Posición de la canción actual, o -1 si no hay ninguna.</summary>
    public int CurrentIndex { get; private set; } = -1;

    public Track? Current => CurrentIndex >= 0 ? _tracks[CurrentIndex] : null;

    /// <summary>true = al terminar la última canción se vuelve a la primera.</summary>
    public bool Repeat { get; set; }

    public void Add(Track track) => _tracks.Add(track);

    public void Select(int index) => CurrentIndex = index;

    public void RemoveAt(int index)
    {
        _tracks.RemoveAt(index);
        if (index < CurrentIndex) CurrentIndex--;              // la actual se corrió un lugar
        else if (index == CurrentIndex) CurrentIndex = -1;     // se quitó la actual
    }

    /// <summary>
    /// Índice de la canción que sigue (step = 1) o la anterior (step = -1) a partir de <paramref name="from"/>, saltando
    /// las que no se pudieron abrir. Devuelve -1 si no hay.
    /// </summary>
    public int Neighbor(int from, int step)
    {
        int index = from;
        for (int tried = 0; tried < _tracks.Count; tried++)
        {
            index += step;
            if (index < 0 || index >= _tracks.Count)
            {
                if (!Repeat) return -1;
                index = (index + _tracks.Count) % _tracks.Count;   // dar la vuelta a la lista
            }
            if (!_tracks[index].Failed) return index;
        }
        return -1;
    }
}

using ReproductorMusical.Audio;

namespace ReproductorMusical.UI;

/// <summary>Pestaña "Música": la lista de canciones y los botones para agregar y quitar.</summary>
internal sealed class PlaylistView : Panel
{
    private readonly PlaybackController _controller;
    private readonly ListBox _list = new()
    {
        Dock = DockStyle.Fill,
        BorderStyle = BorderStyle.None,
        BackColor = UiTheme.Surface,
        ForeColor = UiTheme.TextColor,
        Font = UiTheme.Normal,
        DrawMode = DrawMode.OwnerDrawFixed,
        ItemHeight = UiTheme.Px(38),
        IntegralHeight = false,
        AccessibleName = "Lista de canciones",
    };
    private readonly Label _hint = new()
    {
        Dock = DockStyle.Top,
        Height = UiTheme.Px(64),
        Font = UiTheme.Normal,
        ForeColor = UiTheme.Muted,
        Text = "Tu lista está vacía. Arrastra aquí archivos MP3 o WAV.",
    };
    private readonly FlatButton _remove = new("Quitar", true, UiTheme.Field);
    private Color _accent = Color.DeepSkyBlue;

    public event Action? AddRequested;

    public PlaylistView(PlaybackController controller)
    {
        _controller = controller;
        BackColor = UiTheme.Surface;

        var add = new FlatButton("+  Agregar música", true, UiTheme.Field) { Dock = DockStyle.Fill };
        _remove.Dock = DockStyle.Right;
        _remove.Width = UiTheme.Px(78);
        var gap = new Panel { Dock = DockStyle.Right, Width = UiTheme.Px(6) };
        var buttons = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = UiTheme.Px(48),
            Padding = new Padding(0, UiTheme.Px(10), 0, 0),
        };
        buttons.Controls.AddRange(new Control[] { add, gap, _remove });

        Controls.AddRange(new Control[] { _list, _hint, buttons });
        UiTheme.UseDarkScrollBars(_list);

        add.Click += (_, _) => AddRequested?.Invoke();
        _remove.Click += (_, _) => RemoveSelected();
        _list.DrawItem += DrawTrack;
        _list.DoubleClick += (_, _) => PlaySelected();
        _list.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) PlaySelected();
            else if (e.KeyCode == Keys.Delete) RemoveSelected();
        };
        _list.SelectedIndexChanged += (_, _) => _remove.Visible = gap.Visible = _list.SelectedIndex >= 0;
        _remove.Visible = gap.Visible = false;

        controller.Changed += RefreshTracks;
    }

    public void SetAccent(Color accent)
    {
        _accent = accent;
        _list.Invalidate();
    }

    private void PlaySelected()
    {
        if (_list.SelectedIndex >= 0) _controller.PlayAt(_list.SelectedIndex);
    }

    private void RemoveSelected()
    {
        int index = _list.SelectedIndex;
        if (index < 0) return;
        _controller.Remove(index);
        _list.SelectedIndex = Math.Min(index, _list.Items.Count - 1);   // así se pueden quitar varias seguidas
    }

    private void RefreshTracks()
    {
        IReadOnlyList<Track> tracks = _controller.Playlist.Tracks;
        _hint.Visible = tracks.Count == 0;

        if (!ShowsSame(tracks))
        {
            object? selected = _list.SelectedItem;
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (Track track in tracks) _list.Items.Add(track);
            _list.SelectedItem = selected;
            _list.EndUpdate();
        }
        _list.Invalidate();
    }

    private bool ShowsSame(IReadOnlyList<Track> tracks)
    {
        if (tracks.Count != _list.Items.Count) return false;
        for (int i = 0; i < tracks.Count; i++)
            if (!ReferenceEquals(tracks[i], _list.Items[i])) return false;
        return true;
    }

    /// <summary>Dibuja una fila: número (o símbolo si es la actual), título y duración. Solo texto y color de fondo.</summary>
    private void DrawTrack(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        var track = (Track)_list.Items[e.Index];
        bool current = ReferenceEquals(track, _controller.Playlist.Current);
        bool selected = (e.State & DrawItemState.Selected) != 0;

        Color back = selected ? UiTheme.FieldHover : current ? UiTheme.Field : UiTheme.Surface;
        Color text = track.Failed ? UiTheme.Muted : current ? _accent : UiTheme.TextColor;
        new DrawItemEventArgs(e.Graphics, _list.Font, e.Bounds, e.Index, DrawItemState.None, text, back).DrawBackground();

        const TextFormatFlags Flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        int numberWidth = UiTheme.Px(32), timeWidth = UiTheme.Px(62);
        var number = new Rectangle(e.Bounds.X, e.Bounds.Y, numberWidth, e.Bounds.Height);
        var title = new Rectangle(number.Right, e.Bounds.Y, e.Bounds.Width - numberWidth - timeWidth, e.Bounds.Height);
        var time = new Rectangle(title.Right, e.Bounds.Y, timeWidth - UiTheme.Px(6), e.Bounds.Height);

        string duration = track.Failed ? "error" : track.Duration is { } d ? UiTheme.FormatTime(d) : "…";
        TextRenderer.DrawText(e.Graphics, current ? "▶" : (e.Index + 1).ToString(), UiTheme.Small, number,
                              current ? _accent : UiTheme.Muted, Flags | TextFormatFlags.HorizontalCenter);
        TextRenderer.DrawText(e.Graphics, track.Title, _list.Font, title, text, Flags);
        TextRenderer.DrawText(e.Graphics, duration, UiTheme.Small, time, current ? _accent : UiTheme.Muted,
                              Flags | TextFormatFlags.Right);
    }
}

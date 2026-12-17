namespace ReproductorMusical.UI;

/// <summary>Panel derecho plegable con dos pestañas: "Música" (lista) y "Visuales" (ajustes).</summary>
internal sealed class SidePanel : Panel
{
    private readonly FlatButton _musicTab = new("Música", false, UiTheme.Surface);
    private readonly FlatButton _visualsTab = new("Visuales", false, UiTheme.Surface);
    private readonly PlaylistView _music;
    private readonly VisualSettings _visuals;

    public SidePanel(PlaylistView music, VisualSettings visuals)
    {
        _music = music;
        _visuals = visuals;
        BackColor = UiTheme.Surface;
        Width = UiTheme.Px(300);
        Padding = new Padding(UiTheme.Px(20), UiTheme.Px(12), 0, UiTheme.Px(8));

        int tabWidth = UiTheme.Px(126), tabHeight = UiTheme.Px(34);
        var tabs = new Panel { Dock = DockStyle.Top, Height = tabHeight + UiTheme.Px(12) };
        _musicTab.SetBounds(0, 0, tabWidth, tabHeight);
        _visualsTab.SetBounds(tabWidth, 0, tabWidth, tabHeight);
        tabs.Controls.AddRange(new Control[] { _musicTab, _visualsTab });

        // La lista deja el mismo margen a la derecha; los ajustes lo usan para su barra de desplazamiento.
        _music.Padding = new Padding(0, 0, UiTheme.Px(28), 0);
        _music.Dock = DockStyle.Fill;
        _visuals.Dock = DockStyle.Fill;
        Controls.AddRange(new Control[] { _music, _visuals, tabs });

        _musicTab.Click += (_, _) => ShowTab(music: true);
        _visualsTab.Click += (_, _) => ShowTab(music: false);
        ShowTab(music: true);
    }

    public void SetAccent(Color accent)
    {
        _musicTab.Accent = accent;
        _visualsTab.Accent = accent;
        _music.SetAccent(accent);
    }

    private void ShowTab(bool music)
    {
        _musicTab.Selected = music;
        _visualsTab.Selected = !music;
        _music.Visible = music;
        _visuals.Visible = !music;
    }
}

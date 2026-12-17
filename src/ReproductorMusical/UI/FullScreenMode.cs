namespace ReproductorMusical.UI;

/// <summary>
/// Pantalla completa: quita el marco de la ventana y deja la barra y el panel flotando sobre la visualización.
/// Si el mouse no se mueve durante unos segundos, se ocultan junto con el cursor.
/// </summary>
internal sealed class FullScreenMode
{
    private const double HideAfterSeconds = 3;

    private readonly Form _form;
    private readonly Control _bar;
    private readonly Control _panel;

    private FormWindowState _previousState;
    private Rectangle _previousBounds;
    private bool _previousPanelOpen;
    private Point _lastCursor;
    private double _lastActivity;
    private bool _cursorHidden;

    public bool Active { get; private set; }

    /// <summary>true si el usuario quiere ver el panel derecho.</summary>
    public bool PanelOpen { get; private set; } = true;

    public FullScreenMode(Form form, Control bar, Control panel)
    {
        _form = form;
        _bar = bar;
        _panel = panel;
        form.Resize += (_, _) => PlaceFloating();
        form.Deactivate += (_, _) => ShowCursor();
    }

    public void Toggle()
    {
        _form.SuspendLayout();
        Active = !Active;
        if (Active)
        {
            _previousState = _form.WindowState;
            _previousBounds = _previousState == FormWindowState.Normal ? _form.Bounds : _form.RestoreBounds;
            // Pasar por Normal es necesario: una ventana ya maximizada no cubriría la barra de tareas.
            _form.WindowState = FormWindowState.Normal;
            _form.FormBorderStyle = FormBorderStyle.None;
            _form.WindowState = FormWindowState.Maximized;

            // Sin Dock, la visualización ocupa todo y estos dos controles quedan encima.
            _bar.Dock = DockStyle.None;
            _panel.Dock = DockStyle.None;
            _panel.BringToFront();
            _bar.BringToFront();
            _previousPanelOpen = PanelOpen;
            PanelOpen = false;
        }
        else
        {
            // Al cambiar el borde, Windows recalcula el tamaño: se devuelve el que tenía antes.
            _form.WindowState = FormWindowState.Normal;
            _form.FormBorderStyle = FormBorderStyle.Sizable;
            _form.Bounds = _previousBounds;
            _form.WindowState = _previousState;
            _bar.Dock = DockStyle.Bottom;
            _panel.Dock = DockStyle.Right;
            // El último del orden se acomoda primero: la barra ocupa todo el ancho y el panel queda encima de ella.
            _panel.SendToBack();
            _bar.SendToBack();
            PanelOpen = _previousPanelOpen;   // como estaba antes de entrar
            ShowCursor();
        }
        _form.ResumeLayout(true);
        PlaceFloating();
        _lastCursor = new Point(int.MinValue, 0);   // cuenta como movimiento: los controles empiezan visibles
        ShowControls(true);
    }

    public void TogglePanel()
    {
        PanelOpen = !PanelOpen;
        _panel.Visible = PanelOpen;
        _lastCursor = new Point(int.MinValue, 0);
    }

    /// <summary>Se llama en cada cuadro con el tiempo actual en segundos.</summary>
    public void Update(double now)
    {
        if (!Active) return;

        Point cursor = Cursor.Position;
        bool busy = Control.MouseButtons != MouseButtons.None || IsOver(_bar, cursor) || IsOver(_panel, cursor) ||
                    Form.ActiveForm != _form;   // hay otra ventana encima (por ejemplo, la de abrir archivos)
        if (cursor != _lastCursor || busy)
        {
            _lastCursor = cursor;
            _lastActivity = now;
        }

        bool show = now - _lastActivity < HideAfterSeconds;
        if (show != _bar.Visible) ShowControls(show);
        if (show) ShowCursor();
        else HideCursor();
    }

    private void ShowControls(bool show)
    {
        _bar.Visible = show;
        _panel.Visible = show && PanelOpen;
    }

    private void PlaceFloating()
    {
        if (!Active) return;
        Size area = _form.ClientSize;
        _bar.SetBounds(0, area.Height - _bar.Height, area.Width, _bar.Height);
        _panel.SetBounds(area.Width - _panel.Width, 0, _panel.Width, area.Height - _bar.Height);
    }

    private static bool IsOver(Control control, Point screenPoint) =>
        control.Visible && control.RectangleToScreen(control.ClientRectangle).Contains(screenPoint);

    // Cursor.Hide y Cursor.Show se cuentan por pares: la bandera evita llamarlos dos veces seguidas.
    private void HideCursor()
    {
        if (_cursorHidden) return;
        _cursorHidden = true;
        Cursor.Hide();
    }

    private void ShowCursor()
    {
        if (!_cursorHidden) return;
        _cursorHidden = false;
        Cursor.Show();
    }
}

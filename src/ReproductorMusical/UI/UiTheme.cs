using System.Runtime.InteropServices;
using ReproductorMusical.Theme;

namespace ReproductorMusical.UI;

/// <summary>
/// Apariencia común de la interfaz: colores oscuros, fuentes, iconos y tamaños según la escala de Windows.
/// </summary>
/// <remarks>
/// El color de acento no está aquí porque depende de la paleta elegida: ver <see cref="AccentOf"/>.
/// </remarks>
internal static class UiTheme
{
    public static readonly Color Surface = Color.FromArgb(21, 21, 29);      // fondo de la barra y del panel
    public static readonly Color Field = Color.FromArgb(37, 37, 49);        // botones y fila actual
    public static readonly Color FieldHover = Color.FromArgb(52, 52, 68);
    public static readonly Color Track = Color.FromArgb(66, 66, 84);        // riel de los deslizadores
    public static readonly Color TextColor = Color.FromArgb(230, 230, 238);
    public static readonly Color Muted = Color.FromArgb(163, 163, 181);
    public static readonly Color OnAccent = Color.FromArgb(16, 8, 18);      // texto sobre el color de acento
    public static readonly Color Error = Color.FromArgb(255, 138, 128);

    public static readonly Font Normal = new("Segoe UI", 10f);
    public static readonly Font Bold = new("Segoe UI Semibold", 10.5f);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font IconFont = CreateIconFont();

    private static readonly float Scale = GetSystemScale();

    /// <summary>Convierte una medida pensada para 100 % a la escala de Windows (125 %, 150 %…).</summary>
    public static int Px(int value) => (int)MathF.Round(value * Scale);

    /// <summary>Color de acento de la interfaz: el segundo color de la paleta, que en todas es el más vivo.</summary>
    public static Color AccentOf(Palette palette) =>
        Color.FromArgb(unchecked((int)palette.Colors[Math.Min(1, palette.Colors.Length - 1)]));

    /// <summary>Pasa un color de WinForms al formato ARGB que usan FrameBuffer y Canvas.</summary>
    public static uint ToArgb(Color color) => unchecked((uint)color.ToArgb());

    public static string FormatTime(TimeSpan time) =>
        time.TotalHours >= 1 ? time.ToString(@"h\:mm\:ss") : time.ToString(@"mm\:ss");

    /// <summary>Pide a Windows una barra de título oscura. En versiones que no lo admiten no pasa nada.</summary>
    public static void UseDarkTitleBar(Form form)
    {
        int enabled = 1;
        int caption = ColorTranslator.ToWin32(Surface);
        int text = ColorTranslator.ToWin32(TextColor);
        DwmSetWindowAttribute(form.Handle, DarkModeAttribute, ref enabled, sizeof(int));
        DwmSetWindowAttribute(form.Handle, CaptionColorAttribute, ref caption, sizeof(int));
        DwmSetWindowAttribute(form.Handle, CaptionTextAttribute, ref text, sizeof(int));
    }

    /// <summary>Barras de desplazamiento oscuras para un control.</summary>
    public static void UseDarkScrollBars(Control control) =>
        control.HandleCreated += (_, _) => SetWindowTheme(control.Handle, "DarkMode_Explorer", null);

    // "Segoe Fluent Icons" viene con Windows 11 y "Segoe MDL2 Assets" con Windows 10; los códigos son los mismos.
    private static Font CreateIconFont()
    {
        var font = new Font("Segoe Fluent Icons", 13f);
        if (font.Name == "Segoe Fluent Icons") return font;
        font.Dispose();
        return new Font("Segoe MDL2 Assets", 13f);
    }

    private static float GetSystemScale()
    {
        using Graphics screen = Graphics.FromHwnd(IntPtr.Zero);
        return screen.DpiX / 96f;
    }

    private const int DarkModeAttribute = 20;
    private const int CaptionColorAttribute = 35;
    private const int CaptionTextAttribute = 36;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string appName, string? idList);
}

/// <summary>Códigos de los iconos (caracteres de la fuente <see cref="UiTheme.IconFont"/>).</summary>
internal static class Icons
{
    public const string Stop = "";
    public const string Previous = "";
    public const string Next = "";
    public const string Repeat = "";
    public const string Volume = "";
    public const string Mute = "";
    public const string Panel = "";
    public const string FullScreen = "";
    public const string ExitFullScreen = "";
    public const string Playing = "";
}

using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SpeechApp.UI;

/// <summary>Bir temanın renk takımı.</summary>
public sealed record Palette(Color Window, Color Surface, Color Field, Color Border, Color Text, Color Muted,
                             Color Accent, Color Success, Color Warning, Color Danger);

/// <summary>Temayı kullanan özel kontroller yeniden boyanmak için bunu uygular.</summary>
public interface IThemed
{
    void ApplyTheme();
}

/// <summary>Açık/koyu tema ve vurgu rengi yönetimi.</summary>
public static class Theme
{
    public static readonly IReadOnlyList<Color> Accents =
    [
        Color.FromArgb(124, 92, 255),  // mor
        Color.FromArgb(14, 165, 233),  // mavi
        Color.FromArgb(16, 185, 129),  // yeşil
        Color.FromArgb(244, 114, 62),  // turuncu
        Color.FromArgb(236, 72, 153)   // pembe
    ];

    public static bool Dark { get; private set; } = true;
    public static int AccentIndex { get; private set; }
    public static Palette Colors { get; private set; } = Build(true, 0);

    public static void Set(bool dark, int accent)
    {
        Dark = dark;
        AccentIndex = Math.Clamp(accent, 0, Accents.Count - 1);
        Colors = Build(Dark, AccentIndex);
    }

    private static Palette Build(bool dark, int accent) => dark
        ? new Palette(Color.FromArgb(15, 17, 26), Color.FromArgb(25, 28, 41), Color.FromArgb(34, 38, 55),
            Color.FromArgb(52, 57, 80), Color.FromArgb(236, 238, 248), Color.FromArgb(150, 156, 184),
            Accents[accent], Color.FromArgb(52, 211, 153), Color.FromArgb(251, 191, 36), Color.FromArgb(248, 113, 113))
        : new Palette(Color.FromArgb(240, 242, 248), Color.White, Color.FromArgb(246, 247, 251),
            Color.FromArgb(218, 222, 234), Color.FromArgb(28, 31, 48), Color.FromArgb(104, 110, 136),
            Accents[accent], Color.FromArgb(5, 150, 105), Color.FromArgb(180, 110, 0), Color.FromArgb(220, 38, 38));

    /// <summary>Kontrol ağacındaki tüm renkleri günceller.</summary>
    public static void Apply(Control root)
    {
        var c = Colors;
        switch (root)
        {
            case IThemed themed:
                themed.ApplyTheme();
                break;
            case Form:
                root.BackColor = c.Window;
                root.ForeColor = c.Text;
                break;
            case TextBoxBase:
                root.BackColor = c.Field;
                root.ForeColor = c.Text;
                break;
            case ComboBox:
                root.BackColor = c.Field;
                root.ForeColor = c.Text;
                break;
            case DataGridView grid:
                StyleGrid(grid);
                break;
            case Label label:
                label.ForeColor = label.Tag as string == "muted" ? c.Muted : c.Text;
                break;
        }

        foreach (Control child in root.Controls) Apply(child);
        root.Invalidate();
    }

    private static void StyleGrid(DataGridView grid)
    {
        var c = Colors;
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = c.Field;
        grid.GridColor = c.Border;
        grid.DefaultCellStyle.BackColor = c.Field;
        grid.DefaultCellStyle.ForeColor = c.Text;
        grid.DefaultCellStyle.SelectionBackColor = Blend(c.Field, c.Accent, 0.35f);
        grid.DefaultCellStyle.SelectionForeColor = c.Text;
        grid.ColumnHeadersDefaultCellStyle.BackColor = c.Surface;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = c.Muted;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = c.Surface;
    }

    public static Color Blend(Color from, Color to, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        return Color.FromArgb(
            (int)(from.R + (to.R - from.R) * amount),
            (int)(from.G + (to.G - from.G) * amount),
            (int)(from.B + (to.B - from.B) * amount));
    }

    public static GraphicsPath Rounded(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        float d = Math.Max(1f, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // ── Windows'un kendi çizdiği parçaları (başlık çubuğu, kaydırma çubuğu) temaya uydurma ──
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hwnd, string appName, string? idList);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    public static void ApplyNative(Form form, params Control[] scrollables)
    {
        int dark = Dark ? 1 : 0;
        _ = DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int)); // koyu başlık çubuğu
        // Çerçeveyi yeniden çizdir (NOSIZE | NOMOVE | NOZORDER | NOACTIVATE | FRAMECHANGED).
        // Windows 11: başlık çubuğu rengini temayla birebir eşleştir (eski sürümlerde yok sayılır).
        int caption = ColorTranslator.ToWin32(Colors.Window), captionText = ColorTranslator.ToWin32(Colors.Text);
        _ = DwmSetWindowAttribute(form.Handle, 35, ref caption, sizeof(int));
        _ = DwmSetWindowAttribute(form.Handle, 36, ref captionText, sizeof(int));
        SetWindowPos(form.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0037);
        foreach (var control in scrollables)
            _ = SetWindowTheme(control.Handle, Dark ? "DarkMode_Explorer" : "Explorer", null);
    }
}

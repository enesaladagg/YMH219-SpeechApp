using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

public enum ButtonKind { Primary, Secondary, Danger }

/// <summary>Yuvarlak köşeli; üzerine gelince renk geçişi, tıklanınca dalga (ripple) animasyonu olan buton.</summary>
public class ModernButton : Button, IThemed
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private float _hover, _ripple = 1f;
    private bool _over;
    private Point _rippleCenter;

    public ModernButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        _timer.Tick += (_, _) => Step();
    }

    [DefaultValue(ButtonKind.Secondary)]
    public ButtonKind Kind { get; set; } = ButtonKind.Secondary;

    /// <summary>"Segoe MDL2 Assets" yazı tipindeki simge karakteri.</summary>
    [DefaultValue("")]
    public string Glyph { get; set; } = "";

    public void ApplyTheme() => Invalidate();

    private void Step()
    {
        _hover = Math.Clamp(_hover + (_over && Enabled ? 0.12f : -0.12f), 0f, 1f);
        _ripple = Math.Min(1f, _ripple + 0.06f);
        if (_ripple >= 1f && (_hover is <= 0f or >= 1f)) _timer.Stop();
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { _over = true; _timer.Start(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _over = false; _timer.Start(); base.OnMouseLeave(e); }
    protected override void OnEnabledChanged(EventArgs e) { _timer.Start(); base.OnEnabledChanged(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _rippleCenter = e.Location;
        _ripple = 0f;
        _timer.Start();
        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var c = Theme.Colors;
        var g = e.Graphics;
        float s = DeviceDpi / 96f;
        g.Clear(Parent is Card ? c.Surface : c.Window);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Üst kontrol bir yerleşim paneli olabilir; kartın içindeyse yüzey rengini kullan.
        for (Control? p = Parent; p is not null; p = p.Parent)
            if (p is Card) { g.Clear(c.Surface); break; }

        var (fill, text) = Kind switch
        {
            ButtonKind.Primary => (c.Accent, Color.White),
            ButtonKind.Danger => (Theme.Blend(c.Field, c.Danger, 0.18f), c.Danger),
            _ => (c.Field, c.Text)
        };
        fill = Theme.Blend(fill, Kind == ButtonKind.Primary ? Color.White : c.Accent, _hover * 0.18f);
        if (!Enabled)
        {
            fill = Theme.Blend(c.Surface, c.Field, 0.6f);
            text = Theme.Blend(c.Surface, c.Muted, 0.55f);
        }

        var bounds = new RectangleF(1, 1, Width - 3, Height - 3);
        using var path = Theme.Rounded(bounds, 10 * s);
        using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);

        if (_ripple < 1f && Enabled)
        {
            var state = g.Save();
            g.SetClip(path);
            float radius = _ripple * Width;
            using var wave = new SolidBrush(Color.FromArgb((int)(70 * (1 - _ripple)), Color.White));
            g.FillEllipse(wave, _rippleCenter.X - radius, _rippleCenter.Y - radius, radius * 2, radius * 2);
            g.Restore(state);
        }

        if (Focused && ShowFocusCues)
        {
            using var focus = new Pen(c.Text, 1.5f * s);
            g.DrawPath(focus, path);
        }

        using var iconFont = new Font("Segoe MDL2 Assets", Font.Size + 1);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        var iconSize = Glyph.Length > 0 ? TextRenderer.MeasureText(g, Glyph, iconFont, Size, flags) : Size.Empty;
        var textSize = Text.Length > 0 ? TextRenderer.MeasureText(g, Text, Font, Size, flags) : Size.Empty;
        int gap = iconSize.Width > 0 && textSize.Width > 0 ? (int)(7 * s) : 0;
        int x = (Width - iconSize.Width - gap - textSize.Width) / 2;

        if (iconSize.Width > 0)
            TextRenderer.DrawText(g, Glyph, iconFont, new Point(x, (Height - iconSize.Height) / 2 + 1), text, flags);
        if (textSize.Width > 0)
            TextRenderer.DrawText(g, Text, Font, new Point(x + iconSize.Width + gap, (Height - textSize.Height) / 2), text, flags);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}

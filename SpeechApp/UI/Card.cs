using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>Yuvarlak köşeli, çerçeveli içerik paneli.</summary>
public class Card : Panel, IThemed
{
    public Card()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    [DefaultValue(16)]
    public int Radius { get; set; } = 16;

    public virtual void ApplyTheme()
    {
        BackColor = Theme.Colors.Surface;
        ForeColor = Theme.Colors.Text;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var c = Theme.Colors;
        var g = e.Graphics;
        g.Clear(Parent is { } parent && parent.FindForm() is not null && IsInsideCard(parent) ? c.Surface : c.Window);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Rounded(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Radius * DeviceDpi / 96f);
        using var fill = new SolidBrush(IsInsideCard(Parent) ? c.Field : c.Surface);
        using var border = new Pen(c.Border);
        g.FillPath(fill, path);
        g.DrawPath(border, path);
    }

    private static bool IsInsideCard(Control? control)
    {
        for (; control is not null; control = control.Parent)
            if (control is Card) return true;
        return false;
    }
}

/// <summary>Metin kutularının çevresindeki yuvarlak alan (kart içinde kullanılır).</summary>
public sealed class FieldPanel : Card
{
    public FieldPanel() => Radius = 10;

    public override void ApplyTheme()
    {
        BackColor = Theme.Colors.Field;
        ForeColor = Theme.Colors.Text;
    }
}

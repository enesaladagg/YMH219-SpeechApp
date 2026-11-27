using System.ComponentModel;

namespace SpeechApp.UI;

/// <summary>İnce, yumuşak ilerleyen çubuk (okuma ve indirme ilerlemesi).</summary>
public sealed class ProgressLine : AnimatedControl
{
    private float _target, _shown;

    /// <summary>0..1 arası ilerleme.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float Value
    {
        set
        {
            _target = Math.Clamp(value, 0f, 1f);
            if (_target == 0f) _shown = 0f;
            Animate();
        }
    }

    protected override bool Step()
    {
        _shown += (_target - _shown) * 0.2f;
        if (Math.Abs(_target - _shown) > 0.002f) return true;
        _shown = _target;
        return false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float h = Math.Min(Height, 5 * Scale96), y = (Height - h) / 2;
        using (var path = Theme.Rounded(new RectangleF(0, y, Width - 1, h), h / 2))
        using (var back = new SolidBrush(Theme.Colors.Field))
            e.Graphics.FillPath(back, path);
        if (_shown <= 0.005f) return;
        using var done = Theme.Rounded(new RectangleF(0, y, Math.Max(h, (Width - 1) * _shown), h), h / 2);
        using var fill = new SolidBrush(Theme.Colors.Accent);
        e.Graphics.FillPath(fill, done);
    }
}

/// <summary>Sağ altta kayarak beliren, kendiliğinden kaybolan bildirim.</summary>
public sealed class Toast : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private int _frame;
    private bool _success;

    public Toast()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Visible = false;
        _timer.Tick += (_, _) => Step();
    }

    public void Show(string message, bool success = true)
    {
        if (Parent is null) return;
        float s = DeviceDpi / 96f;
        Text = message;
        _success = success;
        _frame = 0;
        var size = TextRenderer.MeasureText(message, Font);
        Size = new Size(Math.Min(Parent.ClientSize.Width - 40, size.Width + (int)(60 * s)), (int)(46 * s));
        Location = new Point(Parent.ClientSize.Width - Width - (int)(24 * s), Parent.ClientSize.Height);
        Visible = true;
        BringToFront();
        _timer.Start();
        Invalidate();
    }

    private void Step()
    {
        if (Parent is null) return;
        const int slide = 14, hold = 190;
        _frame++;
        float t = _frame < slide ? (float)_frame / slide
                : _frame > slide + hold ? 1f - (float)(_frame - slide - hold) / slide
                : 1f;
        if (t <= 0f) { _timer.Stop(); Visible = false; return; }
        float eased = 1 - (1 - t) * (1 - t);
        Top = Parent.ClientSize.Height - (int)(eased * (Height + 40 * DeviceDpi / 96f));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var c = Theme.Colors;
        var color = _success ? c.Success : c.Warning;
        float s = DeviceDpi / 96f;
        e.Graphics.Clear(Theme.Blend(c.Surface, color, 0.2f));
        using (var bar = new SolidBrush(color)) e.Graphics.FillRectangle(bar, 0, 0, 4 * s, Height);
        using (var icon = new Font("Segoe MDL2 Assets", 12f))
            TextRenderer.DrawText(e.Graphics, _success ? "" : "", icon,
                new Rectangle((int)(10 * s), 0, (int)(28 * s), Height), color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle((int)(42 * s), 0, Width - (int)(50 * s), Height), c.Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}

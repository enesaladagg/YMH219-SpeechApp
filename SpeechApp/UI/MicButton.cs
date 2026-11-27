using System.ComponentModel;

namespace SpeechApp.UI;

/// <summary>Büyük yuvarlak mikrofon butonu; dinlerken ses seviyesine göre halkalar yayılır.</summary>
public sealed class MicButton : AnimatedControl, IButtonControl
{
    private bool _listening, _over;
    private float _phase, _level, _smooth;

    public MicButton()
    {
        SetStyle(ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
        AccessibleName = "Dinlemeyi Başlat";
    }

    [DefaultValue(false)]
    public bool Listening
    {
        get => _listening;
        set
        {
            _listening = value;
            AccessibleName = value ? "Dinlemeyi Durdur" : "Dinlemeyi Başlat";
            if (!value) _level = 0;
            Animate();
        }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Level { set => _level = Math.Clamp(value, 0, 100) / 100f; }

    [DefaultValue(DialogResult.None)]
    public DialogResult DialogResult { get; set; }
    public void NotifyDefault(bool value) { }
    public void PerformClick() { if (Enabled) OnClick(EventArgs.Empty); }

    protected override bool Step()
    {
        _phase = (_phase + 0.014f) % 1f;
        _smooth += (_level - _smooth) * 0.25f;
        return _listening;
    }

    protected override void OnMouseEnter(EventArgs e) { _over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Enter) PerformClick();
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var c = Theme.Colors;
        float cx = Width / 2f, cy = Height / 2f;
        float max = Math.Min(Width, Height) / 2f - 1, core = max * 0.66f;
        var color = !Enabled ? c.Border : _listening ? c.Danger : c.Accent;

        if (_listening)
        {
            for (int i = 0; i < 3; i++)
            {
                float p = (_phase + i / 3f) % 1f;
                float r = core + (max - core) * p;
                using var ring = new Pen(Color.FromArgb((int)(150 * (1 - p)), color), 2 * Scale96);
                g.DrawEllipse(ring, cx - r, cy - r, r * 2, r * 2);
            }
            float vu = core + (max - core) * _smooth;
            using var glow = new SolidBrush(Color.FromArgb(70, color));
            g.FillEllipse(glow, cx - vu, cy - vu, vu * 2, vu * 2);
        }

        var fill = _over && Enabled ? Theme.Blend(color, Color.White, 0.15f) : color;
        using (var brush = new SolidBrush(fill)) g.FillEllipse(brush, cx - core, cy - core, core * 2, core * 2);
        if (Focused && ShowFocusCues)
        {
            using var focus = new Pen(c.Text, 1.5f * Scale96);
            g.DrawEllipse(focus, cx - core - 3, cy - core - 3, (core + 3) * 2, (core + 3) * 2);
        }

        using var font = new Font("Segoe MDL2 Assets", core * 0.62f, GraphicsUnit.Pixel);
        TextRenderer.DrawText(g, _listening ? "" : "", font, ClientRectangle,
            Enabled ? Color.White : c.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

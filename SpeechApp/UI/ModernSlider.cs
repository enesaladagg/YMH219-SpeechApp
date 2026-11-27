using System.ComponentModel;

namespace SpeechApp.UI;

/// <summary>TrackBar yerine temaya uyan kaydırıcı; fare ve ok tuşlarıyla kullanılır.</summary>
public sealed class ModernSlider : AnimatedControl
{
    private int _value, _minimum, _maximum = 100;
    private bool _dragging, _over;
    private float _grow;

    public ModernSlider()
    {
        SetStyle(ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.Slider;
    }

    public event EventHandler? ValueChanged;

    [DefaultValue(0)]
    public int Minimum { get => _minimum; set { _minimum = value; Value = _value; Invalidate(); } }

    [DefaultValue(100)]
    public int Maximum { get => _maximum; set { _maximum = value; Value = _value; Invalidate(); } }

    [DefaultValue(0)]
    public int Value
    {
        get => _value;
        set
        {
            int clamped = Math.Clamp(value, _minimum, Math.Max(_minimum, _maximum));
            if (clamped == _value) return;
            _value = clamped;
            Invalidate();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override bool Step()
    {
        bool grow = _over || _dragging;
        _grow = Math.Clamp(_grow + (grow ? 0.15f : -0.15f), 0f, 1f);
        return grow ? _grow < 1f : _grow > 0f;
    }

    private float Pad => 10 * Scale96;

    private void SetFromX(int x)
    {
        float ratio = Math.Clamp((x - Pad) / (Width - 2 * Pad), 0f, 1f);
        Value = (int)Math.Round(_minimum + ratio * (_maximum - _minimum));
    }

    protected override void OnMouseDown(MouseEventArgs e) { Focus(); _dragging = true; SetFromX(e.X); Animate(); base.OnMouseDown(e); }
    protected override void OnMouseMove(MouseEventArgs e) { if (_dragging) SetFromX(e.X); base.OnMouseMove(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _dragging = false; Animate(); base.OnMouseUp(e); }
    protected override void OnMouseEnter(EventArgs e) { _over = true; Animate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _over = false; Animate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        int step = Math.Max(1, (_maximum - _minimum) / 20);
        if (e.KeyCode is Keys.Left or Keys.Down) Value -= step;
        else if (e.KeyCode is Keys.Right or Keys.Up) Value += step;
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var c = Theme.Colors;
        float s = Scale96, cy = Height / 2f, track = 5 * s;
        float ratio = _maximum > _minimum ? (float)(_value - _minimum) / (_maximum - _minimum) : 0;
        float x = Pad + ratio * (Width - 2 * Pad);

        using (var back = new SolidBrush(c.Field))
        using (var path = Theme.Rounded(new RectangleF(Pad, cy - track / 2, Width - 2 * Pad, track), track / 2))
            g.FillPath(back, path);

        // Simetrik aralıkta (ör. hız -10..+10) dolgu ortadan başlar.
        float origin = _minimum < 0 ? Pad + (float)-_minimum / (_maximum - _minimum) * (Width - 2 * Pad) : Pad;
        float left = Math.Min(origin, x), width = Math.Abs(x - origin);
        if (width > 1)
        {
            using var fill = new SolidBrush(c.Accent);
            using var path = Theme.Rounded(new RectangleF(left, cy - track / 2, width, track), track / 2);
            g.FillPath(fill, path);
        }

        float r = (7 + 2 * _grow) * s;
        if (Focused || _grow > 0)
        {
            using var halo = new SolidBrush(Color.FromArgb(60, c.Accent));
            g.FillEllipse(halo, x - r - 3 * s, cy - r - 3 * s, (r + 3 * s) * 2, (r + 3 * s) * 2);
        }
        using (var knob = new SolidBrush(Color.White)) g.FillEllipse(knob, x - r, cy - r, r * 2, r * 2);
        using var ring = new Pen(c.Accent, 2.5f * s);
        g.DrawEllipse(ring, x - r, cy - r, r * 2, r * 2);
    }
}

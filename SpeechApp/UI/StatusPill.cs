using System.ComponentModel;

namespace SpeechApp.UI;

public enum PillState { Idle, Active, Waiting, Error }

/// <summary>Aktif işlemi renkli ve (çalışırken) nabız gibi atan bir noktayla gösterir.</summary>
public sealed class StatusPill : AnimatedControl
{
    private PillState _state = PillState.Idle;
    private float _phase;

    [DefaultValue(PillState.Idle)]
    public PillState State
    {
        get => _state;
        set
        {
            _state = value;
            if (value == PillState.Active) Animate();
            Invalidate();
        }
    }

    protected override bool Step()
    {
        _phase = (_phase + 0.025f) % 1f;
        return _state == PillState.Active;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        AccessibleName = Text;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var c = Theme.Colors;
        float s = Scale96;
        var color = _state switch
        {
            PillState.Active => c.Success,
            PillState.Waiting => c.Warning,
            PillState.Error => c.Danger,
            _ => c.Muted
        };

        var textSize = TextRenderer.MeasureText(g, Text, Font);
        float width = Math.Min(Width - 1, textSize.Width + 40 * s);
        var bounds = new RectangleF(Width - width - 1, 1, width, Height - 3);
        using (var path = Theme.Rounded(bounds, bounds.Height / 2))
        using (var fill = new SolidBrush(Theme.Blend(c.Surface, color, 0.16f)))
            g.FillPath(fill, path);

        float cx = bounds.X + 17 * s, cy = Height / 2f, r = 4.5f * s;
        if (_state == PillState.Active)
        {
            float halo = r + _phase * 7 * s;
            using var ring = new SolidBrush(Color.FromArgb((int)(140 * (1 - _phase)), color));
            g.FillEllipse(ring, cx - halo, cy - halo, halo * 2, halo * 2);
        }
        using (var dot = new SolidBrush(color)) g.FillEllipse(dot, cx - r, cy - r, r * 2, r * 2);

        var textArea = Rectangle.Round(new RectangleF(bounds.X + 28 * s, bounds.Y, bounds.Width - 32 * s, bounds.Height));
        TextRenderer.DrawText(g, Text, Font, textArea, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

using System.ComponentModel;

namespace SpeechApp.UI;

/// <summary>Kayan vurgulu seçenek çubuğu (dil seçimi).</summary>
public sealed class ChipSelector : AnimatedControl
{
    private string[] _items = [];
    private int _selected;
    private float _position;

    public ChipSelector()
    {
        SetStyle(ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
    }

    public event EventHandler? SelectedIndexChanged;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string[] Items
    {
        get => _items;
        set { _items = value; Invalidate(); }
    }

    [DefaultValue(0)]
    public int SelectedIndex
    {
        get => _selected;
        set
        {
            if (value < 0 || value >= _items.Length || value == _selected) return;
            _selected = value;
            AccessibleName = "Dil: " + _items[value];
            Animate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override bool Step()
    {
        _position += (_selected - _position) * 0.25f;
        if (Math.Abs(_selected - _position) > 0.01f) return true;
        _position = _selected;
        return false;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        if (_items.Length > 0) SelectedIndex = e.X * _items.Length / Math.Max(1, Width);
        base.OnMouseDown(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Left or Keys.Right || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) SelectedIndex--;
        else if (e.KeyCode == Keys.Right) SelectedIndex++;
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_items.Length == 0) return;
        var g = e.Graphics;
        var c = Theme.Colors;
        float slot = (Width - 6f) / _items.Length;

        using (var path = Theme.Rounded(new RectangleF(0, 0, Width - 1, Height - 1), Height / 2f))
        using (var back = new SolidBrush(c.Field))
            g.FillPath(back, path);
        using (var path = Theme.Rounded(new RectangleF(3 + _position * slot, 3, slot, Height - 7), Height / 2f))
        using (var fill = new SolidBrush(c.Accent))
            g.FillPath(fill, path);

        for (int i = 0; i < _items.Length; i++)
        {
            var area = Rectangle.Round(new RectangleF(3 + i * slot, 0, slot, Height - 1));
            TextRenderer.DrawText(g, _items[i], Font, area, i == _selected ? Color.White : c.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>Vurgu rengi seçimi için renk noktaları.</summary>
public sealed class SwatchPicker : AnimatedControl
{
    private int _selected;

    public SwatchPicker()
    {
        Cursor = Cursors.Hand;
        AccessibleName = "Vurgu rengi";
    }

    public event EventHandler? SelectedIndexChanged;

    [DefaultValue(0)]
    public int SelectedIndex
    {
        get => _selected;
        set
        {
            if (value < 0 || value >= Theme.Accents.Count || value == _selected) return;
            _selected = value;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        SelectedIndex = e.X * Theme.Accents.Count / Math.Max(1, Width);
        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float slot = (float)Width / Theme.Accents.Count, r = Math.Min(slot, Height) * 0.29f, cy = Height / 2f;
        for (int i = 0; i < Theme.Accents.Count; i++)
        {
            float cx = slot * i + slot / 2;
            using var brush = new SolidBrush(Theme.Accents[i]);
            e.Graphics.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
            if (i != _selected) continue;
            using var ring = new Pen(Theme.Colors.Text, 1.8f * Scale96);
            e.Graphics.DrawEllipse(ring, cx - r - 3, cy - r - 3, (r + 3) * 2, (r + 3) * 2);
        }
    }
}

/// <summary>Aç/Kapat anahtarı; CheckBox olduğu için klavye ve erişilebilirlik desteği korunur.</summary>
public sealed class ToggleSwitch : CheckBox, IThemed
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private float _position;

    public ToggleSwitch()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        AutoSize = false;
        Cursor = Cursors.Hand;
        _timer.Tick += (_, _) =>
        {
            float target = Checked ? 1f : 0f;
            _position += (target - _position) * 0.3f;
            if (Math.Abs(target - _position) < 0.01f) { _position = target; _timer.Stop(); }
            Invalidate();
        };
    }

    public void ApplyTheme() => Invalidate();

    protected override void OnCheckedChanged(EventArgs e) { _timer.Start(); base.OnCheckedChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var c = Theme.Colors;
        float s = DeviceDpi / 96f, w = 40 * s, h = 22 * s, y = (Height - h) / 2f;
        g.Clear(c.Surface);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var track = Enabled ? Theme.Blend(c.Border, c.Accent, _position) : c.Field;
        using (var path = Theme.Rounded(new RectangleF(1, y, w, h), h / 2))
        using (var brush = new SolidBrush(track))
            g.FillPath(brush, path);
        float knob = h - 6 * s;
        using (var brush = new SolidBrush(Enabled ? Color.White : c.Muted))
            g.FillEllipse(brush, 1 + 3 * s + _position * (w - knob - 6 * s), y + 3 * s, knob, knob);

        var area = new Rectangle((int)(w + 9 * s), 0, Width - (int)(w + 9 * s), Height);
        TextRenderer.DrawText(g, Text, Font, area, Enabled ? c.Text : c.Muted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}

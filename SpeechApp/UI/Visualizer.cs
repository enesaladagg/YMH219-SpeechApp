using System.ComponentModel;

namespace SpeechApp.UI;

public enum VisualizerMode { Idle, Speaking, Listening }

/// <summary>
/// Canlı ses çubukları. Dinlerken yükseklik gerçek mikrofon seviyesinden (VU-meter), okurken
/// dekoratif bir dalgadan gelir.
/// </summary>
public sealed class Visualizer : AnimatedControl
{
    private const int Bars = 36;
    private readonly float[] _heights = new float[Bars];
    private readonly Random _random = new();
    private VisualizerMode _mode;
    private float _level, _time;

    [DefaultValue(VisualizerMode.Idle)]
    public VisualizerMode Mode
    {
        get => _mode;
        set
        {
            _mode = value;
            if (value == VisualizerMode.Idle) _level = 0;
            Animate();
        }
    }

    /// <summary>Mikrofon seviyesi 0..100.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Level
    {
        set => _level = Math.Clamp(value, 0, 100) / 100f;
    }

    protected override bool Step()
    {
        _time += 0.12f;
        bool moving = _mode != VisualizerMode.Idle;
        for (int i = 0; i < Bars; i++)
        {
            float envelope = 0.35f + 0.65f * MathF.Sin(MathF.PI * (i + 0.5f) / Bars);
            float target = _mode switch
            {
                VisualizerMode.Speaking => envelope * (0.45f + 0.3f * MathF.Sin(_time * 1.7f + i * 0.6f)
                                                      + 0.2f * (float)_random.NextDouble()),
                VisualizerMode.Listening => envelope * _level * (0.7f + 0.5f * (float)_random.NextDouble()),
                _ => 0f
            };
            _heights[i] += (Math.Clamp(target, 0f, 1f) - _heights[i]) * 0.3f; // yumuşatma
            moving |= _heights[i] > 0.01f;
        }
        return moving;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        var c = Theme.Colors;
        float slot = (float)Width / Bars, bar = Math.Max(2, slot * 0.55f);
        var peak = _mode == VisualizerMode.Listening ? c.Success : c.Accent;
        for (int i = 0; i < Bars; i++)
        {
            float h = Math.Max(bar, _heights[i] * (Height - 2));
            var rect = new RectangleF(i * slot + (slot - bar) / 2, (Height - h) / 2, bar, h);
            using var brush = new SolidBrush(Theme.Blend(c.Border, peak, _heights[i] * 2.5f));
            using var path = Theme.Rounded(rect, bar / 2);
            g.FillPath(brush, path);
        }
    }
}

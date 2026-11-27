using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SpeechApp.UI;

/// <summary>
/// Özel çizilen kontrollerin ortak tabanı: çift tamponlama, DPI ölçeği ve kare zamanlayıcısı.
/// Alt sınıflar <see cref="Step"/> ile animasyonu ilerletir, false döndürünce zamanlayıcı durur.
/// </summary>
public abstract class AnimatedControl : Control, IThemed
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };

    protected AnimatedControl()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        _timer.Tick += (_, _) =>
        {
            if (!Step()) _timer.Stop();
            Invalidate();
        };
    }

    [Browsable(false)]
    protected float Scale96 => DeviceDpi / 96f;

    protected void Animate() => _timer.Start();

    protected virtual bool Step() => false;

    public virtual void ApplyTheme() => Invalidate();

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        base.OnPaint(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}

namespace SpeechApp.UI;

/// <summary>
/// Temaya uyan açılır liste. Davranış (klavye, erişilebilirlik) ComboBox'tan gelir;
/// yalnızca kapalı görünüm ve öğeler yeniden çizilir.
/// </summary>
public sealed class FlatComboBox : ComboBox, IThemed
{
    private const int WmPaint = 0x000F;

    public FlatComboBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
    }

    public void ApplyTheme()
    {
        BackColor = Theme.Colors.Field;
        ForeColor = Theme.Colors.Text;
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ItemHeight = LogicalToDeviceUnits(28);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        var c = Theme.Colors;
        bool selected = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
        using (var back = new SolidBrush(selected ? Theme.Blend(c.Field, c.Accent, 0.4f) : c.Field))
            e.Graphics.FillRectangle(back, e.Bounds);
        if (e.Index >= 0)
            TextRenderer.DrawText(e.Graphics, Items[e.Index]!.ToString(), Font,
                Rectangle.Inflate(e.Bounds, -LogicalToDeviceUnits(8), 0), c.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg != WmPaint) return;

        var c = Theme.Colors;
        using var g = Graphics.FromHwnd(Handle);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(c.Surface);
        using (var path = Theme.Rounded(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), LogicalToDeviceUnits(10)))
        using (var fill = new SolidBrush(c.Field))
        using (var border = new Pen(Focused ? c.Accent : c.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        int arrow = LogicalToDeviceUnits(34);
        var text = new Rectangle(LogicalToDeviceUnits(12), 0, Width - arrow - LogicalToDeviceUnits(12), Height);
        TextRenderer.DrawText(g, SelectedItem?.ToString() ?? "", Font, text, Enabled ? c.Text : c.Muted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        using var icon = new Font("Segoe MDL2 Assets", 8f);
        TextRenderer.DrawText(g, "", icon, new Rectangle(Width - arrow, 0, arrow, Height), c.Muted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
    }
}

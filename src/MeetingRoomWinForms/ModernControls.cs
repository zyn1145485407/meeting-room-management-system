using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MeetingRoomWinForms;

internal sealed class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorTop { get; set; } = Color.FromArgb(235, 244, 252);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorBottom { get; set; } = Color.FromArgb(246, 249, 252);

    public GradientPanel()
    {
        DoubleBuffered = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var brush = new LinearGradientBrush(ClientRectangle, ColorTop, ColorBottom, 45F);
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }
}

internal class GlassPanel : Panel
{
    private Color _fillColor = Color.FromArgb(248, 252, 255);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            BackColor = value;
            Invalidate();
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(226, 236, 245);

    public GlassPanel()
    {
        DoubleBuffered = true;
        BackColor = FillColor;
        Padding = new Padding(22);
        Margin = new Padding(12);
        Resize += (_, _) => UpdateRegion();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateRegion();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = RoundedRect(rect, Radius);
        using var shadow = RoundedRect(new Rectangle(4, 5, Width - 9, Height - 9), Radius);
        using var shadowBrush = new SolidBrush(Color.FromArgb(225, 236, 246));
        using var fillBrush = new SolidBrush(FillColor);
        using var borderPen = new Pen(BorderColor, 1F);

        e.Graphics.FillPath(shadowBrush, shadow);
        e.Graphics.FillPath(fillBrush, path);
        e.Graphics.DrawPath(borderPen, path);
        base.OnPaint(e);
    }

    private void UpdateRegion()
    {
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        var rect = new Rectangle(0, 0, Width, Height);
        using var path = RoundedRect(rect, Radius);
        Region?.Dispose();
        Region = new Region(path);
    }

    private static GraphicsPath RoundedRect(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 1)
        {
            path.AddRectangle(rect);
            return path;
        }

        var d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal class ModernButton : Button
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 14;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalBack { get; set; } = Ui.Accent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverBack { get; set; } = Ui.AccentDark;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveBack { get; set; } = Ui.Accent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalFore { get; set; } = Color.White;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveFore { get; set; } = Color.White;
    private bool _hover;

    public ModernButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        DoubleBuffered = true;
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var active = Tag?.ToString() == "active";
        var back = active ? ActiveBack : _hover ? HoverBack : NormalBack;
        var fore = active ? ActiveFore : NormalFore;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);

        using var clearBrush = new SolidBrush(Parent?.BackColor ?? BackColor);
        e.Graphics.FillRectangle(clearBrush, ClientRectangle);

        using var path = RoundedRect(rect, Radius);
        using var brush = new SolidBrush(back);
        e.Graphics.FillPath(brush, path);

        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
        flags |= Padding.Left == 0 ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left;

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            new Rectangle(Padding.Left, 0, Width - Padding.Left - 12, Height),
            fore,
            flags);
    }

    protected override bool ShowFocusCues => false;

    private static GraphicsPath RoundedRect(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 1)
        {
            path.AddRectangle(rect);
            return path;
        }

        var d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

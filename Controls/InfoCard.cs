using NetCheck.Helpers;

namespace NetCheck.Controls;

/// <summary>Başlık, durum göstergesi ve değerden oluşan bilgi kartı.</summary>
public sealed class InfoCard : Panel
{
    private readonly Label _title;
    private readonly Label _value;
    private Color _indicator = Theme.Accent;

    public InfoCard(string title)
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = Theme.Card;
        Margin = new Padding(6);
        Padding = new Padding(20, 14, 14, 12);

        _title = new Label
        {
            Text = title, Dock = DockStyle.Top, Height = 28,
            ForeColor = Theme.Muted, Font = new Font("Segoe UI", 10)
        };
        _value = new Label
        {
            Text = "-", Dock = DockStyle.Fill, AutoEllipsis = true,
            ForeColor = Theme.Text, Font = new Font("Segoe UI Semibold", 13)
        };
        Controls.Add(_value);
        Controls.Add(_title);
    }

    public void SetValue(string value, Color? indicator = null)
    {
        _value.Text = value;
        _indicator = indicator ?? Theme.Accent;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var bar = new SolidBrush(_indicator);
        e.Graphics.FillRectangle(bar, 0, 0, 5, Height);
        using var border = new Pen(Theme.Border);
        e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
    }
}

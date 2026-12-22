using System.Drawing.Drawing2D;
using NetCheck.Helpers;
using NetCheck.Models;

namespace NetCheck.Controls;

/// <summary>Yanıt sürelerini çizer; kayıp paketler kırmızı çarpı ile gösterilir.</summary>
public sealed class PingChart : Control
{
    private IReadOnlyList<PingSample> _samples = Array.Empty<PingSample>();

    public PingChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Card;
        Dock = DockStyle.Fill;
    }

    public void SetSamples(IReadOnlyList<PingSample> samples)
    {
        _samples = samples;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float scale = DeviceDpi / 96f;
        var area = new RectangleF(55 * scale, 30 * scale, Width - 75 * scale, Height - 55 * scale);
        using var muted = new SolidBrush(Theme.Muted);
        g.DrawString("Yanıt süresi (ms)", Font, muted, 8 * scale, 6 * scale);
        if (area.Width <= 0 || area.Height <= 0) return;
        if (_samples.Count == 0)
        {
            g.DrawString("Grafik için ping testi başlatın.", Font, muted, area.Left, area.Top + area.Height / 2);
            return;
        }

        long max = Math.Max(10, _samples.Max(s => s.RoundtripMs));
        max = (long)(Math.Ceiling(max * 1.15 / 10) * 10);

        using var gridPen = new Pen(Theme.Border);
        for (int i = 0; i <= 4; i++)
        {
            float y = area.Bottom - area.Height * i / 4;
            g.DrawLine(gridPen, area.Left, y, area.Right, y);
            g.DrawString((max * i / 4.0).ToString("0.#"), Font, muted, 8 * scale, y - 8 * scale);
        }

        float step = _samples.Count > 1 ? area.Width / (_samples.Count - 1) : 0;
        using var line = new Pen(Theme.Accent, 2 * scale);
        using var lost = new Pen(Theme.Danger, 2 * scale);
        using var dot = new SolidBrush(Theme.Accent);
        PointF? previous = null;
        float r = 3.5f * scale;
        for (int i = 0; i < _samples.Count; i++)
        {
            float x = area.Left + step * i;
            if (!_samples[i].Success)
            {
                float y = area.Bottom - r;
                g.DrawLine(lost, x - r, y - r, x + r, y + r);
                g.DrawLine(lost, x - r, y + r, x + r, y - r);
                previous = null;
                continue;
            }
            var point = new PointF(x, area.Bottom - area.Height * _samples[i].RoundtripMs / max);
            if (previous.HasValue) g.DrawLine(line, previous.Value, point);
            g.FillEllipse(dot, point.X - r, point.Y - r, r * 2, r * 2);
            previous = point;
        }
        g.DrawString($"1 → {_samples.Count}. istek", Font, muted, area.Left, area.Bottom + 6 * scale);
    }
}

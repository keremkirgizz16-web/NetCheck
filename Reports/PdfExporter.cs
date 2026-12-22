using System.Drawing.Printing;
using NetCheck.Helpers;
using NetCheck.Models;

namespace NetCheck.Reports;

/// <summary>Windows ile gelen "Microsoft Print to PDF" yazıcısını kullanır.</summary>
public static class PdfExporter
{
    private const string PrinterName = "Microsoft Print to PDF";

    public static void Export(string path, IReadOnlyList<TestRecord> records)
    {
        using var document = new PrintDocument { DocumentName = "NetCheck Raporu" };
        document.PrinterSettings.PrinterName = PrinterName;
        if (!document.PrinterSettings.IsValid)
            throw new InvalidOperationException(
                $"\"{PrinterName}\" yazıcısı bulunamadı. Windows Özellikleri'nden etkinleştirin veya CSV kullanın.");

        document.PrinterSettings.PrintToFile = true;
        document.PrinterSettings.PrintFileName = path;
        document.PrintController = new StandardPrintController();
        document.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);

        using var title = new Font("Segoe UI", 16, FontStyle.Bold);
        using var bold = new Font("Segoe UI", 10, FontStyle.Bold);
        using var body = new Font("Segoe UI", 9);

        var blocks = new Queue<(string Text, Font Font)>();
        blocks.Enqueue(("NetCheck Ağ Tanılama Raporu", title));
        blocks.Enqueue(($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}   Kayıt sayısı: {records.Count}", body));
        foreach (var r in records)
        {
            blocks.Enqueue(($"{r.Time:dd.MM.yyyy HH:mm:ss}  |  {r.Type}  |  {Format.Status(r.Status)}", bold));
            blocks.Enqueue(($"Hedef: {r.Target}\n{r.Detail}\nIP: {r.LocalIp}   Ağ geçidi: {r.Gateway}\nDNS: {r.Dns}", body));
        }

        int page = 0;
        document.PrintPage += (_, e) =>
        {
            var g = e.Graphics!;
            var area = e.MarginBounds;
            float y = area.Top;
            page++;
            while (blocks.Count > 0)
            {
                var (text, font) = blocks.Peek();
                float height = g.MeasureString(text, font, area.Width).Height + 6;
                if (y + height > area.Bottom && y > area.Top) break;
                g.DrawString(text, font, Brushes.Black, new RectangleF(area.Left, y, area.Width, height));
                y += height;
                blocks.Dequeue();
            }
            g.DrawString($"Sayfa {page}", body, Brushes.Gray, area.Left, area.Bottom + 10);
            e.HasMorePages = blocks.Count > 0;
        };
        document.Print();
    }
}

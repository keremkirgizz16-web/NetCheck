using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Reports;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class ReportsPage : PageBase
{
    private readonly DataGridView _grid =
        Ui.Grid("Tarih", "Test", "Hedef", "Sonuç", "Ayrıntı", "IP", "DNS");
    private readonly Button _csv;
    private readonly Button _pdf;
    private readonly Button _clear;

    public ReportsPage(AppServices services) : base(services, "Raporlama")
    {
        _csv = Ui.Button("CSV Aktar", async (_, _) => await ExportAsync(pdf: false));
        _pdf = Ui.Button("PDF Aktar", async (_, _) => await ExportAsync(pdf: true));
        _clear = Ui.Button("Geçmişi Temizle", (_, _) => ClearHistory(), primary: false);
        Toolbar.Controls.AddRange(new Control[] { _csv, _pdf, _clear });
        _grid.Columns[1].FillWeight = 60;
        _grid.Columns[3].FillWeight = 60;
        _grid.Columns[4].FillWeight = 220;
        Body.Controls.Add(_grid);
    }

    public override Task ActivateAsync()
    {
        Fill();
        return Task.CompletedTask;
    }

    private void Fill()
    {
        _grid.Rows.Clear();
        foreach (var r in Services.Reports.Records.Reverse())
        {
            int row = _grid.Rows.Add(r.Time.ToString("dd.MM.yyyy HH:mm:ss"), r.Type, r.Target,
                Format.Status(r.Status), r.Detail, r.LocalIp, r.Dns);
            _grid.Rows[row].Cells[3].Style.ForeColor = Theme.ForStatus(r.Status);
        }
        SetStatus(Services.Reports.LastError ?? $"{Services.Reports.Records.Count} kayıt");
    }

    private async Task ExportAsync(bool pdf)
    {
        var records = Services.Reports.Records.ToList();
        if (records.Count == 0)
        {
            SetStatus("Dışa aktarılacak kayıt yok. Önce bir test yapın.", Theme.Warning);
            return;
        }
        var extension = pdf ? "pdf" : "csv";
        using var dialog = new SaveFileDialog
        {
            Filter = $"{extension.ToUpperInvariant()} dosyası|*.{extension}",
            FileName = $"NetCheck_{DateTime.Now:yyyyMMdd_HHmm}.{extension}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        var path = dialog.FileName;

        await RunAsync("Rapor oluşturuluyor...", _ => Task.Run(() =>
        {
            if (pdf) PdfExporter.Export(path, records);
            else CsvExporter.Export(path, records);
        }), _csv, _pdf, _clear);
    }

    private void ClearHistory()
    {
        if (MessageBox.Show(this, "Tüm test geçmişi silinsin mi?", "NetCheck",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        Services.Reports.Clear();
        Fill();
    }
}

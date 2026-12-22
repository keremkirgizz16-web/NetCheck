using System.Net.Sockets;
using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Models;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class PingPage : PageBase
{
    private readonly TextBox _host = Ui.TextBox("1.1.1.1", 240);
    private readonly NumericUpDown _count = new()
    {
        Minimum = 1, Maximum = 100, Value = 10, Width = 70,
        BackColor = Theme.CardAlt, ForeColor = Theme.Text, Margin = new Padding(0, 6, 12, 0)
    };
    private readonly Button _start;
    private readonly Button _stop;
    private readonly PingChart _chart = new();
    private readonly Label _summary = Ui.Label("Henüz test yapılmadı", 11, bold: true);
    private readonly DataGridView _grid = Ui.Grid("No", "Sonuç", "Süre (ms)", "Açıklama");

    public PingPage(AppServices services) : base(services, "Ping Testi")
    {
        _start = Ui.Button("Başlat", async (_, _) => await StartAsync());
        _stop = Ui.Button("Durdur", (_, _) => Cancel(), primary: false);
        Toolbar.Controls.AddRange(new Control[]
        {
            Ui.Label("Hedef:"), _host, Ui.Label("İstek sayısı:"), _count, _start, _stop
        });

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        _summary.Margin = new Padding(6);
        layout.Controls.Add(_summary, 0, 0);
        layout.Controls.Add(_chart, 0, 1);
        layout.Controls.Add(_grid, 0, 2);
        Body.Controls.Add(layout);
    }

    private async Task StartAsync()
    {
        if (!HostValidator.TryNormalize(_host.Text, out var host))
        {
            SetStatus("Geçerli bir IP adresi veya alan adı girin (ör. example.com).", Theme.Danger);
            return;
        }
        int count = (int)_count.Value;

        await RunAsync($"{host} adresine ping gönderiliyor...", async token =>
        {
            var statistics = new PingStatistics();
            _grid.Rows.Clear();
            _chart.SetSamples(statistics.Samples);
            _summary.Text = "Test sürüyor...";
            var snapshot = Services.Snapshot ?? await Services.RefreshAsync(token);
            try
            {
                var address = await Services.Ping.ResolveAsync(host, token);
                for (int i = 1; i <= count; i++)
                {
                    token.ThrowIfCancellationRequested();
                    var sample = await Services.Ping.SendAsync(address, i);
                    if (IsDisposed) return;
                    statistics.Add(sample);
                    _grid.Rows.Add(i, sample.Success ? "Başarılı" : "Başarısız",
                        sample.Success ? sample.RoundtripMs.ToString() : "-", sample.Message);
                    if (_grid.Visible && _grid.DisplayedRowCount(false) > 0)
                        _grid.FirstDisplayedScrollingRowIndex = _grid.Rows.Count - 1;
                    _summary.Text = statistics.Summary();
                    _chart.SetSamples(statistics.Samples);
                    if (i < count) await Task.Delay(700, token);
                }
                Record(host, statistics, snapshot);
            }
            catch (SocketException ex)
            {
                _summary.Text = "Hedef adı çözümlenemedi.";
                Services.Reports.Add("Ping", host, TestStatus.Failed, "Ad çözümlenemedi: " + ex.Message, snapshot);
            }
            catch (OperationCanceledException)
            {
                if (statistics.Sent > 0) Record(host, statistics, snapshot, " (yarıda durduruldu)");
                else _summary.Text = "Test durduruldu.";
                throw;
            }
        }, _start, _host, _count);
    }

    private void Record(string host, PingStatistics statistics, NetworkSnapshot snapshot, string note = "")
    {
        var status = statistics.Received == 0 ? TestStatus.Failed
            : statistics.Lost > 0 ? TestStatus.Warning : TestStatus.Success;
        Services.Reports.Add("Ping", host, status, statistics.Summary() + note, snapshot);
    }
}

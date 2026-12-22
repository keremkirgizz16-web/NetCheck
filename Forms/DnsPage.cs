using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Models;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class DnsPage : PageBase
{
    private readonly TextBox _host = Ui.TextBox("www.microsoft.com", 260);
    private readonly Button _test;
    private readonly Label _servers = Ui.Label("DNS sunucuları okunuyor...", 10, muted: true);
    private readonly DataGridView _grid = Ui.Grid("Sunucu", "Sonuç", "Süre (ms)", "Açıklama");

    public DnsPage(AppServices services) : base(services, "DNS Testi")
    {
        _test = Ui.Button("Test Et", async (_, _) => await TestAsync());
        Toolbar.Controls.AddRange(new Control[] { Ui.Label("Alan adı:"), _host, _test });
        _grid.Columns[2].FillWeight = 40;
        _grid.Columns[3].FillWeight = 180;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _servers.Margin = new Padding(6);
        layout.Controls.Add(_servers, 0, 0);
        layout.Controls.Add(_grid, 0, 1);
        Body.Controls.Add(layout);
    }

    public override Task ActivateAsync() => RunAsync("DNS sunucuları okunuyor...", async token =>
    {
        ShowServers(await Services.RefreshAsync(token));
    }, _test);

    private void ShowServers(NetworkSnapshot snapshot) =>
        _servers.Text = "Aktif adaptörün DNS sunucuları: " + snapshot.Dns;

    private async Task TestAsync()
    {
        if (!HostValidator.TryNormalize(_host.Text, out var host) || Uri.CheckHostName(host) != UriHostNameType.Dns)
        {
            SetStatus("Geçerli bir alan adı girin (IP adresi veya URL değil).", Theme.Danger);
            return;
        }

        await RunAsync($"{host} sorgulanıyor...", async token =>
        {
            _grid.Rows.Clear();
            var snapshot = await Services.RefreshAsync(token);
            ShowServers(snapshot);
            Show(await Services.Dns.ResolveWithSystemAsync(host, token), host, snapshot);
            foreach (var server in snapshot.Active?.DnsServers ?? new List<string>())
                Show(await Services.Dns.QueryServerAsync(server, host, token), host, snapshot);
        }, _test, _host);
    }

    private void Show(DnsResult result, string host, NetworkSnapshot snapshot)
    {
        int row = _grid.Rows.Add(result.Server, Format.Status(result.Status),
            result.ElapsedMs.ToString("0.0"), result.Detail);
        _grid.Rows[row].Cells[1].Style.ForeColor = Theme.ForStatus(result.Status);
        Services.Reports.Add("DNS", $"{host} @ {result.Server}", result.Status,
            $"{result.ElapsedMs:0.0} ms - {result.Detail}", snapshot);
    }
}

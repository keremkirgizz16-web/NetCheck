using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class IpPage : PageBase
{
    private readonly DataGridView _grid = Ui.Grid("Adaptör", "Özellik", "Değer");
    private readonly Button _refresh;

    public IpPage(AppServices services) : base(services, "IP Analizi")
    {
        _refresh = Ui.Button("Analiz Et", async (_, _) => await LoadAsync());
        Toolbar.Controls.Add(_refresh);
        _grid.Columns[0].FillWeight = 25;
        _grid.Columns[1].FillWeight = 25;
        _grid.Columns[2].FillWeight = 50;
        Body.Controls.Add(_grid);
    }

    public override Task ActivateAsync() => LoadAsync();

    private Task LoadAsync() => RunAsync("IP yapılandırması okunuyor...", async token =>
    {
        var snapshot = await Services.RefreshAsync(token);
        _grid.Rows.Clear();
        foreach (var a in snapshot.Adapters.Where(x => x.IsUp))
        {
            void Row(string key, string value) => _grid.Rows.Add(a.Name, key, value);

            Row("Açıklama", a.Description + (a == snapshot.Active ? "  (aktif)" : ""));
            Row("Tür", a.Kind);
            foreach (var ip in a.Addresses)
                Row(ip.IsIPv6 ? "IPv6 adresi" : "IPv4 adresi",
                    ip.IsIPv6 ? $"{ip.Address}/{ip.PrefixLength}"
                              : $"{ip.Address}/{ip.PrefixLength}  (maske {ip.Mask})");
            Row("Ağ geçidi", a.Gateways.Count > 0 ? string.Join(", ", a.Gateways) : "Yok");
            Row("DNS", a.DnsServers.Count > 0 ? string.Join(", ", a.DnsServers) : "Yok");
            Row("DHCP (IPv4)", a.DhcpEnabled switch { true => "Açık", false => "Kapalı", null => "Bilinmiyor" });
            Row("MAC", a.Mac.Length > 0 ? a.Mac : "Yok");
            Row("Arayüz metriği", a.Metric?.ToString() ?? "Bilinmiyor");
            Row("Ağ profili", a.ProfileName ?? "Bilinmiyor");
        }
    }, _refresh);
}

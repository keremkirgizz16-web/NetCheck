using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Models;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class DashboardPage : PageBase
{
    private readonly InfoCard _internet = new("İnternet bağlantısı");
    private readonly InfoCard _ip = new("Yerel IP adresi");
    private readonly InfoCard _gateway = new("Varsayılan ağ geçidi");
    private readonly InfoCard _dns = new("DNS sunucuları");
    private readonly InfoCard _adapter = new("Aktif ağ adaptörü");
    private readonly InfoCard _last = new("Son bağlantı testi");
    private readonly Button _refresh;

    public DashboardPage(AppServices services) : base(services, "Dashboard")
    {
        _refresh = Ui.Button("Yenile", async (_, _) => await LoadAsync());
        Toolbar.Controls.Add(_refresh);

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
        for (int i = 0; i < 3; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
        for (int i = 0; i < 2; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        grid.Controls.AddRange(new Control[] { _internet, _ip, _gateway, _dns, _adapter, _last });
        Body.Controls.Add(grid);
    }

    public override Task ActivateAsync() => LoadAsync();

    private Task LoadAsync() => RunAsync("Ağ bilgileri okunuyor...", async token =>
    {
        ShowLastTest();
        _internet.SetValue("Kontrol ediliyor...", Theme.Muted);
        var snapshot = await Services.RefreshAsync(token);
        _ip.SetValue(snapshot.LocalIp);
        _gateway.SetValue(snapshot.Gateway);
        _dns.SetValue(snapshot.Dns);
        var active = snapshot.Active;
        _adapter.SetValue(active == null
            ? "Aktif adaptör yok"
            : $"{active.Name} ({active.Kind})\n{Format.Speed(active.SpeedBps)}",
            active == null ? Theme.Danger : Theme.Success);

        var check = await Services.Connectivity.CheckInternetAsync(token);
        _internet.SetValue(check.Status switch
        {
            TestStatus.Success => "Bağlı",
            TestStatus.Warning => "Sınırlı / doğrulanamadı",
            _ => "Bağlantı yok"
        }, Theme.ForStatus(check.Status));
    }, _refresh);

    private void ShowLastTest()
    {
        var last = Services.Reports.Records.LastOrDefault(r => r.Type == ConnectivityPage.RecordType);
        if (last == null) _last.SetValue("Henüz test yapılmadı", Theme.Muted);
        else _last.SetValue($"{Format.Status(last.Status)}\n{last.Time:dd.MM.yyyy HH:mm}", Theme.ForStatus(last.Status));
    }
}

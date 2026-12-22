using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Models;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class ConnectivityPage : PageBase
{
    public const string RecordType = "Bağlantı";

    private readonly InfoCard _gateway = new("1. Varsayılan ağ geçidi");
    private readonly InfoCard _internet = new("2. İnternet erişimi");
    private readonly InfoCard _dns = new("3. DNS çözümleme");
    private readonly Button _run;

    public ConnectivityPage(AppServices services) : base(services, "Bağlantı Testi")
    {
        _run = Ui.Button("Testi Başlat", async (_, _) => await RunTestsAsync());
        Toolbar.Controls.Add(_run);

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 3; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 3));
        grid.Controls.AddRange(new Control[] { _gateway, _internet, _dns });
        Body.Controls.Add(grid);
    }

    private Task RunTestsAsync() => RunAsync("Bağlantı testleri çalışıyor...", async token =>
    {
        foreach (var card in new[] { _gateway, _internet, _dns }) card.SetValue("Bekliyor...", Theme.Muted);
        var snapshot = await Services.RefreshAsync(token);
        var results = new List<CheckResult>
        {
            Show(_gateway, await Services.Connectivity.CheckGatewayAsync(snapshot, token)),
            Show(_internet, await Services.Connectivity.CheckInternetAsync(token)),
            Show(_dns, await Services.Connectivity.CheckDnsAsync(token))
        };
        var overall = results.Max(r => r.Status); // en kötü durum
        var detail = string.Join(" | ", results.Select(r => $"{r.Name}: {Format.Status(r.Status)} ({r.Detail})"));
        Services.Reports.Add(RecordType, "Ağ geçidi, internet, DNS", overall, detail, snapshot);
    }, _run);

    private static CheckResult Show(InfoCard card, CheckResult result)
    {
        card.SetValue($"{Format.Status(result.Status)} - {result.Target}\n{result.Detail}",
            Theme.ForStatus(result.Status));
        return result;
    }
}

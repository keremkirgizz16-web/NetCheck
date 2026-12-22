using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class AdaptersPage : PageBase
{
    private readonly DataGridView _grid =
        Ui.Grid("Adaptör adı", "Tür", "Durum", "MAC adresi", "Hız", "Sanal", "Açıklama");
    private readonly ComboBox _filter = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = 140, FlatStyle = FlatStyle.Flat,
        BackColor = Theme.CardAlt, ForeColor = Theme.Text, Margin = new Padding(0, 6, 12, 0)
    };
    private readonly Button _refresh;

    public AdaptersPage(AppServices services) : base(services, "Ağ Adaptörleri")
    {
        _filter.Items.AddRange(new object[] { "Tümü", "Wi-Fi", "Ethernet", "Diğer" });
        _filter.SelectedIndex = 0;
        _filter.SelectedIndexChanged += (_, _) => Fill();
        _refresh = Ui.Button("Yenile", async (_, _) => await LoadAsync());
        Toolbar.Controls.AddRange(new Control[] { Ui.Label("Tür:"), _filter, _refresh });
        _grid.Columns[6].FillWeight = 200;
        Body.Controls.Add(_grid);
    }

    public override Task ActivateAsync() => LoadAsync();

    private Task LoadAsync() => RunAsync("Adaptörler okunuyor...", async token =>
    {
        await Services.RefreshAsync(token);
        Fill();
    }, _refresh);

    private void Fill()
    {
        _grid.Rows.Clear();
        var selected = _filter.SelectedItem as string;
        foreach (var a in Services.Snapshot?.Adapters ?? new())
        {
            if (selected != "Tümü" && a.Kind != selected) continue;
            int row = _grid.Rows.Add(a.Name, a.Kind, a.IsUp ? "Bağlı" : "Bağlı değil",
                a.Mac.Length > 0 ? a.Mac : "Yok", Format.Speed(a.SpeedBps), Format.YesNo(a.IsVirtual), a.Description);
            _grid.Rows[row].Cells[2].Style.ForeColor = a.IsUp ? Theme.Success : Theme.Muted;
        }
    }
}

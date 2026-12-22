using NetCheck.Helpers;
using NetCheck.Services;

namespace NetCheck.Forms;

public sealed class MainForm : Form
{
    private readonly Panel _content = new() { Dock = DockStyle.Fill };
    private readonly List<(Button Button, PageBase Page)> _navigation = new();

    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "NetCheck - Ağ Tanılama ve Analiz";
        Font = new Font("Segoe UI", 10);
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(960, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var services = new AppServices();
        var sidebar = new FlowLayoutPanel
        {
            Dock = DockStyle.Left, Width = 220, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, BackColor = Theme.Sidebar, Padding = new Padding(10)
        };
        sidebar.Controls.Add(new Label
        {
            Text = "NetCheck", Width = 195, Height = 64, ForeColor = Theme.Accent,
            Font = new Font("Segoe UI", 18, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
        });

        PageBase[] pages =
        {
            new DashboardPage(services), new IpPage(services), new PingPage(services), new DnsPage(services),
            new AdaptersPage(services), new ConnectivityPage(services), new ReportsPage(services)
        };
        foreach (var page in pages)
        {
            var button = new Button
            {
                Text = page.Title, Width = 195, Height = 42, FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0),
                ForeColor = Theme.Text, BackColor = Theme.Sidebar, Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += async (_, _) => await ShowPageAsync(page);
            sidebar.Controls.Add(button);
            _navigation.Add((button, page));
            page.Visible = false;
            _content.Controls.Add(page);
        }

        // Doldurulan panel önce eklenmeli; sol panel yerini ondan önce alır.
        Controls.Add(_content);
        Controls.Add(sidebar);
        ResumeLayout(false);
        PerformLayout();

        Shown += async (_, _) => await ShowPageAsync(pages[0]);
        FormClosing += (_, _) => { foreach (var item in _navigation) item.Page.Cancel(); };
    }

    private async Task ShowPageAsync(PageBase target)
    {
        foreach (var (button, page) in _navigation)
        {
            page.Visible = page == target;
            button.BackColor = page == target ? Theme.Accent : Theme.Sidebar;
        }
        await target.ActivateAsync();
    }
}

using NetCheck.Controls;
using NetCheck.Helpers;
using NetCheck.Services;

namespace NetCheck.Forms;

/// <summary>Ortak sayfa düzeni: başlık, araç çubuğu, içerik ve durum satırı.</summary>
public abstract class PageBase : UserControl
{
    protected readonly AppServices Services;
    protected readonly FlowLayoutPanel Toolbar;
    protected readonly Panel Body;
    private readonly Label _status;
    private bool _busy;
    private CancellationTokenSource? _cancel;

    public string Title { get; }

    protected PageBase(AppServices services, string title)
    {
        Services = services;
        Title = title;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        Padding = new Padding(20);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var heading = Ui.Label(title, 18, bold: true);
        heading.Margin = new Padding(6, 0, 0, 12);
        Toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(6, 0, 6, 10)
        };
        Body = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        _status = Ui.Label("Hazır", 9, muted: true);
        _status.Margin = new Padding(6, 10, 6, 0);

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(Toolbar, 0, 1);
        layout.Controls.Add(Body, 0, 2);
        layout.Controls.Add(_status, 0, 3);
        Controls.Add(layout);
    }

    /// <summary>Sayfa görünür olduğunda çağrılır.</summary>
    public virtual Task ActivateAsync() => Task.CompletedTask;

    public void Cancel() => _cancel?.Cancel();

    protected void SetStatus(string text, Color? color = null)
    {
        _status.Text = text;
        _status.ForeColor = color ?? Theme.Muted;
    }

    /// <summary>Uzun işlemi arayüzü dondurmadan, hata yönetimiyle çalıştırır.</summary>
    protected async Task RunAsync(string message, Func<CancellationToken, Task> action, params Control[] disable)
    {
        if (_busy) return;
        _busy = true;
        using var cancel = new CancellationTokenSource();
        _cancel = cancel;
        foreach (var control in disable) control.Enabled = false;
        SetStatus(message);
        try
        {
            await action(cancel.Token);
            if (IsDisposed) return;
            if (Services.Reports.LastError is { } error) SetStatus(error, Theme.Warning);
            else if (Services.Snapshot?.Warning is { } warning) SetStatus("Kısmi veri. " + warning, Theme.Warning);
            else SetStatus($"Tamamlandı ({DateTime.Now:HH:mm:ss})");
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) SetStatus("İşlem durduruldu.", Theme.Warning);
        }
        catch (Exception ex)
        {
            // Arayüz sınırı: beklenmeyen hata uygulamayı kapatmasın, kullanıcıya gösterilsin.
            if (!IsDisposed) SetStatus("Hata: " + ex.Message, Theme.Danger);
        }
        finally
        {
            _busy = false;
            _cancel = null;
            if (!IsDisposed)
                foreach (var control in disable) control.Enabled = true;
        }
    }
}

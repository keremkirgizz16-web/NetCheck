using NetCheck.Models;

namespace NetCheck.Services;

/// <summary>Sayfaların paylaştığı servisler ve son ağ görüntüsü.</summary>
public sealed class AppServices
{
    public NetworkService Network { get; }
    public PingService Ping { get; } = new();
    public DnsService Dns { get; } = new();
    public ConnectivityService Connectivity { get; }
    public ReportService Reports { get; } = new();
    public NetworkSnapshot? Snapshot { get; private set; }

    public AppServices()
    {
        Network = new NetworkService(new PowerShellService());
        Connectivity = new ConnectivityService(Ping, Dns);
    }

    public async Task<NetworkSnapshot> RefreshAsync(CancellationToken token = default) =>
        Snapshot = await Network.GetSnapshotAsync(token);
}

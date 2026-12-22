using System.Net.Http;
using System.Net;
using System.Net.Sockets;
using NetCheck.Models;

namespace NetCheck.Services;

public sealed class ConnectivityService
{
    private const string ProbeUrl = "http://www.msftconnecttest.com/connecttest.txt";
    private const string ProbeText = "Microsoft Connect Test";
    private const string DnsProbeHost = "www.microsoft.com";

    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(6),
        MaxResponseContentBufferSize = 64 * 1024
    };

    private readonly PingService _ping;
    private readonly DnsService _dns;

    public ConnectivityService(PingService ping, DnsService dns)
    {
        _ping = ping;
        _dns = dns;
    }

    public async Task<CheckResult> CheckInternetAsync(CancellationToken token = default)
    {
        const string name = "İnternet erişimi";
        string detail;
        try
        {
            using var response = await Http.GetAsync(ProbeUrl, token);
            var body = await response.Content.ReadAsStringAsync(token);
            if (response.IsSuccessStatusCode && body.Trim() == ProbeText)
                return new(name, TestStatus.Success, ProbeUrl, "HTTP testi başarılı");
            detail = $"Beklenmeyen yanıt (HTTP {(int)response.StatusCode}). Oturum açma sayfası (captive portal) veya vekil sunucu olabilir.";
            return new(name, TestStatus.Warning, ProbeUrl, detail);
        }
        catch (HttpRequestException ex) { detail = ex.Message; }
        catch (TaskCanceledException) when (!token.IsCancellationRequested) { detail = "HTTP zaman aşımı"; }

        return await CanConnectAsync("1.1.1.1", 443, token)
            ? new(name, TestStatus.Warning, "1.1.1.1:443", "IP bağlantısı var ancak HTTP testi başarısız: " + detail)
            : new(name, TestStatus.Failed, ProbeUrl, detail);
    }

    public async Task<CheckResult> CheckGatewayAsync(NetworkSnapshot snapshot, CancellationToken token = default)
    {
        const string name = "Varsayılan ağ geçidi";
        var gateways = snapshot.Active?.Gateways;
        var gateway = gateways?.FirstOrDefault(g => !g.Contains(':')) ?? gateways?.FirstOrDefault();
        if (gateway == null || !IPAddress.TryParse(gateway, out var address))
            return new(name, TestStatus.Failed, "-", "Ağ geçidi bulunamadı");

        for (int i = 1; i <= 3; i++)
        {
            token.ThrowIfCancellationRequested();
            var sample = await _ping.SendAsync(address, i);
            if (sample.Success)
                return new(name, TestStatus.Success, gateway, $"Yanıt süresi {sample.RoundtripMs} ms");
        }
        return new(name, TestStatus.Warning, gateway,
            "Ping yanıtı yok. Bazı yönlendiriciler ICMP'yi engeller; erişim doğrulanamadı.");
    }

    public async Task<CheckResult> CheckDnsAsync(CancellationToken token = default)
    {
        var result = await _dns.ResolveWithSystemAsync(DnsProbeHost, token);
        return new("DNS çözümleme", result.Status, DnsProbeHost, $"{result.ElapsedMs:0} ms - {result.Detail}");
    }

    private static async Task<bool> CanConnectAsync(string ip, int port, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(IPAddress.Parse(ip), port, timeout.Token);
            return true;
        }
        catch (SocketException) { return false; }
        catch (OperationCanceledException) when (!token.IsCancellationRequested) { return false; }
    }
}

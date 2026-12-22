using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using NetCheck.Models;

namespace NetCheck.Services;

public sealed class PingService
{
    public const int TimeoutMs = 3000;

    /// <summary>Adı bir kez çözer; böylece DNS süresi ping süresine karışmaz.</summary>
    public async Task<IPAddress> ResolveAsync(string host, CancellationToken token)
    {
        if (IPAddress.TryParse(host, out var ip)) return ip;
        var addresses = await Dns.GetHostAddressesAsync(host, token);
        return addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
               ?? addresses.FirstOrDefault()
               ?? throw new SocketException((int)SocketError.HostNotFound);
    }

    public async Task<PingSample> SendAsync(IPAddress address, int sequence)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(address, TimeoutMs);
            return reply.Status == IPStatus.Success
                ? new PingSample(sequence, true, reply.RoundtripTime, $"{reply.Address} yanıt verdi")
                : new PingSample(sequence, false, 0, Describe(reply.Status));
        }
        catch (PingException ex)
        {
            return new PingSample(sequence, false, 0, ex.InnerException?.Message ?? ex.Message);
        }
    }

    private static string Describe(IPStatus status) => status switch
    {
        IPStatus.TimedOut => "Zaman aşımı",
        IPStatus.DestinationHostUnreachable => "Hedef ana bilgisayara ulaşılamıyor",
        IPStatus.DestinationNetworkUnreachable => "Hedef ağa ulaşılamıyor",
        IPStatus.TtlExpired => "TTL süresi doldu",
        _ => "Hata: " + status
    };
}

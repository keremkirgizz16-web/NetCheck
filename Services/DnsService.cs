using System.IO;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using NetCheck.Models;

namespace NetCheck.Services;

public sealed class DnsService
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(3);

    /// <summary>Windows çözümleyicisini kullanır (önbellek dahil).</summary>
    public async Task<DnsResult> ResolveWithSystemAsync(string host, CancellationToken token = default)
    {
        const string server = "Windows çözümleyici";
        var watch = Stopwatch.StartNew();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, timeout.Token)
                .WaitAsync(timeout.Token);
            return new DnsResult(server, addresses.Length > 0 ? TestStatus.Success : TestStatus.Failed,
                watch.Elapsed.TotalMilliseconds,
                addresses.Length > 0 ? string.Join(", ", addresses.Select(a => a.ToString())) : "Adres dönmedi");
        }
        catch (SocketException ex)
        {
            var reason = ex.SocketErrorCode switch
            {
                SocketError.HostNotFound => "Alan adı bulunamadı. Yazımı kontrol edin.",
                SocketError.TryAgain => "DNS sunucusu geçici olarak yanıt veremiyor.",
                SocketError.NoData => "Alan adı var ancak IP adresi kaydı yok.",
                _ => ex.Message
            };
            return new DnsResult(server, TestStatus.Failed, watch.Elapsed.TotalMilliseconds, reason);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return new DnsResult(server, TestStatus.Failed, watch.Elapsed.TotalMilliseconds, "Zaman aşımı");
        }
    }

    /// <summary>Yapılandırılmış DNS sunucusuna doğrudan UDP A sorgusu gönderir.</summary>
    public async Task<DnsResult> QueryServerAsync(string server, string host, CancellationToken token = default)
    {
        var watch = Stopwatch.StartNew();
        DnsResult Result(TestStatus status, string detail) =>
            new(server, status, watch.Elapsed.TotalMilliseconds, detail);

        if (!IPAddress.TryParse(server, out var address))
            return Result(TestStatus.Failed, "Geçersiz sunucu adresi");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(Timeout);
        try
        {
            ushort id = (ushort)RandomNumberGenerator.GetInt32(ushort.MaxValue);
            var query = BuildQuery(id, host);
            using var udp = new UdpClient(address.AddressFamily);
            udp.Connect(address, 53);
            watch.Restart();
            await udp.SendAsync(query, timeout.Token);
            var response = (await udp.ReceiveAsync(timeout.Token)).Buffer;
            watch.Stop();

            if (response.Length < 12 || BinaryPrimitives.ReadUInt16BigEndian(response) != id
                || (response[2] & 0x80) == 0)
                return Result(TestStatus.Failed, "Geçersiz DNS yanıtı");

            int code = response[3] & 0x0F;
            if (code != 0) return Result(TestStatus.Failed, DescribeCode(code));
            if ((response[2] & 0x02) != 0)
                return Result(TestStatus.Warning, "Sunucu yanıt verdi; yanıt UDP için fazla büyük (kesildi)");

            int answers = BinaryPrimitives.ReadUInt16BigEndian(response.AsSpan(6));
            return answers > 0
                ? Result(TestStatus.Success, $"Yanıt alındı, {answers} kayıt")
                : Result(TestStatus.Warning, "Sunucu yanıt verdi ancak IPv4 (A) kaydı yok");
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return Result(TestStatus.Failed, "Zaman aşımı: sunucu yanıt vermedi veya UDP 53 engelli");
        }
        catch (SocketException ex)
        {
            return Result(TestStatus.Failed, "Bağlantı hatası: " + ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result(TestStatus.Failed, ex.Message);
        }
    }

    private static byte[] BuildQuery(ushort id, string host)
    {
        using var stream = new MemoryStream();
        // başlık: kimlik, "özyineleme istiyorum" bayrağı, 1 soru
        stream.Write(new byte[] { (byte)(id >> 8), (byte)id, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0 });
        foreach (var label in host.Split('.'))
        {
            if (label.Length is 0 or > 63) throw new ArgumentException("Geçersiz alan adı");
            stream.WriteByte((byte)label.Length);
            stream.Write(Encoding.ASCII.GetBytes(label));
        }
        stream.Write(new byte[] { 0, 0, 1, 0, 1 }); // kök, tür A, sınıf IN
        return stream.ToArray();
    }

    private static string DescribeCode(int code) => code switch
    {
        1 => "Sunucu sorguyu anlayamadı (FORMERR)",
        2 => "Sunucu hatası (SERVFAIL)",
        3 => "Alan adı bulunamadı (NXDOMAIN)",
        5 => "Sunucu sorguyu reddetti (REFUSED)",
        _ => $"DNS hata kodu {code}"
    };
}

namespace NetCheck.Models;

public enum TestStatus { Success, Warning, Failed }

public sealed record IpAddressInfo(string Address, bool IsIPv6, int PrefixLength, string Mask);

public sealed class AdapterInfo
{
    public int Index { get; init; } = -1;
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public string Kind { get; init; } = "Diğer";
    public string Mac { get; init; } = "";
    public bool IsUp { get; init; }
    public long SpeedBps { get; init; }
    public List<IpAddressInfo> Addresses { get; init; } = new();
    public List<string> Gateways { get; init; } = new();
    public List<string> DnsServers { get; set; } = new();
    public bool? DhcpEnabled { get; set; }
    public bool? IsVirtual { get; set; }
    public int? Metric { get; set; }
    public string? ProfileName { get; set; }
}

public sealed class NetworkSnapshot
{
    public DateTime TakenAt { get; init; } = DateTime.Now;
    public List<AdapterInfo> Adapters { get; init; } = new();
    public AdapterInfo? Active { get; init; }
    public string? Warning { get; init; }

    public string LocalIp => Active?.Addresses.FirstOrDefault(a => !a.IsIPv6)?.Address
                             ?? Active?.Addresses.FirstOrDefault()?.Address ?? "Yok";
    public string Gateway => Join(Active?.Gateways);
    public string Dns => Join(Active?.DnsServers);

    private static string Join(List<string>? items) =>
        items is { Count: > 0 } ? string.Join(", ", items) : "Yok";
}

public sealed class PowerShellAdapter
{
    public int InterfaceIndex { get; set; }
    public bool Virtual { get; set; }
    public string? Dhcp { get; set; }
    public int? Metric { get; set; }
    public string? ProfileName { get; set; }
    public string[]? DnsServers { get; set; }
}

public sealed record PingSample(int Sequence, bool Success, long RoundtripMs, string Message);

public sealed class PingStatistics
{
    private readonly List<PingSample> _samples = new();

    public IReadOnlyList<PingSample> Samples => _samples;
    public void Add(PingSample sample) => _samples.Add(sample);
    public int Sent => _samples.Count;
    public int Received => _samples.Count(s => s.Success);
    public int Lost => Sent - Received;
    public double LossPercent => Sent == 0 ? 0 : Lost * 100.0 / Sent;

    public string Summary()
    {
        var text = $"Gönderilen: {Sent}   Başarılı: {Received}   Başarısız: {Lost}   Kayıp: %{LossPercent:0.#}";
        var times = _samples.Where(s => s.Success).Select(s => s.RoundtripMs).ToList();
        if (times.Count > 0)
            text += $"   Min/Ort/Maks: {times.Min()}/{times.Average():0.#}/{times.Max()} ms";
        return text;
    }
}

public sealed record DnsResult(string Server, TestStatus Status, double ElapsedMs, string Detail);

public sealed record CheckResult(string Name, TestStatus Status, string Target, string Detail);

public sealed record TestRecord(DateTime Time, string Type, string Target, TestStatus Status,
                                string Detail, string LocalIp, string Gateway, string Dns);

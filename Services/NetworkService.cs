using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using NetCheck.Helpers;
using NetCheck.Models;

namespace NetCheck.Services;

public sealed class NetworkService
{
    private readonly PowerShellService _powerShell;

    public NetworkService(PowerShellService powerShell) => _powerShell = powerShell;

    public async Task<NetworkSnapshot> GetSnapshotAsync(CancellationToken token = default)
    {
        var adapters = await Task.Run(ReadAdapters, token);
        string? warning = null;
        try
        {
            Merge(adapters, await _powerShell.GetAdapterDetailsAsync(token));
        }
        catch (PowerShellException ex)
        {
            // .NET verileri yine gösterilir; eksik kalan bilgi kullanıcıya bildirilir.
            warning = ex.Message;
        }
        return new NetworkSnapshot
        {
            Adapters = adapters,
            Active = FindActive(adapters),
            Warning = warning
        };
    }

    private static List<AdapterInfo> ReadAdapters() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
            .Select(ReadAdapter)
            .OrderByDescending(a => a.IsUp)
            .ThenBy(a => a.Name)
            .ToList();

    private static AdapterInfo ReadAdapter(NetworkInterface nic)
    {
        var props = nic.GetIPProperties();
        int index = -1;
        bool? dhcp = null;
        try
        {
            var v4 = props.GetIPv4Properties();
            if (v4 != null) { index = v4.Index; dhcp = v4.IsDhcpEnabled; }
        }
        catch (NetworkInformationException) { /* adaptörde IPv4 yok */ }
        if (index < 0)
        {
            try { index = props.GetIPv6Properties()?.Index ?? -1; }
            catch (NetworkInformationException) { /* adaptörde IPv6 yok */ }
        }

        var addresses = props.UnicastAddresses.Select(u =>
        {
            bool v6 = u.Address.AddressFamily == AddressFamily.InterNetworkV6;
            return new IpAddressInfo(u.Address.ToString(), v6, u.PrefixLength,
                v6 ? "-" : Format.PrefixToMask(u.PrefixLength));
        }).ToList();

        return new AdapterInfo
        {
            Index = index,
            Name = nic.Name,
            Description = nic.Description,
            Kind = KindOf(nic.NetworkInterfaceType),
            Mac = string.Join(":", nic.GetPhysicalAddress().GetAddressBytes().Select(b => b.ToString("X2"))),
            IsUp = nic.OperationalStatus == OperationalStatus.Up,
            SpeedBps = nic.OperationalStatus == OperationalStatus.Up ? nic.Speed : -1,
            Addresses = addresses,
            Gateways = props.GatewayAddresses.Select(g => g.Address)
                .Where(a => !a.Equals(IPAddress.Any) && !a.Equals(IPAddress.IPv6Any))
                .Select(a => a.ToString()).ToList(),
            DnsServers = props.DnsAddresses.Select(a => a.ToString()).Where(IsRealDns).ToList(),
            DhcpEnabled = dhcp
        };
    }

    // fec0:0:0:ffff::x, Windows'un yapılandırma yokken gösterdiği yer tutucudur.
    private static bool IsRealDns(string address) =>
        !address.StartsWith("fec0:0:0:ffff", StringComparison.OrdinalIgnoreCase);

    private static string KindOf(NetworkInterfaceType type) => type switch
    {
        NetworkInterfaceType.Wireless80211 => "Wi-Fi",
        NetworkInterfaceType.Ethernet or NetworkInterfaceType.GigabitEthernet or
        NetworkInterfaceType.FastEthernetT or NetworkInterfaceType.FastEthernetFx => "Ethernet",
        _ => "Diğer"
    };

    private static void Merge(List<AdapterInfo> adapters, List<PowerShellAdapter> details)
    {
        foreach (var adapter in adapters)
        {
            var d = details.FirstOrDefault(x => x.InterfaceIndex == adapter.Index);
            if (d == null) continue;
            adapter.IsVirtual = d.Virtual;
            adapter.Metric = d.Metric;
            adapter.ProfileName = d.ProfileName;
            if (d.Dhcp != null) adapter.DhcpEnabled = d.Dhcp.Equals("Enabled", StringComparison.OrdinalIgnoreCase);
            var servers = d.DnsServers?.Where(IsRealDns).Distinct().ToList();
            if (servers is { Count: > 0 }) adapter.DnsServers = servers;
        }
    }

    [DllImport("iphlpapi.dll")]
    private static extern int GetBestInterface(uint destinationAddress, out uint bestInterfaceIndex);

    // Windows yönlendirme tablosuna sorar; ağa paket göndermez.
    private static AdapterInfo? FindActive(List<AdapterInfo> adapters)
    {
        uint destination = BitConverter.ToUInt32(IPAddress.Parse("1.1.1.1").GetAddressBytes(), 0);
        if (GetBestInterface(destination, out uint index) == 0)
        {
            var best = adapters.FirstOrDefault(a => a.Index == (int)index && a.IsUp);
            if (best != null) return best;
        }
        return adapters.Where(a => a.IsUp && a.Gateways.Count > 0)
            .OrderBy(a => a.Metric ?? int.MaxValue)
            .FirstOrDefault();
    }
}

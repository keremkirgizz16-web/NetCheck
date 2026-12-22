using System.Net;
using NetCheck.Models;

namespace NetCheck.Helpers;

public static class Format
{
    public static string Status(TestStatus status) => status switch
    {
        TestStatus.Success => "Başarılı",
        TestStatus.Warning => "Uyarı",
        _ => "Başarısız"
    };

    public static string Speed(long bps) => bps switch
    {
        <= 0 => "Bilinmiyor",
        >= 1_000_000_000 => $"{bps / 1_000_000_000.0:0.##} Gbps",
        >= 1_000_000 => $"{bps / 1_000_000.0:0.##} Mbps",
        _ => $"{bps / 1000.0:0.##} Kbps"
    };

    public static string YesNo(bool? value) => value switch
    {
        true => "Evet",
        false => "Hayır",
        null => "Bilinmiyor"
    };

    public static string PrefixToMask(int prefix)
    {
        if (prefix is < 0 or > 32) return "-";
        uint mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
        return new IPAddress(new[]
        {
            (byte)(mask >> 24), (byte)(mask >> 16), (byte)(mask >> 8), (byte)mask
        }).ToString();
    }
}

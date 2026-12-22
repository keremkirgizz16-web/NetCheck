namespace NetCheck.Helpers;

public static class HostValidator
{
    /// <summary>IP adresi veya alan adı kabul eder; URL, boşluk ve komut karakterlerini reddeder.</summary>
    public static bool TryNormalize(string? input, out string host)
    {
        host = (input ?? "").Trim().TrimEnd('.');
        if (host.Length is 0 or > 253) return false;

        // Türkçe karakterli alan adlarını ASCII (punycode) biçimine çevir.
        if (Uri.CheckHostName(host) == UriHostNameType.Dns && host.Any(c => c > 127))
        {
            try { host = new System.Globalization.IdnMapping().GetAscii(host); }
            catch (ArgumentException) { return false; }
        }
        return Uri.CheckHostName(host) != UriHostNameType.Unknown;
    }
}

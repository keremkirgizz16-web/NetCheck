# NetCheck - salt okunur ağ sorgusu. Hiçbir ayarı değiştirmez, parametre almaz.
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)

try {
    $adapters   = @(Get-NetAdapter)
    $configs    = @(Get-NetIPConfiguration -All -ErrorAction SilentlyContinue)
    $interfaces = @(Get-NetIPInterface -AddressFamily IPv4 -ErrorAction SilentlyContinue)
    $dns        = @(Get-DnsClientServerAddress -ErrorAction SilentlyContinue)

    $result = @(foreach ($a in $adapters) {
        $index   = $a.InterfaceIndex
        $ip      = $interfaces | Where-Object { $_.InterfaceIndex -eq $index } | Select-Object -First 1
        $config  = $configs | Where-Object { $_.InterfaceIndex -eq $index } | Select-Object -First 1
        $servers = @($dns | Where-Object { $_.InterfaceIndex -eq $index } | ForEach-Object { $_.ServerAddresses })

        [PSCustomObject]@{
            InterfaceIndex = [int]$index
            Virtual        = [bool]$a.Virtual
            Dhcp           = if ($ip) { "$($ip.Dhcp)" } else { $null }
            Metric         = if ($ip) { [int]$ip.InterfaceMetric } else { $null }
            ProfileName    = if ($config -and $config.NetProfile) { "$($config.NetProfile.Name)" } else { $null }
            DnsServers     = [string[]]$servers
        }
    })

    ConvertTo-Json -InputObject $result -Depth 4 -Compress
    exit 0
}
catch {
    [Console]::Error.WriteLine($_.Exception.Message)
    exit 1
}

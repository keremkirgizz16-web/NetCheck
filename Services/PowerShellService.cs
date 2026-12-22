using System.IO;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using NetCheck.Models;

namespace NetCheck.Services;

public sealed class PowerShellException : Exception
{
    public PowerShellException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>Yalnızca uygulamaya gömülü, sabit betikleri çalıştırır. Kullanıcı girdisi almaz.</summary>
public sealed class PowerShellService
{
    private const string DetailsScript = "Get-NetworkDetails.ps1";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    public async Task<List<PowerShellAdapter>> GetAdapterDetailsAsync(CancellationToken token = default)
    {
        var json = await RunAsync(DetailsScript, token);
        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<PowerShellAdapter>>(json, options) ?? new();
        }
        catch (JsonException ex)
        {
            throw new PowerShellException("PowerShell çıktısı okunamadı (geçersiz JSON).", ex);
        }
    }

    private static async Task<string> RunAsync(string scriptName, CancellationToken token)
    {
        var path = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");
        if (!File.Exists(path))
            throw new PowerShellException($"Windows PowerShell bulunamadı: {path}");

        var info = new ProcessStartInfo(path)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8
        };
        info.ArgumentList.Add("-NoProfile");
        info.ArgumentList.Add("-NonInteractive");
        info.ArgumentList.Add("-EncodedCommand");
        info.ArgumentList.Add(Convert.ToBase64String(Encoding.Unicode.GetBytes(LoadScript(scriptName))));

        using var process = new Process { StartInfo = info };
        try { process.Start(); }
        catch (Win32Exception ex)
        {
            throw new PowerShellException("PowerShell başlatılamadı: " + ex.Message, ex);
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(Timeout);
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException ex)
        {
            try { process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { /* süreç zaten bitmiş */ }
            if (token.IsCancellationRequested) throw;
            throw new PowerShellException($"PowerShell {Timeout.TotalSeconds} saniyede yanıt vermedi.", ex);
        }

        var stdout = await output;
        var stderr = await error;
        if (process.ExitCode != 0)
            throw new PowerShellException("PowerShell hatası: " +
                (string.IsNullOrWhiteSpace(stderr) ? $"çıkış kodu {process.ExitCode}" : stderr.Trim()));
        return stdout;
    }

    private static string LoadScript(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            ?? throw new PowerShellException("Gömülü betik bulunamadı: " + name);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }
}

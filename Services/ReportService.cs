using System.IO;
using System.Text.Json;
using NetCheck.Models;

namespace NetCheck.Services;

/// <summary>Test geçmişini bellekte tutar ve %LOCALAPPDATA%\NetCheck altına kaydeder.</summary>
public sealed class ReportService
{
    private const int MaxRecords = 500;
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NetCheck", "history.json");
    private readonly List<TestRecord> _records = new();

    public IReadOnlyList<TestRecord> Records => _records;
    public string? LastError { get; private set; }

    public ReportService() => Load();

    public void Add(string type, string target, TestStatus status, string detail, NetworkSnapshot? snapshot)
    {
        _records.Add(new TestRecord(DateTime.Now, type, target, status, detail,
            snapshot?.LocalIp ?? "Bilinmiyor", snapshot?.Gateway ?? "Bilinmiyor", snapshot?.Dns ?? "Bilinmiyor"));
        if (_records.Count > MaxRecords) _records.RemoveRange(0, _records.Count - MaxRecords);
        Save();
    }

    public void Clear()
    {
        _records.Clear();
        Save();
    }

    private void Load()
    {
        try
        {
            if (File.Exists(_path))
                _records.AddRange(JsonSerializer.Deserialize<List<TestRecord>>(File.ReadAllText(_path)) ?? new());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            LastError = "Test geçmişi okunamadı: " + ex.Message;
        }
    }

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path + ".tmp", JsonSerializer.Serialize(_records));
            File.Move(_path + ".tmp", _path, overwrite: true);
            LastError = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastError = "Test geçmişi kaydedilemedi: " + ex.Message;
        }
    }
}

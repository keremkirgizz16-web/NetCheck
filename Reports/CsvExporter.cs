using System.IO;
using System.Text;
using NetCheck.Helpers;
using NetCheck.Models;

namespace NetCheck.Reports;

public static class CsvExporter
{
    public static void Export(string path, IEnumerable<TestRecord> records)
    {
        var text = new StringBuilder();
        text.AppendLine("Tarih;Saat;Test;Hedef;Sonuç;Ayrıntı;Yerel IP;Ağ Geçidi;DNS");
        foreach (var r in records)
        {
            text.AppendLine(string.Join(";", new[]
            {
                r.Time.ToString("dd.MM.yyyy"), r.Time.ToString("HH:mm:ss"), r.Type, r.Target,
                Format.Status(r.Status), r.Detail, r.LocalIp, r.Gateway, r.Dns
            }.Select(Escape)));
        }
        File.WriteAllText(path, text.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string value)
    {
        // Excel'in hücreyi formül sanmasını engelle.
        if (value.Length > 1 && value[0] is '=' or '+' or '-' or '@') value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

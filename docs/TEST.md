# Test Talimatları (Windows)

Komut satırında karşılaştırma için: `ipconfig /all`, `Get-NetAdapter`, `ping`, `Resolve-DnsName`.

| No | Adım | Beklenen |
|---|---|---|
| 1 | `dotnet build` | 0 hata |
| 2 | Uygulamayı açın | Dashboard dolar, durum satırında "Kısmi veri" uyarısı yoktur |
| 3 | IP Analizi ile `ipconfig /all` karşılaştırın | IP, maske, geçit, DNS, DHCP, MAC aynıdır |
| 4 | Ping: `1.1.1.1`, 10 istek | 10 satır, grafik ve istatistik |
| 5 | Ping: `192.0.2.1` | %100 kayıp, kırmızı çarpılar, "Başarısız" |
| 6 | Ping: `a b; dir` | Girdi reddedilir |
| 7 | 100 istek başlatıp Durdur | Hemen durur, "yarıda durduruldu" kaydı oluşur |
| 8 | DNS: `www.microsoft.com` | Windows çözümleyici ve her DNS sunucusu için satır |
| 9 | DNS: `yok.invalid` | "Alan adı bulunamadı" |
| 10 | Adaptörler: tür filtresi | Wi-Fi / Ethernet doğru ayrılır |
| 11 | Bağlantı testi | Üç ayrı sonuç |
| 12 | Wi-Fi ve kabloyu kapatıp 11'i tekrarlayın | Hiçbiri yanlışlıkla "Başarılı" görünmez* |
| 13 | CSV aktarın, Excel'de açın | Türkçe karakterler ve sütunlar doğru |
| 14 | 30+ kayıtla PDF aktarın | Çok sayfalı, okunur PDF |
| 15 | Ekran ölçeği %100, %150, %200; pencereyi küçültün | Metin kesilmesi veya taşma yok |
| 16 | VPN açıkken Dashboard | Aktif adaptör olarak Windows'un kullandığı yol görünür |
| 17 | Uygulamayı kapatıp açın | Geçmiş korunur |

\* DNS adımı Windows önbelleğinden yanıt alabilir; gerekirse önce `ipconfig /flushdns` çalıştırın.

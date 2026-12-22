# NetCheck

Windows için Türkçe ağ tanılama ve analiz uygulaması (C#, Windows Forms, .NET 8, PowerShell 5.1).

## Modüller
Dashboard, IP Analizi, Ping Testi (grafikli), DNS Testi, Ağ Adaptörleri, Bağlantı Testi, Raporlama (CSV / PDF).

## Mimari
| Klasör | Görev |
|---|---|
| Forms | Ana pencere ve sayfalar |
| Controls | Bilgi kartı, ping grafiği, ortak kontroller |
| Models | Veri sınıfları |
| Services | Ağ, ping, DNS, bağlantı, PowerShell, geçmiş |
| PowerShell | Uygulamaya gömülen salt okunur betik |
| Helpers | Tema, biçimlendirme, girdi doğrulama |
| Resources | Uygulama bildirimi (manifest) |
| Reports | CSV ve PDF dışa aktarıcılar |

Akış: `Forms -> Services -> (.NET API / iphlpapi / PowerShell)`.

## Güvenlik
- Ağ ayarı değiştirilmez, yönetici yetkisi istenmez.
- PowerShell'e kullanıcı girdisi aktarılmaz; yalnızca gömülü betik çalışır (`-EncodedCommand`).
- Ağ taraması veya cihaz keşfi yapılmaz.

## Dışarıya giden trafik
- İnternet testi: `http://www.msftconnecttest.com/connecttest.txt` (başarısızsa `1.1.1.1:443`).
- DNS testi: `www.microsoft.com` veya girdiğiniz ad.
- Ping: yalnızca girdiğiniz hedef ve varsayılan ağ geçidiniz.

## Veriler
Test geçmişi (IP ve DNS bilgisi dahil, en çok 500 kayıt): `%LOCALAPPDATA%\NetCheck\history.json`.

## NuGet
Harici paket yoktur. PDF için Windows'taki "Microsoft Print to PDF" yazıcısı gerekir.

Kurulum: `docs/KURULUM.md` - Testler: `docs/TEST.md`

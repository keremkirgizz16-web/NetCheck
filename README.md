# NetCheck – Ağ Tanılama ve Analiz Aracı

NetCheck, Windows işletim sistemlerinde ağ yapılandırmasını incelemek ve internet bağlantısıyla ilgili temel testleri gerçekleştirmek amacıyla geliştirilmiş bir masaüstü uygulamasıdır.

C# Windows Forms kullanılarak geliştirilen proje, ağ bilgilerini ve tanılama sonuçlarını tek bir arayüz üzerinden görüntülemeyi hedefler.

## Özellikler

- **Dashboard:** Genel ağ ve bağlantı durumunu görüntüleme.
- **IP Analizi:** Yerel IP, ağ geçidi, DNS, DHCP ve ağ adaptörü bilgilerini inceleme.
- **Ping Testi:** Hedef adreslere bağlantı testi ve gecikme takibi.
- **DNS Testi:** Alan adlarının DNS üzerinden çözümlenmesini kontrol etme.
- **Ağ Adaptörleri:** Bilgisayardaki ağ adaptörlerini listeleme.
- **Bağlantı Testi:** İnternet bağlantısının durumunu kontrol etme.
- **Raporlama:** Test sonuçlarını CSV ve PDF formatlarında dışa aktarma.

## Kullanılan Teknolojiler

- C#
- .NET 8
- Windows Forms
- PowerShell 5.1
- JSON

## Proje Yapısı

| Klasör | Açıklama |
|---|---|
| `Forms` | Ana pencere ve uygulama sayfaları |
| `Controls` | Yeniden kullanılabilir arayüz bileşenleri |
| `Models` | Veri modelleri |
| `Services` | Ağ ve tanılama işlemleri |
| `PowerShell` | Windows ağ bilgilerini okumaya yönelik betikler |
| `Helpers` | Yardımcı sınıflar ve araçlar |
| `Resources` | Uygulama kaynakları |
| `Reports` | Rapor oluşturma işlemleri |
| `docs` | Kurulum ve test belgeleri |

## Güvenlik Yaklaşımı

NetCheck, yerel ağ tanılama amacıyla tasarlanmıştır.

- Ağ yapılandırmasını değiştirmez.
- Yönetici yetkisi gerektirmeden çalışacak şekilde tasarlanmıştır.
- Yetkisiz ağ taraması veya cihaz keşfi gerçekleştirmez.
- Tanılama işlemlerinde yalnızca gerekli bağlantı kontrollerini yapar.

## Kurulum

1. Depodaki projeyi bilgisayarınıza indirin.
2. `NetCheck.sln` dosyasını Visual Studio ile açın.
3. Gerekli .NET 8 bileşenlerinin yüklü olduğundan emin olun.
4. Projeyi derleyip çalıştırın.

Daha ayrıntılı bilgi için `docs/KURULUM.md` dosyasına göz atabilirsiniz.

## Geliştirme Amacı

Bu proje, C# programlama, Windows sistem yönetimi ve bilgisayar ağları alanındaki bilgilerimi uygulamalı olarak geliştirmek amacıyla hazırlanmıştır.

NetCheck, geliştirme sürecinde yeni özelliklerle iyileştirilmeye açık bir projedir.
 
## Lisans

Bu proje kişisel ve eğitim amaçlı geliştirilmiştir.

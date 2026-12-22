# NetCheck – Network Diagnostic & Analysis Tool

NetCheck, Windows işletim sistemi üzerinde çalışan, bilgisayarın ağ yapılandırmasını incelemek ve bağlantı testleri gerçekleştirmek amacıyla geliştirilen bir masaüstü uygulamasıdır.

**Geliştirme Teknolojileri**
- C#
- Windows Forms
- .NET 8
- PowerShell 5.1

## Özellikler

- **Dashboard:** Ağ bağlantısının genel durumunu görüntüleme.
- **IP Analizi:** IP adresi, ağ geçidi, DNS ve DHCP bilgilerini inceleme.
- **Ping Testi:** Hedef adreslere bağlantı ve yanıt süresi testi.
- **DNS Testi:** Alan adı çözümleme kontrolleri.
- **Ağ Adaptörleri:** Bilgisayardaki ağ adaptörlerini görüntüleme.
- **Bağlantı Testi:** İnternet erişimini kontrol etme.
- **Raporlama:** Test sonuçlarını CSV ve PDF olarak dışa aktarma.

## Proje Mimarisi

- `Forms`: Ana pencere ve uygulama sayfaları.
- `Controls`: Ortak arayüz bileşenleri.
- `Models`: Veri sınıfları.
- `Services`: Ağ ve bağlantı işlemleri.
- `PowerShell`: Windows sistem bilgilerini okuyan betikler.
- `Helpers`: Yardımcı sınıflar.
- `Resources`: Uygulama kaynakları.
- `Reports`: Rapor oluşturma işlemleri.

## Güvenlik

- Ağ ayarlarını değiştirmez.
- Yönetici yetkisi gerektirmez.
- Ağ taraması veya cihaz keşfi gerçekleştirmez.
- Yerel sistem bilgilerini salt okunur şekilde inceler.

## Kurulum

1. Projeyi bilgisayarınıza indirin.
2. `NetCheck.sln` dosyasını Visual Studio ile açın.
3. .NET 8 desteğinin kurulu olduğundan emin olun.
4. Projeyi derleyip çalıştırın.

Kurulum ve test ayrıntıları için `docs` klasöründeki belgeleri inceleyebilirsiniz.

## Proje Durumu

NetCheck aktif geliştirme aşamasındadır. Yeni özellikler ve iyileştirmeler geliştirme sürecinde eklenmektedir.

## Amaç

Bu proje, C# masaüstü uygulama geliştirme, Windows sistem yönetimi ve bilgisayar ağları konularındaki teorik bilgileri uygulamalı çalışmalarla pekiştirmek amacıyla hazırlanmıştır.

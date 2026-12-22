# Kurulum ve Çalıştırma

## Gereksinimler
- Windows 10 veya 11
- Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) veya .NET SDK 8 ve üzeri
- Windows PowerShell 5.1 (Windows ile gelir)

## Visual Studio
1. ZIP'i bir klasöre çıkarın.
2. `NetCheck.sln` dosyasını açın.
3. `F5` ile çalıştırın.

## Komut satırı
    cd NetCheck
    dotnet build -c Release
    dotnet run -c Release

## Dağıtım (.NET kurulu olmayan bilgisayar için)
    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
Bu komut çalışma zamanı paketlerini indirmek için internet ister.

## .NET sürümü hakkında
.NET 8'in Microsoft desteği Kasım 2026'da sona erdi. Proje istenen şekilde .NET 8 hedefler.
Güncel sürüme geçmek için `NetCheck.csproj` içinde `net8.0-windows` değerini `net10.0-windows`
yapın (.NET 10 SDK gerekir). Geçişten sonra testleri yeniden uygulayın.

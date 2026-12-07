# Gönüllülük Etkinliği Yönetimi

Nesne Yönelimli Programlama dönem projesi. Etkinlik, gönüllü, başvuru, görev ve katılım kayıtlarını takip etmek için geliştiriliyor.

Ekip: Mert, Kerem, Ahmet ve Yasin.

## Proje yapısı

- WinForms: Uygulama ekranları.
- Entities: Model sınıfları.
- BLL: İş kuralları ve servisler.
- DAL: Veri tabanı işlemleri.

Ekranlar BLL'yi, BLL ise DAL'ı kullanır. Ortak bilgiler Entities sınıflarıyla taşınır.

## Çalıştırma

Windows, .NET 8 SDK ve Visual Studio 2022'nin .NET masaüstü geliştirme bileşeni gereklidir.

1. `GonullulukYonetimi.sln` dosyasını açın.
2. WinForms projesini başlangıç projesi olarak seçin.
3. F5 ile çalıştırın.

Komut satırından da çalıştırılabilir:

```powershell
dotnet build GonullulukYonetimi.sln
dotnet run --project WinForms/WinForms.csproj
```

Şu an yalnızca başlangıç ekranı ve dört katmanlı proje yapısı hazırdır. Model sınıfları, iş kuralları ve modül ekranları sonraki görevlerde eklenecektir. MySQL bağlantısı henüz yoktur.


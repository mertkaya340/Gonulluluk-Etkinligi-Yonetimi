# Gönüllülük Etkinliği Yönetimi

Nesne Yönelimli Programlama dönem projesi. Etkinlik, gönüllü, başvuru, görev ve katılım kayıtlarını takip etmek için geliştiriliyor.

G22 ekibi • Mert Kaya, Kerem Eğridere, Ahmet Yasin Gençalp ve Ahmet Özçakır

[Proje panosu](https://github.com/users/mertkaya340/projects/3)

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

Etkinlikler bölümünde bir etkinlik kaydedin. Görevler bölümünde etkinliği seçip saat ve kontenjan girin. Gönüllü Kayıt ekranında ad, soyad ve öğrenci numarasıyla kişi ekleyin.

## MySQL kurulumu

1. Bölüm sunucusunda kullanma izniniz olan boş şemayı seçin. `SELECT DATABASE(), VERSION();` ile adı ve sürümü kontrol edin.
2. Aynı şemada sırasıyla `database/01_kurulum.sql` ve `database/02_ornek.sql` betiklerini bir kez çalıştırın. İkinci betik iki gönüllü, iki görev ve üç başvuru ekler.
3. `database/mysql.example.json` dosyasını `%LOCALAPPDATA%\GonullulukYonetimi\mysql.local.json` olarak kopyalayın. Klasörü gerekirse oluşturun. Port dahil tüm değerleri çift tırnak içinde kendi bağlantı bilgilerinizle doldurun.

DAL, MySqlConnector 2.6.1 kullanır. Depo sınıflarında `using var baglanti = Veritabani.BaglantiOlustur();` ile bağlantı oluşturup `baglanti.Open();` çağırın. Bu aşamada üç kayıt ekranı verileri oturum belleğinde tutuyor.


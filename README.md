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

## Kullanım

1. **Etkinlikler** ekranında bir etkinlik kaydedin. **Görevler** ekranında etkinliği seçip görev adı, saat aralığı ve kontenjan girin.
2. **Gönüllü Kayıt** ekranında bir gönüllü ekleyin. Aynı ekrandaki **Görev Başvuruları** düğmesiyle gönüllüyü ve görevi seçip başvuruyu kaydedin. Başvuru listesinde durum **Bekliyor** görünür.
3. **Görevler** ekranında ilgili görevi seçin ve **Atama ve Katılım** düğmesine basın. Bekleyen başvuruyu seçip **Ata** düğmesine tıklayın. Kontenjan doluysa veya gönüllünün aynı gün saatleri çakışan bir ataması varsa uygulama başvuruyu beklemede bırakır.
4. **Katılım** ekranında atanan gönüllüyü seçip **Geldi** veya **Gelmedi** olarak kaydedin. Ekranı yeniden açarak kaydın korunduğunu kontrol edebilirsiniz.

## MySQL kurulumu

Uygulama bölümün MySQL 8.0 sunucusunu kullanır. Sunucu adresi, port ve hesap bilgileri dersin bağlantı rehberindedir. Kampüs dışından bağlanırken önce ders rehberinde gösterilen Check Point masaüstü istemcisiyle üniversite VPN'ine bağlanın.

1. phpMyAdmin veya Workbench ile kendi hesabınıza girip boş veritabanınızı seçin. `SELECT DATABASE(), VERSION();` ile adı ve sürümü kontrol edin.
2. Aynı şemada sırasıyla [kurulum](database/01_kurulum.sql) ve [örnek veri](database/02_ornek.sql) betiklerini bir kez çalıştırın. İkinci betik bir etkinlik, iki gönüllü, iki görev ve üç başvuru ekler.
3. `database/mysql.example.json` dosyasını `%LOCALAPPDATA%\GonullulukYonetimi\mysql.local.json` olarak kopyalayın. Klasörü gerekirse oluşturun. Port dahil tüm değerleri çift tırnak içinde kendi bağlantı bilgilerinizle doldurun.

Uygulama kayıtları MySQL’de saklar. DAL katmanı MySqlConnector 2.6.1 ile bağlantıyı açar. Gerçek bağlantı bilgilerini depoya veya ekran kaydına eklemeyin.

## Testler

Bölüm sunucusundaki [birleşik sürüm test özeti](docs/birlesik-surum-testleri.md) ile [etkinlik](docs/etkinlik.md), [başvuru](docs/basvuru.md) ve [atama](docs/atama.md) modüllerinin ilk deneme notları.


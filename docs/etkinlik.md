# Etkinlik Modülü (#10) Deneme Notları

## Derleme

- Komut: `dotnet build GonullulukYonetimi.sln`
- Beklenen: Hatasız derleme.
- Gerçekleşen: Başarılı, 0 uyarı, 0 hata.

## Veritabanı Denemesi

İlk modül denemesinde MySQL erişimi yoktu. Etkinlik ekleme, güncelleme, arama, pasife alma ve görevi olan etkinliğin tarihini koruma sonuçları sonraki [birleşik sürüm test özetinde](birlesik-surum-testleri.md) yer alıyor. Aşağıdaki durumlar ilk modül denemesine aittir.

## Senaryolar

### 1. Etkinlik ekle, yerini değiştir, kapatıp aç

- Durum: **Yapılmadı** (MySQL yok).
- Adım: Etkinlik ekle, yerini güncelle, uygulamayı kapatıp yeniden aç ve yeni yeri kontrol et.
- Beklenen: Yeni yer listede görünmeli.
- Gerçekleşen: Veritabanı olmadığı için çalıştırılmadı.

### 2. Adı boş bırak

- Durum: **Yapıldı** (form ve BLL doğrulaması; veritabanı gerekmiyor).
- Adım: Etkinlik formu açıldı, ad alanı boş bırakılıp Kaydet tetiklendi. Ayrıca yeri boş bırakma ve boş nesne kontrolleri BLL üzerinden denendi.
- Beklenen: Kayıt reddedilmeli.
- Gerçekleşen: `EtkinlikServisi.Ekle` `false` döndürdü; formda "Etkinlik adı boş bırakılamaz." uyarısı görüntülendi. Yer boşken "Etkinlik yeri boş bırakılamaz.", boş nesnede "Etkinlik bilgileri eksik." mesajı alındı.

### 3. Görevi olan etkinliğin tarihini değiştir

- Durum: **Yapılmadı** (MySQL yok).
- Adım: `database/02_ornek.sql` verisiyle görevi olan etkinliğin tarihini değiştirmeyi dene.
- Beklenen: Güncelleme reddedilmeli, tarih değişmemeli.
- Gerçekleşen: Veritabanı olmadığı için çalıştırılmadı. İlgili kontrol `EtkinlikDeposu.Guncelle` içinde, etkinlik satırı `SELECT ... FOR UPDATE` ile kilitlenerek aynı transaction içinde yapılır.

### 4. Görevi olmayan etkinliği pasife al

- Durum: **Yapılmadı** (MySQL yok).
- Adım: Görevi olmayan bir etkinliği pasife al, ardından `EtkinlikServisi.Listele()` sonucunu kontrol et.
- Beklenen: Etkinlik `Listele()` sonucunda çıkmamalı.
- Gerçekleşen: Veritabanı olmadığı için çalıştırılmadı. Pasife alma işlemi `EtkinlikDeposu.PasifeAl` içinde etkinlik satırını `SELECT ... FOR UPDATE` ile kilitleyip görev sayısını aynı transaction içinde kontrol eder.

## Ek Kontrol

- Ayar dosyası yokken form açılışı: **Yapıldı**.
- Beklenen: Program kapanmamalı, ekranda anlaşılır bir hata görünmeli.
- Gerçekleşen: Form açıldı ve hata etiketi "MySQL ayarlarını README'deki adımlarla oluşturun." mesajını gösterdi; istisna dışarı taşmadı.

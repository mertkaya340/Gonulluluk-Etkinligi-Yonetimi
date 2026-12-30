# Görev, atama ve katılım (#12)

Ana menüden **Görevler** ekranını açın. Etkinliği seçip görev adı, kontenjan ve saatleri girin. **Kaydet** ile eklenen görevi listede seçin. **Atama ve Katılım** düğmesi seçili görevin bekleyen başvurularını açar. Başvuruyu seçip **Ata** düğmesine basın. **Katılım** ekranında atanmış kişiyi seçip **Geldi** veya **Gelmedi** ile kaydedin. **Yenile** güncel verileri okur.

## Deneme ortamı

İlk modül denemesinde Windows, .NET 8 ve geçici MySQL 8.0.45 sunucusu kullanıldı. Boş test şemasında sırasıyla `database/01_kurulum.sql` ve `database/02_ornek.sql` çalıştırıldı. Otomatik test kopyasında yalnızca ayar dosyasının yolu geçici klasöre yönlendirildi. Bölüm sunucusundaki sonraki denemeler [birleşik sürüm test özetinde](birlesik-surum-testleri.md) yer alıyor.

| Adım | Beklenen | Gerçekleşen |
|---|---|---|
| Karşılama için Deneme Bir'i seçip Ata | Durum Atandi olur | Atandi oldu ve bekleyenlerden çıktı. |
| Karşılama için Deneme İki'yi ata | Bir kişilik kontenjan dolu, başvuru Bekliyor kalır | Kontenjan dolu uyarısı çıktı, durum Bekliyor kaldı. |
| Deneme Bir'i Tasnif'e ata | 09.30–10.30, Karşılama ile çakışır | Saat çakışması uyarısı çıktı, durum Bekliyor kaldı. |
| 10.00–11.00 aralığında Dağıtım görevi ekle ve yeni servisle listele | Kayıt yeniden okunur | Aynı görev kimliğiyle listelendi. |
| Deneme Bir'in Dağıtım başvurusunu test şemasına ekleyip ata | 10.00 sınırında çakışma olmaz | Atandi oldu. |
| Bekleyen Deneme İki için servis üzerinden katılım kaydet | Reddedilir | İşlem reddedildi, katılım satırı eklenmedi. |
| Karşılama için katılım ekranını aç | Sadece atanmış kişi görünür | Deneme Bir, Kaydedilmedi durumuyla göründü. |
| Geldi seçip ardından Gelmedi seç | Aynı kayıt güncellenir | İki değer de yeniden okunabildi, tek satır kaldı. |
| Aynı başvuruyu tekrar ata | İkinci işlem reddedilir | Atandi durumu korundu. |
| Farklı güne aynı saatlerde görev ekle ve aynı gönüllüyü ata | Atama kabul edilir | Görev kaydedildi ve atama gerçekleşti. |
| Pasif etkinliği listele ve eski seçimle görev ekle | Listede görünmez, kayıt reddedilir | İki kontrol de geçti. |
| İki gönüllüyü aynı anda son kontenjana ata | Tek atama yapılır | Biri Atandi, diğeri Bekliyor kaldı. |
| Aynı gönüllüyü eşzamanlı olarak çakışan iki göreve ata | Tek atama yapılır | Biri Atandi, diğeri Bekliyor kaldı. |
| Eksik görev, etkinlik veya boşluklardan oluşan ad gönder | İşlem reddedilir | Üçü de reddedildi. |
| Kontenjanı 0 ve -1 gir | İşlem reddedilir | İkisi de reddedildi. |
| Eşit, ters veya ertesi güne taşan saatler gir | İşlem reddedilir | Üçü de reddedildi. |
| Başvuru seçmeden atama veya katılım iste | Seçim uyarısı | İki işlem de reddedildi. |
| Ayar dosyası olmadan üç ekranı aç | Uyarı gösterilir, uygulama açık kalır | Üç ekranda da MySQL uyarısı görüldü. |
| Kerem'in #17 dalıyla birlikte etkinlik ekle, yerini güncelle, ara ve görev ekle | Yeni etkinlik görev ekranında görünür, güncel yer okunur | Etkinlik listelendi, arama ve görev kaydı başarılı oldu. |
| Görevli etkinliğin tarihini değiştir veya pasife al | İkisi de reddedilir | Tarih korundu, etkinlik aktif kaldı. |

## İş kuralları

`GorevServisi` görev bilgilerini doğrular. `GorevDeposu` kayıt anında etkinliğin aktifliğini kilit altında kontrol eder. `AtamaDeposu` aynı işlem içinde önce gönüllüyü, sonra görevi kilitler. Bekleyen başvuruyu, kontenjanı ve aynı günün saat aralıklarını kontrol eder. Yeni başlangıç eski bitişten önce ve yeni bitiş eski başlangıçtan sonraysa çakışma vardır. Katılım yalnızca Atandi durumundaki başvuruya kaydedilir.

Kodun hazırlanması ve denemelerin otomasyonu için Codex desteği kullanıldı.

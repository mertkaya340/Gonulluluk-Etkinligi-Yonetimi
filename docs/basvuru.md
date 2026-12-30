# Gönüllü ve Başvuru Denemeleri (#11)

İlk modül denemesinde MySQL erişimi yoktu. `dotnet build GonullulukYonetimi.sln` 0 uyarı ve 0 hata ile tamamlandı. Öğrenci numarasının korunması ve mükerrer gönüllü ile başvuruların reddedilmesi sonraki [birleşik sürüm test özetinde](birlesik-surum-testleri.md) yer alıyor. Aşağıdaki tablo ilk modül denemesine aittir.

## Senaryolar

| # | Adım | Beklenen Sonuç | Gerçekleşen Sonuç |
|---|------|----------------|-------------------|
| 1 | Yeni gönüllü ekle (baştaki sıfır içeren metin öğrenci numarasıyla), programı kapatıp aç. | Kayıt `gonullu` tablosundan okunarak listede baştaki sıfırlar korunmuş biçimde görünmeli. | Yapılmadı (MySQL ortamı yok). |
| 2 | Aynı öğrenci numarasını başına ve sonuna boşluk koyarak tekrar gir. | BLL boşlukları temizler (`Trim`), MySQL `1062` (UNIQUE) hatası yakalanır ve anlaşılır uyarı gösterilir. | Yapılmadı (MySQL ortamı yok). |
| 3 | Gönüllüyle aktif etkinliğe ait bir göreve başvur. | Başvuru `Bekliyor` durumuyla `basvuru` tablosuna kaydedilir ve listede `Bekliyor` görünür. | Yapılmadı (MySQL ortamı yok). |
| 4 | Aynı gönüllüyle aynı göreve tekrar başvur. | MySQL `1062` (UNIQUE) hatası yakalanır, reddedilir ve kayıt sayısı değişmez. | Yapılmadı (MySQL ortamı yok). |

## Notlar
- `Veritabani.BaglantiOlustur()` ayar dosyası bulamazsa veya MySQL bağlantısı kurulamazsa `GonulluFormu` ve `BasvuruFormu` hata yakalayarak ekranda uyarı gösterir; uygulama kapanmaz.
- `dotnet build GonullulukYonetimi.sln` → 0 Uyarı, 0 Hata.

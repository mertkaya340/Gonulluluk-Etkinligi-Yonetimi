# Bölüm sunucusunda birleşik sürüm testleri

30 Aralık 2026’da, `main` dalındaki `57c7e21` sürümü bölümün MySQL 8.0.46 sunucusunda kontrol edildi. Beş proje tablosu kuruldu ve örnek veriler eklendi. Aşağıdaki sonuçlar o oturumun test özetinden derlendi. Özet, uygulamanın servisleriyle yapılan 19 denemenin geçtiğini bildiriyor. Denemeler kendi örnek kayıtlarını kullandı ve işlem sonunda bu kayıtlar kaldırıldı.

| Senaryo | Bildirilen sonuç |
|---|---|
| Etkinlik ekleme, güncelleme ve arama | Kayıt eklendi, değişiklikler kaydedildi ve etkinlik aramada bulundu. |
| Boş etkinlik adı | Ekleme reddedildi. |
| Etkinliği pasife alma | Uygun etkinlik pasife alındı. Görevi olan etkinlikte işlem engellendi. |
| Görevi olan etkinliğin tarihini değiştirme | İşlem reddedildi. |
| Sıfırla başlayan öğrenci numarasıyla gönüllü kaydetme | Baştaki sıfırlar korundu. |
| Aynı öğrenci numarasıyla tekrar gönüllü ekleme | Kayıt reddedildi. |
| Aynı gönüllünün aynı göreve ikinci kez başvurması | İkinci başvuru reddedildi. |
| Geçersiz kontenjan veya saatle görev ekleme | Kayıt reddedildi. |
| Kontenjanı dolu göreve atama | Atama reddedildi. |
| Aynı gün çakışan saatlerde iki göreve atama | Çakışan atama reddedildi. |
| Eşzamanlı atama | Denemede yalnızca bir atama kabul edildi. |
| Atanmış ve atanmamış gönüllünün katılımı | Atanan gönüllü için Geldi ve Gelmedi kaydedildi. Atanmamış gönüllü için işlem reddedildi. |

Aynı oturumda yedi WinForms ekranının açıldığı ve verilerin göründüğü bildirildi. Tüm düğmelerin fareyle sınanması ve ana akışın tek seferde ekran üzerinden tekrarlanması ayrı bir kontroldür.

Sonraki salt okunur kontrolde uygulamanın yerel ayarlarıyla MySQL 8.0.46’ya bağlanıldığı ve `etkinlik`, `gonullu`, `gorev`, `basvuru` ve `katilim` tablolarının var olduğu doğrulandı. Bu kontrolde veriler değiştirilmedi.

-- Boş kurulumda bir kez çalıştırın.
START TRANSACTION;
INSERT INTO etkinlik (ad, aciklama, yer, tarih)
VALUES ('Kitap toplama', 'Örnek etkinlik', 'Kütüphane', CURRENT_DATE);
SET @etkinlik = LAST_INSERT_ID();
INSERT INTO gonullu (ad, soyad, ogrenci_no) VALUES ('Deneme', 'Bir', 'TEST-01');
SET @bir = LAST_INSERT_ID();
INSERT INTO gonullu (ad, soyad, ogrenci_no) VALUES ('Deneme', 'İki', 'TEST-02');
SET @iki = LAST_INSERT_ID();
INSERT INTO gorev (etkinlik_id, ad, kontenjan, baslangic, bitis)
VALUES (@etkinlik, 'Karşılama', 1, '09:00', '10:00');
SET @ilk = LAST_INSERT_ID();
INSERT INTO gorev (etkinlik_id, ad, kontenjan, baslangic, bitis)
VALUES (@etkinlik, 'Tasnif', 2, '09:30', '10:30');
SET @ikinci = LAST_INSERT_ID();
INSERT INTO basvuru (gonullu_id, gorev_id) VALUES (@bir, @ilk), (@iki, @ilk), (@bir, @ikinci);
COMMIT;

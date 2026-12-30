using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.DAL
{
    public class BasvuruDeposu
    {
        public List<Gorev> AktifGorevleriListele()
        {
            var sonuc = new List<Gorev>();

            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            const string sql = @"
                SELECT g.id, g.ad, g.kontenjan, g.baslangic, g.bitis,
                       e.id AS etkinlik_id, e.ad AS etkinlik_ad, e.yer AS etkinlik_yer, e.tarih AS etkinlik_tarih
                FROM gorev g
                INNER JOIN etkinlik e ON e.id = g.etkinlik_id
                WHERE e.aktif = TRUE
                ORDER BY e.tarih, e.ad, g.baslangic, g.ad;";

            using var komut = new MySqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                sonuc.Add(new Gorev
                {
                    Id = okuyucu.GetInt32("id"),
                    Ad = okuyucu.GetString("ad"),
                    Kontenjan = okuyucu.GetInt32("kontenjan"),
                    BaslangicSaati = okuyucu.GetTimeSpan("baslangic"),
                    BitisSaati = okuyucu.GetTimeSpan("bitis"),
                    Etkinlik = new Etkinlik
                    {
                        Id = okuyucu.GetInt32("etkinlik_id"),
                        Ad = okuyucu.GetString("etkinlik_ad"),
                        Yer = okuyucu.GetString("etkinlik_yer"),
                        Tarih = okuyucu.GetDateTime("etkinlik_tarih")
                    }
                });
            }

            return sonuc;
        }

        public int Ekle(int gonulluId, int gorevId)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            using var islem = baglanti.BeginTransaction();

            const string kontrolSql = @"
                SELECT g.id
                FROM gorev g
                INNER JOIN etkinlik e ON e.id = g.etkinlik_id
                WHERE g.id = @gorevId AND e.aktif = TRUE
                FOR UPDATE;";

            using (var kontrolKomut = new MySqlCommand(kontrolSql, baglanti, islem))
            {
                kontrolKomut.Parameters.Add("@gorevId", MySqlDbType.Int32).Value = gorevId;
                object? sonuc = kontrolKomut.ExecuteScalar();
                if (sonuc == null)
                {
                    islem.Rollback();
                    throw new InvalidOperationException("Seçilen görev aktif bir etkinliğe ait değil.");
                }
            }

            const string ekleSql = @"
                INSERT INTO basvuru (gonullu_id, gorev_id, durum)
                VALUES (@gonulluId, @gorevId, 'Bekliyor');
                SELECT LAST_INSERT_ID();";

            try
            {
                using var komut = new MySqlCommand(ekleSql, baglanti, islem);
                komut.Parameters.Add("@gonulluId", MySqlDbType.Int32).Value = gonulluId;
                komut.Parameters.Add("@gorevId", MySqlDbType.Int32).Value = gorevId;
                int id = Convert.ToInt32(komut.ExecuteScalar());
                islem.Commit();
                return id;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                islem.Rollback();
                throw new InvalidOperationException("Bu gönüllü bu göreve zaten başvurmuş.", ex);
            }
            catch
            {
                islem.Rollback();
                throw;
            }
        }

        public List<Basvuru> Listele()
        {
            var sonuc = new List<Basvuru>();

            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            const string sql = @"
                SELECT b.id, b.gonullu_id, b.gorev_id, b.durum,
                       gn.ad AS gonullu_ad, gn.soyad AS gonullu_soyad, gn.ogrenci_no,
                       e.ad AS etkinlik_ad, g.ad AS gorev_ad
                FROM basvuru b
                INNER JOIN gonullu gn ON gn.id = b.gonullu_id
                INNER JOIN gorev g ON g.id = b.gorev_id
                INNER JOIN etkinlik e ON e.id = g.etkinlik_id
                ORDER BY b.id DESC;";

            using var komut = new MySqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                string ad = okuyucu.GetString("gonullu_ad");
                string soyad = okuyucu.GetString("gonullu_soyad");

                sonuc.Add(new Basvuru
                {
                    Id = okuyucu.GetInt32("id"),
                    GonulluId = okuyucu.GetInt32("gonullu_id"),
                    GorevId = okuyucu.GetInt32("gorev_id"),
                    Durum = okuyucu.GetString("durum"),
                    GonulluAdSoyad = ad + " " + soyad,
                    OgrenciNo = okuyucu.GetString("ogrenci_no"),
                    EtkinlikAd = okuyucu.GetString("etkinlik_ad"),
                    GorevAd = okuyucu.GetString("gorev_ad")
                });
            }

            return sonuc;
        }
    }
}

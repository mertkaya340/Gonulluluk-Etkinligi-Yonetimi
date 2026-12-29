using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.DAL
{
    public class GorevDeposu
    {
        public List<Etkinlik> AktifEtkinlikleriListele()
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var komut = new MySqlCommand(
                "SELECT id, ad, aciklama, yer, tarih FROM etkinlik WHERE aktif = 1 ORDER BY tarih, ad, id", baglanti);
            using var okuyucu = komut.ExecuteReader();
            var etkinlikler = new List<Etkinlik>();
            while (okuyucu.Read())
            {
                etkinlikler.Add(new Etkinlik(okuyucu.GetString(1), okuyucu.GetString(2),
                    okuyucu.GetString(3), okuyucu.GetDateTime(4)) { Id = okuyucu.GetInt32(0) });
            }
            return etkinlikler;
        }

        public bool Ekle(Gorev gorev)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();
            using var kontrol = new MySqlCommand(
                "SELECT aktif FROM etkinlik WHERE id = @id FOR UPDATE", baglanti, islem);
            kontrol.Parameters.AddWithValue("@id", gorev.Etkinlik!.Id);
            if (!Convert.ToBoolean(kontrol.ExecuteScalar()))
            {
                islem.Rollback();
                return false;
            }

            using var ekle = new MySqlCommand(
                @"INSERT INTO gorev (etkinlik_id, ad, kontenjan, baslangic, bitis)
                  VALUES (@etkinlik, @ad, @kontenjan, @baslangic, @bitis)", baglanti, islem);
            ekle.Parameters.AddWithValue("@etkinlik", gorev.Etkinlik.Id);
            ekle.Parameters.AddWithValue("@ad", gorev.Ad);
            ekle.Parameters.AddWithValue("@kontenjan", gorev.Kontenjan);
            ekle.Parameters.AddWithValue("@baslangic", gorev.BaslangicSaati);
            ekle.Parameters.AddWithValue("@bitis", gorev.BitisSaati);
            ekle.ExecuteNonQuery();
            int id = checked((int)ekle.LastInsertedId);
            islem.Commit();
            gorev.Id = id;
            return true;
        }

        public List<Gorev> Listele()
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var komut = new MySqlCommand(
                @"SELECT g.id, g.ad, g.kontenjan, g.baslangic, g.bitis,
                         e.id, e.ad, e.aciklama, e.yer, e.tarih
                  FROM gorev g JOIN etkinlik e ON e.id = g.etkinlik_id
                  ORDER BY g.id", baglanti);
            using var okuyucu = komut.ExecuteReader();
            var gorevler = new List<Gorev>();
            while (okuyucu.Read())
            {
                gorevler.Add(new Gorev
                {
                    Id = okuyucu.GetInt32(0),
                    Ad = okuyucu.GetString(1),
                    Kontenjan = okuyucu.GetInt32(2),
                    BaslangicSaati = okuyucu.GetTimeSpan(3),
                    BitisSaati = okuyucu.GetTimeSpan(4),
                    Etkinlik = new Etkinlik(okuyucu.GetString(6), okuyucu.GetString(7),
                        okuyucu.GetString(8), okuyucu.GetDateTime(9)) { Id = okuyucu.GetInt32(5) }
                });
            }
            return gorevler;
        }
    }
}

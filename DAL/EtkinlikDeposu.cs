using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.DAL
{
    public class EtkinlikDeposu
    {
        public int Ekle(Etkinlik etkinlik)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            using (var komut = new MySqlCommand(
                "INSERT INTO etkinlik (ad, aciklama, yer, tarih, aktif) VALUES (@ad, @aciklama, @yer, @tarih, @aktif)",
                baglanti))
            {
                komut.Parameters.AddWithValue("@ad", etkinlik.Ad);
                komut.Parameters.AddWithValue("@aciklama", etkinlik.Aciklama);
                komut.Parameters.AddWithValue("@yer", etkinlik.Yer);
                komut.Parameters.AddWithValue("@tarih", etkinlik.Tarih.Date);
                komut.Parameters.AddWithValue("@aktif", etkinlik.Aktif);
                komut.ExecuteNonQuery();
            }

            using var idKomutu = new MySqlCommand("SELECT LAST_INSERT_ID()", baglanti);
            return Convert.ToInt32(idKomutu.ExecuteScalar());
        }

        public List<Etkinlik> Listele(bool pasiflerDahil)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            string sorgu = "SELECT id, ad, aciklama, yer, tarih, aktif FROM etkinlik";
            if (!pasiflerDahil)
            {
                sorgu += " WHERE aktif = TRUE";
            }
            sorgu += " ORDER BY tarih DESC, id DESC";

            using var komut = new MySqlCommand(sorgu, baglanti);
            using MySqlDataReader okuyucu = komut.ExecuteReader();

            List<Etkinlik> etkinlikler = new List<Etkinlik>();
            while (okuyucu.Read())
            {
                etkinlikler.Add(new Etkinlik
                {
                    Id = okuyucu.GetInt32("id"),
                    Ad = okuyucu.GetString("ad"),
                    Aciklama = okuyucu.GetString("aciklama"),
                    Yer = okuyucu.GetString("yer"),
                    Tarih = okuyucu.GetDateTime("tarih").Date,
                    Aktif = okuyucu.GetBoolean("aktif")
                });
            }

            return etkinlikler;
        }

        public string Guncelle(Etkinlik etkinlik)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();

            DateTime eskiTarih;
            using (var kilitKomutu = new MySqlCommand(
                "SELECT tarih FROM etkinlik WHERE id = @id FOR UPDATE", baglanti, islem))
            {
                kilitKomutu.Parameters.AddWithValue("@id", etkinlik.Id);
                object? sonuc = kilitKomutu.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                {
                    islem.Rollback();
                    return "Etkinlik bulunamadı.";
                }

                eskiTarih = Convert.ToDateTime(sonuc).Date;
            }

            int gorevSayisi;
            using (var gorevKomutu = new MySqlCommand(
                "SELECT COUNT(*) FROM gorev WHERE etkinlik_id = @id", baglanti, islem))
            {
                gorevKomutu.Parameters.AddWithValue("@id", etkinlik.Id);
                gorevSayisi = Convert.ToInt32(gorevKomutu.ExecuteScalar());
            }

            if (gorevSayisi > 0 && eskiTarih != etkinlik.Tarih.Date)
            {
                islem.Rollback();
                return "Görevi olan etkinliğin tarihi değiştirilemez.";
            }

            using (var guncelleKomutu = new MySqlCommand(
                "UPDATE etkinlik SET ad = @ad, aciklama = @aciklama, yer = @yer, tarih = @tarih WHERE id = @id",
                baglanti, islem))
            {
                guncelleKomutu.Parameters.AddWithValue("@ad", etkinlik.Ad);
                guncelleKomutu.Parameters.AddWithValue("@aciklama", etkinlik.Aciklama);
                guncelleKomutu.Parameters.AddWithValue("@yer", etkinlik.Yer);
                guncelleKomutu.Parameters.AddWithValue("@tarih", etkinlik.Tarih.Date);
                guncelleKomutu.Parameters.AddWithValue("@id", etkinlik.Id);
                guncelleKomutu.ExecuteNonQuery();
            }

            islem.Commit();
            return string.Empty;
        }

        public string PasifeAl(int id)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();

            using (var kilitKomutu = new MySqlCommand(
                "SELECT id FROM etkinlik WHERE id = @id FOR UPDATE", baglanti, islem))
            {
                kilitKomutu.Parameters.AddWithValue("@id", id);
                object? sonuc = kilitKomutu.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                {
                    islem.Rollback();
                    return "Etkinlik bulunamadı.";
                }
            }

            int gorevSayisi;
            using (var gorevKomutu = new MySqlCommand(
                "SELECT COUNT(*) FROM gorev WHERE etkinlik_id = @id", baglanti, islem))
            {
                gorevKomutu.Parameters.AddWithValue("@id", id);
                gorevSayisi = Convert.ToInt32(gorevKomutu.ExecuteScalar());
            }

            if (gorevSayisi > 0)
            {
                islem.Rollback();
                return "Görevi olan etkinlik pasife alınamaz.";
            }

            using (var guncelleKomutu = new MySqlCommand(
                "UPDATE etkinlik SET aktif = FALSE WHERE id = @id", baglanti, islem))
            {
                guncelleKomutu.Parameters.AddWithValue("@id", id);
                guncelleKomutu.ExecuteNonQuery();
            }

            islem.Commit();
            return string.Empty;
        }
    }
}

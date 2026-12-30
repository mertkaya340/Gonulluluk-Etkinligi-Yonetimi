using System;
using System.Collections.Generic;
using System.Data;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.DAL
{
    public class AtamaDeposu
    {
        public List<Atama> Listele(int gorevId, string durum)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var komut = new MySqlCommand(
                @"SELECT b.id, v.ad, v.soyad, k.katildi
                  FROM basvuru b JOIN gonullu v ON v.id = b.gonullu_id
                  LEFT JOIN katilim k ON k.basvuru_id = b.id
                  WHERE b.gorev_id = @gorev AND b.durum = @durum
                  ORDER BY v.ad, v.soyad, b.id", baglanti);
            komut.Parameters.AddWithValue("@gorev", gorevId);
            komut.Parameters.AddWithValue("@durum", durum);
            using var okuyucu = komut.ExecuteReader();
            var sonuc = new List<Atama>();
            while (okuyucu.Read())
            {
                sonuc.Add(new Atama
                {
                    BasvuruId = okuyucu.GetInt32(0),
                    GorevId = gorevId,
                    GonulluAdi = okuyucu.GetString(1) + " " + okuyucu.GetString(2),
                    Katildi = okuyucu.IsDBNull(3) ? null : okuyucu.GetBoolean(3)
                });
            }
            return sonuc;
        }

        public string Ata(int basvuruId, int gorevId)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction(IsolationLevel.ReadCommitted);

            using var basvuru = new MySqlCommand(
                "SELECT gonullu_id FROM basvuru WHERE id = @id AND gorev_id = @gorev", baglanti, islem);
            basvuru.Parameters.AddWithValue("@id", basvuruId);
            basvuru.Parameters.AddWithValue("@gorev", gorevId);
            if (basvuru.ExecuteScalar() is not int gonulluId)
                return "Başvuru bu görevde bulunamadı.";

            // Aynı gönüllü ve aynı görev için eşzamanlı işlemler bu sırayla bekler.
            using var gonullu = new MySqlCommand(
                "SELECT id FROM gonullu WHERE id = @id FOR UPDATE", baglanti, islem);
            gonullu.Parameters.AddWithValue("@id", gonulluId);
            if (gonullu.ExecuteScalar() == null)
                return "Gönüllü bulunamadı.";

            using var gorev = new MySqlCommand(
                "SELECT kontenjan FROM gorev WHERE id = @id FOR UPDATE", baglanti, islem);
            gorev.Parameters.AddWithValue("@id", gorevId);
            if (gorev.ExecuteScalar() is not int kontenjan)
                return "Görev bulunamadı.";

            using var durum = new MySqlCommand(
                @"SELECT durum FROM basvuru
                  WHERE id = @id AND gorev_id = @gorev AND gonullu_id = @gonullu FOR UPDATE", baglanti, islem);
            durum.Parameters.AddWithValue("@id", basvuruId);
            durum.Parameters.AddWithValue("@gorev", gorevId);
            durum.Parameters.AddWithValue("@gonullu", gonulluId);
            if (durum.ExecuteScalar() as string != "Bekliyor")
                return "Başvuru artık beklemiyor. Listeyi yenileyin.";

            using var say = new MySqlCommand(
                "SELECT COUNT(*) FROM basvuru WHERE gorev_id = @gorev AND durum = 'Atandi'", baglanti, islem);
            say.Parameters.AddWithValue("@gorev", gorevId);
            if (Convert.ToInt64(say.ExecuteScalar()) >= kontenjan)
                return "Görevin kontenjanı dolu.";

            using var cakisma = new MySqlCommand(
                @"SELECT 1 FROM basvuru b
                  JOIN gorev eski ON eski.id = b.gorev_id
                  JOIN etkinlik onceki ON onceki.id = eski.etkinlik_id
                  JOIN gorev yeni ON yeni.id = @gorev
                  JOIN etkinlik secili ON secili.id = yeni.etkinlik_id
                  WHERE b.gonullu_id = @gonullu AND b.durum = 'Atandi'
                    AND onceki.tarih = secili.tarih
                    AND yeni.baslangic < eski.bitis AND yeni.bitis > eski.baslangic
                  LIMIT 1", baglanti, islem);
            cakisma.Parameters.AddWithValue("@gorev", gorevId);
            cakisma.Parameters.AddWithValue("@gonullu", gonulluId);
            if (cakisma.ExecuteScalar() != null)
                return "Gönüllünün aynı gün başka bir göreviyle saat çakışması var.";

            using var guncelle = new MySqlCommand(
                "UPDATE basvuru SET durum = 'Atandi' WHERE id = @id AND durum = 'Bekliyor'", baglanti, islem);
            guncelle.Parameters.AddWithValue("@id", basvuruId);
            if (guncelle.ExecuteNonQuery() != 1)
                return "Atama yapılamadı. Listeyi yenileyin.";

            islem.Commit();
            return string.Empty;
        }

        public bool KatilimKaydet(int basvuruId, int gorevId, bool katildi)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();
            using var kontrol = new MySqlCommand(
                @"SELECT id FROM basvuru
                  WHERE id = @id AND gorev_id = @gorev AND durum = 'Atandi' FOR UPDATE", baglanti, islem);
            kontrol.Parameters.AddWithValue("@id", basvuruId);
            kontrol.Parameters.AddWithValue("@gorev", gorevId);
            if (kontrol.ExecuteScalar() == null)
                return false;

            using var kaydet = new MySqlCommand(
                @"INSERT INTO katilim (basvuru_id, katildi) VALUES (@id, @katildi)
                  ON DUPLICATE KEY UPDATE katildi = @katildi", baglanti, islem);
            kaydet.Parameters.AddWithValue("@id", basvuruId);
            kaydet.Parameters.AddWithValue("@katildi", katildi);
            kaydet.ExecuteNonQuery();
            islem.Commit();
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.DAL
{
    public class GonulluDeposu
    {
        public int Ekle(Gonullu gonullu)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            const string sql = @"
                INSERT INTO gonullu (ad, soyad, ogrenci_no)
                VALUES (@ad, @soyad, @ogrenciNo);
                SELECT LAST_INSERT_ID();";

            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.Add("@ad", MySqlDbType.VarChar).Value = gonullu.Ad;
            komut.Parameters.Add("@soyad", MySqlDbType.VarChar).Value = gonullu.Soyad;
            komut.Parameters.Add("@ogrenciNo", MySqlDbType.VarChar).Value = gonullu.OgrenciNo;

            try
            {
                return Convert.ToInt32(komut.ExecuteScalar());
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException("Bu öğrenci numarası zaten kayıtlı.", ex);
            }
        }

        public List<Gonullu> Listele()
        {
            var sonuc = new List<Gonullu>();

            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            const string sql = @"
                SELECT id, ad, soyad, ogrenci_no
                FROM gonullu
                ORDER BY ad, soyad, ogrenci_no;";

            using var komut = new MySqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                sonuc.Add(new Gonullu
                {
                    Id = okuyucu.GetInt32("id"),
                    Ad = okuyucu.GetString("ad"),
                    Soyad = okuyucu.GetString("soyad"),
                    OgrenciNo = okuyucu.GetString("ogrenci_no")
                });
            }

            return sonuc;
        }
    }
}

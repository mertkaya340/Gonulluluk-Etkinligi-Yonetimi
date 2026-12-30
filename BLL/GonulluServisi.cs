using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GonullulukYonetimi.DAL;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.BLL
{
    public class GonulluServisi
    {
        private readonly GonulluDeposu gonulluDeposu = new GonulluDeposu();

        public string HataMesaji { get; private set; } = string.Empty;

        public bool Ekle(Gonullu? gonullu)
        {
            if (gonullu == null)
            {
                HataMesaji = "Gönüllü bilgileri eksik.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(gonullu.Ad))
            {
                HataMesaji = "Ad alanı boş bırakılamaz.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(gonullu.Soyad))
            {
                HataMesaji = "Soyad alanı boş bırakılamaz.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(gonullu.OgrenciNo))
            {
                HataMesaji = "Öğrenci numarası boş bırakılamaz.";
                return false;
            }

            Gonullu kayit = new Gonullu
            {
                Ad = gonullu.Ad.Trim(),
                Soyad = gonullu.Soyad.Trim(),
                OgrenciNo = gonullu.OgrenciNo.Trim()
            };

            try
            {
                gonullu.Id = gonulluDeposu.Ekle(kayit);
                HataMesaji = string.Empty;
                return true;
            }
            catch (InvalidOperationException ex)
            {
                HataMesaji = ex.Message;
                return false;
            }
            catch (MySqlException ex)
            {
                HataMesaji = "Veritabanı işlemi başarısız: " + ex.Message;
                return false;
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
            {
                HataMesaji = "MySQL ayar dosyası okunamadı: " + ex.Message;
                return false;
            }
        }

        public List<Gonullu> Listele()
        {
            return gonulluDeposu.Listele();
        }

        public int KayitSayisi
        {
            get { return Listele().Count; }
        }
    }
}

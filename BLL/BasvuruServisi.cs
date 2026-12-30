using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GonullulukYonetimi.DAL;
using GonullulukYonetimi.Entities;
using MySqlConnector;

namespace GonullulukYonetimi.BLL
{
    public class BasvuruServisi
    {
        private readonly BasvuruDeposu basvuruDeposu = new BasvuruDeposu();

        public string HataMesaji { get; private set; } = string.Empty;

        public bool BasvuruEkle(int gonulluId, int gorevId)
        {
            if (gonulluId <= 0)
            {
                HataMesaji = "Lütfen bir gönüllü seçin.";
                return false;
            }

            if (gorevId <= 0)
            {
                HataMesaji = "Lütfen bir görev seçin.";
                return false;
            }

            try
            {
                basvuruDeposu.Ekle(gonulluId, gorevId);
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

        public List<Gorev> AktifGorevleriListele()
        {
            return basvuruDeposu.AktifGorevleriListele();
        }

        public List<Basvuru> Listele()
        {
            return basvuruDeposu.Listele();
        }
    }
}

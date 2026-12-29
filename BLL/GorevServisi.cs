using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;
using GonullulukYonetimi.DAL;

namespace GonullulukYonetimi.BLL
{
    public class GorevServisi
    {
        private readonly GorevDeposu depo = new GorevDeposu();

        public string HataMesaji { get; private set; } = string.Empty;

        public bool Ekle(Gorev? gorev)
        {
            if (gorev == null)
            {
                HataMesaji = "Görev bilgileri eksik.";
                return false;
            }

            if (gorev.Etkinlik == null || gorev.Etkinlik.Id <= 0)
            {
                HataMesaji = "Lütfen bir etkinlik seçin.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(gorev.Ad))
            {
                HataMesaji = "Görev adı boş bırakılamaz.";
                return false;
            }

            if (gorev.Ad.Trim().Length > 150)
            {
                HataMesaji = "Görev adı en fazla 150 karakter olabilir.";
                return false;
            }

            if (gorev.Kontenjan <= 0)
            {
                HataMesaji = "Kontenjan en az 1 kişi olmalıdır.";
                return false;
            }

            if (gorev.BaslangicSaati < TimeSpan.Zero || gorev.BitisSaati >= TimeSpan.FromDays(1))
            {
                HataMesaji = "Görev aynı etkinlik günü içinde başlayıp bitmelidir.";
                return false;
            }

            if (gorev.BitisSaati <= gorev.BaslangicSaati)
            {
                HataMesaji = "Bitiş saati başlangıç saatinden sonra olmalıdır.";
                return false;
            }

            gorev.Ad = gorev.Ad.Trim();
            try
            {
                HataMesaji = depo.Ekle(gorev) ? string.Empty : "Etkinlik artık aktif değil. Listeyi yenileyin.";
            }
            catch (Exception hata) when (VeritabaniHatasi.Taniniyor(hata))
            {
                HataMesaji = VeritabaniHatasi.Mesaj(hata);
            }
            return HataMesaji == string.Empty;
        }

        public List<Etkinlik> AktifEtkinlikleriListele()
        {
            try
            {
                HataMesaji = string.Empty;
                return depo.AktifEtkinlikleriListele();
            }
            catch (Exception hata) when (VeritabaniHatasi.Taniniyor(hata))
            {
                HataMesaji = VeritabaniHatasi.Mesaj(hata);
                return new List<Etkinlik>();
            }
        }

        public List<Gorev> Listele()
        {
            try
            {
                HataMesaji = string.Empty;
                return depo.Listele();
            }
            catch (Exception hata) when (VeritabaniHatasi.Taniniyor(hata))
            {
                HataMesaji = VeritabaniHatasi.Mesaj(hata);
                return new List<Gorev>();
            }
        }

        public int KayitSayisi
        {
            get { return Listele().Count; }
        }
    }

    internal static class VeritabaniHatasi
    {
        public static bool Taniniyor(Exception hata)
        {
            return hata is MySqlConnector.MySqlException or System.IO.IOException
                or UnauthorizedAccessException or System.Text.Json.JsonException
                or InvalidOperationException or ArgumentException or TimeoutException;
        }

        public static string Mesaj(Exception hata)
        {
            if (hata is MySqlConnector.MySqlException or TimeoutException)
                return "MySQL işlemi başarısız. Bağlantıyı ve tabloları kontrol edin.";
            return "MySQL ayarlarını README'deki adımlara göre kontrol edin.";
        }
    }
}

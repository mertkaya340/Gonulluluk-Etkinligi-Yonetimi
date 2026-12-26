using System;
using System.Collections.Generic;
using System.Globalization;
using GonullulukYonetimi.DAL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi.BLL
{
    public class EtkinlikServisi
    {
        private readonly EtkinlikDeposu etkinlikDeposu = new EtkinlikDeposu();

        public string HataMesaji { get; private set; } = string.Empty;

        public bool Ekle(Etkinlik? etkinlik)
        {
            string hata = Dogrula(etkinlik);
            if (hata.Length > 0)
            {
                HataMesaji = hata;
                return false;
            }

            Etkinlik kayit = etkinlik!;
            kayit.Ad = kayit.Ad.Trim();
            kayit.Yer = kayit.Yer.Trim();
            kayit.Aciklama = (kayit.Aciklama ?? string.Empty).Trim();
            kayit.Tarih = kayit.Tarih.Date;
            kayit.Aktif = true;

            try
            {
                kayit.Id = etkinlikDeposu.Ekle(kayit);
                HataMesaji = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                HataMesaji = VeritabaniHatasi(ex);
                return false;
            }
        }

        public bool Guncelle(Etkinlik? etkinlik)
        {
            string hata = Dogrula(etkinlik);
            if (hata.Length > 0)
            {
                HataMesaji = hata;
                return false;
            }

            Etkinlik kayit = etkinlik!;
            if (kayit.Id <= 0)
            {
                HataMesaji = "Güncellenecek etkinliği seçin.";
                return false;
            }

            kayit.Ad = kayit.Ad.Trim();
            kayit.Yer = kayit.Yer.Trim();
            kayit.Aciklama = (kayit.Aciklama ?? string.Empty).Trim();
            kayit.Tarih = kayit.Tarih.Date;

            try
            {
                string sonuc = etkinlikDeposu.Guncelle(kayit);
                if (sonuc.Length > 0)
                {
                    HataMesaji = sonuc;
                    return false;
                }

                HataMesaji = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                HataMesaji = VeritabaniHatasi(ex);
                return false;
            }
        }

        public bool PasifeAl(int id)
        {
            if (id <= 0)
            {
                HataMesaji = "Pasife alınacak etkinliği seçin.";
                return false;
            }

            try
            {
                string sonuc = etkinlikDeposu.PasifeAl(id);
                if (sonuc.Length > 0)
                {
                    HataMesaji = sonuc;
                    return false;
                }

                HataMesaji = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                HataMesaji = VeritabaniHatasi(ex);
                return false;
            }
        }

        public List<Etkinlik> Listele()
        {
            return Listele(false);
        }

        public List<Etkinlik> Listele(bool pasiflerDahil)
        {
            try
            {
                List<Etkinlik> sonuc = etkinlikDeposu.Listele(pasiflerDahil);
                HataMesaji = string.Empty;
                return sonuc;
            }
            catch (Exception ex)
            {
                HataMesaji = VeritabaniHatasi(ex);
                return new List<Etkinlik>();
            }
        }

        public List<Etkinlik> Ara(string? arama)
        {
            List<Etkinlik> etkinlikler = Listele(true);
            string aranan = (arama ?? string.Empty).Trim();
            if (aranan.Length == 0)
            {
                return etkinlikler;
            }

            CultureInfo kultur = new CultureInfo("tr-TR");
            string arananKucuk = aranan.ToLower(kultur);
            bool tarihMi = DateTime.TryParseExact(
                aranan,
                new[] { "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                kultur,
                DateTimeStyles.None,
                out DateTime arananTarih);

            List<Etkinlik> sonuc = new List<Etkinlik>();
            foreach (Etkinlik etkinlik in etkinlikler)
            {
                bool adUyuyor = etkinlik.Ad.ToLower(kultur).Contains(arananKucuk);
                bool tarihUyuyor = tarihMi
                    ? etkinlik.Tarih.Date == arananTarih.Date
                    : etkinlik.Tarih.ToString("dd.MM.yyyy").Contains(aranan);

                if (adUyuyor || tarihUyuyor)
                {
                    sonuc.Add(etkinlik);
                }
            }

            return sonuc;
        }

        public int KayitSayisi
        {
            get { return Listele().Count; }
        }

        private static string Dogrula(Etkinlik? etkinlik)
        {
            if (etkinlik == null)
            {
                return "Etkinlik bilgileri eksik.";
            }

            if (string.IsNullOrWhiteSpace(etkinlik.Ad))
            {
                return "Etkinlik adı boş bırakılamaz.";
            }

            if (string.IsNullOrWhiteSpace(etkinlik.Yer))
            {
                return "Etkinlik yeri boş bırakılamaz.";
            }

            return string.Empty;
        }

        private static string VeritabaniHatasi(Exception hata)
        {
            if (hata is InvalidOperationException)
            {
                return hata.Message;
            }

            return "Veritabanına bağlanılamadı. MySQL ayarlarını ve sunucuyu kontrol edin.";
        }
    }
}

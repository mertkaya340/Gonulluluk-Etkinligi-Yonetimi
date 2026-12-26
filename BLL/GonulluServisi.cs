using System.Collections.Generic;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi.BLL
{
    public class GonulluServisi
    {
        private readonly List<Gonullu> gonulluler = new List<Gonullu>();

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

            Gonullu kayit = Kopyala(gonullu);
            kayit.Ad = kayit.Ad.Trim();
            kayit.Soyad = kayit.Soyad.Trim();
            kayit.OgrenciNo = kayit.OgrenciNo.Trim();

            gonulluler.Add(kayit);
            HataMesaji = string.Empty;
            return true;
        }

        public List<Gonullu> Listele()
        {
            List<Gonullu> sonuc = new List<Gonullu>();
            foreach (Gonullu gonullu in gonulluler)
            {
                sonuc.Add(Kopyala(gonullu));
            }
            return sonuc;
        }

        public int KayitSayisi
        {
            get { return gonulluler.Count; }
        }

        private static Gonullu Kopyala(Gonullu gonullu)
        {
            return new Gonullu
            {
                Ad = gonullu.Ad,
                Soyad = gonullu.Soyad,
                OgrenciNo = gonullu.OgrenciNo
            };
        }
    }
}

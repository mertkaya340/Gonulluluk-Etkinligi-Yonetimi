using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi.BLL
{
    public class GorevServisi
    {
        private readonly List<Gorev> gorevler = new List<Gorev>();

        public string HataMesaji { get; private set; } = string.Empty;

        public bool Ekle(Gorev? gorev)
        {
            if (gorev == null)
            {
                HataMesaji = "Görev bilgileri eksik.";
                return false;
            }

            if (gorev.Etkinlik == null)
            {
                HataMesaji = "Lütfen bir etkinlik seçin.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(gorev.Ad))
            {
                HataMesaji = "Görev adı boş bırakılamaz.";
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

            Gorev kayit = Kopyala(gorev);
            kayit.Ad = kayit.Ad.Trim();
            gorevler.Add(kayit);
            HataMesaji = string.Empty;
            return true;
        }

        public List<Gorev> Listele()
        {
            List<Gorev> sonuc = new List<Gorev>();
            foreach (Gorev gorev in gorevler)
            {
                sonuc.Add(Kopyala(gorev));
            }
            return sonuc;
        }

        // Formdaki değişiklikler kayıtları etkilemesin. Etkinlik ise ortak kalır.
        private static Gorev Kopyala(Gorev gorev)
        {
            return new Gorev
            {
                Etkinlik = gorev.Etkinlik,
                Ad = gorev.Ad,
                Kontenjan = gorev.Kontenjan,
                BaslangicSaati = gorev.BaslangicSaati,
                BitisSaati = gorev.BitisSaati
            };
        }

        public int KayitSayisi
        {
            get { return gorevler.Count; }
        }
    }
}

using System;
using System.Collections.Generic;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi.BLL
{
    public class EtkinlikServisi
    {
        private readonly List<Etkinlik> etkinlikler;

        public EtkinlikServisi()
        {
            etkinlikler = new List<Etkinlik>();
        }

        public bool Ekle(Etkinlik etkinlik)
        {
            if (etkinlik == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(etkinlik.Ad) || string.IsNullOrWhiteSpace(etkinlik.Yer))
            {
                return false;
            }

            etkinlik.Ad = etkinlik.Ad.Trim();
            etkinlik.Yer = etkinlik.Yer.Trim();
            etkinlik.Aciklama = (etkinlik.Aciklama ?? string.Empty).Trim();
            etkinlik.Tarih = etkinlik.Tarih.Date;

            etkinlikler.Add(etkinlik);
            return true;
        }

        public List<Etkinlik> Listele()
        {
            return new List<Etkinlik>(etkinlikler);
        }

        public int KayitSayisi
        {
            get { return etkinlikler.Count; }
        }
    }
}

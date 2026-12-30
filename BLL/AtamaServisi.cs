using System;
using System.Collections.Generic;
using GonullulukYonetimi.DAL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi.BLL
{
    public class AtamaServisi
    {
        private readonly AtamaDeposu depo = new AtamaDeposu();
        public string HataMesaji { get; private set; } = string.Empty;

        public List<Atama> BekleyenleriListele(int gorevId)
        {
            return Listele(gorevId, "Bekliyor");
        }

        public List<Atama> AtananlariListele(int gorevId)
        {
            return Listele(gorevId, "Atandi");
        }

        private List<Atama> Listele(int gorevId, string durum)
        {
            HataMesaji = string.Empty;
            if (gorevId <= 0)
                HataMesaji = "Lütfen kayıtlı bir görev seçin.";
            else
            {
                try
                {
                    return depo.Listele(gorevId, durum);
                }
                catch (Exception hata) when (VeritabaniHatasi.Taniniyor(hata))
                {
                    HataMesaji = VeritabaniHatasi.Mesaj(hata);
                }
            }
            return new List<Atama>();
        }

        public bool Ata(Atama? basvuru)
        {
            if (basvuru == null || basvuru.BasvuruId <= 0 || basvuru.GorevId <= 0)
            {
                HataMesaji = "Lütfen bir başvuru seçin.";
                return false;
            }
            try
            {
                HataMesaji = depo.Ata(basvuru.BasvuruId, basvuru.GorevId);
            }
            catch (Exception hata) when (VeritabaniHatasi.Taniniyor(hata))
            {
                HataMesaji = VeritabaniHatasi.Mesaj(hata);
            }
            return HataMesaji == string.Empty;
        }

        public bool KatilimKaydet(Atama? atama, bool katildi)
        {
            if (atama == null || atama.BasvuruId <= 0 || atama.GorevId <= 0)
            {
                HataMesaji = "Lütfen atanmış bir gönüllü seçin.";
                return false;
            }
            try
            {
                HataMesaji = depo.KatilimKaydet(atama.BasvuruId, atama.GorevId, katildi)
                    ? string.Empty : "Katılım yalnızca atanmış gönüllü için kaydedilebilir.";
            }
            catch (Exception hata) when (VeritabaniHatasi.Taniniyor(hata))
            {
                HataMesaji = VeritabaniHatasi.Mesaj(hata);
            }
            return HataMesaji == string.Empty;
        }
    }
}

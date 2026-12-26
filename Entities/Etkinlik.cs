using System;

namespace GonullulukYonetimi.Entities
{
    public class Etkinlik
    {
        private DateTime tarih;
        public int Id { get; set; }

        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public string Yer { get; set; }

        public DateTime Tarih
        {
            get { return tarih; }
            set { tarih = value.Date; }
        }

        public Etkinlik()
        {
            Ad = string.Empty;
            Aciklama = string.Empty;
            Yer = string.Empty;
            Tarih = DateTime.Today;
        }

        public Etkinlik(string ad, string aciklama, string yer, DateTime tarih)
        {
            Ad = ad;
            Aciklama = aciklama;
            Yer = yer;
            Tarih = tarih.Date;
        }
    }
}

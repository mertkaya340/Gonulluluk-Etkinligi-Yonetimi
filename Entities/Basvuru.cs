namespace GonullulukYonetimi.Entities
{
    public class Basvuru
    {
        public int Id { get; set; }
        public int GonulluId { get; set; }
        public int GorevId { get; set; }
        public string Durum { get; set; } = "Bekliyor";
        public string GonulluAdSoyad { get; set; } = string.Empty;
        public string OgrenciNo { get; set; } = string.Empty;
        public string EtkinlikAd { get; set; } = string.Empty;
        public string GorevAd { get; set; } = string.Empty;
    }
}

namespace GonullulukYonetimi.Entities
{
    public class Atama
    {
        public int BasvuruId { get; set; }
        public int GorevId { get; set; }
        public string GonulluAdi { get; set; } = string.Empty;
        public bool? Katildi { get; set; }
    }
}

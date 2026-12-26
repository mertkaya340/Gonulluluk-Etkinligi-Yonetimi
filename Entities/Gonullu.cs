namespace GonullulukYonetimi.Entities
{
    public class Gonullu
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string OgrenciNo { get; set; }

        public Gonullu()
        {
            Ad = string.Empty;
            Soyad = string.Empty;
            OgrenciNo = string.Empty;
        }

        public Gonullu(string ad, string soyad, string ogrenciNo)
        {
            Ad = ad;
            Soyad = soyad;
            OgrenciNo = ogrenciNo;
        }
    }
}

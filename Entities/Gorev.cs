using System;

namespace GonullulukYonetimi.Entities
{
    public class Gorev
    {
        public int Id { get; set; }
        public Etkinlik? Etkinlik { get; set; }
        public string Ad { get; set; } = string.Empty;
        public int Kontenjan { get; set; }

        // Görevin günü bağlı olduğu etkinlikten gelir.
        public TimeSpan BaslangicSaati { get; set; }
        public TimeSpan BitisSaati { get; set; }

        public override string ToString()
        {
            return $"{Etkinlik?.Tarih:dd.MM.yyyy} - {Etkinlik?.Ad} ({Etkinlik?.Yer}) - {Ad} " +
                $@"({Kontenjan} kişi) - {BaslangicSaati:hh\:mm} - {BitisSaati:hh\:mm}";
        }
    }
}

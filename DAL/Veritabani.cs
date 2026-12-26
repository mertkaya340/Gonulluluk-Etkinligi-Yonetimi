using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace GonullulukYonetimi.DAL
{
    public static class Veritabani
    {
        public static MySqlConnection BaglantiOlustur()
        {
            string yol = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "GonullulukYonetimi", "mysql.local.json");
            if (!File.Exists(yol))
                throw new InvalidOperationException("MySQL ayarlarını README'deki adımlarla oluşturun.");

            using JsonDocument belge = JsonDocument.Parse(File.ReadAllText(yol));
            string Alan(string ad)
            {
                if (!belge.RootElement.TryGetProperty(ad, out var alan) ||
                    alan.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(alan.GetString()))
                    throw new InvalidOperationException($"MySQL ayarlarında {ad} alanını kontrol edin.");
                return alan.GetString()!;
            }

            if (!ushort.TryParse(Alan("Port"), out ushort port) || port == 0)
                throw new InvalidOperationException("MySQL portu geçersiz.");

            var ayarlar = new MySqlConnectionStringBuilder
            {
                Server = Alan("Server"),
                Port = port,
                Database = Alan("Database"),
                UserID = Alan("UserID"),
                Password = Alan("Password")
            };
            return new MySqlConnection(ayarlar.ConnectionString);
        }
    }
}

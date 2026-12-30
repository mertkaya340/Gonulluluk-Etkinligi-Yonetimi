using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class KatilimFormu : Form
    {
        private readonly Gorev gorev;
        private readonly AtamaServisi servis;

        public KatilimFormu(Gorev gorev, AtamaServisi servis)
        {
            this.gorev = gorev;
            this.servis = servis;
            InitializeComponent();
            gorevEtiketi.Text = gorev.ToString();
            Yenile();
        }

        private void Yenile()
        {
            liste.Items.Clear();
            foreach (Atama kayit in servis.AtananlariListele(gorev.Id))
                liste.Items.Add(kayit);

            bilgiEtiketi.Text = servis.HataMesaji;
            if (bilgiEtiketi.Text == "" && liste.Items.Count == 0)
                bilgiEtiketi.Text = "Bu göreve henüz gönüllü atanmadı.";
        }

        private void YenileTiklandi(object? sender, EventArgs e)
        {
            Yenile();
        }

        private void ListeBicimlendir(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Atama kayit)
            {
                string satir = kayit.GonulluAdi + " (Başvuru #" + kayit.BasvuruId + ")";
                string durum = kayit.Katildi == null ? "Kaydedilmedi" : kayit.Katildi.Value ? "Geldi" : "Gelmedi";
                e.Value = satir + " - " + durum;
            }
        }

        private void GeldiTiklandi(object? sender, EventArgs e)
        {
            Kaydet(true);
        }

        private void GelmediTiklandi(object? sender, EventArgs e)
        {
            Kaydet(false);
        }

        private void Kaydet(bool katildi)
        {
            if (!servis.KatilimKaydet(liste.SelectedItem as Atama, katildi))
            {
                bilgiEtiketi.Text = servis.HataMesaji;
                return;
            }

            Yenile();
            if (servis.HataMesaji == "")
                bilgiEtiketi.Text = "Katılım kaydedildi.";
        }
    }
}

using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class AtamaFormu : Form
    {
        private readonly Gorev gorev;
        private readonly AtamaServisi servis;

        public AtamaFormu(Gorev gorev, AtamaServisi servis)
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
            foreach (Atama kayit in servis.BekleyenleriListele(gorev.Id))
                liste.Items.Add(kayit);

            bilgiEtiketi.Text = servis.HataMesaji;
            if (bilgiEtiketi.Text == "" && liste.Items.Count == 0)
                bilgiEtiketi.Text = "Bu görev için bekleyen başvuru yok.";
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
                e.Value = satir;
            }
        }

        private void AtaTiklandi(object? sender, EventArgs e)
        {
            if (!servis.Ata(liste.SelectedItem as Atama))
            {
                bilgiEtiketi.Text = servis.HataMesaji;
                return;
            }

            Yenile();
            if (servis.HataMesaji == "")
                bilgiEtiketi.Text = "Gönüllü göreve atandı. Katılım ekranından durumunu kaydedebilirsiniz.";
        }

        private void KatilimTiklandi(object? sender, EventArgs e)
        {
            using var form = new KatilimFormu(gorev, servis);
            form.ShowDialog(this);
        }
    }
}

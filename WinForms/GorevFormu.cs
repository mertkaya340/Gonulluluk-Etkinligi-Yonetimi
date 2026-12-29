using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class GorevFormu : Form
    {
        private readonly AtamaServisi atamaServisi = new AtamaServisi();
        private readonly GorevServisi gorevServisi;

        public GorevFormu()
            : this(new EtkinlikServisi(), new GorevServisi())
        {
        }

        public GorevFormu(EtkinlikServisi etkinlikServisi, GorevServisi gorevServisi)
        {
            ArgumentNullException.ThrowIfNull(etkinlikServisi);
            this.gorevServisi = gorevServisi ?? throw new ArgumentNullException(nameof(gorevServisi));

            InitializeComponent();
            baslangicSecici.Value = DateTime.Today.AddHours(9);
            bitisSecici.Value = DateTime.Today.AddHours(10);
            Yenile();
        }

        private void Yenile()
        {
            int seciliId = (etkinlikSecici.SelectedItem as Etkinlik)?.Id ?? 0;
            etkinlikSecici.Items.Clear();
            foreach (Etkinlik etkinlik in gorevServisi.AktifEtkinlikleriListele())
            {
                etkinlikSecici.Items.Add(etkinlik);
                if (etkinlik.Id == seciliId)
                    etkinlikSecici.SelectedItem = etkinlik;
            }

            kaydetDugmesi.Enabled = etkinlikSecici.Items.Count > 0;
            uyariEtiketi.Text = gorevServisi.HataMesaji;
            if (uyariEtiketi.Text == "" && !kaydetDugmesi.Enabled)
                uyariEtiketi.Text = "Önce Etkinlik Kayıtları ekranından bir etkinlik ekleyin.";

            ListeyiYenile();
        }

        private void YenileDugmesiTiklandi(object? sender, EventArgs e)
        {
            Yenile();
        }

        private void AtamaDugmesiTiklandi(object? sender, EventArgs e)
        {
            if (gorevListesi.SelectedItem is not Gorev gorev)
            {
                uyariEtiketi.Text = "Listeden bir görev seçin.";
                return;
            }
            using var form = new AtamaFormu(gorev, atamaServisi);
            form.ShowDialog(this);
        }

        private void EtkinlikBicimlendir(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Etkinlik etkinlik)
            {
                e.Value = etkinlik.Tarih.ToString("dd.MM.yyyy")
                    + " - " + etkinlik.Ad + " (" + etkinlik.Yer + ")";
            }
        }

        private void KaydetDugmesiTiklandi(object? sender, EventArgs e)
        {
            if (!int.TryParse(kontenjanKutusu.Text, out int kontenjan))
            {
                uyariEtiketi.Text = "Kontenjan için bir tam sayı girin.";
                kontenjanKutusu.Focus();
                return;
            }

            Gorev gorev = new Gorev();
            gorev.Etkinlik = etkinlikSecici.SelectedItem as Etkinlik;
            gorev.Ad = adKutusu.Text;
            gorev.Kontenjan = kontenjan;
            gorev.BaslangicSaati = new TimeSpan(baslangicSecici.Value.Hour, baslangicSecici.Value.Minute, 0);
            gorev.BitisSaati = new TimeSpan(bitisSecici.Value.Hour, bitisSecici.Value.Minute, 0);

            if (!gorevServisi.Ekle(gorev))
            {
                uyariEtiketi.Text = gorevServisi.HataMesaji;
                return;
            }

            uyariEtiketi.Text = string.Empty;
            ListeyiYenile(gorev.Id);
            adKutusu.Clear();
            kontenjanKutusu.Clear();
            adKutusu.Focus();
        }

        private void ListeyiYenile(int seciliId = 0)
        {
            if (seciliId == 0 && gorevListesi.SelectedItem is Gorev secili)
                seciliId = secili.Id;

            gorevListesi.Items.Clear();
            foreach (Gorev gorev in gorevServisi.Listele())
            {
                gorevListesi.Items.Add(gorev);
                if (gorev.Id == seciliId)
                    gorevListesi.SelectedItem = gorev;
            }

            if (gorevServisi.HataMesaji != "")
                uyariEtiketi.Text = gorevServisi.HataMesaji;
        }
    }
}

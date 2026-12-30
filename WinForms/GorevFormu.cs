using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class GorevFormu : Form
    {
        private readonly EtkinlikServisi etkinlikServisi;
        private readonly GorevServisi gorevServisi;

        public GorevFormu()
            : this(new EtkinlikServisi(), new GorevServisi())
        {
        }

        public GorevFormu(EtkinlikServisi etkinlikServisi, GorevServisi gorevServisi)
        {
            this.etkinlikServisi = etkinlikServisi ?? throw new ArgumentNullException(nameof(etkinlikServisi));
            this.gorevServisi = gorevServisi ?? throw new ArgumentNullException(nameof(gorevServisi));

            InitializeComponent();
            baslangicSecici.Value = DateTime.Today.AddHours(9);
            bitisSecici.Value = DateTime.Today.AddHours(10);
            EtkinlikleriYenile();
            ListeyiYenile();
        }

        private void FormEtkinlesti(object? sender, EventArgs e)
        {
            if (etkinlikSecici.Items.Count != etkinlikServisi.KayitSayisi)
            {
                EtkinlikleriYenile();
            }

            if (gorevListesi.Items.Count != gorevServisi.KayitSayisi)
            {
                ListeyiYenile();
            }
        }

        private void EtkinlikleriYenile()
        {
            Etkinlik? secili = etkinlikSecici.SelectedItem as Etkinlik;
            etkinlikSecici.Items.Clear();
            foreach (Etkinlik etkinlik in etkinlikServisi.Listele())
            {
                etkinlikSecici.Items.Add(etkinlik);
            }

            etkinlikSecici.SelectedItem = secili;
            kaydetDugmesi.Enabled = etkinlikSecici.Items.Count > 0;
            uyariEtiketi.Text = etkinlikSecici.Items.Count == 0
                ? "Önce Etkinlik Kayıtları ekranından bir etkinlik ekleyin."
                : string.Empty;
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

            ListeyiYenile();
            gorevListesi.TopIndex = gorevListesi.Items.Count - 1;
            uyariEtiketi.Text = string.Empty;
            adKutusu.Clear();
            kontenjanKutusu.Clear();
            adKutusu.Focus();
        }

        private void ListeyiYenile()
        {
            gorevListesi.Items.Clear();
            foreach (Gorev gorev in gorevServisi.Listele())
            {
                string satir = gorev.Etkinlik?.Tarih.ToString("dd.MM.yyyy")
                    + " - " + gorev.Etkinlik?.Ad + " (" + gorev.Etkinlik?.Yer + ")"
                    + " - " + gorev.Ad
                    + " (" + gorev.Kontenjan + " kişi)"
                    + " - " + gorev.BaslangicSaati.ToString(@"hh\:mm")
                    + " - " + gorev.BitisSaati.ToString(@"hh\:mm");
                gorevListesi.Items.Add(satir);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class EtkinlikFormu : Form
    {
        private readonly EtkinlikServisi etkinlikServisi;
        private readonly List<Etkinlik> gosterilenEtkinlikler = new List<Etkinlik>();
        private Etkinlik? seciliEtkinlik;

        public EtkinlikFormu()
            : this(new EtkinlikServisi())
        {
        }

        public EtkinlikFormu(EtkinlikServisi servis)
        {
            etkinlikServisi = servis ?? throw new ArgumentNullException(nameof(servis));
            InitializeComponent();
            tarihSecici.Value = DateTime.Today;
            ListeyiYenile();
        }

        private void KaydetDugmesiTiklandi(object? sender, EventArgs e)
        {
            Etkinlik etkinlik = new Etkinlik();
            etkinlik.Ad = adKutusu.Text;
            etkinlik.Aciklama = aciklamaKutusu.Text;
            etkinlik.Yer = yerKutusu.Text;
            etkinlik.Tarih = tarihSecici.Value.Date;

            if (!etkinlikServisi.Ekle(etkinlik))
            {
                HataGoster(etkinlikServisi.HataMesaji);
                return;
            }

            ListeyiYenile();
            GirdileriTemizle();
        }

        private void GuncelleDugmesiTiklandi(object? sender, EventArgs e)
        {
            if (seciliEtkinlik == null)
            {
                HataGoster("Güncellenecek etkinliği listeden seçin.");
                return;
            }

            Etkinlik etkinlik = new Etkinlik();
            etkinlik.Id = seciliEtkinlik.Id;
            etkinlik.Ad = adKutusu.Text;
            etkinlik.Aciklama = aciklamaKutusu.Text;
            etkinlik.Yer = yerKutusu.Text;
            etkinlik.Tarih = tarihSecici.Value.Date;
            etkinlik.Aktif = seciliEtkinlik.Aktif;

            if (!etkinlikServisi.Guncelle(etkinlik))
            {
                HataGoster(etkinlikServisi.HataMesaji);
                return;
            }

            ListeyiYenile();
            GirdileriTemizle();
        }

        private void PasifeAlDugmesiTiklandi(object? sender, EventArgs e)
        {
            if (seciliEtkinlik == null)
            {
                HataGoster("Pasife alınacak etkinliği listeden seçin.");
                return;
            }

            if (!etkinlikServisi.PasifeAl(seciliEtkinlik.Id))
            {
                HataGoster(etkinlikServisi.HataMesaji);
                return;
            }

            ListeyiYenile();
            GirdileriTemizle();
        }

        private void YeniKayitDugmesiTiklandi(object? sender, EventArgs e)
        {
            GirdileriTemizle();
        }

        private void AramaMetniDegisti(object? sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void EtkinlikSecildi(object? sender, EventArgs e)
        {
            int indeks = etkinlikListesi.SelectedIndex;
            if (indeks < 0 || indeks >= gosterilenEtkinlikler.Count)
            {
                seciliEtkinlik = null;
                return;
            }

            seciliEtkinlik = gosterilenEtkinlikler[indeks];
            adKutusu.Text = seciliEtkinlik.Ad;
            aciklamaKutusu.Text = seciliEtkinlik.Aciklama;
            yerKutusu.Text = seciliEtkinlik.Yer;
            tarihSecici.Value = seciliEtkinlik.Tarih;
            uyariEtiketi.Text = string.Empty;
        }

        private void ListeyiYenile()
        {
            etkinlikListesi.Items.Clear();
            gosterilenEtkinlikler.Clear();
            seciliEtkinlik = null;

            List<Etkinlik> etkinlikler = etkinlikServisi.Ara(aramaKutusu.Text);
            if (etkinlikServisi.HataMesaji.Length > 0)
            {
                HataGoster(etkinlikServisi.HataMesaji);
                return;
            }

            uyariEtiketi.Text = string.Empty;
            foreach (Etkinlik etkinlik in etkinlikler)
            {
                gosterilenEtkinlikler.Add(etkinlik);
                string durum = etkinlik.Aktif ? "Aktif" : "Pasif";
                etkinlikListesi.Items.Add(etkinlik.Tarih.ToString("dd.MM.yyyy")
                    + " - " + etkinlik.Ad
                    + " (" + etkinlik.Yer + ") - " + durum);
            }
        }

        private void GirdileriTemizle()
        {
            adKutusu.Clear();
            aciklamaKutusu.Clear();
            yerKutusu.Clear();
            tarihSecici.Value = DateTime.Today;
            etkinlikListesi.ClearSelected();
            seciliEtkinlik = null;
            uyariEtiketi.Text = string.Empty;
            adKutusu.Focus();
        }

        private void HataGoster(string mesaj)
        {
            uyariEtiketi.Text = mesaj;
        }
    }
}

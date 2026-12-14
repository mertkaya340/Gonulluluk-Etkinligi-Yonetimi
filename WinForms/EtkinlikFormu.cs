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

        public EtkinlikFormu()
            : this(new EtkinlikServisi())
        {
        }

        public EtkinlikFormu(EtkinlikServisi servis)
        {
            if (servis == null)
            {
                throw new ArgumentNullException(nameof(servis));
            }

            etkinlikServisi = servis;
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

            bool eklendi = etkinlikServisi.Ekle(etkinlik);

            if (!eklendi)
            {
                MessageBox.Show(
                    "Etkinlik adı ve yer alanları boş bırakılamaz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ListeyiYenile();
            GirdileriTemizle();
        }

        private void ListeyiYenile()
        {
            etkinlikListesi.Items.Clear();

            List<Etkinlik> etkinlikler = etkinlikServisi.Listele();
            foreach (Etkinlik etkinlik in etkinlikler)
            {
                string satir = etkinlik.Tarih.ToString("dd.MM.yyyy")
                    + " - " + etkinlik.Ad
                    + " (" + etkinlik.Yer + ")";
                etkinlikListesi.Items.Add(satir);
            }
        }

        private void GirdileriTemizle()
        {
            adKutusu.Clear();
            aciklamaKutusu.Clear();
            yerKutusu.Clear();
            tarihSecici.Value = DateTime.Today;
            adKutusu.Focus();
        }
    }
}

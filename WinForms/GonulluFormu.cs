using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class GonulluFormu : Form
    {
        private readonly GonulluServisi gonulluServisi;

        public GonulluFormu() : this(new GonulluServisi())
        {
        }

        public GonulluFormu(GonulluServisi gonulluServisi)
        {
            this.gonulluServisi = gonulluServisi ?? throw new ArgumentNullException(nameof(gonulluServisi));
            InitializeComponent();
            ListeyiYenile();
        }

        private void KaydetDugmesiTiklandi(object? sender, EventArgs e)
        {
            Gonullu yeniGonullu = new Gonullu(
                txtAd.Text,
                txtSoyad.Text,
                txtOgrenciNo.Text
            );

            bool eklendi = gonulluServisi.Ekle(yeniGonullu);
            if (!eklendi)
            {
                MessageBox.Show(
                    gonulluServisi.HataMesaji,
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ListeyiYenile();
            AlanlariTemizle();
        }

        private void BasvuruEkraniDugmesiTiklandi(object? sender, EventArgs e)
        {
            using BasvuruFormu basvuruFormu = new BasvuruFormu(gonulluServisi, new BasvuruServisi());
            basvuruFormu.ShowDialog(this);
        }

        private void ListeyiYenile()
        {
            try
            {
                dgvGonulluler.Rows.Clear();
                foreach (Gonullu gonullu in gonulluServisi.Listele())
                {
                    dgvGonulluler.Rows.Add(gonullu.Ad, gonullu.Soyad, gonullu.OgrenciNo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gönüllü listesi yüklenemedi: " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void AlanlariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtOgrenciNo.Clear();
            txtAd.Focus();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;
using GonullulukYonetimi.Entities;

namespace GonullulukYonetimi
{
    public partial class BasvuruFormu : Form
    {
        private readonly GonulluServisi gonulluServisi;
        private readonly BasvuruServisi basvuruServisi;

        public BasvuruFormu()
            : this(new GonulluServisi(), new BasvuruServisi())
        {
        }

        public BasvuruFormu(GonulluServisi gonulluServisi, BasvuruServisi basvuruServisi)
        {
            this.gonulluServisi = gonulluServisi ?? throw new ArgumentNullException(nameof(gonulluServisi));
            this.basvuruServisi = basvuruServisi ?? throw new ArgumentNullException(nameof(basvuruServisi));
            InitializeComponent();
            VerileriYukle();
        }

        private void BasvurDugmesiTiklandi(object? sender, EventArgs e)
        {
            if (cmbGonullu.SelectedItem is not Gonullu seciliGonullu)
            {
                MessageBox.Show(
                    "Lütfen bir gönüllü seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cmbGorev.SelectedItem is not Gorev seciliGorev)
            {
                MessageBox.Show(
                    "Lütfen bir görev seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool eklendi = basvuruServisi.BasvuruEkle(seciliGonullu.Id, seciliGorev.Id);
            if (!eklendi)
            {
                MessageBox.Show(
                    basvuruServisi.HataMesaji,
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ListeyiYenile();
        }

        private void VerileriYukle()
        {
            try
            {
                cmbGonullu.Items.Clear();
                List<Gonullu> gonulluler = gonulluServisi.Listele();
                foreach (Gonullu gonullu in gonulluler)
                {
                    cmbGonullu.Items.Add(gonullu);
                }

                cmbGorev.Items.Clear();
                List<Gorev> gorevler = basvuruServisi.AktifGorevleriListele();
                foreach (Gorev gorev in gorevler)
                {
                    cmbGorev.Items.Add(gorev);
                }

                btnBasvur.Enabled = cmbGonullu.Items.Count > 0 && cmbGorev.Items.Count > 0;
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                btnBasvur.Enabled = false;
                MessageBox.Show(
                    "Veriler yüklenemedi: " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void ListeyiYenile()
        {
            try
            {
                List<Basvuru> basvurular = basvuruServisi.Listele();
                dgvBasvurular.Rows.Clear();
                foreach (Basvuru basvuru in basvurular)
                {
                    dgvBasvurular.Rows.Add(
                        basvuru.GonulluAdSoyad,
                        basvuru.OgrenciNo,
                        basvuru.EtkinlikAd,
                        basvuru.GorevAd,
                        basvuru.Durum
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Başvuru listesi yüklenemedi: " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void GonulluBicimlendir(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Gonullu gonullu)
            {
                e.Value = gonullu.Ad + " " + gonullu.Soyad + " (" + gonullu.OgrenciNo + ")";
            }
        }

        private void GorevBicimlendir(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Gorev gorev)
            {
                string tarih = gorev.Etkinlik != null ? gorev.Etkinlik.Tarih.ToString("dd.MM.yyyy") : string.Empty;
                string etkinlikAd = gorev.Etkinlik != null ? gorev.Etkinlik.Ad : string.Empty;
                e.Value = tarih + " - " + etkinlikAd + " - " + gorev.Ad;
            }
        }
    }
}

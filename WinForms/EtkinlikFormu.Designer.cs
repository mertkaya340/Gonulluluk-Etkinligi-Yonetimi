namespace GonullulukYonetimi
{
    partial class EtkinlikFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            baslikEtiketi = new System.Windows.Forms.Label();
            adEtiketi = new System.Windows.Forms.Label();
            adKutusu = new System.Windows.Forms.TextBox();
            yerEtiketi = new System.Windows.Forms.Label();
            yerKutusu = new System.Windows.Forms.TextBox();
            tarihEtiketi = new System.Windows.Forms.Label();
            tarihSecici = new System.Windows.Forms.DateTimePicker();
            aciklamaEtiketi = new System.Windows.Forms.Label();
            aciklamaKutusu = new System.Windows.Forms.TextBox();
            kaydetDugmesi = new System.Windows.Forms.Button();
            guncelleDugmesi = new System.Windows.Forms.Button();
            pasifeAlDugmesi = new System.Windows.Forms.Button();
            yeniKayitDugmesi = new System.Windows.Forms.Button();
            uyariEtiketi = new System.Windows.Forms.Label();
            aramaEtiketi = new System.Windows.Forms.Label();
            aramaKutusu = new System.Windows.Forms.TextBox();
            listeEtiketi = new System.Windows.Forms.Label();
            etkinlikListesi = new System.Windows.Forms.ListBox();
            SuspendLayout();
            //
            // baslikEtiketi
            //
            baslikEtiketi.AutoSize = true;
            baslikEtiketi.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            baslikEtiketi.Location = new System.Drawing.Point(24, 18);
            baslikEtiketi.Name = "baslikEtiketi";
            baslikEtiketi.Size = new System.Drawing.Size(194, 28);
            baslikEtiketi.TabIndex = 0;
            baslikEtiketi.Text = "Etkinlik Kayıtları";
            //
            // adEtiketi
            //
            adEtiketi.AutoSize = true;
            adEtiketi.Location = new System.Drawing.Point(24, 70);
            adEtiketi.Name = "adEtiketi";
            adEtiketi.Size = new System.Drawing.Size(74, 15);
            adEtiketi.TabIndex = 1;
            adEtiketi.Text = "Etkinlik Adı:";
            //
            // adKutusu
            //
            adKutusu.Location = new System.Drawing.Point(140, 67);
            adKutusu.Name = "adKutusu";
            adKutusu.Size = new System.Drawing.Size(320, 23);
            adKutusu.TabIndex = 2;
            //
            // yerEtiketi
            //
            yerEtiketi.AutoSize = true;
            yerEtiketi.Location = new System.Drawing.Point(24, 110);
            yerEtiketi.Name = "yerEtiketi";
            yerEtiketi.Size = new System.Drawing.Size(30, 15);
            yerEtiketi.TabIndex = 3;
            yerEtiketi.Text = "Yer:";
            //
            // yerKutusu
            //
            yerKutusu.Location = new System.Drawing.Point(140, 107);
            yerKutusu.Name = "yerKutusu";
            yerKutusu.Size = new System.Drawing.Size(320, 23);
            yerKutusu.TabIndex = 4;
            //
            // tarihEtiketi
            //
            tarihEtiketi.AutoSize = true;
            tarihEtiketi.Location = new System.Drawing.Point(24, 150);
            tarihEtiketi.Name = "tarihEtiketi";
            tarihEtiketi.Size = new System.Drawing.Size(37, 15);
            tarihEtiketi.TabIndex = 5;
            tarihEtiketi.Text = "Tarih:";
            //
            // tarihSecici
            //
            tarihSecici.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            tarihSecici.Location = new System.Drawing.Point(140, 147);
            tarihSecici.Name = "tarihSecici";
            tarihSecici.Size = new System.Drawing.Size(200, 23);
            tarihSecici.TabIndex = 6;
            //
            // aciklamaEtiketi
            //
            aciklamaEtiketi.AutoSize = true;
            aciklamaEtiketi.Location = new System.Drawing.Point(24, 190);
            aciklamaEtiketi.Name = "aciklamaEtiketi";
            aciklamaEtiketi.Size = new System.Drawing.Size(59, 15);
            aciklamaEtiketi.TabIndex = 7;
            aciklamaEtiketi.Text = "Açıklama:";
            //
            // aciklamaKutusu
            //
            aciklamaKutusu.Location = new System.Drawing.Point(140, 187);
            aciklamaKutusu.Multiline = true;
            aciklamaKutusu.Name = "aciklamaKutusu";
            aciklamaKutusu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            aciklamaKutusu.Size = new System.Drawing.Size(540, 70);
            aciklamaKutusu.TabIndex = 8;
            //
            // kaydetDugmesi
            //
            kaydetDugmesi.Location = new System.Drawing.Point(140, 270);
            kaydetDugmesi.Name = "kaydetDugmesi";
            kaydetDugmesi.Size = new System.Drawing.Size(110, 34);
            kaydetDugmesi.TabIndex = 9;
            kaydetDugmesi.Text = "Kaydet";
            kaydetDugmesi.UseVisualStyleBackColor = true;
            kaydetDugmesi.Click += KaydetDugmesiTiklandi;
            //
            // guncelleDugmesi
            //
            guncelleDugmesi.Location = new System.Drawing.Point(258, 270);
            guncelleDugmesi.Name = "guncelleDugmesi";
            guncelleDugmesi.Size = new System.Drawing.Size(110, 34);
            guncelleDugmesi.TabIndex = 10;
            guncelleDugmesi.Text = "Güncelle";
            guncelleDugmesi.UseVisualStyleBackColor = true;
            guncelleDugmesi.Click += GuncelleDugmesiTiklandi;
            //
            // pasifeAlDugmesi
            //
            pasifeAlDugmesi.Location = new System.Drawing.Point(376, 270);
            pasifeAlDugmesi.Name = "pasifeAlDugmesi";
            pasifeAlDugmesi.Size = new System.Drawing.Size(110, 34);
            pasifeAlDugmesi.TabIndex = 11;
            pasifeAlDugmesi.Text = "Pasife Al";
            pasifeAlDugmesi.UseVisualStyleBackColor = true;
            pasifeAlDugmesi.Click += PasifeAlDugmesiTiklandi;
            //
            // yeniKayitDugmesi
            //
            yeniKayitDugmesi.Location = new System.Drawing.Point(494, 270);
            yeniKayitDugmesi.Name = "yeniKayitDugmesi";
            yeniKayitDugmesi.Size = new System.Drawing.Size(110, 34);
            yeniKayitDugmesi.TabIndex = 12;
            yeniKayitDugmesi.Text = "Yeni Kayıt";
            yeniKayitDugmesi.UseVisualStyleBackColor = true;
            yeniKayitDugmesi.Click += YeniKayitDugmesiTiklandi;
            //
            // uyariEtiketi
            //
            uyariEtiketi.AutoEllipsis = true;
            uyariEtiketi.ForeColor = System.Drawing.Color.Firebrick;
            uyariEtiketi.Location = new System.Drawing.Point(140, 310);
            uyariEtiketi.Name = "uyariEtiketi";
            uyariEtiketi.Size = new System.Drawing.Size(540, 22);
            uyariEtiketi.TabIndex = 13;
            uyariEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // aramaEtiketi
            //
            aramaEtiketi.AutoSize = true;
            aramaEtiketi.Location = new System.Drawing.Point(24, 347);
            aramaEtiketi.Name = "aramaEtiketi";
            aramaEtiketi.Size = new System.Drawing.Size(118, 15);
            aramaEtiketi.TabIndex = 14;
            aramaEtiketi.Text = "Ara (ad veya tarih):";
            //
            // aramaKutusu
            //
            aramaKutusu.Location = new System.Drawing.Point(170, 344);
            aramaKutusu.Name = "aramaKutusu";
            aramaKutusu.PlaceholderText = "Örn: Kitap veya 25.12.2026";
            aramaKutusu.Size = new System.Drawing.Size(300, 23);
            aramaKutusu.TabIndex = 15;
            aramaKutusu.TextChanged += AramaMetniDegisti;
            //
            // listeEtiketi
            //
            listeEtiketi.AutoSize = true;
            listeEtiketi.Location = new System.Drawing.Point(24, 378);
            listeEtiketi.Name = "listeEtiketi";
            listeEtiketi.Size = new System.Drawing.Size(190, 15);
            listeEtiketi.TabIndex = 16;
            listeEtiketi.Text = "Kayıtlı Etkinlikler (aktif ve pasif):";
            //
            // etkinlikListesi
            //
            etkinlikListesi.FormattingEnabled = true;
            etkinlikListesi.HorizontalScrollbar = true;
            etkinlikListesi.IntegralHeight = false;
            etkinlikListesi.ItemHeight = 15;
            etkinlikListesi.Location = new System.Drawing.Point(24, 400);
            etkinlikListesi.Name = "etkinlikListesi";
            etkinlikListesi.Size = new System.Drawing.Size(656, 182);
            etkinlikListesi.TabIndex = 17;
            etkinlikListesi.SelectedIndexChanged += EtkinlikSecildi;
            //
            // EtkinlikFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(704, 606);
            Controls.Add(etkinlikListesi);
            Controls.Add(listeEtiketi);
            Controls.Add(aramaKutusu);
            Controls.Add(aramaEtiketi);
            Controls.Add(uyariEtiketi);
            Controls.Add(yeniKayitDugmesi);
            Controls.Add(pasifeAlDugmesi);
            Controls.Add(guncelleDugmesi);
            Controls.Add(kaydetDugmesi);
            Controls.Add(aciklamaKutusu);
            Controls.Add(aciklamaEtiketi);
            Controls.Add(tarihSecici);
            Controls.Add(tarihEtiketi);
            Controls.Add(yerKutusu);
            Controls.Add(yerEtiketi);
            Controls.Add(adKutusu);
            Controls.Add(adEtiketi);
            Controls.Add(baslikEtiketi);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EtkinlikFormu";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Etkinlik Kayıtları";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label baslikEtiketi;
        private System.Windows.Forms.Label adEtiketi;
        private System.Windows.Forms.TextBox adKutusu;
        private System.Windows.Forms.Label yerEtiketi;
        private System.Windows.Forms.TextBox yerKutusu;
        private System.Windows.Forms.Label tarihEtiketi;
        private System.Windows.Forms.DateTimePicker tarihSecici;
        private System.Windows.Forms.Label aciklamaEtiketi;
        private System.Windows.Forms.TextBox aciklamaKutusu;
        private System.Windows.Forms.Button kaydetDugmesi;
        private System.Windows.Forms.Button guncelleDugmesi;
        private System.Windows.Forms.Button pasifeAlDugmesi;
        private System.Windows.Forms.Button yeniKayitDugmesi;
        private System.Windows.Forms.Label uyariEtiketi;
        private System.Windows.Forms.Label aramaEtiketi;
        private System.Windows.Forms.TextBox aramaKutusu;
        private System.Windows.Forms.Label listeEtiketi;
        private System.Windows.Forms.ListBox etkinlikListesi;
    }
}

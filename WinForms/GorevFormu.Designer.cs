namespace GonullulukYonetimi
{
    partial class GorevFormu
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
            etkinlikEtiketi = new System.Windows.Forms.Label();
            etkinlikSecici = new System.Windows.Forms.ComboBox();
            adEtiketi = new System.Windows.Forms.Label();
            adKutusu = new System.Windows.Forms.TextBox();
            kontenjanEtiketi = new System.Windows.Forms.Label();
            kontenjanKutusu = new System.Windows.Forms.TextBox();
            baslangicEtiketi = new System.Windows.Forms.Label();
            baslangicSecici = new System.Windows.Forms.DateTimePicker();
            bitisEtiketi = new System.Windows.Forms.Label();
            bitisSecici = new System.Windows.Forms.DateTimePicker();
            kaydetDugmesi = new System.Windows.Forms.Button();
            uyariEtiketi = new System.Windows.Forms.Label();
            listeEtiketi = new System.Windows.Forms.Label();
            gorevListesi = new System.Windows.Forms.ListBox();
            atamaDugmesi = new System.Windows.Forms.Button();
            yenileDugmesi = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // baslikEtiketi
            //
            baslikEtiketi.AutoSize = true;
            baslikEtiketi.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            baslikEtiketi.Location = new System.Drawing.Point(24, 18);
            baslikEtiketi.Name = "baslikEtiketi";
            baslikEtiketi.Size = new System.Drawing.Size(176, 28);
            baslikEtiketi.TabIndex = 0;
            baslikEtiketi.Text = "Görev Kayıtları";
            //
            // etkinlikEtiketi
            //
            etkinlikEtiketi.AutoSize = true;
            etkinlikEtiketi.Location = new System.Drawing.Point(24, 70);
            etkinlikEtiketi.Name = "etkinlikEtiketi";
            etkinlikEtiketi.Size = new System.Drawing.Size(50, 15);
            etkinlikEtiketi.TabIndex = 1;
            etkinlikEtiketi.Text = "Etkinlik:";
            //
            // etkinlikSecici
            //
            etkinlikSecici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            etkinlikSecici.FormattingEnabled = true;
            etkinlikSecici.Format += EtkinlikBicimlendir;
            etkinlikSecici.Location = new System.Drawing.Point(140, 67);
            etkinlikSecici.Name = "etkinlikSecici";
            etkinlikSecici.Size = new System.Drawing.Size(540, 23);
            etkinlikSecici.TabIndex = 2;
            //
            // adEtiketi
            //
            adEtiketi.AutoSize = true;
            adEtiketi.Location = new System.Drawing.Point(24, 110);
            adEtiketi.Name = "adEtiketi";
            adEtiketi.Size = new System.Drawing.Size(66, 15);
            adEtiketi.TabIndex = 3;
            adEtiketi.Text = "Görev Adı:";
            //
            // adKutusu
            //
            adKutusu.Location = new System.Drawing.Point(140, 107);
            adKutusu.Name = "adKutusu";
            adKutusu.Size = new System.Drawing.Size(320, 23);
            adKutusu.TabIndex = 4;
            //
            // kontenjanEtiketi
            //
            kontenjanEtiketi.AutoSize = true;
            kontenjanEtiketi.Location = new System.Drawing.Point(24, 150);
            kontenjanEtiketi.Name = "kontenjanEtiketi";
            kontenjanEtiketi.Size = new System.Drawing.Size(66, 15);
            kontenjanEtiketi.TabIndex = 5;
            kontenjanEtiketi.Text = "Kontenjan:";
            //
            // kontenjanKutusu
            //
            kontenjanKutusu.Location = new System.Drawing.Point(140, 147);
            kontenjanKutusu.Name = "kontenjanKutusu";
            kontenjanKutusu.Size = new System.Drawing.Size(200, 23);
            kontenjanKutusu.TabIndex = 6;
            //
            // baslangicEtiketi
            //
            baslangicEtiketi.AutoSize = true;
            baslangicEtiketi.Location = new System.Drawing.Point(24, 190);
            baslangicEtiketi.Name = "baslangicEtiketi";
            baslangicEtiketi.Size = new System.Drawing.Size(91, 15);
            baslangicEtiketi.TabIndex = 7;
            baslangicEtiketi.Text = "Başlangıç Saati:";
            //
            // baslangicSecici
            //
            baslangicSecici.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            baslangicSecici.CustomFormat = "HH:mm";
            baslangicSecici.ShowUpDown = true;
            baslangicSecici.Location = new System.Drawing.Point(140, 187);
            baslangicSecici.Name = "baslangicSecici";
            baslangicSecici.Size = new System.Drawing.Size(200, 23);
            baslangicSecici.TabIndex = 8;
            //
            // bitisEtiketi
            //
            bitisEtiketi.AutoSize = true;
            bitisEtiketi.Location = new System.Drawing.Point(24, 230);
            bitisEtiketi.Name = "bitisEtiketi";
            bitisEtiketi.Size = new System.Drawing.Size(62, 15);
            bitisEtiketi.TabIndex = 9;
            bitisEtiketi.Text = "Bitiş Saati:";
            //
            // bitisSecici
            //
            bitisSecici.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            bitisSecici.CustomFormat = "HH:mm";
            bitisSecici.ShowUpDown = true;
            bitisSecici.Location = new System.Drawing.Point(140, 227);
            bitisSecici.Name = "bitisSecici";
            bitisSecici.Size = new System.Drawing.Size(200, 23);
            bitisSecici.TabIndex = 10;
            //
            // kaydetDugmesi
            //
            kaydetDugmesi.UseVisualStyleBackColor = true;
            kaydetDugmesi.Click += KaydetDugmesiTiklandi;
            kaydetDugmesi.Location = new System.Drawing.Point(140, 278);
            kaydetDugmesi.Name = "kaydetDugmesi";
            kaydetDugmesi.Size = new System.Drawing.Size(120, 36);
            kaydetDugmesi.TabIndex = 11;
            kaydetDugmesi.Text = "Kaydet";
            //
            // uyariEtiketi
            //
            uyariEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            uyariEtiketi.AccessibleRole = System.Windows.Forms.AccessibleRole.Alert;
            uyariEtiketi.Location = new System.Drawing.Point(276, 278);
            uyariEtiketi.Name = "uyariEtiketi";
            uyariEtiketi.Size = new System.Drawing.Size(404, 36);
            uyariEtiketi.TabIndex = 12;
            //
            // listeEtiketi
            //
            listeEtiketi.AutoSize = true;
            listeEtiketi.Location = new System.Drawing.Point(24, 335);
            listeEtiketi.Name = "listeEtiketi";
            listeEtiketi.Size = new System.Drawing.Size(96, 15);
            listeEtiketi.TabIndex = 13;
            listeEtiketi.Text = "Kayıtlı Görevler:";
            //
            // gorevListesi
            //
            gorevListesi.FormattingEnabled = true;
            gorevListesi.HorizontalScrollbar = true;
            gorevListesi.IntegralHeight = false;
            gorevListesi.ItemHeight = 15;
            gorevListesi.Location = new System.Drawing.Point(24, 358);
            gorevListesi.Name = "gorevListesi";
            gorevListesi.Size = new System.Drawing.Size(656, 140);
            gorevListesi.TabIndex = 14;
            //
            // GorevFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            atamaDugmesi.Location = new System.Drawing.Point(540, 316);
            atamaDugmesi.Name = "atamaDugmesi";
            atamaDugmesi.Size = new System.Drawing.Size(140, 36);
            atamaDugmesi.TabIndex = 16;
            atamaDugmesi.Text = "Atama ve Katılım";
            atamaDugmesi.UseVisualStyleBackColor = true;
            atamaDugmesi.Click += AtamaDugmesiTiklandi;
            yenileDugmesi.Location = new System.Drawing.Point(410, 316);
            yenileDugmesi.Name = "yenileDugmesi";
            yenileDugmesi.Size = new System.Drawing.Size(120, 36);
            yenileDugmesi.TabIndex = 17;
            yenileDugmesi.Text = "Yenile";
            yenileDugmesi.UseVisualStyleBackColor = true;
            yenileDugmesi.Click += YenileDugmesiTiklandi;
            ClientSize = new System.Drawing.Size(704, 520);
            Controls.Add(atamaDugmesi);
            Controls.Add(yenileDugmesi);
            Controls.Add(gorevListesi);
            Controls.Add(listeEtiketi);
            Controls.Add(uyariEtiketi);
            Controls.Add(kaydetDugmesi);
            Controls.Add(bitisSecici);
            Controls.Add(bitisEtiketi);
            Controls.Add(baslangicSecici);
            Controls.Add(baslangicEtiketi);
            Controls.Add(kontenjanKutusu);
            Controls.Add(kontenjanEtiketi);
            Controls.Add(adKutusu);
            Controls.Add(adEtiketi);
            Controls.Add(etkinlikSecici);
            Controls.Add(etkinlikEtiketi);
            Controls.Add(baslikEtiketi);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GorevFormu";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Görev Kayıtları";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label baslikEtiketi;
        private System.Windows.Forms.Label etkinlikEtiketi;
        private System.Windows.Forms.ComboBox etkinlikSecici;
        private System.Windows.Forms.Label adEtiketi;
        private System.Windows.Forms.TextBox adKutusu;
        private System.Windows.Forms.Label kontenjanEtiketi;
        private System.Windows.Forms.TextBox kontenjanKutusu;
        private System.Windows.Forms.Label baslangicEtiketi;
        private System.Windows.Forms.DateTimePicker baslangicSecici;
        private System.Windows.Forms.Label bitisEtiketi;
        private System.Windows.Forms.DateTimePicker bitisSecici;
        private System.Windows.Forms.Button kaydetDugmesi;
        private System.Windows.Forms.Label uyariEtiketi;
        private System.Windows.Forms.Label listeEtiketi;
        private System.Windows.Forms.ListBox gorevListesi;
        private System.Windows.Forms.Button atamaDugmesi;
        private System.Windows.Forms.Button yenileDugmesi;
    }
}

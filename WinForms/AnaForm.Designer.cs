namespace GonullulukYonetimi
{
    partial class AnaForm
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
            karsilamaEtiketi = new System.Windows.Forms.Label();
            bolumlerGrubu = new System.Windows.Forms.GroupBox();
            etkinliklerDugmesi = new System.Windows.Forms.Button();
            gorevlerDugmesi = new System.Windows.Forms.Button();
            gonullulerDugmesi = new System.Windows.Forms.Button();
            bolumlerEtiketi = new System.Windows.Forms.Label();
            cikisDugmesi = new System.Windows.Forms.Button();
            bolumlerGrubu.SuspendLayout();
            SuspendLayout();
            //
            // baslikEtiketi
            //
            baslikEtiketi.AutoSize = true;
            baslikEtiketi.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            baslikEtiketi.Location = new System.Drawing.Point(24, 24);
            baslikEtiketi.Name = "baslikEtiketi";
            baslikEtiketi.Size = new System.Drawing.Size(348, 30);
            baslikEtiketi.TabIndex = 0;
            baslikEtiketi.Text = "Gönüllülük Etkinliği Yönetimi";
            //
            // karsilamaEtiketi
            //
            karsilamaEtiketi.AutoSize = true;
            karsilamaEtiketi.Location = new System.Drawing.Point(26, 70);
            karsilamaEtiketi.Name = "karsilamaEtiketi";
            karsilamaEtiketi.Size = new System.Drawing.Size(348, 15);
            karsilamaEtiketi.TabIndex = 1;
            karsilamaEtiketi.Text = "Hoş geldiniz.";
            //
            // bolumlerGrubu
            //
            bolumlerGrubu.Controls.Add(etkinliklerDugmesi);
            bolumlerGrubu.Controls.Add(gorevlerDugmesi);
            bolumlerGrubu.Controls.Add(gonullulerDugmesi);
            bolumlerGrubu.Controls.Add(bolumlerEtiketi);
            bolumlerGrubu.Location = new System.Drawing.Point(26, 110);
            bolumlerGrubu.Name = "bolumlerGrubu";
            bolumlerGrubu.Size = new System.Drawing.Size(500, 170);
            bolumlerGrubu.TabIndex = 2;
            bolumlerGrubu.TabStop = false;
            bolumlerGrubu.Text = "Uygulama bölümleri";
            //
            // etkinliklerDugmesi
            //
            etkinliklerDugmesi.Location = new System.Drawing.Point(18, 24);
            etkinliklerDugmesi.Name = "etkinliklerDugmesi";
            etkinliklerDugmesi.Size = new System.Drawing.Size(154, 32);
            etkinliklerDugmesi.TabIndex = 0;
            etkinliklerDugmesi.Text = "Etkinlikler";
            etkinliklerDugmesi.UseVisualStyleBackColor = true;
            etkinliklerDugmesi.Click += EtkinliklerDugmesiTiklandi;
            //
            // gorevlerDugmesi
            //
            gorevlerDugmesi.Location = new System.Drawing.Point(184, 24);
            gorevlerDugmesi.Name = "gorevlerDugmesi";
            gorevlerDugmesi.Size = new System.Drawing.Size(154, 32);
            gorevlerDugmesi.TabIndex = 1;
            gorevlerDugmesi.Text = "Görevler";
            gorevlerDugmesi.UseVisualStyleBackColor = true;
            gorevlerDugmesi.Click += GorevlerDugmesiTiklandi;
            //
            // gonullulerDugmesi
            //
            gonullulerDugmesi.Location = new System.Drawing.Point(350, 24);
            gonullulerDugmesi.Name = "gonullulerDugmesi";
            gonullulerDugmesi.Size = new System.Drawing.Size(132, 32);
            gonullulerDugmesi.TabIndex = 2;
            gonullulerDugmesi.Text = "Gönüllü Kayıt";
            gonullulerDugmesi.UseVisualStyleBackColor = true;
            gonullulerDugmesi.Click += GonullulerDugmesiTiklandi;
            //
            // bolumlerEtiketi
            //
            bolumlerEtiketi.AutoSize = true;
            bolumlerEtiketi.Location = new System.Drawing.Point(18, 74);
            bolumlerEtiketi.Name = "bolumlerEtiketi";
            bolumlerEtiketi.Size = new System.Drawing.Size(153, 45);
            bolumlerEtiketi.TabIndex = 3;
            bolumlerEtiketi.Text = "Görev eklemek için önce Etkinlikler bölümünde bir etkinlik kaydedin.";
            //
            // cikisDugmesi
            //
            cikisDugmesi.Location = new System.Drawing.Point(426, 300);
            cikisDugmesi.Name = "cikisDugmesi";
            cikisDugmesi.Size = new System.Drawing.Size(100, 32);
            cikisDugmesi.TabIndex = 3;
            cikisDugmesi.Text = "Çıkış";
            cikisDugmesi.UseVisualStyleBackColor = true;
            cikisDugmesi.Click += CikisDugmesiTiklandi;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(554, 356);
            Controls.Add(cikisDugmesi);
            Controls.Add(bolumlerGrubu);
            Controls.Add(karsilamaEtiketi);
            Controls.Add(baslikEtiketi);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Gönüllülük Etkinliği Yönetimi";
            bolumlerGrubu.ResumeLayout(false);
            bolumlerGrubu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label baslikEtiketi;
        private System.Windows.Forms.Label karsilamaEtiketi;
        private System.Windows.Forms.GroupBox bolumlerGrubu;
        private System.Windows.Forms.Button etkinliklerDugmesi;
        private System.Windows.Forms.Button gorevlerDugmesi;
        private System.Windows.Forms.Button gonullulerDugmesi;
        private System.Windows.Forms.Label bolumlerEtiketi;
        private System.Windows.Forms.Button cikisDugmesi;
    }
}

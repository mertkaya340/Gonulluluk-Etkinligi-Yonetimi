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
            bolumlerEtiketi = new System.Windows.Forms.Label();
            gonullulerDugmesi = new System.Windows.Forms.Button();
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
            bolumlerGrubu.Controls.Add(gonullulerDugmesi);
            bolumlerGrubu.Controls.Add(bolumlerEtiketi);
            bolumlerGrubu.Location = new System.Drawing.Point(26, 110);
            bolumlerGrubu.Name = "bolumlerGrubu";
            bolumlerGrubu.Size = new System.Drawing.Size(500, 170);
            bolumlerGrubu.TabIndex = 2;
            bolumlerGrubu.TabStop = false;
            bolumlerGrubu.Text = "Uygulama bölümleri";
            //
            // bolumlerEtiketi
            //
            bolumlerEtiketi.AutoSize = true;
            bolumlerEtiketi.Location = new System.Drawing.Point(18, 30);
            bolumlerEtiketi.Name = "bolumlerEtiketi";
            bolumlerEtiketi.Size = new System.Drawing.Size(153, 105);
            bolumlerEtiketi.TabIndex = 0;
            bolumlerEtiketi.Text = "Etkinlikler\r\n\r\nGönüllüler ve başvurular\r\n\r\nGörev atamaları ve katılım";
            //
            // gonullulerDugmesi
            //
            gonullulerDugmesi.Location = new System.Drawing.Point(290, 56);
            gonullulerDugmesi.Name = "gonullulerDugmesi";
            gonullulerDugmesi.Size = new System.Drawing.Size(185, 32);
            gonullulerDugmesi.TabIndex = 1;
            gonullulerDugmesi.Text = "Gönüllü Kayıt";
            gonullulerDugmesi.UseVisualStyleBackColor = true;
            gonullulerDugmesi.Click += GonullulerDugmesiTiklandi;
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
        private System.Windows.Forms.Label bolumlerEtiketi;
        private System.Windows.Forms.Button gonullulerDugmesi;
        private System.Windows.Forms.Button cikisDugmesi;
    }
}

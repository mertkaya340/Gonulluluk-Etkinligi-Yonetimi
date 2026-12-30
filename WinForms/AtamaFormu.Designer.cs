using System.Drawing;
using System.Windows.Forms;

namespace GonullulukYonetimi
{
    partial class AtamaFormu
    {
        private Label baslik;
        private Label gorevEtiketi;
        private Label listeEtiketi;
        private ListBox liste;
        private Button ilkDugme;
        private Button ikinciDugme;
        private Button yenileDugmesi;
        private Label bilgiEtiketi;

        private void InitializeComponent()
        {
            baslik = new Label();
            gorevEtiketi = new Label();
            listeEtiketi = new Label();
            liste = new ListBox();
            ilkDugme = new Button();
            ikinciDugme = new Button();
            yenileDugmesi = new Button();
            bilgiEtiketi = new Label();
            SuspendLayout();

            baslik.Name = "baslik";
            baslik.Location = new Point(24, 18);
            baslik.Size = new Size(650, 28);
            baslik.TabIndex = 0;
            baslik.Text = "Görev Atama";
            baslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);

            gorevEtiketi.Name = "gorevEtiketi";
            gorevEtiketi.Location = new Point(24, 56);
            gorevEtiketi.Size = new Size(656, 46);
            gorevEtiketi.TabIndex = 1;
            gorevEtiketi.AutoEllipsis = true;

            listeEtiketi.Name = "listeEtiketi";
            listeEtiketi.Location = new Point(24, 112);
            listeEtiketi.Size = new Size(656, 20);
            listeEtiketi.TabIndex = 2;
            listeEtiketi.Text = "Bekleyen başvurular";

            liste.Name = "liste";
            liste.Location = new Point(24, 138);
            liste.Size = new Size(656, 210);
            liste.TabIndex = 3;
            liste.FormattingEnabled = true;
            liste.HorizontalScrollbar = true;
            liste.IntegralHeight = false;
            liste.Format += ListeBicimlendir;

            ilkDugme.Name = "ilkDugme";
            ilkDugme.Location = new Point(24, 363);
            ilkDugme.Size = new Size(120, 36);
            ilkDugme.TabIndex = 4;
            ilkDugme.Text = "Ata";
            ilkDugme.UseVisualStyleBackColor = true;
            ilkDugme.Click += AtaTiklandi;

            ikinciDugme.Name = "ikinciDugme";
            ikinciDugme.Location = new Point(156, 363);
            ikinciDugme.Size = new Size(120, 36);
            ikinciDugme.TabIndex = 5;
            ikinciDugme.Text = "Katılım";
            ikinciDugme.UseVisualStyleBackColor = true;
            ikinciDugme.Click += KatilimTiklandi;

            yenileDugmesi.Name = "yenileDugmesi";
            yenileDugmesi.Location = new Point(560, 363);
            yenileDugmesi.Size = new Size(120, 36);
            yenileDugmesi.TabIndex = 6;
            yenileDugmesi.Text = "Yenile";
            yenileDugmesi.UseVisualStyleBackColor = true;
            yenileDugmesi.Click += YenileTiklandi;

            bilgiEtiketi.Name = "bilgiEtiketi";
            bilgiEtiketi.Location = new Point(24, 416);
            bilgiEtiketi.Size = new Size(656, 50);
            bilgiEtiketi.TabIndex = 7;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(704, 490);
            Controls.Add(baslik);
            Controls.Add(gorevEtiketi);
            Controls.Add(listeEtiketi);
            Controls.Add(liste);
            Controls.Add(ilkDugme);
            Controls.Add(ikinciDugme);
            Controls.Add(yenileDugmesi);
            Controls.Add(bilgiEtiketi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AtamaFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Görev Atama";
            ResumeLayout(false);
        }
    }
}

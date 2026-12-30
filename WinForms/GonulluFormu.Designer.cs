namespace GonullulukYonetimi
{
    partial class GonulluFormu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblOgrenciNo;
        private System.Windows.Forms.TextBox txtOgrenciNo;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnBasvuruEkrani;
        private System.Windows.Forms.DataGridView dgvGonulluler;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOgrenciNo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblAd = new System.Windows.Forms.Label();
            txtAd = new System.Windows.Forms.TextBox();
            lblSoyad = new System.Windows.Forms.Label();
            txtSoyad = new System.Windows.Forms.TextBox();
            lblOgrenciNo = new System.Windows.Forms.Label();
            txtOgrenciNo = new System.Windows.Forms.TextBox();
            btnKaydet = new System.Windows.Forms.Button();
            btnBasvuruEkrani = new System.Windows.Forms.Button();
            dgvGonulluler = new System.Windows.Forms.DataGridView();
            colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colOgrenciNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(dgvGonulluler)).BeginInit();
            SuspendLayout();

            lblAd.AutoSize = true;
            lblAd.Location = new System.Drawing.Point(20, 23);
            lblAd.Name = "lblAd";
            lblAd.Size = new System.Drawing.Size(25, 15);
            lblAd.Text = "Ad:";

            txtAd.Location = new System.Drawing.Point(115, 20);
            txtAd.Name = "txtAd";
            txtAd.Size = new System.Drawing.Size(200, 23);
            txtAd.TabIndex = 0;

            lblSoyad.AutoSize = true;
            lblSoyad.Location = new System.Drawing.Point(20, 58);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new System.Drawing.Size(42, 15);
            lblSoyad.Text = "Soyad:";

            txtSoyad.Location = new System.Drawing.Point(115, 55);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new System.Drawing.Size(200, 23);
            txtSoyad.TabIndex = 1;

            lblOgrenciNo.AutoSize = true;
            lblOgrenciNo.Location = new System.Drawing.Point(20, 93);
            lblOgrenciNo.Name = "lblOgrenciNo";
            lblOgrenciNo.Size = new System.Drawing.Size(75, 15);
            lblOgrenciNo.Text = "Öğrenci No:";

            txtOgrenciNo.Location = new System.Drawing.Point(115, 90);
            txtOgrenciNo.Name = "txtOgrenciNo";
            txtOgrenciNo.Size = new System.Drawing.Size(200, 23);
            txtOgrenciNo.TabIndex = 2;

            btnKaydet.Location = new System.Drawing.Point(225, 125);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(90, 28);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += KaydetDugmesiTiklandi;

            btnBasvuruEkrani.Location = new System.Drawing.Point(325, 125);
            btnBasvuruEkrani.Name = "btnBasvuruEkrani";
            btnBasvuruEkrani.Size = new System.Drawing.Size(135, 28);
            btnBasvuruEkrani.TabIndex = 4;
            btnBasvuruEkrani.Text = "Görev Başvuruları";
            btnBasvuruEkrani.UseVisualStyleBackColor = true;
            btnBasvuruEkrani.Click += BasvuruEkraniDugmesiTiklandi;

            dgvGonulluler.AllowUserToAddRows = false;
            dgvGonulluler.AllowUserToDeleteRows = false;
            dgvGonulluler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvGonulluler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGonulluler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colAd,
                colSoyad,
                colOgrenciNo
            });
            dgvGonulluler.Location = new System.Drawing.Point(20, 170);
            dgvGonulluler.Name = "dgvGonulluler";
            dgvGonulluler.ReadOnly = true;
            dgvGonulluler.RowHeadersVisible = false;
            dgvGonulluler.Size = new System.Drawing.Size(440, 200);
            dgvGonulluler.TabIndex = 5;

            colAd.HeaderText = "Ad";
            colAd.Name = "colAd";

            colSoyad.HeaderText = "Soyad";
            colSoyad.Name = "colSoyad";

            colOgrenciNo.HeaderText = "Öğrenci No";
            colOgrenciNo.Name = "colOgrenciNo";

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(480, 390);
            Controls.Add(dgvGonulluler);
            Controls.Add(btnBasvuruEkrani);
            Controls.Add(btnKaydet);
            Controls.Add(txtOgrenciNo);
            Controls.Add(lblOgrenciNo);
            Controls.Add(txtSoyad);
            Controls.Add(lblSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GonulluFormu";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Gönüllü Kayıt";
            ((System.ComponentModel.ISupportInitialize)(dgvGonulluler)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

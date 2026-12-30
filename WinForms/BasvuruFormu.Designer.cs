namespace GonullulukYonetimi
{
    partial class BasvuruFormu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblGonullu;
        private System.Windows.Forms.ComboBox cmbGonullu;
        private System.Windows.Forms.Label lblGorev;
        private System.Windows.Forms.ComboBox cmbGorev;
        private System.Windows.Forms.Button btnBasvur;
        private System.Windows.Forms.DataGridView dgvBasvurular;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGonullu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOgrenciNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinlik;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGorev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;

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
            lblGonullu = new System.Windows.Forms.Label();
            cmbGonullu = new System.Windows.Forms.ComboBox();
            lblGorev = new System.Windows.Forms.Label();
            cmbGorev = new System.Windows.Forms.ComboBox();
            btnBasvur = new System.Windows.Forms.Button();
            dgvBasvurular = new System.Windows.Forms.DataGridView();
            colGonullu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colOgrenciNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEtkinlik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGorev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(dgvBasvurular)).BeginInit();
            SuspendLayout();

            lblGonullu.AutoSize = true;
            lblGonullu.Location = new System.Drawing.Point(20, 23);
            lblGonullu.Name = "lblGonullu";
            lblGonullu.Size = new System.Drawing.Size(52, 15);
            lblGonullu.Text = "Gönüllü:";

            cmbGonullu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbGonullu.FormattingEnabled = true;
            cmbGonullu.Location = new System.Drawing.Point(100, 20);
            cmbGonullu.Name = "cmbGonullu";
            cmbGonullu.Size = new System.Drawing.Size(420, 23);
            cmbGonullu.TabIndex = 0;
            cmbGonullu.Format += GonulluBicimlendir;

            lblGorev.AutoSize = true;
            lblGorev.Location = new System.Drawing.Point(20, 58);
            lblGorev.Name = "lblGorev";
            lblGorev.Size = new System.Drawing.Size(40, 15);
            lblGorev.Text = "Görev:";

            cmbGorev.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbGorev.FormattingEnabled = true;
            cmbGorev.Location = new System.Drawing.Point(100, 55);
            cmbGorev.Name = "cmbGorev";
            cmbGorev.Size = new System.Drawing.Size(420, 23);
            cmbGorev.TabIndex = 1;
            cmbGorev.Format += GorevBicimlendir;

            btnBasvur.Location = new System.Drawing.Point(410, 90);
            btnBasvur.Name = "btnBasvur";
            btnBasvur.Size = new System.Drawing.Size(110, 28);
            btnBasvur.TabIndex = 2;
            btnBasvur.Text = "Başvur";
            btnBasvur.UseVisualStyleBackColor = true;
            btnBasvur.Click += BasvurDugmesiTiklandi;

            dgvBasvurular.AllowUserToAddRows = false;
            dgvBasvurular.AllowUserToDeleteRows = false;
            dgvBasvurular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvBasvurular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBasvurular.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colGonullu,
                colOgrenciNo,
                colEtkinlik,
                colGorev,
                colDurum
            });
            dgvBasvurular.Location = new System.Drawing.Point(20, 135);
            dgvBasvurular.Name = "dgvBasvurular";
            dgvBasvurular.ReadOnly = true;
            dgvBasvurular.RowHeadersVisible = false;
            dgvBasvurular.Size = new System.Drawing.Size(640, 240);
            dgvBasvurular.TabIndex = 3;

            colGonullu.HeaderText = "Gönüllü";
            colGonullu.Name = "colGonullu";

            colOgrenciNo.HeaderText = "Öğrenci No";
            colOgrenciNo.Name = "colOgrenciNo";

            colEtkinlik.HeaderText = "Etkinlik";
            colEtkinlik.Name = "colEtkinlik";

            colGorev.HeaderText = "Görev";
            colGorev.Name = "colGorev";

            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(680, 395);
            Controls.Add(dgvBasvurular);
            Controls.Add(btnBasvur);
            Controls.Add(cmbGorev);
            Controls.Add(lblGorev);
            Controls.Add(cmbGonullu);
            Controls.Add(lblGonullu);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BasvuruFormu";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Görev Başvuruları";
            ((System.ComponentModel.ISupportInitialize)(dgvBasvurular)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

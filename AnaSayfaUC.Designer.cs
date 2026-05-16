namespace TeknikServisTakipSistemi
{
    partial class AnaSayfaUC
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMusteriKart = new Panel();
            label8 = new Label();
            lblToplamMusteri = new Label();
            pnlBekleyenCihazlar = new Panel();
            label3 = new Label();
            lblTamamlananCihaz = new Label();
            pnlTamamlananCihazlar = new Panel();
            label2 = new Label();
            lblBekleyenCihaz = new Label();
            pnlPersonelKart = new Panel();
            label1 = new Label();
            lblToplamPersonel = new Label();
            label4 = new Label();
            dgvSonKayitlar = new DataGridView();
            pnlMusteriKart.SuspendLayout();
            pnlBekleyenCihazlar.SuspendLayout();
            pnlTamamlananCihazlar.SuspendLayout();
            pnlPersonelKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSonKayitlar).BeginInit();
            SuspendLayout();
            // 
            // pnlMusteriKart
            // 
            pnlMusteriKart.BackColor = SystemColors.ActiveCaption;
            pnlMusteriKart.Controls.Add(label8);
            pnlMusteriKart.Controls.Add(lblToplamMusteri);
            pnlMusteriKart.ForeColor = SystemColors.ActiveCaptionText;
            pnlMusteriKart.Location = new Point(19, 15);
            pnlMusteriKart.Name = "pnlMusteriKart";
            pnlMusteriKart.Size = new Size(160, 100);
            pnlMusteriKart.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(13, 65);
            label8.Name = "label8";
            label8.Size = new Size(134, 25);
            label8.TabIndex = 9;
            label8.Text = "Toplam Müşteri";
            // 
            // lblToplamMusteri
            // 
            lblToplamMusteri.AutoSize = true;
            lblToplamMusteri.Font = new Font("Segoe UI", 22F);
            lblToplamMusteri.Location = new Point(56, 5);
            lblToplamMusteri.Name = "lblToplamMusteri";
            lblToplamMusteri.Size = new Size(49, 60);
            lblToplamMusteri.TabIndex = 2;
            lblToplamMusteri.Text = "0";
            // 
            // pnlBekleyenCihazlar
            // 
            pnlBekleyenCihazlar.BackColor = Color.FromArgb(128, 255, 128);
            pnlBekleyenCihazlar.Controls.Add(label3);
            pnlBekleyenCihazlar.Controls.Add(lblTamamlananCihaz);
            pnlBekleyenCihazlar.ForeColor = SystemColors.ActiveCaptionText;
            pnlBekleyenCihazlar.Location = new Point(205, 15);
            pnlBekleyenCihazlar.Name = "pnlBekleyenCihazlar";
            pnlBekleyenCihazlar.Size = new Size(160, 100);
            pnlBekleyenCihazlar.TabIndex = 1;
            // 
            // label3
            // 
            label3.Location = new Point(19, 60);
            label3.Name = "label3";
            label3.Size = new Size(124, 35);
            label3.TabIndex = 12;
            label3.Text = "Biten Cihazlar";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTamamlananCihaz
            // 
            lblTamamlananCihaz.AutoSize = true;
            lblTamamlananCihaz.Font = new Font("Segoe UI", 22F);
            lblTamamlananCihaz.Location = new Point(57, 5);
            lblTamamlananCihaz.Name = "lblTamamlananCihaz";
            lblTamamlananCihaz.Size = new Size(49, 60);
            lblTamamlananCihaz.TabIndex = 3;
            lblTamamlananCihaz.Text = "0";
            // 
            // pnlTamamlananCihazlar
            // 
            pnlTamamlananCihazlar.BackColor = Color.FromArgb(255, 192, 128);
            pnlTamamlananCihazlar.Controls.Add(label2);
            pnlTamamlananCihazlar.Controls.Add(lblBekleyenCihaz);
            pnlTamamlananCihazlar.ForeColor = SystemColors.ActiveCaptionText;
            pnlTamamlananCihazlar.Location = new Point(389, 15);
            pnlTamamlananCihazlar.Name = "pnlTamamlananCihazlar";
            pnlTamamlananCihazlar.Size = new Size(160, 100);
            pnlTamamlananCihazlar.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 65);
            label2.Name = "label2";
            label2.Size = new Size(147, 25);
            label2.TabIndex = 11;
            label2.Text = "Bekleyen Cihazlar";
            // 
            // lblBekleyenCihaz
            // 
            lblBekleyenCihaz.AutoSize = true;
            lblBekleyenCihaz.Font = new Font("Segoe UI", 22F);
            lblBekleyenCihaz.Location = new Point(59, 5);
            lblBekleyenCihaz.Name = "lblBekleyenCihaz";
            lblBekleyenCihaz.Size = new Size(49, 60);
            lblBekleyenCihaz.TabIndex = 5;
            lblBekleyenCihaz.Text = "0";
            // 
            // pnlPersonelKart
            // 
            pnlPersonelKart.BackColor = Color.FromArgb(128, 128, 255);
            pnlPersonelKart.Controls.Add(label1);
            pnlPersonelKart.Controls.Add(lblToplamPersonel);
            pnlPersonelKart.ForeColor = SystemColors.ActiveCaptionText;
            pnlPersonelKart.Location = new Point(572, 15);
            pnlPersonelKart.Name = "pnlPersonelKart";
            pnlPersonelKart.Size = new Size(160, 100);
            pnlPersonelKart.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 65);
            label1.Name = "label1";
            label1.Size = new Size(141, 25);
            label1.TabIndex = 10;
            label1.Text = "Toplam Personel";
            // 
            // lblToplamPersonel
            // 
            lblToplamPersonel.AutoSize = true;
            lblToplamPersonel.Font = new Font("Segoe UI", 22F);
            lblToplamPersonel.Location = new Point(60, 5);
            lblToplamPersonel.Name = "lblToplamPersonel";
            lblToplamPersonel.Size = new Size(49, 60);
            lblToplamPersonel.TabIndex = 6;
            lblToplamPersonel.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(19, 142);
            label4.Name = "label4";
            label4.Size = new Size(330, 32);
            label4.TabIndex = 2;
            label4.Text = "Son Eklenen Servis Kayıtları";
            // 
            // dgvSonKayitlar
            // 
            dgvSonKayitlar.AllowUserToAddRows = false;
            dgvSonKayitlar.AllowUserToDeleteRows = false;
            dgvSonKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSonKayitlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSonKayitlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSonKayitlar.Location = new Point(19, 187);
            dgvSonKayitlar.Name = "dgvSonKayitlar";
            dgvSonKayitlar.ReadOnly = true;
            dgvSonKayitlar.RowHeadersWidth = 62;
            dgvSonKayitlar.Size = new Size(710, 407);
            dgvSonKayitlar.TabIndex = 3;
            // 
            // AnaSayfaUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvSonKayitlar);
            Controls.Add(label4);
            Controls.Add(pnlTamamlananCihazlar);
            Controls.Add(pnlPersonelKart);
            Controls.Add(pnlBekleyenCihazlar);
            Controls.Add(pnlMusteriKart);
            Name = "AnaSayfaUC";
            Size = new Size(753, 607);
            pnlMusteriKart.ResumeLayout(false);
            pnlMusteriKart.PerformLayout();
            pnlBekleyenCihazlar.ResumeLayout(false);
            pnlBekleyenCihazlar.PerformLayout();
            pnlTamamlananCihazlar.ResumeLayout(false);
            pnlTamamlananCihazlar.PerformLayout();
            pnlPersonelKart.ResumeLayout(false);
            pnlPersonelKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSonKayitlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMusteriKart;
        private Panel pnlBekleyenCihazlar;
        private Panel pnlTamamlananCihazlar;
        private Panel pnlPersonelKart;
        private Label label8;
        private Label lblToplamMusteri;
        private Label label3;
        private Label lblTamamlananCihaz;
        private Label lblBekleyenCihaz;
        private Label lblToplamPersonel;
        private Label label1;
        private Label label2;
        private Label label4;
        private DataGridView dgvSonKayitlar;
    }
}

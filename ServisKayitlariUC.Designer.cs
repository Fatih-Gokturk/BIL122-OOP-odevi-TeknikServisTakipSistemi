namespace TeknikServisTakipSistemi
{
    partial class ServisKayitlariUC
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
            pnlUst = new Panel();
            txtArama = new TextBox();
            label1 = new Label();
            btnSil = new Button();
            btnYeniKayit = new Button();
            pnlAlt = new Panel();
            dgvServisKayitlari = new DataGridView();
            KayitNo = new DataGridViewTextBoxColumn();
            Musteri = new DataGridViewTextBoxColumn();
            Cihaz = new DataGridViewTextBoxColumn();
            Ariza = new DataGridViewTextBoxColumn();
            Durum = new DataGridViewTextBoxColumn();
            Tarih = new DataGridViewTextBoxColumn();
            pnlUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServisKayitlari).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.Controls.Add(txtArama);
            pnlUst.Controls.Add(label1);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnYeniKayit);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(753, 54);
            pnlUst.TabIndex = 0;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(510, 16);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(222, 31);
            txtArama.TabIndex = 3;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(398, 19);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 2;
            label1.Text = "Hızlı Arama:";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(176, 14);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(154, 34);
            btnSil.TabIndex = 1;
            btnSil.Text = "Seçili Kaydı Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnYeniKayit
            // 
            btnYeniKayit.Location = new Point(16, 14);
            btnYeniKayit.Name = "btnYeniKayit";
            btnYeniKayit.Size = new Size(154, 34);
            btnYeniKayit.TabIndex = 0;
            btnYeniKayit.Text = "Yeni Kayıt Ekle";
            btnYeniKayit.UseVisualStyleBackColor = true;
            btnYeniKayit.Click += button1_Click;
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(dgvServisKayitlari);
            pnlAlt.Dock = DockStyle.Fill;
            pnlAlt.Location = new Point(0, 54);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(753, 553);
            pnlAlt.TabIndex = 1;
            pnlAlt.Paint += pnlAlt_Paint;
            // 
            // dgvServisKayitlari
            // 
            dgvServisKayitlari.AllowUserToAddRows = false;
            dgvServisKayitlari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServisKayitlari.BackgroundColor = Color.White;
            dgvServisKayitlari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServisKayitlari.Columns.AddRange(new DataGridViewColumn[] { KayitNo, Musteri, Cihaz, Ariza, Durum, Tarih });
            dgvServisKayitlari.Dock = DockStyle.Fill;
            dgvServisKayitlari.Location = new Point(0, 0);
            dgvServisKayitlari.Name = "dgvServisKayitlari";
            dgvServisKayitlari.ReadOnly = true;
            dgvServisKayitlari.RowHeadersWidth = 62;
            dgvServisKayitlari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServisKayitlari.Size = new Size(753, 553);
            dgvServisKayitlari.TabIndex = 0;
            dgvServisKayitlari.CellFormatting += dgvServisKayitlari_CellFormatting;
            // 
            // KayitNo
            // 
            KayitNo.DataPropertyName = "KayitNo";
            KayitNo.HeaderText = "Kayıt No";
            KayitNo.MinimumWidth = 8;
            KayitNo.Name = "KayitNo";
            KayitNo.ReadOnly = true;
            // 
            // Musteri
            // 
            Musteri.DataPropertyName = "MusteriAdi";
            Musteri.HeaderText = "Müşteri Adı";
            Musteri.MinimumWidth = 8;
            Musteri.Name = "Musteri";
            Musteri.ReadOnly = true;
            // 
            // Cihaz
            // 
            Cihaz.DataPropertyName = "ArizaliCihaz";
            Cihaz.HeaderText = "Marka/Model";
            Cihaz.MinimumWidth = 8;
            Cihaz.Name = "Cihaz";
            Cihaz.ReadOnly = true;
            // 
            // Ariza
            // 
            Ariza.DataPropertyName = "ArizaOzeti";
            Ariza.HeaderText = "Arıza Özeti";
            Ariza.MinimumWidth = 8;
            Ariza.Name = "Ariza";
            Ariza.ReadOnly = true;
            // 
            // Durum
            // 
            Durum.DataPropertyName = "Durum";
            Durum.HeaderText = "Durum";
            Durum.MinimumWidth = 8;
            Durum.Name = "Durum";
            Durum.ReadOnly = true;
            // 
            // Tarih
            // 
            Tarih.DataPropertyName = "GelisTarihi";
            Tarih.HeaderText = "Geliş Tarihi";
            Tarih.MinimumWidth = 8;
            Tarih.Name = "Tarih";
            Tarih.ReadOnly = true;
            // 
            // ServisKayitlariUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Name = "ServisKayitlariUC";
            Size = new Size(753, 607);
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvServisKayitlari).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Panel pnlAlt;
        private DataGridView dgvServisKayitlari;
        private Button btnSil;
        private Button btnYeniKayit;
        private TextBox txtArama;
        private Label label1;
        private DataGridViewTextBoxColumn KayitNo;
        private DataGridViewTextBoxColumn Musteri;
        private DataGridViewTextBoxColumn Cihaz;
        private DataGridViewTextBoxColumn Ariza;
        private DataGridViewTextBoxColumn Durum;
        private DataGridViewTextBoxColumn Tarih;
    }
}

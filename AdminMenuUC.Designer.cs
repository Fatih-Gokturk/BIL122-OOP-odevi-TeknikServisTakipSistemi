namespace TeknikServisTakipSistemi
{
    partial class AdminMenuUC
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
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnAnaSayfa = new Button();
            btnServisKayitlari = new Button();
            btnMusteriler = new Button();
            btnPersoneller = new Button();
            icerikPaneli = new Panel();
            btnCikis = new Button();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            icerikPaneli.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(953, 124);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnAnaSayfa, 0, 0);
            tableLayoutPanel1.Controls.Add(btnServisKayitlari, 1, 0);
            tableLayoutPanel1.Controls.Add(btnMusteriler, 2, 0);
            tableLayoutPanel1.Controls.Add(btnPersoneller, 3, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(953, 124);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.BackColor = Color.FromArgb(255, 192, 128);
            btnAnaSayfa.Dock = DockStyle.Fill;
            btnAnaSayfa.FlatStyle = FlatStyle.Flat;
            btnAnaSayfa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAnaSayfa.Location = new Point(3, 3);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(232, 118);
            btnAnaSayfa.TabIndex = 0;
            btnAnaSayfa.Text = "Ana Sayfa";
            btnAnaSayfa.UseVisualStyleBackColor = false;
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            // 
            // btnServisKayitlari
            // 
            btnServisKayitlari.BackColor = Color.FromArgb(255, 192, 128);
            btnServisKayitlari.Dock = DockStyle.Fill;
            btnServisKayitlari.FlatStyle = FlatStyle.Flat;
            btnServisKayitlari.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnServisKayitlari.Location = new Point(241, 3);
            btnServisKayitlari.Name = "btnServisKayitlari";
            btnServisKayitlari.Size = new Size(232, 118);
            btnServisKayitlari.TabIndex = 1;
            btnServisKayitlari.Text = "Servis Kayıtları";
            btnServisKayitlari.UseVisualStyleBackColor = false;
            btnServisKayitlari.Click += btnServisKayitlari_Click;
            // 
            // btnMusteriler
            // 
            btnMusteriler.BackColor = Color.FromArgb(255, 192, 128);
            btnMusteriler.Dock = DockStyle.Fill;
            btnMusteriler.FlatStyle = FlatStyle.Flat;
            btnMusteriler.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMusteriler.Location = new Point(479, 3);
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Size = new Size(232, 118);
            btnMusteriler.TabIndex = 2;
            btnMusteriler.Text = "Müşteriler";
            btnMusteriler.UseVisualStyleBackColor = false;
            btnMusteriler.Click += btnMusteriler_Click;
            // 
            // btnPersoneller
            // 
            btnPersoneller.BackColor = Color.FromArgb(255, 192, 128);
            btnPersoneller.Dock = DockStyle.Fill;
            btnPersoneller.FlatStyle = FlatStyle.Flat;
            btnPersoneller.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPersoneller.Location = new Point(717, 3);
            btnPersoneller.Name = "btnPersoneller";
            btnPersoneller.Size = new Size(233, 118);
            btnPersoneller.TabIndex = 3;
            btnPersoneller.Text = "Personeller";
            btnPersoneller.UseVisualStyleBackColor = false;
            btnPersoneller.Click += btnPersoneller_Click;
            // 
            // icerikPaneli
            // 
            icerikPaneli.Controls.Add(btnCikis);
            icerikPaneli.Dock = DockStyle.Fill;
            icerikPaneli.Location = new Point(0, 124);
            icerikPaneli.Name = "icerikPaneli";
            icerikPaneli.Size = new Size(953, 611);
            icerikPaneli.TabIndex = 1;
            icerikPaneli.Paint += panel2_Paint;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Red;
            btnCikis.Location = new Point(847, 61);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(62, 42);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // AdminMenuUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(icerikPaneli);
            Controls.Add(panel1);
            Name = "AdminMenuUC";
            Size = new Size(953, 735);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            icerikPaneli.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel icerikPaneli;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnAnaSayfa;
        private Button btnServisKayitlari;
        private Button btnMusteriler;
        private Button btnPersoneller;
        private Button btnCikis;
    }
}

namespace TeknikServisTakipSistemi
{
    partial class PersonellerUC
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
            txtPersonelAra = new TextBox();
            label1 = new Label();
            btnPersonelSil = new Button();
            btnPersonelEkle = new Button();
            dgvPersoneller = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersoneller).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(txtPersonelAra);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnPersonelSil);
            panel1.Controls.Add(btnPersonelEkle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(753, 54);
            panel1.TabIndex = 0;
            // 
            // txtPersonelAra
            // 
            txtPersonelAra.Location = new Point(510, 16);
            txtPersonelAra.Name = "txtPersonelAra";
            txtPersonelAra.Size = new Size(222, 31);
            txtPersonelAra.TabIndex = 11;
            txtPersonelAra.TextChanged += txtPersonelAra_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(398, 19);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 10;
            label1.Text = "Hızlı Arama:";
            // 
            // btnPersonelSil
            // 
            btnPersonelSil.Location = new Point(176, 14);
            btnPersonelSil.Name = "btnPersonelSil";
            btnPersonelSil.Size = new Size(154, 34);
            btnPersonelSil.TabIndex = 9;
            btnPersonelSil.Text = "Seçili Kaydı Sil";
            btnPersonelSil.UseVisualStyleBackColor = true;
            btnPersonelSil.Click += btnPersonelSil_Click;
            // 
            // btnPersonelEkle
            // 
            btnPersonelEkle.Location = new Point(16, 14);
            btnPersonelEkle.Name = "btnPersonelEkle";
            btnPersonelEkle.Size = new Size(154, 34);
            btnPersonelEkle.TabIndex = 8;
            btnPersonelEkle.Text = "Yeni Kayıt Ekle";
            btnPersonelEkle.UseVisualStyleBackColor = true;
            btnPersonelEkle.Click += btnPersonelEkle_Click;
            // 
            // dgvPersoneller
            // 
            dgvPersoneller.BackgroundColor = Color.White;
            dgvPersoneller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersoneller.Dock = DockStyle.Fill;
            dgvPersoneller.Location = new Point(0, 54);
            dgvPersoneller.Name = "dgvPersoneller";
            dgvPersoneller.RowHeadersWidth = 62;
            dgvPersoneller.Size = new Size(753, 553);
            dgvPersoneller.TabIndex = 1;
            // 
            // PersonellerUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvPersoneller);
            Controls.Add(panel1);
            Name = "PersonellerUC";
            Size = new Size(753, 607);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersoneller).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtPersonelAra;
        private Label label1;
        private Button btnPersonelSil;
        private Button btnPersonelEkle;
        private DataGridView dgvPersoneller;
    }
}

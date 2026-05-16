namespace TeknikServisTakipSistemi
{
    partial class MusterilerUC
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
            txtArama = new TextBox();
            label1 = new Label();
            btnSil = new Button();
            btnYeniKayit = new Button();
            dgvMusteriler = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(txtArama);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnSil);
            panel1.Controls.Add(btnYeniKayit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(753, 54);
            panel1.TabIndex = 0;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(510, 16);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(222, 31);
            txtArama.TabIndex = 7;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(398, 19);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 6;
            label1.Text = "Hızlı Arama:";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(176, 14);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(154, 34);
            btnSil.TabIndex = 5;
            btnSil.Text = "Seçili Kaydı Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnYeniKayit
            // 
            btnYeniKayit.Location = new Point(16, 14);
            btnYeniKayit.Name = "btnYeniKayit";
            btnYeniKayit.Size = new Size(154, 34);
            btnYeniKayit.TabIndex = 4;
            btnYeniKayit.Text = "Yeni Kayıt Ekle";
            btnYeniKayit.UseVisualStyleBackColor = true;
            btnYeniKayit.Click += btnYeniKayit_Click;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.BackgroundColor = Color.White;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Dock = DockStyle.Fill;
            dgvMusteriler.Location = new Point(0, 54);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersWidth = 62;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Size = new Size(753, 553);
            dgvMusteriler.TabIndex = 1;
            // 
            // MusterilerUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvMusteriler);
            Controls.Add(panel1);
            Name = "MusterilerUC";
            Size = new Size(753, 607);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtArama;
        private Label label1;
        private Button btnSil;
        private Button btnYeniKayit;
        private DataGridView dgvMusteriler;
    }
}

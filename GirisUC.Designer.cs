namespace TeknikServisTakipSistemi
{
    partial class GirisUC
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
            label1 = new Label();
            label2 = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            btnGirisYap = new Button();
            btnGeriDon = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(97, 52);
            label1.Name = "label1";
            label1.Size = new Size(204, 45);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı ";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.Location = new Point(137, 173);
            label2.Name = "label2";
            label2.Size = new Size(108, 45);
            label2.TabIndex = 1;
            label2.Text = "Şifre : ";
            label2.Click += label2_Click;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(51, 114);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(282, 31);
            txtKullaniciAdi.TabIndex = 2;
            txtKullaniciAdi.TextChanged += textBox1_TextChanged;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(51, 231);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(282, 31);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            txtSifre.TextChanged += textBox2_TextChanged;
            txtSifre.KeyDown += txtSifre_KeyDown;
            // 
            // btnGirisYap
            // 
            btnGirisYap.Location = new Point(118, 291);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(144, 53);
            btnGirisYap.TabIndex = 4;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = true;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(28, 27);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(56, 40);
            btnGeriDon.TabIndex = 5;
            btnGeriDon.Text = "<--";
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtKullaniciAdi);
            panel1.Controls.Add(btnGirisYap);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSifre);
            panel1.Location = new Point(162, 109);
            panel1.Name = "panel1";
            panel1.Size = new Size(383, 367);
            panel1.TabIndex = 6;
            // 
            // GirisUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(btnGeriDon);
            Name = "GirisUC";
            Size = new Size(706, 633);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Button btnGeriDon;
        private Panel panel1;
    }
}

namespace TeknikServisTakipSistemi
{
    partial class YeniPersonelForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtAdSoyad = new TextBox();
            txtKullaniciAdi = new TextBox();
            txtUzmanlik = new TextBox();
            txtSifre = new TextBox();
            txtTelefon = new TextBox();
            btnKaydet = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(116, 126);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 0;
            label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(174, 249);
            label2.Name = "label2";
            label2.Size = new Size(68, 25);
            label2.TabIndex = 1;
            label2.Text = "Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(448, 249);
            label3.Name = "label3";
            label3.Size = new Size(128, 25);
            label3.TabIndex = 2;
            label3.Text = "Uzmanlık Alanı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(598, 126);
            label4.Name = "label4";
            label4.Size = new Size(47, 25);
            label4.TabIndex = 3;
            label4.Text = "Şifre";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(345, 126);
            label5.Name = "label5";
            label5.Size = new Size(107, 25);
            label5.TabIndex = 4;
            label5.Text = "Kullanıcı Adı";
            label5.Click += label5_Click;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(86, 154);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(150, 31);
            txtAdSoyad.TabIndex = 5;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(323, 154);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(150, 31);
            txtKullaniciAdi.TabIndex = 6;
            // 
            // txtUzmanlik
            // 
            txtUzmanlik.Location = new Point(437, 287);
            txtUzmanlik.Name = "txtUzmanlik";
            txtUzmanlik.Size = new Size(150, 31);
            txtUzmanlik.TabIndex = 7;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(546, 154);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(150, 31);
            txtSifre.TabIndex = 8;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(133, 287);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(150, 31);
            txtTelefon.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(624, 361);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // YeniPersonelForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKaydet);
            Controls.Add(txtTelefon);
            Controls.Add(txtSifre);
            Controls.Add(txtUzmanlik);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(txtAdSoyad);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "YeniPersonelForm";
            Text = "YeniPersonelForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtAdSoyad;
        private TextBox txtKullaniciAdi;
        private TextBox txtUzmanlik;
        private TextBox txtSifre;
        private TextBox txtTelefon;
        private Button btnKaydet;
    }
}
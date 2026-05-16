namespace TeknikServisTakipSistemi
{
    partial class YeniKayitForm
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
            txtMusteri = new TextBox();
            txtModel = new TextBox();
            txtAriza = new TextBox();
            cmbDurum = new ComboBox();
            btnKaydet = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbCihazTuru = new ComboBox();
            label5 = new Label();
            chkGaranti = new CheckBox();
            SuspendLayout();
            // 
            // txtMusteri
            // 
            txtMusteri.Location = new Point(46, 192);
            txtMusteri.Name = "txtMusteri";
            txtMusteri.Size = new Size(150, 31);
            txtMusteri.TabIndex = 0;
            txtMusteri.TextChanged += txtMusteri_TextChanged;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(583, 192);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(150, 31);
            txtModel.TabIndex = 1;
            // 
            // txtAriza
            // 
            txtAriza.Location = new Point(328, 293);
            txtAriza.Name = "txtAriza";
            txtAriza.Size = new Size(150, 31);
            txtAriza.TabIndex = 2;
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(30, 291);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 33);
            cmbDurum.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(610, 367);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(136, 51);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 146);
            label1.Name = "label1";
            label1.Size = new Size(103, 25);
            label1.TabIndex = 5;
            label1.Text = "Müşteri Adı";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(570, 146);
            label2.Name = "label2";
            label2.Size = new Size(176, 25);
            label2.TabIndex = 6;
            label2.Text = "Cihaz Marka / Model";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(355, 251);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 7;
            label3.Text = "Arıza Özeti";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 251);
            label4.Name = "label4";
            label4.Size = new Size(124, 25);
            label4.TabIndex = 8;
            label4.Text = "Cihaz Durumu";
            label4.Click += label4_Click;
            // 
            // cmbCihazTuru
            // 
            cmbCihazTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCihazTuru.FormattingEnabled = true;
            cmbCihazTuru.Location = new Point(312, 192);
            cmbCihazTuru.Name = "cmbCihazTuru";
            cmbCihazTuru.Size = new Size(182, 33);
            cmbCihazTuru.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(356, 146);
            label5.Name = "label5";
            label5.Size = new Size(94, 25);
            label5.TabIndex = 10;
            label5.Text = "Cihaz Türü";
            // 
            // chkGaranti
            // 
            chkGaranti.AutoSize = true;
            chkGaranti.Location = new Point(590, 276);
            chkGaranti.Name = "chkGaranti";
            chkGaranti.Size = new Size(136, 29);
            chkGaranti.TabIndex = 11;
            chkGaranti.Text = "Garantisi Var";
            chkGaranti.UseVisualStyleBackColor = true;
            // 
            // YeniKayitForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chkGaranti);
            Controls.Add(label5);
            Controls.Add(cmbCihazTuru);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKaydet);
            Controls.Add(cmbDurum);
            Controls.Add(txtAriza);
            Controls.Add(txtModel);
            Controls.Add(txtMusteri);
            Name = "YeniKayitForm";
            Text = "YeniKayitForm";
            Load += YeniKayitForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMusteri;
        private TextBox txtModel;
        private TextBox txtAriza;
        private ComboBox cmbDurum;
        private Button btnKaydet;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbCihazTuru;
        private Label label5;
        private CheckBox chkGaranti;
    }
}
namespace TeknikServisTakipSistemi
{
    partial class AyarlarUC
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
            btnGeriDon = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(261, 56);
            label1.Name = "label1";
            label1.Size = new Size(151, 45);
            label1.TabIndex = 0;
            label1.Text = "AYARLAR";
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(28, 27);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(56, 40);
            btnGeriDon.TabIndex = 1;
            btnGeriDon.Text = "<--";
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += button1_Click;
            // 
            // AyarlarUC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnGeriDon);
            Controls.Add(label1);
            Name = "AyarlarUC";
            Size = new Size(649, 498);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnGeriDon;
    }
}

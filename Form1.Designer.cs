namespace TeknikServisTakipSistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            anaPanel = new Panel();
            anaPanel.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(197, 47);
            label1.Name = "label1";
            label1.Size = new Size(393, 45);
            label1.TabIndex = 0;
            label1.Text = "Teknik Servis Takip Sistemi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.Location = new Point(311, 157);
            button1.Name = "button1";
            button1.Size = new Size(166, 67);
            button1.TabIndex = 1;
            button1.Text = "GİRİŞ YAP";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.Location = new Point(311, 253);
            button2.Name = "button2";
            button2.Size = new Size(166, 67);
            button2.TabIndex = 2;
            button2.Text = "AYARLAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // anaPanel
            // 
            anaPanel.Controls.Add(button1);
            anaPanel.Controls.Add(label1);
            anaPanel.Controls.Add(button2);
            anaPanel.Dock = DockStyle.Fill;
            anaPanel.Location = new Point(0, 0);
            anaPanel.Name = "anaPanel";
            anaPanel.Size = new Size(800, 450);
            anaPanel.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(anaPanel);
            Name = "Form1";
            Text = "Form1";
            anaPanel.ResumeLayout(false);
            anaPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Panel anaPanel;
    }
}

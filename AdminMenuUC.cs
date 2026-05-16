using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class AdminMenuUC : UserControl
    {
        
        public AdminMenuUC(bool isAdmin = true)
        {
            InitializeComponent();
            SayfaGoster(new AnaSayfaUC(isAdmin));

            // Çakışmadan dolayı çıkış butonunu zorla konumlandırdım.
            this.Controls.Add(btnCikis); 
            btnCikis.Location = new Point(this.Width - btnCikis.Width - 12, 12); 
            btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right; 
            btnCikis.BringToFront(); 

            // Admin Kontrol
            if (!isAdmin)
            {
                btnPersoneller.Visible = false;
               
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SayfaGoster(UserControl yeniSayfa)
        {
            icerikPaneli.Controls.Clear(); 
            yeniSayfa.Dock = DockStyle.Fill; 
            icerikPaneli.Controls.Add(yeniSayfa); 
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            SayfaGoster(new AnaSayfaUC());
        }

        private void btnServisKayitlari_Click(object sender, EventArgs e)
        {
            SayfaGoster(new ServisKayitlariUC());
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            SayfaGoster(new MusterilerUC());
        }

        private void btnPersoneller_Click(object sender, EventArgs e)
        {
            SayfaGoster(new PersonellerUC());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Sistemden Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                // Ana Form'a (Form1) ulaşıyoruz
                Form1 anaForm = (Form1)this.ParentForm;

                if (anaForm != null)
                {
                    anaForm.Controls["anaPanel"].Visible = true;
                }

                this.Dispose();
            }
        }
    }
}


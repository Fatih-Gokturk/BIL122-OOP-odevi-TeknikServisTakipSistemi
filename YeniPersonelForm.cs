using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class YeniPersonelForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Personel YeniPersonel { get; set; }

        public YeniPersonelForm()
        {
            InitializeComponent();
        }
        //Kapsülleme işlemleri

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                YeniPersonel = new Personel
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                    Sifre = txtSifre.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    UzmanlikAlani = txtUzmanlik.Text.Trim() 
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Güvenlik Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
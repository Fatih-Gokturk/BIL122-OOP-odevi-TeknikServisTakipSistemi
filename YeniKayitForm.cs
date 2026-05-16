using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class YeniKayitForm : Form
    {
        public ServisKaydi OlusturulanKayit { get; private set; }
        public YeniKayitForm()
        {
            InitializeComponent();
            cmbCihazTuru.DataSource = Enum.GetValues(typeof(CihazTuru));
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtMusteri_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            string rastgeleNo = "KAYIT-" + rnd.Next(1000, 9999).ToString();

            OlusturulanKayit = new ServisKaydi
            {
                KayitNo = rastgeleNo,
                MusteriAdi = txtMusteri.Text,

                ArizaliCihaz = new Cihaz
                {
                    Tur = (CihazTuru)cmbCihazTuru.SelectedItem,
                    Marka = txtModel.Text.Trim(),
                    GarantiVarMi = chkGaranti.Checked
                },

                ArizaOzeti = txtAriza.Text,
                Durum = cmbDurum.Text,
                GelisTarihi = DateTime.Now.ToShortDateString()
            };

            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void YeniKayitForm_Load(object sender, EventArgs e)
        {
            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Bekliyor");
            cmbDurum.Items.Add("Onarımda");
            cmbDurum.Items.Add("Parça Bekliyor");
            cmbDurum.Items.Add("Teslim Edildi");

            cmbDurum.SelectedIndex = 0;
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

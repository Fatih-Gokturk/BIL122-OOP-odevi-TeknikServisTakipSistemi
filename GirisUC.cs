using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class GirisUC : UserControl
    {
        public GirisUC()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 anaForm = (Form1)this.ParentForm;
            anaForm.Controls["anaPanel"].Visible = true;

 
            this.Dispose();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            // Admin Giriş
            if (kullaniciAdi == "admin" && sifre == "admin123")
            {
                AdminMenuUC adminSayfasi = new AdminMenuUC(isAdmin: true);
                adminSayfasi.Dock = DockStyle.Fill;

                Form1 anaForm = (Form1)this.ParentForm;
                anaForm.Controls.Add(adminSayfasi);
                adminSayfasi.BringToFront();

                this.Dispose();
                return;
            }

            // Personel Girişi
            string dosyaYolu = "personeller.json";
            if (File.Exists(dosyaYolu))
            {
                try
                {
                    string json = File.ReadAllText(dosyaYolu);
                    var personelListesi = JsonSerializer.Deserialize<List<Personel>>(json);

                    if (personelListesi != null)
                    {
                        var bulunanPersonel = personelListesi.Find(p => p.KullaniciAdi == kullaniciAdi && p.Sifre == sifre);

                        if (bulunanPersonel != null)
                        {
                            AdminMenuUC personelSayfasi = new AdminMenuUC(isAdmin: false);
                            personelSayfasi.Dock = DockStyle.Fill;

                            Form1 anaForm = (Form1)this.ParentForm;
                            anaForm.Controls.Add(personelSayfasi);
                            personelSayfasi.BringToFront();

                            this.Dispose();
                            return; 
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Personel verileri okunurken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            //Hata kısmı
            MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }   

        private void txtSifre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
                btnGirisYap.PerformClick();
            }
        }
    }
}

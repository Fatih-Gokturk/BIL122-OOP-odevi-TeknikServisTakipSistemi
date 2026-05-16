using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class PersonellerUC : UserControl
    {
        BindingList<Personel> personellerListesi;
        string dosyaYolu = "personeller.json";

        public PersonellerUC()
        {

            InitializeComponent();
            dgvPersoneller.CellDoubleClick += dgvPersoneller_CellDoubleClick;
            VerileriYukle();

            dgvPersoneller.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersoneller.ReadOnly = true;
            dgvPersoneller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersoneller.AllowUserToAddRows = false; 
        }

        private void VerileriYukle()
        {
            if (System.IO.File.Exists(dosyaYolu))
            {
                string json = System.IO.File.ReadAllText(dosyaYolu);
                var liste = System.Text.Json.JsonSerializer.Deserialize<BindingList<Personel>>(json);
                personellerListesi = liste ?? new BindingList<Personel>();
            }
            else
            {
                personellerListesi = new BindingList<Personel>();
            }

            dgvPersoneller.AutoGenerateColumns = true; 
            dgvPersoneller.DataSource = personellerListesi;
        }

        public void VerileriKaydet()
        {
            string json = System.Text.Json.JsonSerializer.Serialize(personellerListesi);
            System.IO.File.WriteAllText(dosyaYolu, json);
        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {

            YeniPersonelForm form = new YeniPersonelForm();


            if (form.ShowDialog() == DialogResult.OK)
            {

                personellerListesi.Add(form.YeniPersonel);

 
                VerileriKaydet();
            }
        }
        private void dgvPersoneller_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPersoneller.CurrentRow != null)
            {

                Kisi seciliKisi = dgvPersoneller.CurrentRow.DataBoundItem as Personel;

                if (seciliKisi != null)
                {

                    MessageBox.Show(seciliKisi.BilgiVer(), "Personel Kartı (Polymorphism)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnPersonelSil_Click(object sender, EventArgs e)
        {

            if (dgvPersoneller.CurrentRow != null)
            {

                Personel seciliPersonel = dgvPersoneller.CurrentRow.DataBoundItem as Personel;

                if (seciliPersonel != null)
                {
     
                    DialogResult onay = MessageBox.Show($"{seciliPersonel.AdSoyad} isimli personeli silmek istediğinize emin misiniz?", "Personel Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (onay == DialogResult.Yes)
                    {

                        personellerListesi.Remove(seciliPersonel);

                        VerileriKaydet();
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz personeli tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtPersonelAra_TextChanged(object sender, EventArgs e)
        {

            string aramaMetni = txtPersonelAra.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(aramaMetni))
            {

                dgvPersoneller.DataSource = personellerListesi;
            }
            else
            {
                var filtrelenmisListe = personellerListesi.Where(p =>
                    (p.AdSoyad != null && p.AdSoyad.ToLower().Contains(aramaMetni)) ||
                    (p.KullaniciAdi != null && p.KullaniciAdi.ToLower().Contains(aramaMetni)) ||
                    (p.UzmanlikAlani != null && p.UzmanlikAlani.ToLower().Contains(aramaMetni))
                ).ToList();

                dgvPersoneller.DataSource = filtrelenmisListe;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class MusterilerUC : UserControl
    {
        BindingList<Musteri> musterilerListesi;
        string dosyaYolu = "musteriler.json";

        public MusterilerUC()
        {
            InitializeComponent();
            dgvMusteriler.CellDoubleClick += dgvMusteriler_CellDoubleClick;
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            if (System.IO.File.Exists(dosyaYolu))
            {
                string json = System.IO.File.ReadAllText(dosyaYolu);
                var liste = System.Text.Json.JsonSerializer.Deserialize<BindingList<Musteri>>(json);
                musterilerListesi = liste ?? new BindingList<Musteri>();
            }
            else
            {
                musterilerListesi = new BindingList<Musteri>();
            }

            dgvMusteriler.AutoGenerateColumns = true;
            dgvMusteriler.DataSource = musterilerListesi;
        }
        private void dgvMusteriler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMusteriler.CurrentRow != null)
            {
                // Nesneyi bilerek ata sınıf olan "Kisi" referansı ile yakalıyoruz!
                Kisi seciliKisi = dgvMusteriler.CurrentRow.DataBoundItem as Musteri;

                if (seciliKisi != null)
                {
                    // Polymorphism
                    MessageBox.Show(seciliKisi.BilgiVer(), "Müşteri Kartı (Polymorphism)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        public void VerileriKaydet()
        {
            string json = System.Text.Json.JsonSerializer.Serialize(musterilerListesi);
            System.IO.File.WriteAllText(dosyaYolu, json);
        }

        private void btnYeniKayit_Click(object sender, EventArgs e)
        {
            YeniMusteriForm form = new YeniMusteriForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                musterilerListesi.Add(form.YeniMusteri);

                VerileriKaydet();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow != null)
            {
                Musteri seciliMusteri = dgvMusteriler.CurrentRow.DataBoundItem as Musteri;

                if (seciliMusteri != null)
                {
                    DialogResult onay = MessageBox.Show($"{seciliMusteri.AdSoyad} isimli müşteriyi silmek istediğinize emin misiniz?", "Kayıt Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (onay == DialogResult.Yes)
                    {
                        musterilerListesi.Remove(seciliMusteri);

                        VerileriKaydet();
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz müşteriyi tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
  
            string aramaMetni = ((TextBox)sender).Text.ToLower().Trim();

            if (string.IsNullOrEmpty(aramaMetni))
            {
                dgvMusteriler.DataSource = musterilerListesi;
            }
            else
            {
                var filtrelenmisListe = musterilerListesi.Where(m =>
                    (m.AdSoyad != null && m.AdSoyad.ToLower().Contains(aramaMetni)) ||
                    (m.Telefon != null && m.Telefon.Contains(aramaMetni))
                ).ToList();

                dgvMusteriler.DataSource = filtrelenmisListe;
            }
        }
    }
}

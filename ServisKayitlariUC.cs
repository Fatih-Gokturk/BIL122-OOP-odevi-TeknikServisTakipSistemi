using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Data;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class ServisKayitlariUC : UserControl
    {
        private BindingList<ServisKaydi> kayitlarListesi = new BindingList<ServisKaydi>();

        private string dosyaYolu = "kayitlar.json";

        public ServisKayitlariUC()
        {
            InitializeComponent();
            dgvServisKayitlari.AutoGenerateColumns = false;

            dgvServisKayitlari.DataSource = kayitlarListesi;

            VerileriYukle();

            ContextMenuStrip sagTikMenusu = new ContextMenuStrip();
            sagTikMenusu.Items.Add("Bekliyor");
            sagTikMenusu.Items.Add("Onarımda");
            sagTikMenusu.Items.Add("Parça Bekliyor");
            sagTikMenusu.Items.Add("Teslim Edildi");

            dgvServisKayitlari.ContextMenuStrip = sagTikMenusu;

            sagTikMenusu.ItemClicked += SagTikMenusu_ItemClicked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            YeniKayitForm form = new YeniKayitForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                kayitlarListesi.Add(form.OlusturulanKayit);

                VerileriKaydet();
            }
        }
        private void SagTikMenusu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (dgvServisKayitlari.CurrentRow != null)
            {
                var seciliKayit = dgvServisKayitlari.CurrentRow.DataBoundItem as ServisKaydi;

                if (seciliKayit != null)
                {
                    seciliKayit.Durum = e.ClickedItem.Text;

                    VerileriKaydet();

                    dgvServisKayitlari.Refresh();
                }
            }
        }
        private void VerileriKaydet()
        {
            string jsonString = JsonSerializer.Serialize(kayitlarListesi);
            File.WriteAllText(dosyaYolu, jsonString);
        }

        private void VerileriYukle()
        {
            if (File.Exists(dosyaYolu))
            {
                string jsonString = File.ReadAllText(dosyaYolu);
                var yuklenenVeriler = JsonSerializer.Deserialize<BindingList<ServisKaydi>>(jsonString);

                if (yuklenenVeriler != null)
                {
                    kayitlarListesi.Clear();
                    foreach (var kayit in yuklenenVeriler)
                    {
                        kayitlarListesi.Add(kayit);
                    }
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Tabloda gerçekten bir satır seçilmiş mi diye kontrol ediyoruz
            if (dgvServisKayitlari.SelectedRows.Count > 0)
            {
                // Kazara silmelere karşı kullanıcıya onay soralım (Şov kısmı)
                DialogResult cevap = MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?", "Kayıt Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap == DialogResult.Yes)
                {
                    // Seçili satırın arka plandaki gerçek verisini yakala
                    var seciliKayit = (ServisKaydi)dgvServisKayitlari.SelectedRows[0].DataBoundItem;

                    // Kuryeyi listeden uçur (BindingList olduğu için tablodan da anında silinir)
                    kayitlarListesi.Remove(seciliKayit);

                    // Değişikliği anında JSON dosyasına kaydet
                    VerileriKaydet();
                }
            }
            else
            {
                // Hiçbir şey seçmeden butona basarsa uyaralım
                MessageBox.Show("Lütfen silmek için tablodan bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtArama.Text.ToLower();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                // Kutu boşsa tüm listeyi orijinal haline döndür
                dgvServisKayitlari.DataSource = kayitlarListesi;
            }
            else
            {
                // Müşteri Adı VEYA Kayıt Numarası içinde yazılan harfler geçiyor mu diye kontrol et
                var filtrelenmisListe = kayitlarListesi.Where(k =>
                    k.MusteriAdi.ToLower().Contains(aranan) ||
                    k.KayitNo.ToLower().Contains(aranan)).ToList();

                // Tabloyu sadece bulunan kayıtlarla güncelle
                dgvServisKayitlari.DataSource = filtrelenmisListe;
            }
        }

        private void pnlAlt_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvServisKayitlari_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Sadece içi dolu satırları kontrol et
            if (e.RowIndex >= 0 && dgvServisKayitlari.Rows[e.RowIndex].Cells["Durum"].Value != null)
            {
                // Satırdaki "Durum" hücresinin içindeki yazıyı alıyoruz
                // DİKKAT: Eğer Durum sütununun Name özelliği farklıysa buradaki "Durum" yazısını ona göre düzeltmelisin.
                string durum = dgvServisKayitlari.Rows[e.RowIndex].Cells["Durum"].Value.ToString();
                DataGridViewRow satir = dgvServisKayitlari.Rows[e.RowIndex];

                // Duruma göre satırın arka plan rengini boyuyoruz
                switch (durum)
                {
                    case "Bekliyor":
                        satir.DefaultCellStyle.BackColor = Color.LightYellow;
                        break;
                    case "Onarımda":
                        satir.DefaultCellStyle.BackColor = Color.LightSkyBlue;
                        break;
                    case "Parça Bekliyor":
                        satir.DefaultCellStyle.BackColor = Color.LightSalmon;
                        break;
                    case "Tamamlandı":
                    case "Teslim Edildi":
                        satir.DefaultCellStyle.BackColor = Color.LightGreen;
                        break;
                    default:
                        satir.DefaultCellStyle.BackColor = Color.White; // Bilinmeyen durumlarda beyaz kalır
                        break;
                }
            }
        }
    }
}

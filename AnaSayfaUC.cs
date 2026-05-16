using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class AnaSayfaUC : UserControl
    {
        public AnaSayfaUC(bool isAdmin = true)
        {
            InitializeComponent();
            IstatistikleriYenile();

            // Admin olmayan hesaplar için bazı bilgileri gizlediğim yer
            if (!isAdmin)
            {
                pnlPersonelKart.Visible = false;
            }
        }

        private void AnaSayfaUC_Load(object sender, EventArgs e)
        {
            IstatistikleriYenile();
        }

        public void IstatistikleriYenile()
        {
            // Ödev için Exception Handling (Hata Yönetimi)  kullandığım yer burası. Dosya okuma sırasında herhangi bir sorun çıkarsa programın çökmesini engelliyor ve kullanıcıya bilgi veriyor.
            try
            {
                if (File.Exists("kayitlar.json"))
                {
                    string json = File.ReadAllText("kayitlar.json");
                    var list = JsonSerializer.Deserialize<List<Musteri>>(json);
                    lblToplamMusteri.Text = list != null ? list.Count.ToString() : "0";
                }

                if (File.Exists("personeller.json"))
                {
                    string json = File.ReadAllText("personeller.json");
                    var list = JsonSerializer.Deserialize<List<Personel>>(json);
                    lblToplamPersonel.Text = list != null ? list.Count.ToString() : "0";
                }

                if (File.Exists("kayitlar.json"))
                {
                    string json = File.ReadAllText("kayitlar.json");

                    var list = JsonSerializer.Deserialize<List<ServisKaydi>>(json) ?? new List<ServisKaydi>();

                    int bekleyen = 0;
                    int tamamlanan = 0;

                    foreach (var kayit in list)
                    {
                        if (kayit.Durum != null && (kayit.Durum == "Tamamlandı" || kayit.Durum == "Teslim Edildi"))
                        {
                            tamamlanan++;
                        }
                        else
                        {
                            bekleyen++;
                        }
                    }

                    lblTamamlananCihaz.Text = tamamlanan.ToString();
                    lblBekleyenCihaz.Text = bekleyen.ToString();

                    list.Reverse();
                    dgvSonKayitlar.DataSource = list.GetRange(0, Math.Min(5, list.Count));
                }
                else
                {
                    dgvSonKayitlar.DataSource = new List<ServisKaydi>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İstatistikler yüklenirken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
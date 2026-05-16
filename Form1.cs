namespace TeknikServisTakipSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            anaPanel.Visible = false;

            AyarlarUC ayarlarSayfasi = new AyarlarUC();

            ayarlarSayfasi.Dock = DockStyle.Fill;

            this.Controls.Add(ayarlarSayfasi);
            ayarlarSayfasi.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            anaPanel.Visible = false;

            GirisUC girisSayfasi = new GirisUC();

            girisSayfasi.Dock = DockStyle.Fill;

            this.Controls.Add(girisSayfasi);
            girisSayfasi.BringToFront();
        }
    }
}

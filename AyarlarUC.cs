using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TeknikServisTakipSistemi
{
    public partial class AyarlarUC : UserControl
    {
        public AyarlarUC()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 anaForm = (Form1)this.ParentForm;
            anaForm.Controls["anaPanel"].Visible = true;

            this.Dispose();
        }
    }
}

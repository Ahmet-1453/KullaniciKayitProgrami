using System;
using System.Windows.Forms;

namespace KullaniciKayit
{
    public partial class MenuForm : Form
    {
        public MenuForm(string gelenAd)
        {
            InitializeComponent();
            lblKullaniciBilgi.Text = "Hoş geldin: " + gelenAd;
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
        }

        private void btnOgrenciIslemleri_Click(object sender, EventArgs e)
        {
            OgrenciForm ogr = new OgrenciForm();
            ogr.ShowDialog();
        }

        private void btnSinifIslemleri_Click(object sender, EventArgs e)
        {
            SinifForm sinifForm = new SinifForm();
            sinifForm.ShowDialog();
        }
    }
}
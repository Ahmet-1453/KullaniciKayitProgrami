using System;
using System.Linq;
using System.Windows.Forms;

namespace KullaniciKayit
{
    public partial class SinifForm : Form
    {
        public SinifForm()
        {
            InitializeComponent();
        }

        private void SinifForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        void Listele()
        {
            using (var db = new OkulContext())
            {
                dataGridView1.DataSource = db.Siniflar.ToList();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;

            using (var db = new OkulContext())
            {
                var yeniSinif = new Sinif { SinifAdi = textBox1.Text };
                db.Siniflar.Add(yeniSinif);
                db.SaveChanges();
                textBox1.Clear();
                Listele();
            }
        }
    }
}
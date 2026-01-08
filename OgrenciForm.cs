using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace KullaniciKayit
{
    public partial class OgrenciForm : Form
    {
        int seciliOgrenciId = 0;

        public OgrenciForm()
        {
            InitializeComponent();
        }

        private void OgrenciForm_Load(object sender, EventArgs e)
        {
            using (var db = new OkulContext())
            {
                db.Database.EnsureCreated();

                if (!db.Siniflar.Any())
                {
                    db.Siniflar.Add(new Sinif { SinifAdi = "9-A" });
                    db.Siniflar.Add(new Sinif { SinifAdi = "10-A" });
                    db.Siniflar.Add(new Sinif { SinifAdi = "11-A" });
                    db.SaveChanges();
                }
            }
            Listele();
            SiniflariGetir();
        }

        public void Listele()
        {
            using (var db = new OkulContext())
            {
                db.Database.EnsureCreated();

                var veriler = db.Ogrenciler.Include(x => x.Sinif).Select(x => new {
                    x.OgrenciId,
                    x.Ad,
                    x.Soyad,
                    x.Numara,
                    Sinif = x.Sinif != null ? x.Sinif.SinifAdi : "Atanmadı"
                }).ToList();
                dataGridView1.DataSource = veriler;
            }
        }

        void SiniflariGetir()
        {
            using (var db = new OkulContext())
            {
                db.Database.EnsureCreated();
                cmbSiniflar.DataSource = db.Siniflar.ToList();
                cmbSiniflar.DisplayMember = "SinifAdi";
                cmbSiniflar.ValueMember = "SinifId";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                seciliOgrenciId = (int)dataGridView1.Rows[e.RowIndex].Cells["OgrenciId"].Value;
                txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells["Ad"].Value.ToString();
                txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells["Soyad"].Value.ToString();
                txtNumara.Text = dataGridView1.Rows[e.RowIndex].Cells["Numara"].Value.ToString();
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbSiniflar.SelectedValue == null) return;

            using (var db = new OkulContext())
            {
                var yeniOgr = new Ogrenci
                {
                    Ad = txtAd.Text,
                    Soyad = txtSoyad.Text,
                    Numara = txtNumara.Text,
                    SinifId = (int)cmbSiniflar.SelectedValue
                };
                db.Ogrenciler.Add(yeniOgr);
                db.SaveChanges();
                MessageBox.Show("Öğrenci Kaydedildi!");
                Listele();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliOgrenciId == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz öğrenciyi listeden seçin!");
                return;
            }

            var cevap = MessageBox.Show("Seçili öğrenciyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.Yes)
            {
                using (var db = new OkulContext())
                {
                    var silinecek = db.Ogrenciler.Find(seciliOgrenciId);
                    if (silinecek != null)
                    {
                        db.Ogrenciler.Remove(silinecek);
                        db.SaveChanges();
                        MessageBox.Show("Öğrenci başarıyla silindi.");
                        Listele();
                        seciliOgrenciId = 0;
                    }
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliOgrenciId == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz öğrenciyi listeden seçin!");
                return;
            }

            using (var db = new OkulContext())
            {
                var guncellenecek = db.Ogrenciler.Find(seciliOgrenciId);
                if (guncellenecek != null)
                {
                    guncellenecek.Ad = txtAd.Text;
                    guncellenecek.Soyad = txtSoyad.Text;
                    guncellenecek.Numara = txtNumara.Text;
                    guncellenecek.SinifId = (int)cmbSiniflar.SelectedValue;

                    db.SaveChanges();
                    MessageBox.Show("Öğrenci bilgileri güncellendi.");
                    Listele();
                }
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            using (var db = new OkulContext())
            {
                var aranan = txtAra.Text.ToLower();
                var veriler = db.Ogrenciler.Include(x => x.Sinif)
                    .Where(x => x.Ad.ToLower().Contains(aranan) || x.Soyad.ToLower().Contains(aranan))
                    .Select(x => new {
                        x.OgrenciId,
                        x.Ad,
                        x.Soyad,
                        x.Numara,
                        Sinif = x.Sinif != null ? x.Sinif.SinifAdi : "Atanmadı"
                    }).ToList();

                dataGridView1.DataSource = veriler;
            }
        }
    }
}
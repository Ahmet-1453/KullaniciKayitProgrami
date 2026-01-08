using System;
using System.Linq;
using System.Windows.Forms;

namespace KullaniciKayit
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

            try
            {
                using (var db = new OkulContext())
                {
                    db.Database.EnsureCreated();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı başlatılamadı: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new OkulContext())
                {

                    db.Database.EnsureCreated();


                    var kontrolAdmin = db.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == "admin");
                    if (kontrolAdmin == null)
                    {
                        db.Kullanicilar.Add(new Kullanici { KullaniciAdi = "admin", Sifre = "123" });
                        db.SaveChanges();
                    }


                    string kadi = textBox1.Text.Trim();
                    string sifre = textBox2.Text.Trim();

                    if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
                    {
                        MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!", "Uyarı");
                        return;
                    }


                    var user = db.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == kadi && u.Sifre == sifre);

                    if (user != null)
                    {

                        MessageBox.Show("Giriş Başarılı! Hoş geldin " + user.KullaniciAdi);

                        MenuForm menu = new MenuForm(user.KullaniciAdi);
                        menu.Show();
                        this.Hide();
                    }
                    else
                    {

                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!\n\nİpucu: admin / 123", "Giriş Başarısız");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

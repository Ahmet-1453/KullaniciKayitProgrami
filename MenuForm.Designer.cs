namespace KullaniciKayit
{
    partial class MenuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblKullaniciBilgi = new System.Windows.Forms.Label();
            this.btnOgrenciIslemleri = new System.Windows.Forms.Button();
            this.btnSinifIslemleri = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblKullaniciBilgi.AutoSize = false;
            this.lblKullaniciBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblKullaniciBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKullaniciBilgi.Height = 50;
            this.lblKullaniciBilgi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            this.lblKullaniciBilgi.Text = "Hoş geldiniz";

            this.btnOgrenciIslemleri.Location = new System.Drawing.Point(50, 70);
            this.btnOgrenciIslemleri.Name = "btnOgrenciIslemleri";
            this.btnOgrenciIslemleri.Size = new System.Drawing.Size(200, 50);
            this.btnOgrenciIslemleri.Text = "Öğrenci İşlemleri";
            this.btnOgrenciIslemleri.Click += new System.EventHandler(this.btnOgrenciIslemleri_Click);

            this.btnSinifIslemleri.Location = new System.Drawing.Point(50, 130);
            this.btnSinifIslemleri.Name = "btnSinifIslemleri";
            this.btnSinifIslemleri.Size = new System.Drawing.Size(200, 50);
            this.btnSinifIslemleri.Text = "Sınıf İşlemleri";
            this.btnSinifIslemleri.Click += new System.EventHandler(this.btnSinifIslemleri_Click);

            this.ClientSize = new System.Drawing.Size(300, 250);
            this.Controls.Add(this.btnSinifIslemleri);
            this.Controls.Add(this.btnOgrenciIslemleri);
            this.Controls.Add(this.lblKullaniciBilgi);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "MenuForm";
            this.Text = "Ana Menü";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblKullaniciBilgi;
        private System.Windows.Forms.Button btnOgrenciIslemleri;
        private System.Windows.Forms.Button btnSinifIslemleri;
    }
}
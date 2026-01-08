namespace KullaniciKayit
{
    partial class OgrenciForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtNumara = new System.Windows.Forms.TextBox();
            this.cmbSiniflar = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblNumara = new System.Windows.Forms.Label();
            this.lblSinif = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            int labelX = 20, inputX = 100, startY = 20, gap = 35;

            this.lblAd.Text = "Ad:";
            this.lblAd.Location = new System.Drawing.Point(labelX, startY);
            this.lblAd.AutoSize = true;
            this.txtAd.Location = new System.Drawing.Point(inputX, startY - 3);
            this.txtAd.Size = new System.Drawing.Size(150, 27);

            this.lblSoyad.Text = "Soyad:";
            this.lblSoyad.Location = new System.Drawing.Point(labelX, startY + gap);
            this.lblSoyad.AutoSize = true;
            this.txtSoyad.Location = new System.Drawing.Point(inputX, startY + gap - 3);
            this.txtSoyad.Size = new System.Drawing.Size(150, 27);

            this.lblNumara.Text = "Numara:";
            this.lblNumara.Location = new System.Drawing.Point(labelX, startY + gap * 2);
            this.lblNumara.AutoSize = true;
            this.txtNumara.Location = new System.Drawing.Point(inputX, startY + gap * 2 - 3);
            this.txtNumara.Size = new System.Drawing.Size(150, 27);

            this.lblSinif.Text = "Sınıf:";
            this.lblSinif.Location = new System.Drawing.Point(labelX, startY + gap * 3);
            this.lblSinif.AutoSize = true;
            this.cmbSiniflar.Location = new System.Drawing.Point(inputX, startY + gap * 3 - 3);
            this.cmbSiniflar.Size = new System.Drawing.Size(150, 28);

            this.btnKaydet.Location = new System.Drawing.Point(280, 20);
            this.btnKaydet.Size = new System.Drawing.Size(100, 30);
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.btnSil.Location = new System.Drawing.Point(280, 60);
            this.btnSil.Size = new System.Drawing.Size(100, 30);
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(280, 100);
            this.btnGuncelle.Size = new System.Drawing.Size(100, 30);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.lblAra.Text = "İsme Göre Ara:";
            this.lblAra.Location = new System.Drawing.Point(20, 160);
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.txtAra.Location = new System.Drawing.Point(130, 157);
            this.txtAra.Size = new System.Drawing.Size(250, 27);
            this.txtAra.PlaceholderText = "Aranacak öğrenci adını yazın...";
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);

            this.dataGridView1.Location = new System.Drawing.Point(12, 200);
            this.dataGridView1.Size = new System.Drawing.Size(760, 240);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);

            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblSinif);
            this.Controls.Add(this.lblNumara);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.cmbSiniflar);
            this.Controls.Add(this.txtNumara);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.dataGridView1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrenci Yönetimi";
            this.Load += new System.EventHandler(this.OgrenciForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtNumara;
        private System.Windows.Forms.ComboBox cmbSiniflar;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblNumara;
        private System.Windows.Forms.Label lblSinif;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblAra;
    }
}
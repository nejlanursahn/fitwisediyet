namespace FiteWiseDiyet1
{
    partial class AktivitelerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AktivitelerForm));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtRapor = new System.Windows.Forms.TextBox();
            this.lblRapor = new System.Windows.Forms.Label();
            this.btnRaporOlustur = new System.Windows.Forms.Button();
            this.btnGeri = new System.Windows.Forms.Button();
            this.lstAktiviteler = new System.Windows.Forms.ListBox();
            this.lblAktiviteListesi = new System.Windows.Forms.Label();
            this.btnAktiviteEkle = new System.Windows.Forms.Button();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.dtpAktiviteTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblAktiviteTarihi = new System.Windows.Forms.Label();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.lblSure = new System.Windows.Forms.Label();
            this.txtAktiviteAdi = new System.Windows.Forms.TextBox();
            this.lblAktiviteAdi = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.DarkCyan;
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1924, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(573, 23);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(434, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "FİZİKSEL AKTİVİTE YÖNETİMİ";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelMain.Controls.Add(this.pictureBox4);
            this.panelMain.Controls.Add(this.pictureBox3);
            this.panelMain.Controls.Add(this.pictureBox2);
            this.panelMain.Controls.Add(this.pictureBox1);
            this.panelMain.Controls.Add(this.txtRapor);
            this.panelMain.Controls.Add(this.lblRapor);
            this.panelMain.Controls.Add(this.btnRaporOlustur);
            this.panelMain.Controls.Add(this.btnGeri);
            this.panelMain.Controls.Add(this.lstAktiviteler);
            this.panelMain.Controls.Add(this.lblAktiviteListesi);
            this.panelMain.Controls.Add(this.btnAktiviteEkle);
            this.panelMain.Controls.Add(this.txtNotlar);
            this.panelMain.Controls.Add(this.lblNotlar);
            this.panelMain.Controls.Add(this.dtpAktiviteTarihi);
            this.panelMain.Controls.Add(this.lblAktiviteTarihi);
            this.panelMain.Controls.Add(this.txtSure);
            this.panelMain.Controls.Add(this.lblSure);
            this.panelMain.Controls.Add(this.txtAktiviteAdi);
            this.panelMain.Controls.Add(this.lblAktiviteAdi);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(1924, 651);
            this.panelMain.TabIndex = 1;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(873, 110);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(221, 201);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // txtRapor
            // 
            this.txtRapor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.txtRapor.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtRapor.ForeColor = System.Drawing.Color.White;
            this.txtRapor.Location = new System.Drawing.Point(650, 380);
            this.txtRapor.Multiline = true;
            this.txtRapor.Name = "txtRapor";
            this.txtRapor.ReadOnly = true;
            this.txtRapor.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRapor.Size = new System.Drawing.Size(520, 200);
            this.txtRapor.TabIndex = 14;
            // 
            // lblRapor
            // 
            this.lblRapor.AutoSize = true;
            this.lblRapor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRapor.ForeColor = System.Drawing.Color.White;
            this.lblRapor.Location = new System.Drawing.Point(650, 350);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.Size = new System.Drawing.Size(74, 28);
            this.lblRapor.TabIndex = 13;
            this.lblRapor.Text = "Rapor:";
            // 
            // btnRaporOlustur
            // 
            this.btnRaporOlustur.BackColor = System.Drawing.Color.Teal;
            this.btnRaporOlustur.FlatAppearance.BorderSize = 0;
            this.btnRaporOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporOlustur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRaporOlustur.ForeColor = System.Drawing.Color.White;
            this.btnRaporOlustur.Location = new System.Drawing.Point(650, 300);
            this.btnRaporOlustur.Name = "btnRaporOlustur";
            this.btnRaporOlustur.Size = new System.Drawing.Size(200, 40);
            this.btnRaporOlustur.TabIndex = 12;
            this.btnRaporOlustur.Text = "RAPOR OLUŞTUR";
            this.btnRaporOlustur.UseVisualStyleBackColor = false;
            this.btnRaporOlustur.Click += new System.EventHandler(this.btnRaporOlustur_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.Gray;
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(994, 600);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(120, 40);
            this.btnGeri.TabIndex = 11;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // lstAktiviteler
            // 
            this.lstAktiviteler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.lstAktiviteler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstAktiviteler.ForeColor = System.Drawing.Color.White;
            this.lstAktiviteler.FormattingEnabled = true;
            this.lstAktiviteler.ItemHeight = 23;
            this.lstAktiviteler.Location = new System.Drawing.Point(30, 380);
            this.lstAktiviteler.Name = "lstAktiviteler";
            this.lstAktiviteler.Size = new System.Drawing.Size(600, 188);
            this.lstAktiviteler.TabIndex = 10;
            // 
            // lblAktiviteListesi
            // 
            this.lblAktiviteListesi.AutoSize = true;
            this.lblAktiviteListesi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAktiviteListesi.ForeColor = System.Drawing.Color.White;
            this.lblAktiviteListesi.Location = new System.Drawing.Point(30, 350);
            this.lblAktiviteListesi.Name = "lblAktiviteListesi";
            this.lblAktiviteListesi.Size = new System.Drawing.Size(157, 28);
            this.lblAktiviteListesi.TabIndex = 9;
            this.lblAktiviteListesi.Text = "Aktivite Listesi:";
            // 
            // btnAktiviteEkle
            // 
            this.btnAktiviteEkle.BackColor = System.Drawing.Color.Green;
            this.btnAktiviteEkle.FlatAppearance.BorderSize = 0;
            this.btnAktiviteEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAktiviteEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAktiviteEkle.ForeColor = System.Drawing.Color.White;
            this.btnAktiviteEkle.Location = new System.Drawing.Point(30, 300);
            this.btnAktiviteEkle.Name = "btnAktiviteEkle";
            this.btnAktiviteEkle.Size = new System.Drawing.Size(200, 40);
            this.btnAktiviteEkle.TabIndex = 8;
            this.btnAktiviteEkle.Text = "AKTİVİTE EKLE";
            this.btnAktiviteEkle.UseVisualStyleBackColor = false;
            this.btnAktiviteEkle.Click += new System.EventHandler(this.btnAktiviteEkle_Click);
            // 
            // txtNotlar
            // 
            this.txtNotlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotlar.Location = new System.Drawing.Point(30, 250);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(600, 40);
            this.txtNotlar.TabIndex = 7;
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotlar.ForeColor = System.Drawing.Color.White;
            this.lblNotlar.Location = new System.Drawing.Point(30, 220);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(79, 28);
            this.lblNotlar.TabIndex = 6;
            this.lblNotlar.Text = "Notlar:";
            // 
            // dtpAktiviteTarihi
            // 
            this.dtpAktiviteTarihi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpAktiviteTarihi.Location = new System.Drawing.Point(30, 180);
            this.dtpAktiviteTarihi.Name = "dtpAktiviteTarihi";
            this.dtpAktiviteTarihi.Size = new System.Drawing.Size(250, 30);
            this.dtpAktiviteTarihi.TabIndex = 5;
            // 
            // lblAktiviteTarihi
            // 
            this.lblAktiviteTarihi.AutoSize = true;
            this.lblAktiviteTarihi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAktiviteTarihi.ForeColor = System.Drawing.Color.White;
            this.lblAktiviteTarihi.Location = new System.Drawing.Point(30, 150);
            this.lblAktiviteTarihi.Name = "lblAktiviteTarihi";
            this.lblAktiviteTarihi.Size = new System.Drawing.Size(151, 28);
            this.lblAktiviteTarihi.TabIndex = 4;
            this.lblAktiviteTarihi.Text = "Aktivite Tarihi:";
            // 
            // txtSure
            // 
            this.txtSure.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSure.Location = new System.Drawing.Point(500, 110);
            this.txtSure.Name = "txtSure";
            this.txtSure.Size = new System.Drawing.Size(130, 30);
            this.txtSure.TabIndex = 3;
            this.txtSure.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSure_KeyPress);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.White;
            this.lblSure.Location = new System.Drawing.Point(500, 80);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(59, 28);
            this.lblSure.TabIndex = 2;
            this.lblSure.Text = "Süre:";
            // 
            // txtAktiviteAdi
            // 
            this.txtAktiviteAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAktiviteAdi.Location = new System.Drawing.Point(30, 110);
            this.txtAktiviteAdi.Name = "txtAktiviteAdi";
            this.txtAktiviteAdi.Size = new System.Drawing.Size(450, 30);
            this.txtAktiviteAdi.TabIndex = 1;
            // 
            // lblAktiviteAdi
            // 
            this.lblAktiviteAdi.AutoSize = true;
            this.lblAktiviteAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAktiviteAdi.ForeColor = System.Drawing.Color.White;
            this.lblAktiviteAdi.Location = new System.Drawing.Point(30, 80);
            this.lblAktiviteAdi.Name = "lblAktiviteAdi";
            this.lblAktiviteAdi.Size = new System.Drawing.Size(130, 28);
            this.lblAktiviteAdi.TabIndex = 0;
            this.lblAktiviteAdi.Text = "Aktivite Adı:";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1119, 108);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(221, 201);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(1378, 110);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(221, 201);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 17;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(1632, 108);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(221, 201);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 18;
            this.pictureBox4.TabStop = false;
            // 
            // AktivitelerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 731);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Name = "AktivitelerForm";
            this.Text = "Fiziksel Aktivite Yönetimi";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblAktiviteAdi;
        private System.Windows.Forms.TextBox txtAktiviteAdi;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.Label lblAktiviteTarihi;
        private System.Windows.Forms.DateTimePicker dtpAktiviteTarihi;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.Button btnAktiviteEkle;
        private System.Windows.Forms.Label lblAktiviteListesi;
        private System.Windows.Forms.ListBox lstAktiviteler;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnRaporOlustur;
        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.TextBox txtRapor;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

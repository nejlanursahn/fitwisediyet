using System;

namespace FiteWiseDiyet1
{
    partial class RandevuForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.txtRapor = new System.Windows.Forms.TextBox();
            this.lblRapor = new System.Windows.Forms.Label();
            this.btnRaporOlustur = new System.Windows.Forms.Button();
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnRandevuTamamla = new System.Windows.Forms.Button();
            this.btnRandevuIptal = new System.Windows.Forms.Button();
            this.btnRandevuEkle = new System.Windows.Forms.Button();
            this.lstRandevular = new System.Windows.Forms.ListBox();
            this.lblRandevuListesi = new System.Windows.Forms.Label();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.cmbDiyetisyen = new System.Windows.Forms.ComboBox();
            this.lblDiyetisyen = new System.Windows.Forms.Label();
            this.txtHastaAdi = new System.Windows.Forms.TextBox();
            this.lblHastaAdi = new System.Windows.Forms.Label();
            this.dtpRandevuTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblRandevuTarihi = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(300, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(400, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "RANDEVU YÖNETİM SİSTEMİ";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelMain.Controls.Add(this.txtRapor);
            this.panelMain.Controls.Add(this.lblRapor);
            this.panelMain.Controls.Add(this.btnRaporOlustur);
            this.panelMain.Controls.Add(this.btnGeri);
            this.panelMain.Controls.Add(this.btnRandevuTamamla);
            this.panelMain.Controls.Add(this.btnRandevuIptal);
            this.panelMain.Controls.Add(this.btnRandevuEkle);
            this.panelMain.Controls.Add(this.lstRandevular);
            this.panelMain.Controls.Add(this.lblRandevuListesi);
            this.panelMain.Controls.Add(this.txtNotlar);
            this.panelMain.Controls.Add(this.lblNotlar);
            this.panelMain.Controls.Add(this.cmbDiyetisyen);
            this.panelMain.Controls.Add(this.lblDiyetisyen);
            this.panelMain.Controls.Add(this.txtHastaAdi);
            this.panelMain.Controls.Add(this.lblHastaAdi);
            this.panelMain.Controls.Add(this.dtpRandevuTarihi);
            this.panelMain.Controls.Add(this.lblRandevuTarihi);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(1000, 620);
            this.panelMain.TabIndex = 1;
            // 
            // txtRapor
            // 
            this.txtRapor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.txtRapor.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtRapor.ForeColor = System.Drawing.Color.White;
            this.txtRapor.Location = new System.Drawing.Point(500, 350);
            this.txtRapor.Multiline = true;
            this.txtRapor.Name = "txtRapor";
            this.txtRapor.ReadOnly = true;
            this.txtRapor.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRapor.Size = new System.Drawing.Size(470, 230);
            this.txtRapor.TabIndex = 16;
            // 
            // lblRapor
            // 
            this.lblRapor.AutoSize = true;
            this.lblRapor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRapor.ForeColor = System.Drawing.Color.White;
            this.lblRapor.Location = new System.Drawing.Point(500, 320);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.Size = new System.Drawing.Size(70, 28);
            this.lblRapor.TabIndex = 15;
            this.lblRapor.Text = "Rapor:";
            // 
            // btnRaporOlustur
            // 
            this.btnRaporOlustur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnRaporOlustur.FlatAppearance.BorderSize = 0;
            this.btnRaporOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporOlustur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRaporOlustur.ForeColor = System.Drawing.Color.White;
            this.btnRaporOlustur.Location = new System.Drawing.Point(500, 270);
            this.btnRaporOlustur.Name = "btnRaporOlustur";
            this.btnRaporOlustur.Size = new System.Drawing.Size(200, 40);
            this.btnRaporOlustur.TabIndex = 14;
            this.btnRaporOlustur.Text = "RAPOR OLUŞTUR";
            this.btnRaporOlustur.UseVisualStyleBackColor = false;
            this.btnRaporOlustur.Click += new System.EventHandler(this.btnRaporOlustur_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(850, 550);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(120, 40);
            this.btnGeri.TabIndex = 13;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnRandevuTamamla
            // 
            this.btnRandevuTamamla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnRandevuTamamla.FlatAppearance.BorderSize = 0;
            this.btnRandevuTamamla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuTamamla.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRandevuTamamla.ForeColor = System.Drawing.Color.White;
            this.btnRandevuTamamla.Location = new System.Drawing.Point(200, 270);
            this.btnRandevuTamamla.Name = "btnRandevuTamamla";
            this.btnRandevuTamamla.Size = new System.Drawing.Size(200, 40);
            this.btnRandevuTamamla.TabIndex = 12;
            this.btnRandevuTamamla.Text = "RANDEVU TAMAMLA";
            this.btnRandevuTamamla.UseVisualStyleBackColor = false;
            this.btnRandevuTamamla.Click += new System.EventHandler(this.btnRandevuTamamla_Click);
            // 
            // btnRandevuIptal
            // 
            this.btnRandevuIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnRandevuIptal.FlatAppearance.BorderSize = 0;
            this.btnRandevuIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuIptal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRandevuIptal.ForeColor = System.Drawing.Color.White;
            this.btnRandevuIptal.Location = new System.Drawing.Point(30, 270);
            this.btnRandevuIptal.Name = "btnRandevuIptal";
            this.btnRandevuIptal.Size = new System.Drawing.Size(150, 40);
            this.btnRandevuIptal.TabIndex = 11;
            this.btnRandevuIptal.Text = "RANDEVU İPTAL";
            this.btnRandevuIptal.UseVisualStyleBackColor = false;
            this.btnRandevuIptal.Click += new System.EventHandler(this.btnRandevuIptal_Click);
            // 
            // btnRandevuEkle
            // 
            this.btnRandevuEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnRandevuEkle.FlatAppearance.BorderSize = 0;
            this.btnRandevuEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRandevuEkle.ForeColor = System.Drawing.Color.White;
            this.btnRandevuEkle.Location = new System.Drawing.Point(30, 220);
            this.btnRandevuEkle.Name = "btnRandevuEkle";
            this.btnRandevuEkle.Size = new System.Drawing.Size(150, 40);
            this.btnRandevuEkle.TabIndex = 10;
            this.btnRandevuEkle.Text = "RANDEVU EKLE";
            this.btnRandevuEkle.UseVisualStyleBackColor = false;
            this.btnRandevuEkle.Click += new System.EventHandler(this.btnRandevuEkle_Click);
            // 
            // lstRandevular
            // 
            this.lstRandevular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.lstRandevular.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstRandevular.ForeColor = System.Drawing.Color.White;
            this.lstRandevular.FormattingEnabled = true;
            this.lstRandevular.ItemHeight = 23;
            this.lstRandevular.Location = new System.Drawing.Point(30, 350);
            this.lstRandevular.Name = "lstRandevular";
            this.lstRandevular.Size = new System.Drawing.Size(450, 230);
            this.lstRandevular.TabIndex = 9;
            // 
            // lblRandevuListesi
            // 
            this.lblRandevuListesi.AutoSize = true;
            this.lblRandevuListesi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRandevuListesi.ForeColor = System.Drawing.Color.White;
            this.lblRandevuListesi.Location = new System.Drawing.Point(30, 320);
            this.lblRandevuListesi.Name = "lblRandevuListesi";
            this.lblRandevuListesi.Size = new System.Drawing.Size(160, 28);
            this.lblRandevuListesi.TabIndex = 8;
            this.lblRandevuListesi.Text = "Randevu Listesi:";
            // 
            // txtNotlar
            // 
            this.txtNotlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotlar.Location = new System.Drawing.Point(30, 170);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(450, 40);
            this.txtNotlar.TabIndex = 7;
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotlar.ForeColor = System.Drawing.Color.White;
            this.lblNotlar.Location = new System.Drawing.Point(30, 140);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(70, 28);
            this.lblNotlar.TabIndex = 6;
            this.lblNotlar.Text = "Notlar:";
            // 
            // cmbDiyetisyen
            // 
            this.cmbDiyetisyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiyetisyen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDiyetisyen.FormattingEnabled = true;
            this.cmbDiyetisyen.Items.AddRange(new object[] {
            "Dr. Ayşe Yılmaz",
            "Dr. Mehmet Demir",
            "Dr. Zeynep Kaya",
            "Dr. Ali Çelik"});
            this.cmbDiyetisyen.Location = new System.Drawing.Point(200, 100);
            this.cmbDiyetisyen.Name = "cmbDiyetisyen";
            this.cmbDiyetisyen.Size = new System.Drawing.Size(200, 31);
            this.cmbDiyetisyen.TabIndex = 5;
            // 
            // lblDiyetisyen
            // 
            this.lblDiyetisyen.AutoSize = true;
            this.lblDiyetisyen.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDiyetisyen.ForeColor = System.Drawing.Color.White;
            this.lblDiyetisyen.Location = new System.Drawing.Point(200, 70);
            this.lblDiyetisyen.Name = "lblDiyetisyen";
            this.lblDiyetisyen.Size = new System.Drawing.Size(110, 28);
            this.lblDiyetisyen.TabIndex = 4;
            this.lblDiyetisyen.Text = "Diyetisyen:";
            // 
            // txtHastaAdi
            // 
            this.txtHastaAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHastaAdi.Location = new System.Drawing.Point(30, 100);
            this.txtHastaAdi.Name = "txtHastaAdi";
            this.txtHastaAdi.Size = new System.Drawing.Size(150, 30);
            this.txtHastaAdi.TabIndex = 3;
            // 
            // lblHastaAdi
            // 
            this.lblHastaAdi.AutoSize = true;
            this.lblHastaAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHastaAdi.ForeColor = System.Drawing.Color.White;
            this.lblHastaAdi.Location = new System.Drawing.Point(30, 70);
            this.lblHastaAdi.Name = "lblHastaAdi";
            this.lblHastaAdi.Size = new System.Drawing.Size(100, 28);
            this.lblHastaAdi.TabIndex = 2;
            this.lblHastaAdi.Text = "Hasta Adı:";
            // 
            // dtpRandevuTarihi
            // 
            this.dtpRandevuTarihi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpRandevuTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRandevuTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpRandevuTarihi.Location = new System.Drawing.Point(30, 30);
            this.dtpRandevuTarihi.Name = "dtpRandevuTarihi";
            this.dtpRandevuTarihi.ShowUpDown = true;
            this.dtpRandevuTarihi.Size = new System.Drawing.Size(200, 30);
            this.dtpRandevuTarihi.TabIndex = 1;
            this.dtpRandevuTarihi.Value = DateTime.Now.AddDays(1);
            // 
            // lblRandevuTarihi
            // 
            this.lblRandevuTarihi.AutoSize = true;
            this.lblRandevuTarihi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRandevuTarihi.ForeColor = System.Drawing.Color.White;
            this.lblRandevuTarihi.Location = new System.Drawing.Point(30, 0);
            this.lblRandevuTarihi.Name = "lblRandevuTarihi";
            this.lblRandevuTarihi.Size = new System.Drawing.Size(150, 28);
            this.lblRandevuTarihi.TabIndex = 0;
            this.lblRandevuTarihi.Text = "Randevu Tarihi:";
            // 
            // RandevuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Name = "RandevuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Normal;
            this.Text = "Randevu Yönetim Sistemi";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblRandevuTarihi;
        private System.Windows.Forms.DateTimePicker dtpRandevuTarihi;
        private System.Windows.Forms.Label lblHastaAdi;
        private System.Windows.Forms.TextBox txtHastaAdi;
        private System.Windows.Forms.Label lblDiyetisyen;
        private System.Windows.Forms.ComboBox cmbDiyetisyen;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.Label lblRandevuListesi;
        private System.Windows.Forms.ListBox lstRandevular;
        private System.Windows.Forms.Button btnRandevuEkle;
        private System.Windows.Forms.Button btnRandevuIptal;
        private System.Windows.Forms.Button btnRandevuTamamla;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnRaporOlustur;
        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.TextBox txtRapor;
    }
}


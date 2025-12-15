namespace FiteWiseDiyet1
{
    partial class AlerjenlerForm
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
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnAlerjenSil = new System.Windows.Forms.Button();
            this.btnAlerjenEkle = new System.Windows.Forms.Button();
            this.lstAlerjenler = new System.Windows.Forms.ListBox();
            this.lblAlerjenListesi = new System.Windows.Forms.Label();
            this.txtAlerjenAdi = new System.Windows.Forms.TextBox();
            this.lblAlerjenAdi = new System.Windows.Forms.Label();
            this.btnAlerjenGuncelle = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.Fuchsia;
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1052, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(280, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(299, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "ALERJEN YÖNETİMİ";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelMain.Controls.Add(this.btnGeri);
            this.panelMain.Controls.Add(this.btnAlerjenSil);
            this.panelMain.Controls.Add(this.btnAlerjenGuncelle);
            this.panelMain.Controls.Add(this.btnAlerjenEkle);
            this.panelMain.Controls.Add(this.lstAlerjenler);
            this.panelMain.Controls.Add(this.lblAlerjenListesi);
            this.panelMain.Controls.Add(this.txtAlerjenAdi);
            this.panelMain.Controls.Add(this.lblAlerjenAdi);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(1052, 548);
            this.panelMain.TabIndex = 1;
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(650, 450);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(120, 40);
            this.btnGeri.TabIndex = 6;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnAlerjenSil
            // 
            this.btnAlerjenSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnAlerjenSil.FlatAppearance.BorderSize = 0;
            this.btnAlerjenSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlerjenSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAlerjenSil.ForeColor = System.Drawing.Color.White;
            this.btnAlerjenSil.Location = new System.Drawing.Point(400, 200);
            this.btnAlerjenSil.Name = "btnAlerjenSil";
            this.btnAlerjenSil.Size = new System.Drawing.Size(150, 40);
            this.btnAlerjenSil.TabIndex = 5;
            this.btnAlerjenSil.Text = "ALERJEN SİL";
            this.btnAlerjenSil.UseVisualStyleBackColor = false;
            this.btnAlerjenSil.Click += new System.EventHandler(this.btnAlerjenSil_Click);
            // 
            // btnAlerjenEkle
            // 
            this.btnAlerjenEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAlerjenEkle.FlatAppearance.BorderSize = 0;
            this.btnAlerjenEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlerjenEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAlerjenEkle.ForeColor = System.Drawing.Color.White;
            this.btnAlerjenEkle.Location = new System.Drawing.Point(400, 150);
            this.btnAlerjenEkle.Name = "btnAlerjenEkle";
            this.btnAlerjenEkle.Size = new System.Drawing.Size(150, 40);
            this.btnAlerjenEkle.TabIndex = 4;
            this.btnAlerjenEkle.Text = "ALERJEN EKLE";
            this.btnAlerjenEkle.UseVisualStyleBackColor = false;
            this.btnAlerjenEkle.Click += new System.EventHandler(this.btnAlerjenEkle_Click);
            // 
            // lstAlerjenler
            // 
            this.lstAlerjenler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.lstAlerjenler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstAlerjenler.ForeColor = System.Drawing.Color.White;
            this.lstAlerjenler.FormattingEnabled = true;
            this.lstAlerjenler.ItemHeight = 23;
            this.lstAlerjenler.Location = new System.Drawing.Point(30, 150);
            this.lstAlerjenler.Name = "lstAlerjenler";
            this.lstAlerjenler.Size = new System.Drawing.Size(350, 326);
            this.lstAlerjenler.TabIndex = 3;
            // 
            // lblAlerjenListesi
            // 
            this.lblAlerjenListesi.AutoSize = true;
            this.lblAlerjenListesi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAlerjenListesi.ForeColor = System.Drawing.Color.White;
            this.lblAlerjenListesi.Location = new System.Drawing.Point(30, 120);
            this.lblAlerjenListesi.Name = "lblAlerjenListesi";
            this.lblAlerjenListesi.Size = new System.Drawing.Size(150, 28);
            this.lblAlerjenListesi.TabIndex = 2;
            this.lblAlerjenListesi.Text = "Alerjen Listesi:";
            // 
            // txtAlerjenAdi
            // 
            this.txtAlerjenAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAlerjenAdi.Location = new System.Drawing.Point(30, 70);
            this.txtAlerjenAdi.Name = "txtAlerjenAdi";
            this.txtAlerjenAdi.Size = new System.Drawing.Size(350, 30);
            this.txtAlerjenAdi.TabIndex = 1;
            this.txtAlerjenAdi.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAlerjenAdi_KeyPress);
            // 
            // lblAlerjenAdi
            // 
            this.lblAlerjenAdi.AutoSize = true;
            this.lblAlerjenAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAlerjenAdi.ForeColor = System.Drawing.Color.White;
            this.lblAlerjenAdi.Location = new System.Drawing.Point(30, 40);
            this.lblAlerjenAdi.Name = "lblAlerjenAdi";
            this.lblAlerjenAdi.Size = new System.Drawing.Size(123, 28);
            this.lblAlerjenAdi.TabIndex = 0;
            this.lblAlerjenAdi.Text = "Alerjen Adı:";
            // 
            // btnAlerjenGuncelle
            // 
            this.btnAlerjenGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAlerjenGuncelle.FlatAppearance.BorderSize = 0;
            this.btnAlerjenGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlerjenGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAlerjenGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnAlerjenGuncelle.Location = new System.Drawing.Point(556, 150);
            this.btnAlerjenGuncelle.Name = "btnAlerjenGuncelle";
            this.btnAlerjenGuncelle.Size = new System.Drawing.Size(150, 40);
            this.btnAlerjenGuncelle.TabIndex = 4;
            this.btnAlerjenGuncelle.Text = "GÜNCELLE";
            this.btnAlerjenGuncelle.UseVisualStyleBackColor = false;
            this.btnAlerjenGuncelle.Click += new System.EventHandler(this.btnAlerjenGuncelle_Click);
            // 
            // AlerjenlerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1052, 628);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Name = "AlerjenlerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alerjen Yönetimi";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblAlerjenAdi;
        private System.Windows.Forms.TextBox txtAlerjenAdi;
        private System.Windows.Forms.Label lblAlerjenListesi;
        private System.Windows.Forms.ListBox lstAlerjenler;
        private System.Windows.Forms.Button btnAlerjenEkle;
        private System.Windows.Forms.Button btnAlerjenSil;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnAlerjenGuncelle;
    }
}


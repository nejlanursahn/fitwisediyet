namespace FiteWiseDiyet1
{
    partial class OlcumForm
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
            this.btnOlcumSil = new System.Windows.Forms.Button();
            this.btnOlcumEkle = new System.Windows.Forms.Button();
            this.lstOlcumler = new System.Windows.Forms.ListBox();
            this.lblOlcumListesi = new System.Windows.Forms.Label();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.txtKalcaCevresi = new System.Windows.Forms.TextBox();
            this.lblKalcaCevresi = new System.Windows.Forms.Label();
            this.txtBelCevresi = new System.Windows.Forms.TextBox();
            this.lblBelCevresi = new System.Windows.Forms.Label();
            this.dtpOlcumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOlcumTarihi = new System.Windows.Forms.Label();
            this.txtBoy = new System.Windows.Forms.TextBox();
            this.lblBoy = new System.Windows.Forms.Label();
            this.txtKilo = new System.Windows.Forms.TextBox();
            this.lblKilo = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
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
            this.lblBaslik.Location = new System.Drawing.Point(350, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(300, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "ÖLÇÜM KAYIT SİSTEMİ";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelMain.Controls.Add(this.txtRapor);
            this.panelMain.Controls.Add(this.lblRapor);
            this.panelMain.Controls.Add(this.btnRaporOlustur);
            this.panelMain.Controls.Add(this.btnGeri);
            this.panelMain.Controls.Add(this.btnOlcumSil);
            this.panelMain.Controls.Add(this.btnOlcumEkle);
            this.panelMain.Controls.Add(this.lstOlcumler);
            this.panelMain.Controls.Add(this.lblOlcumListesi);
            this.panelMain.Controls.Add(this.txtNotlar);
            this.panelMain.Controls.Add(this.lblNotlar);
            this.panelMain.Controls.Add(this.txtKalcaCevresi);
            this.panelMain.Controls.Add(this.lblKalcaCevresi);
            this.panelMain.Controls.Add(this.txtBelCevresi);
            this.panelMain.Controls.Add(this.lblBelCevresi);
            this.panelMain.Controls.Add(this.dtpOlcumTarihi);
            this.panelMain.Controls.Add(this.lblOlcumTarihi);
            this.panelMain.Controls.Add(this.txtBoy);
            this.panelMain.Controls.Add(this.lblBoy);
            this.panelMain.Controls.Add(this.txtKilo);
            this.panelMain.Controls.Add(this.lblKilo);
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
            this.txtRapor.TabIndex = 19;
            // 
            // lblRapor
            // 
            this.lblRapor.AutoSize = true;
            this.lblRapor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRapor.ForeColor = System.Drawing.Color.White;
            this.lblRapor.Location = new System.Drawing.Point(500, 320);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.Size = new System.Drawing.Size(70, 28);
            this.lblRapor.TabIndex = 18;
            this.lblRapor.Text = "Rapor:";
            // 
            // btnRaporOlustur
            // 
            this.btnRaporOlustur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnRaporOlustur.FlatAppearance.BorderSize = 0;
            this.btnRaporOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporOlustur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRaporOlustur.ForeColor = System.Drawing.Color.White;
            this.btnRaporOlustur.Location = new System.Drawing.Point(500, 270);
            this.btnRaporOlustur.Name = "btnRaporOlustur";
            this.btnRaporOlustur.Size = new System.Drawing.Size(200, 40);
            this.btnRaporOlustur.TabIndex = 17;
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
            this.btnGeri.TabIndex = 16;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnOlcumSil
            // 
            this.btnOlcumSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnOlcumSil.FlatAppearance.BorderSize = 0;
            this.btnOlcumSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOlcumSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOlcumSil.ForeColor = System.Drawing.Color.White;
            this.btnOlcumSil.Location = new System.Drawing.Point(30, 400);
            this.btnOlcumSil.Name = "btnOlcumSil";
            this.btnOlcumSil.Size = new System.Drawing.Size(150, 40);
            this.btnOlcumSil.TabIndex = 15;
            this.btnOlcumSil.Text = "ÖLÇÜM SİL";
            this.btnOlcumSil.UseVisualStyleBackColor = false;
            this.btnOlcumSil.Click += new System.EventHandler(this.btnOlcumSil_Click);
            // 
            // btnOlcumEkle
            // 
            this.btnOlcumEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnOlcumEkle.FlatAppearance.BorderSize = 0;
            this.btnOlcumEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOlcumEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOlcumEkle.ForeColor = System.Drawing.Color.White;
            this.btnOlcumEkle.Location = new System.Drawing.Point(30, 350);
            this.btnOlcumEkle.Name = "btnOlcumEkle";
            this.btnOlcumEkle.Size = new System.Drawing.Size(150, 40);
            this.btnOlcumEkle.TabIndex = 14;
            this.btnOlcumEkle.Text = "ÖLÇÜM EKLE";
            this.btnOlcumEkle.UseVisualStyleBackColor = false;
            this.btnOlcumEkle.Click += new System.EventHandler(this.btnOlcumEkle_Click);
            // 
            // lstOlcumler
            // 
            this.lstOlcumler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.lstOlcumler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstOlcumler.ForeColor = System.Drawing.Color.White;
            this.lstOlcumler.FormattingEnabled = true;
            this.lstOlcumler.ItemHeight = 23;
            this.lstOlcumler.Location = new System.Drawing.Point(30, 270);
            this.lstOlcumler.Name = "lstOlcumler";
            this.lstOlcumler.Size = new System.Drawing.Size(450, 210);
            this.lstOlcumler.TabIndex = 13;
            // 
            // lblOlcumListesi
            // 
            this.lblOlcumListesi.AutoSize = true;
            this.lblOlcumListesi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOlcumListesi.ForeColor = System.Drawing.Color.White;
            this.lblOlcumListesi.Location = new System.Drawing.Point(30, 240);
            this.lblOlcumListesi.Name = "lblOlcumListesi";
            this.lblOlcumListesi.Size = new System.Drawing.Size(140, 28);
            this.lblOlcumListesi.TabIndex = 12;
            this.lblOlcumListesi.Text = "Ölçüm Listesi:";
            // 
            // txtNotlar
            // 
            this.txtNotlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotlar.Location = new System.Drawing.Point(30, 200);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(450, 30);
            this.txtNotlar.TabIndex = 11;
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotlar.ForeColor = System.Drawing.Color.White;
            this.lblNotlar.Location = new System.Drawing.Point(30, 170);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(70, 28);
            this.lblNotlar.TabIndex = 10;
            this.lblNotlar.Text = "Notlar:";
            // 
            // txtKalcaCevresi
            // 
            this.txtKalcaCevresi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKalcaCevresi.Location = new System.Drawing.Point(350, 130);
            this.txtKalcaCevresi.Name = "txtKalcaCevresi";
            this.txtKalcaCevresi.Size = new System.Drawing.Size(130, 30);
            this.txtKalcaCevresi.TabIndex = 9;
            // 
            // lblKalcaCevresi
            // 
            this.lblKalcaCevresi.AutoSize = true;
            this.lblKalcaCevresi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKalcaCevresi.ForeColor = System.Drawing.Color.White;
            this.lblKalcaCevresi.Location = new System.Drawing.Point(350, 100);
            this.lblKalcaCevresi.Name = "lblKalcaCevresi";
            this.lblKalcaCevresi.Size = new System.Drawing.Size(130, 28);
            this.lblKalcaCevresi.TabIndex = 8;
            this.lblKalcaCevresi.Text = "Kalça Çevresi:";
            // 
            // txtBelCevresi
            // 
            this.txtBelCevresi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBelCevresi.Location = new System.Drawing.Point(200, 130);
            this.txtBelCevresi.Name = "txtBelCevresi";
            this.txtBelCevresi.Size = new System.Drawing.Size(130, 30);
            this.txtBelCevresi.TabIndex = 7;
            // 
            // lblBelCevresi
            // 
            this.lblBelCevresi.AutoSize = true;
            this.lblBelCevresi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBelCevresi.ForeColor = System.Drawing.Color.White;
            this.lblBelCevresi.Location = new System.Drawing.Point(200, 100);
            this.lblBelCevresi.Name = "lblBelCevresi";
            this.lblBelCevresi.Size = new System.Drawing.Size(110, 28);
            this.lblBelCevresi.TabIndex = 6;
            this.lblBelCevresi.Text = "Bel Çevresi:";
            // 
            // dtpOlcumTarihi
            // 
            this.dtpOlcumTarihi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpOlcumTarihi.Location = new System.Drawing.Point(30, 60);
            this.dtpOlcumTarihi.Name = "dtpOlcumTarihi";
            this.dtpOlcumTarihi.Size = new System.Drawing.Size(250, 30);
            this.dtpOlcumTarihi.TabIndex = 5;
            // 
            // lblOlcumTarihi
            // 
            this.lblOlcumTarihi.AutoSize = true;
            this.lblOlcumTarihi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOlcumTarihi.ForeColor = System.Drawing.Color.White;
            this.lblOlcumTarihi.Location = new System.Drawing.Point(30, 30);
            this.lblOlcumTarihi.Name = "lblOlcumTarihi";
            this.lblOlcumTarihi.Size = new System.Drawing.Size(120, 28);
            this.lblOlcumTarihi.TabIndex = 4;
            this.lblOlcumTarihi.Text = "Ölçüm Tarihi:";
            // 
            // txtBoy
            // 
            this.txtBoy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBoy.Location = new System.Drawing.Point(350, 60);
            this.txtBoy.Name = "txtBoy";
            this.txtBoy.Size = new System.Drawing.Size(130, 30);
            this.txtBoy.TabIndex = 3;
            this.txtBoy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBoy_KeyPress);
            // 
            // lblBoy
            // 
            this.lblBoy.AutoSize = true;
            this.lblBoy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBoy.ForeColor = System.Drawing.Color.White;
            this.lblBoy.Location = new System.Drawing.Point(350, 30);
            this.lblBoy.Name = "lblBoy";
            this.lblBoy.Size = new System.Drawing.Size(50, 28);
            this.lblBoy.TabIndex = 2;
            this.lblBoy.Text = "Boy:";
            // 
            // txtKilo
            // 
            this.txtKilo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKilo.Location = new System.Drawing.Point(200, 60);
            this.txtKilo.Name = "txtKilo";
            this.txtKilo.Size = new System.Drawing.Size(130, 30);
            this.txtKilo.TabIndex = 1;
            this.txtKilo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKilo_KeyPress);
            // 
            // lblKilo
            // 
            this.lblKilo.AutoSize = true;
            this.lblKilo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKilo.ForeColor = System.Drawing.Color.White;
            this.lblKilo.Location = new System.Drawing.Point(200, 30);
            this.lblKilo.Name = "lblKilo";
            this.lblKilo.Size = new System.Drawing.Size(50, 28);
            this.lblKilo.TabIndex = 0;
            this.lblKilo.Text = "Kilo:";
            // 
            // OlcumForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Name = "OlcumForm";
            this.Text = "Ölçüm Kayıt Sistemi";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblKilo;
        private System.Windows.Forms.TextBox txtKilo;
        private System.Windows.Forms.Label lblBoy;
        private System.Windows.Forms.TextBox txtBoy;
        private System.Windows.Forms.Label lblOlcumTarihi;
        private System.Windows.Forms.DateTimePicker dtpOlcumTarihi;
        private System.Windows.Forms.Label lblBelCevresi;
        private System.Windows.Forms.TextBox txtBelCevresi;
        private System.Windows.Forms.Label lblKalcaCevresi;
        private System.Windows.Forms.TextBox txtKalcaCevresi;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.Label lblOlcumListesi;
        private System.Windows.Forms.ListBox lstOlcumler;
        private System.Windows.Forms.Button btnOlcumEkle;
        private System.Windows.Forms.Button btnOlcumSil;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnRaporOlustur;
        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.TextBox txtRapor;
    }
}


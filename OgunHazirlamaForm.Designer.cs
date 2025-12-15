namespace FiteWiseDiyet1
{
    partial class OgunHazirlamaForm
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
            this.btnOgunSil = new System.Windows.Forms.Button();
            this.btnOgunEkle = new System.Windows.Forms.Button();
            this.lstOgunler = new System.Windows.Forms.ListBox();
            this.lblOgunListesi = new System.Windows.Forms.Label();
            this.txtOgunNotlari = new System.Windows.Forms.TextBox();
            this.lblOgunNotlari = new System.Windows.Forms.Label();
            this.txtPorsiyon = new System.Windows.Forms.TextBox();
            this.lblPorsiyon = new System.Windows.Forms.Label();
            this.txtKalori = new System.Windows.Forms.TextBox();
            this.lblKalori = new System.Windows.Forms.Label();
            this.txtYemekAdi = new System.Windows.Forms.TextBox();
            this.lblYemekAdi = new System.Windows.Forms.Label();
            this.cmbOgunTipi = new System.Windows.Forms.ComboBox();
            this.lblOgunTipi = new System.Windows.Forms.Label();
            this.lblPlanAciklama = new System.Windows.Forms.Label();
            this.cmbDiyetPlani = new System.Windows.Forms.ComboBox();
            this.lblDiyetPlani = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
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
            this.lblBaslik.Text = "ÖĞÜN HAZIRLAMA";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelMain.Controls.Add(this.btnGeri);
            this.panelMain.Controls.Add(this.btnOgunSil);
            this.panelMain.Controls.Add(this.btnOgunEkle);
            this.panelMain.Controls.Add(this.lstOgunler);
            this.panelMain.Controls.Add(this.lblOgunListesi);
            this.panelMain.Controls.Add(this.txtOgunNotlari);
            this.panelMain.Controls.Add(this.lblOgunNotlari);
            this.panelMain.Controls.Add(this.txtPorsiyon);
            this.panelMain.Controls.Add(this.lblPorsiyon);
            this.panelMain.Controls.Add(this.txtKalori);
            this.panelMain.Controls.Add(this.lblKalori);
            this.panelMain.Controls.Add(this.txtYemekAdi);
            this.panelMain.Controls.Add(this.lblYemekAdi);
            this.panelMain.Controls.Add(this.cmbOgunTipi);
            this.panelMain.Controls.Add(this.lblOgunTipi);
            this.panelMain.Controls.Add(this.lblPlanAciklama);
            this.panelMain.Controls.Add(this.cmbDiyetPlani);
            this.panelMain.Controls.Add(this.lblDiyetPlani);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(1000, 620);
            this.panelMain.TabIndex = 1;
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
            this.btnGeri.TabIndex = 17;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnOgunSil
            // 
            this.btnOgunSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnOgunSil.FlatAppearance.BorderSize = 0;
            this.btnOgunSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOgunSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOgunSil.ForeColor = System.Drawing.Color.White;
            this.btnOgunSil.Location = new System.Drawing.Point(500, 400);
            this.btnOgunSil.Name = "btnOgunSil";
            this.btnOgunSil.Size = new System.Drawing.Size(150, 40);
            this.btnOgunSil.TabIndex = 16;
            this.btnOgunSil.Text = "ÖĞÜN SİL";
            this.btnOgunSil.UseVisualStyleBackColor = false;
            this.btnOgunSil.Click += new System.EventHandler(this.btnOgunSil_Click);
            // 
            // btnOgunEkle
            // 
            this.btnOgunEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnOgunEkle.FlatAppearance.BorderSize = 0;
            this.btnOgunEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOgunEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOgunEkle.ForeColor = System.Drawing.Color.White;
            this.btnOgunEkle.Location = new System.Drawing.Point(500, 350);
            this.btnOgunEkle.Name = "btnOgunEkle";
            this.btnOgunEkle.Size = new System.Drawing.Size(150, 40);
            this.btnOgunEkle.TabIndex = 15;
            this.btnOgunEkle.Text = "ÖĞÜN EKLE";
            this.btnOgunEkle.UseVisualStyleBackColor = false;
            this.btnOgunEkle.Click += new System.EventHandler(this.btnOgunEkle_Click);
            // 
            // lstOgunler
            // 
            this.lstOgunler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(63)))));
            this.lstOgunler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstOgunler.ForeColor = System.Drawing.Color.White;
            this.lstOgunler.FormattingEnabled = true;
            this.lstOgunler.ItemHeight = 23;
            this.lstOgunler.Location = new System.Drawing.Point(30, 350);
            this.lstOgunler.Name = "lstOgunler";
            this.lstOgunler.Size = new System.Drawing.Size(450, 240);
            this.lstOgunler.TabIndex = 14;
            // 
            // lblOgunListesi
            // 
            this.lblOgunListesi.AutoSize = true;
            this.lblOgunListesi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOgunListesi.ForeColor = System.Drawing.Color.White;
            this.lblOgunListesi.Location = new System.Drawing.Point(30, 320);
            this.lblOgunListesi.Name = "lblOgunListesi";
            this.lblOgunListesi.Size = new System.Drawing.Size(130, 28);
            this.lblOgunListesi.TabIndex = 13;
            this.lblOgunListesi.Text = "Öğün Listesi:";
            // 
            // txtOgunNotlari
            // 
            this.txtOgunNotlari.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOgunNotlari.Location = new System.Drawing.Point(30, 270);
            this.txtOgunNotlari.Multiline = true;
            this.txtOgunNotlari.Name = "txtOgunNotlari";
            this.txtOgunNotlari.Size = new System.Drawing.Size(620, 40);
            this.txtOgunNotlari.TabIndex = 12;
            // 
            // lblOgunNotlari
            // 
            this.lblOgunNotlari.AutoSize = true;
            this.lblOgunNotlari.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOgunNotlari.ForeColor = System.Drawing.Color.White;
            this.lblOgunNotlari.Location = new System.Drawing.Point(30, 240);
            this.lblOgunNotlari.Name = "lblOgunNotlari";
            this.lblOgunNotlari.Size = new System.Drawing.Size(70, 28);
            this.lblOgunNotlari.TabIndex = 11;
            this.lblOgunNotlari.Text = "Notlar:";
            // 
            // txtPorsiyon
            // 
            this.txtPorsiyon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPorsiyon.Location = new System.Drawing.Point(500, 200);
            this.txtPorsiyon.Name = "txtPorsiyon";
            this.txtPorsiyon.Size = new System.Drawing.Size(150, 30);
            this.txtPorsiyon.TabIndex = 10;
            // 
            // lblPorsiyon
            // 
            this.lblPorsiyon.AutoSize = true;
            this.lblPorsiyon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPorsiyon.ForeColor = System.Drawing.Color.White;
            this.lblPorsiyon.Location = new System.Drawing.Point(500, 170);
            this.lblPorsiyon.Name = "lblPorsiyon";
            this.lblPorsiyon.Size = new System.Drawing.Size(90, 28);
            this.lblPorsiyon.TabIndex = 9;
            this.lblPorsiyon.Text = "Porsiyon:";
            // 
            // txtKalori
            // 
            this.txtKalori.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKalori.Location = new System.Drawing.Point(350, 200);
            this.txtKalori.Name = "txtKalori";
            this.txtKalori.Size = new System.Drawing.Size(130, 30);
            this.txtKalori.TabIndex = 8;
            this.txtKalori.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKalori_KeyPress);
            // 
            // lblKalori
            // 
            this.lblKalori.AutoSize = true;
            this.lblKalori.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKalori.ForeColor = System.Drawing.Color.White;
            this.lblKalori.Location = new System.Drawing.Point(350, 170);
            this.lblKalori.Name = "lblKalori";
            this.lblKalori.Size = new System.Drawing.Size(70, 28);
            this.lblKalori.TabIndex = 7;
            this.lblKalori.Text = "Kalori:";
            // 
            // txtYemekAdi
            // 
            this.txtYemekAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtYemekAdi.Location = new System.Drawing.Point(30, 200);
            this.txtYemekAdi.Name = "txtYemekAdi";
            this.txtYemekAdi.Size = new System.Drawing.Size(300, 30);
            this.txtYemekAdi.TabIndex = 6;
            // 
            // lblYemekAdi
            // 
            this.lblYemekAdi.AutoSize = true;
            this.lblYemekAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblYemekAdi.ForeColor = System.Drawing.Color.White;
            this.lblYemekAdi.Location = new System.Drawing.Point(30, 170);
            this.lblYemekAdi.Name = "lblYemekAdi";
            this.lblYemekAdi.Size = new System.Drawing.Size(110, 28);
            this.lblYemekAdi.TabIndex = 5;
            this.lblYemekAdi.Text = "Yemek Adı:";
            // 
            // cmbOgunTipi
            // 
            this.cmbOgunTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgunTipi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOgunTipi.FormattingEnabled = true;
            this.cmbOgunTipi.Items.AddRange(new object[] {
            "Kahvaltı",
            "Öğle Yemeği",
            "Akşam Yemeği",
            "Ara Öğün 1",
            "Ara Öğün 2"});
            this.cmbOgunTipi.Location = new System.Drawing.Point(30, 130);
            this.cmbOgunTipi.Name = "cmbOgunTipi";
            this.cmbOgunTipi.Size = new System.Drawing.Size(200, 31);
            this.cmbOgunTipi.TabIndex = 4;
            // 
            // lblOgunTipi
            // 
            this.lblOgunTipi.AutoSize = true;
            this.lblOgunTipi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOgunTipi.ForeColor = System.Drawing.Color.White;
            this.lblOgunTipi.Location = new System.Drawing.Point(30, 100);
            this.lblOgunTipi.Name = "lblOgunTipi";
            this.lblOgunTipi.Size = new System.Drawing.Size(100, 28);
            this.lblOgunTipi.TabIndex = 3;
            this.lblOgunTipi.Text = "Öğün Tipi:";
            // 
            // lblPlanAciklama
            // 
            this.lblPlanAciklama.AutoSize = true;
            this.lblPlanAciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPlanAciklama.ForeColor = System.Drawing.Color.LightGray;
            this.lblPlanAciklama.Location = new System.Drawing.Point(250, 60);
            this.lblPlanAciklama.Name = "lblPlanAciklama";
            this.lblPlanAciklama.Size = new System.Drawing.Size(0, 23);
            this.lblPlanAciklama.TabIndex = 2;
            // 
            // cmbDiyetPlani
            // 
            this.cmbDiyetPlani.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiyetPlani.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDiyetPlani.FormattingEnabled = true;
            this.cmbDiyetPlani.Location = new System.Drawing.Point(30, 60);
            this.cmbDiyetPlani.Name = "cmbDiyetPlani";
            this.cmbDiyetPlani.Size = new System.Drawing.Size(200, 31);
            this.cmbDiyetPlani.TabIndex = 1;
            this.cmbDiyetPlani.SelectedIndexChanged += new System.EventHandler(this.cmbDiyetPlani_SelectedIndexChanged);
            // 
            // lblDiyetPlani
            // 
            this.lblDiyetPlani.AutoSize = true;
            this.lblDiyetPlani.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDiyetPlani.ForeColor = System.Drawing.Color.White;
            this.lblDiyetPlani.Location = new System.Drawing.Point(30, 30);
            this.lblDiyetPlani.Name = "lblDiyetPlani";
            this.lblDiyetPlani.Size = new System.Drawing.Size(120, 28);
            this.lblDiyetPlani.TabIndex = 0;
            this.lblDiyetPlani.Text = "Diyet Planı:";
            // 
            // OgunHazirlamaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Name = "OgunHazirlamaForm";
            this.Text = "Öğün Hazırlama";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblDiyetPlani;
        private System.Windows.Forms.ComboBox cmbDiyetPlani;
        private System.Windows.Forms.Label lblPlanAciklama;
        private System.Windows.Forms.Label lblOgunTipi;
        private System.Windows.Forms.ComboBox cmbOgunTipi;
        private System.Windows.Forms.Label lblYemekAdi;
        private System.Windows.Forms.TextBox txtYemekAdi;
        private System.Windows.Forms.Label lblKalori;
        private System.Windows.Forms.TextBox txtKalori;
        private System.Windows.Forms.Label lblPorsiyon;
        private System.Windows.Forms.TextBox txtPorsiyon;
        private System.Windows.Forms.Label lblOgunNotlari;
        private System.Windows.Forms.TextBox txtOgunNotlari;
        private System.Windows.Forms.Label lblOgunListesi;
        private System.Windows.Forms.ListBox lstOgunler;
        private System.Windows.Forms.Button btnOgunEkle;
        private System.Windows.Forms.Button btnOgunSil;
        private System.Windows.Forms.Button btnGeri;
    }
}


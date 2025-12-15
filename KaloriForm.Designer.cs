using System.ComponentModel;

namespace FiteWiseDiyet1
{
    partial class KaloriForm
    {
        private System.ComponentModel.IContainer components = null;

        public KaloriForm(IContainer components)
        {
            this.components = components;
        }

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelButtons;

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.ListBox lstBesinler;
        private System.Windows.Forms.Label lblSecilenBesinler;
        private System.Windows.Forms.ListBox lstSecilenBesinler;
        private System.Windows.Forms.Label lblMiktar;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Button btnBesinEkle;
        private System.Windows.Forms.Button btnBesinSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnKapat;

        private System.Windows.Forms.Label lblToplamKalori;
        private System.Windows.Forms.Label lblToplamProtein;
        private System.Windows.Forms.Label lblToplamKarbonhidrat;
        private System.Windows.Forms.Label lblToplamYag;
        private System.Windows.Forms.Label lblToplamLif;

        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lstBesinler = new System.Windows.Forms.ListBox();
            this.lblSecilenBesinler = new System.Windows.Forms.Label();
            this.lstSecilenBesinler = new System.Windows.Forms.ListBox();
            this.lblMiktar = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.lblToplamKalori = new System.Windows.Forms.Label();
            this.lblToplamProtein = new System.Windows.Forms.Label();
            this.lblToplamKarbonhidrat = new System.Windows.Forms.Label();
            this.lblToplamYag = new System.Windows.Forms.Label();
            this.lblToplamLif = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnBesinEkle = new System.Windows.Forms.Button();
            this.btnBesinSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnGeri = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelButtons);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1038, 592);
            this.panelMain.TabIndex = 0;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelContent.Controls.Add(this.lstBesinler);
            this.panelContent.Controls.Add(this.lblSecilenBesinler);
            this.panelContent.Controls.Add(this.lstSecilenBesinler);
            this.panelContent.Controls.Add(this.lblMiktar);
            this.panelContent.Controls.Add(this.txtMiktar);
            this.panelContent.Controls.Add(this.lblToplamKalori);
            this.panelContent.Controls.Add(this.lblToplamProtein);
            this.panelContent.Controls.Add(this.lblToplamKarbonhidrat);
            this.panelContent.Controls.Add(this.lblToplamYag);
            this.panelContent.Controls.Add(this.lblToplamLif);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(1038, 444);
            this.panelContent.TabIndex = 0;
            this.panelContent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContent_Paint);
            // 
            // lstBesinler
            // 
            this.lstBesinler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstBesinler.ItemHeight = 23;
            this.lstBesinler.Items.AddRange(new object[] {
            "Elma",
            "Muz",
            "Yumurta",
            "Tavuk Göğsü",
            "Yoğurt",
            "Pirinç",
            "Zeytinyağı",
            "Ceviz"});
            this.lstBesinler.Location = new System.Drawing.Point(30, 40);
            this.lstBesinler.Name = "lstBesinler";
            this.lstBesinler.Size = new System.Drawing.Size(180, 188);
            this.lstBesinler.TabIndex = 0;
            // 
            // lblSecilenBesinler
            // 
            this.lblSecilenBesinler.Location = new System.Drawing.Point(250, 20);
            this.lblSecilenBesinler.Name = "lblSecilenBesinler";
            this.lblSecilenBesinler.Size = new System.Drawing.Size(100, 23);
            this.lblSecilenBesinler.TabIndex = 1;
            this.lblSecilenBesinler.Text = "Seçilen Besinler:";
            // 
            // lstSecilenBesinler
            // 
            this.lstSecilenBesinler.ItemHeight = 16;
            this.lstSecilenBesinler.Location = new System.Drawing.Point(250, 40);
            this.lstSecilenBesinler.Name = "lstSecilenBesinler";
            this.lstSecilenBesinler.Size = new System.Drawing.Size(220, 196);
            this.lstSecilenBesinler.TabIndex = 2;
            // 
            // lblMiktar
            // 
            this.lblMiktar.Location = new System.Drawing.Point(30, 250);
            this.lblMiktar.Name = "lblMiktar";
            this.lblMiktar.Size = new System.Drawing.Size(100, 23);
            this.lblMiktar.TabIndex = 3;
            this.lblMiktar.Text = "Miktar (gram):";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Location = new System.Drawing.Point(130, 250);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(80, 22);
            this.txtMiktar.TabIndex = 4;
            // 
            // lblToplamKalori
            // 
            this.lblToplamKalori.Location = new System.Drawing.Point(27, 317);
            this.lblToplamKalori.Name = "lblToplamKalori";
            this.lblToplamKalori.Size = new System.Drawing.Size(208, 23);
            this.lblToplamKalori.TabIndex = 5;
            this.lblToplamKalori.Text = "Toplam Kalori: 0 kcal";
            // 
            // lblToplamProtein
            // 
            this.lblToplamProtein.Location = new System.Drawing.Point(27, 409);
            this.lblToplamProtein.Name = "lblToplamProtein";
            this.lblToplamProtein.Size = new System.Drawing.Size(183, 23);
            this.lblToplamProtein.TabIndex = 6;
            this.lblToplamProtein.Text = "Toplam Protein: 0 g";
            // 
            // lblToplamKarbonhidrat
            // 
            this.lblToplamKarbonhidrat.Location = new System.Drawing.Point(27, 386);
            this.lblToplamKarbonhidrat.Name = "lblToplamKarbonhidrat";
            this.lblToplamKarbonhidrat.Size = new System.Drawing.Size(183, 23);
            this.lblToplamKarbonhidrat.TabIndex = 7;
            this.lblToplamKarbonhidrat.Text = "Toplam Karbonhidrat: 0 g";
            // 
            // lblToplamYag
            // 
            this.lblToplamYag.Location = new System.Drawing.Point(27, 340);
            this.lblToplamYag.Name = "lblToplamYag";
            this.lblToplamYag.Size = new System.Drawing.Size(208, 23);
            this.lblToplamYag.TabIndex = 8;
            this.lblToplamYag.Text = "Toplam Yağ: 0 g";
            // 
            // lblToplamLif
            // 
            this.lblToplamLif.Location = new System.Drawing.Point(27, 363);
            this.lblToplamLif.Name = "lblToplamLif";
            this.lblToplamLif.Size = new System.Drawing.Size(183, 23);
            this.lblToplamLif.TabIndex = 9;
            this.lblToplamLif.Text = "Toplam Lif: 0 g";
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelButtons.Controls.Add(this.btnGeri);
            this.panelButtons.Controls.Add(this.btnBesinEkle);
            this.panelButtons.Controls.Add(this.btnBesinSil);
            this.panelButtons.Controls.Add(this.btnTemizle);
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 504);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(1038, 88);
            this.panelButtons.TabIndex = 1;
            // 
            // btnBesinEkle
            // 
            this.btnBesinEkle.BackColor = System.Drawing.Color.White;
            this.btnBesinEkle.Location = new System.Drawing.Point(30, 10);
            this.btnBesinEkle.Name = "btnBesinEkle";
            this.btnBesinEkle.Size = new System.Drawing.Size(75, 23);
            this.btnBesinEkle.TabIndex = 0;
            this.btnBesinEkle.Text = "Ekle";
            this.btnBesinEkle.UseVisualStyleBackColor = false;
            // 
            // btnBesinSil
            // 
            this.btnBesinSil.BackColor = System.Drawing.Color.White;
            this.btnBesinSil.Location = new System.Drawing.Point(110, 10);
            this.btnBesinSil.Name = "btnBesinSil";
            this.btnBesinSil.Size = new System.Drawing.Size(75, 23);
            this.btnBesinSil.TabIndex = 1;
            this.btnBesinSil.Text = "Sil";
            this.btnBesinSil.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(190, 10);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(75, 23);
            this.btnTemizle.TabIndex = 2;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(270, 10);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(75, 23);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1038, 60);
            this.panelHeader.TabIndex = 2;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1038, 60);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kalori Hesaplama";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(849, 19);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(120, 40);
            this.btnGeri.TabIndex = 7;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            // 
            // KaloriForm
            // 
            this.ClientSize = new System.Drawing.Size(1038, 592);
            this.Controls.Add(this.panelMain);
            this.Name = "KaloriForm";
            this.Text = "Kalori Hesaplama";
            this.panelMain.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnGeri;
    }
}

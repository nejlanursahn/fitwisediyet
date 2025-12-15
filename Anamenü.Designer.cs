using System;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    partial class Anamenü
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnKaloriHesaplayici = new System.Windows.Forms.Button();
            this.btnDiyetPlani = new System.Windows.Forms.Button();
            this.btnOgunHazirlama = new System.Windows.Forms.Button();
            this.btnRandevuForm = new System.Windows.Forms.Button();
            this.btnOlcum = new System.Windows.Forms.Button();
            this.btnHastaGiris = new System.Windows.Forms.Button();
            this.btnHastaKayit = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblYetkiSeviyesi = new System.Windows.Forms.Label();
            this.lblKullaniciBilgi = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panelFooter.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.panelFooter.Controls.Add(this.btnCikis);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 776);
            this.panelFooter.Margin = new System.Windows.Forms.Padding(4);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1463, 62);
            this.panelFooter.TabIndex = 2;
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(1200, 12);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(4);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(107, 37);
            this.btnCikis.TabIndex = 0;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.UseVisualStyleBackColor = false;
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.button2);
            this.panelMenu.Controls.Add(this.button1);
            this.panelMenu.Controls.Add(this.btnKaloriHesaplayici);
            this.panelMenu.Controls.Add(this.btnDiyetPlani);
            this.panelMenu.Controls.Add(this.btnOgunHazirlama);
            this.panelMenu.Controls.Add(this.btnRandevuForm);
            this.panelMenu.Controls.Add(this.btnOlcum);
            this.panelMenu.Controls.Add(this.btnHastaGiris);
            this.panelMenu.Controls.Add(this.btnHastaKayit);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenu.Location = new System.Drawing.Point(0, 123);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(4);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Padding = new System.Windows.Forms.Padding(67, 62, 67, 62);
            this.panelMenu.Size = new System.Drawing.Size(1463, 715);
            this.panelMenu.TabIndex = 1;
            this.panelMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMenu_Paint);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DarkCyan;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(933, 62);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(267, 98);
            this.button2.TabIndex = 10;
            this.button2.Text = "FİZİKSEL AKTİVİTELER";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Fuchsia;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(600, 62);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(267, 98);
            this.button1.TabIndex = 9;
            this.button1.Text = "ALERJENLER";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnKaloriHesaplayici
            // 
            this.btnKaloriHesaplayici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnKaloriHesaplayici.FlatAppearance.BorderSize = 0;
            this.btnKaloriHesaplayici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaloriHesaplayici.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaloriHesaplayici.ForeColor = System.Drawing.Color.White;
            this.btnKaloriHesaplayici.Location = new System.Drawing.Point(933, 431);
            this.btnKaloriHesaplayici.Margin = new System.Windows.Forms.Padding(4);
            this.btnKaloriHesaplayici.Name = "btnKaloriHesaplayici";
            this.btnKaloriHesaplayici.Size = new System.Drawing.Size(267, 98);
            this.btnKaloriHesaplayici.TabIndex = 6;
            this.btnKaloriHesaplayici.Text = "KALORİ VE BESİN DEĞERİ HESAPLAYICI";
            this.btnKaloriHesaplayici.UseVisualStyleBackColor = false;
            this.btnKaloriHesaplayici.Click += new System.EventHandler(this.btnKaloriHesaplayici_Click);
            // 
            // btnDiyetPlani
            // 
            this.btnDiyetPlani.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnDiyetPlani.FlatAppearance.BorderSize = 0;
            this.btnDiyetPlani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiyetPlani.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDiyetPlani.ForeColor = System.Drawing.Color.White;
            this.btnDiyetPlani.Location = new System.Drawing.Point(591, 431);
            this.btnDiyetPlani.Margin = new System.Windows.Forms.Padding(4);
            this.btnDiyetPlani.Name = "btnDiyetPlani";
            this.btnDiyetPlani.Size = new System.Drawing.Size(267, 88);
            this.btnDiyetPlani.TabIndex = 5;
            this.btnDiyetPlani.Text = "DİYET PLANI BELİRLEME";
            this.btnDiyetPlani.UseVisualStyleBackColor = false;
            this.btnDiyetPlani.Click += new System.EventHandler(this.btnDiyetPlani_Click);
            // 
            // btnOgunHazirlama
            // 
            this.btnOgunHazirlama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnOgunHazirlama.FlatAppearance.BorderSize = 0;
            this.btnOgunHazirlama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOgunHazirlama.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOgunHazirlama.ForeColor = System.Drawing.Color.White;
            this.btnOgunHazirlama.Location = new System.Drawing.Point(267, 431);
            this.btnOgunHazirlama.Margin = new System.Windows.Forms.Padding(4);
            this.btnOgunHazirlama.Name = "btnOgunHazirlama";
            this.btnOgunHazirlama.Size = new System.Drawing.Size(267, 98);
            this.btnOgunHazirlama.TabIndex = 4;
            this.btnOgunHazirlama.Text = "ÖĞÜN HAZIRLAMA";
            this.btnOgunHazirlama.UseVisualStyleBackColor = false;
            this.btnOgunHazirlama.Click += new System.EventHandler(this.btnOgunHazirlama_Click);
            // 
            // btnRandevuForm
            // 
            this.btnRandevuForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnRandevuForm.FlatAppearance.BorderSize = 0;
            this.btnRandevuForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuForm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRandevuForm.ForeColor = System.Drawing.Color.White;
            this.btnRandevuForm.Location = new System.Drawing.Point(933, 246);
            this.btnRandevuForm.Margin = new System.Windows.Forms.Padding(4);
            this.btnRandevuForm.Name = "btnRandevuForm";
            this.btnRandevuForm.Size = new System.Drawing.Size(267, 98);
            this.btnRandevuForm.TabIndex = 3;
            this.btnRandevuForm.Text = "RANDEVU SİSTEMİ";
            this.btnRandevuForm.UseVisualStyleBackColor = false;
            this.btnRandevuForm.Click += new System.EventHandler(this.btnRandevuForm_Click);
            // 
            // btnOlcum
            // 
            this.btnOlcum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnOlcum.FlatAppearance.BorderSize = 0;
            this.btnOlcum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOlcum.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOlcum.ForeColor = System.Drawing.Color.White;
            this.btnOlcum.Location = new System.Drawing.Point(600, 246);
            this.btnOlcum.Margin = new System.Windows.Forms.Padding(4);
            this.btnOlcum.Name = "btnOlcum";
            this.btnOlcum.Size = new System.Drawing.Size(267, 98);
            this.btnOlcum.TabIndex = 2;
            this.btnOlcum.Text = "ÖLÇÜM KAYIT";
            this.btnOlcum.UseVisualStyleBackColor = false;
            this.btnOlcum.Click += new System.EventHandler(this.btnOlcum_Click);
            // 
            // btnHastaGiris
            // 
            this.btnHastaGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.btnHastaGiris.FlatAppearance.BorderSize = 0;
            this.btnHastaGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHastaGiris.ForeColor = System.Drawing.Color.White;
            this.btnHastaGiris.Location = new System.Drawing.Point(267, 246);
            this.btnHastaGiris.Margin = new System.Windows.Forms.Padding(4);
            this.btnHastaGiris.Name = "btnHastaGiris";
            this.btnHastaGiris.Size = new System.Drawing.Size(267, 98);
            this.btnHastaGiris.TabIndex = 1;
            this.btnHastaGiris.Text = "HASTA GİRİŞ";
            this.btnHastaGiris.UseVisualStyleBackColor = false;
            this.btnHastaGiris.Click += new System.EventHandler(this.btnHastaGiris_Click);
            // 
            // btnHastaKayit
            // 
            this.btnHastaKayit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnHastaKayit.FlatAppearance.BorderSize = 0;
            this.btnHastaKayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaKayit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHastaKayit.ForeColor = System.Drawing.Color.White;
            this.btnHastaKayit.Location = new System.Drawing.Point(267, 62);
            this.btnHastaKayit.Margin = new System.Windows.Forms.Padding(4);
            this.btnHastaKayit.Name = "btnHastaKayit";
            this.btnHastaKayit.Size = new System.Drawing.Size(267, 98);
            this.btnHastaKayit.TabIndex = 0;
            this.btnHastaKayit.Text = "HASTA KAYIT";
            this.btnHastaKayit.UseVisualStyleBackColor = false;
            this.btnHastaKayit.Click += new System.EventHandler(this.btnHastaKayit_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panelMain.Controls.Add(this.panelFooter);
            this.panelMain.Controls.Add(this.panelMenu);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1463, 838);
            this.panelMain.TabIndex = 1;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panelHeader.Controls.Add(this.lblYetkiSeviyesi);
            this.panelHeader.Controls.Add(this.lblKullaniciBilgi);
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1463, 123);
            this.panelHeader.TabIndex = 0;
            // 
            // lblYetkiSeviyesi
            // 
            this.lblYetkiSeviyesi.AutoSize = true;
            this.lblYetkiSeviyesi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYetkiSeviyesi.ForeColor = System.Drawing.Color.White;
            this.lblYetkiSeviyesi.Location = new System.Drawing.Point(27, 74);
            this.lblYetkiSeviyesi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblYetkiSeviyesi.Name = "lblYetkiSeviyesi";
            this.lblYetkiSeviyesi.Size = new System.Drawing.Size(117, 23);
            this.lblYetkiSeviyesi.TabIndex = 2;
            this.lblYetkiSeviyesi.Text = "Yetki: Kullanıcı";
            // 
            // lblKullaniciBilgi
            // 
            this.lblKullaniciBilgi.AutoSize = true;
            this.lblKullaniciBilgi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciBilgi.ForeColor = System.Drawing.Color.White;
            this.lblKullaniciBilgi.Location = new System.Drawing.Point(27, 37);
            this.lblKullaniciBilgi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            this.lblKullaniciBilgi.Size = new System.Drawing.Size(129, 28);
            this.lblKullaniciBilgi.TabIndex = 1;
            this.lblKullaniciBilgi.Text = "Hoş geldiniz";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(533, 37);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(295, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "FitWise Diyet Klinik";
            // 
            // Anamenü
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1463, 838);
            this.Controls.Add(this.panelMain);
            this.Name = "Anamenü";
            this.Text = "Anamenü";
            this.panelFooter.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }
  
        #endregion

        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnKaloriHesaplayici;
        private System.Windows.Forms.Button btnDiyetPlani;
        private System.Windows.Forms.Button btnOgunHazirlama;
        private System.Windows.Forms.Button btnRandevuForm;
        private System.Windows.Forms.Button btnOlcum;
        private System.Windows.Forms.Button btnHastaGiris;
        private System.Windows.Forms.Button btnHastaKayit;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblYetkiSeviyesi;
        private System.Windows.Forms.Label lblKullaniciBilgi;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
    }
}
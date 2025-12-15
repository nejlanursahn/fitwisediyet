using System.Drawing;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    partial class HastaGiris
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTc = new System.Windows.Forms.Label();
            this.btnRandevuIptal = new System.Windows.Forms.Button();
            this.btnGiris = new System.Windows.Forms.Button();
            this.lblHastaAdi = new System.Windows.Forms.Label();
            this.txtTcGiris = new System.Windows.Forms.TextBox();
            this.dataGridRandevular = new System.Windows.Forms.DataGridView();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRandevular)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTc
            // 
            this.lblTc.AutoSize = true;
            this.lblTc.ForeColor = System.Drawing.Color.White;
            this.lblTc.Location = new System.Drawing.Point(55, 124);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(87, 16);
            this.lblTc.TabIndex = 0;
            this.lblTc.Text = "TC Kimlik No:";
            // 
            // btnRandevuIptal
            // 
            this.btnRandevuIptal.Location = new System.Drawing.Point(394, 475);
            this.btnRandevuIptal.Name = "btnRandevuIptal";
            this.btnRandevuIptal.Size = new System.Drawing.Size(155, 30);
            this.btnRandevuIptal.TabIndex = 3;
            this.btnRandevuIptal.Text = "Randevuyu İptal Et";
            this.btnRandevuIptal.UseVisualStyleBackColor = true;
            this.btnRandevuIptal.Click += new System.EventHandler(this.btnRandevuIptal_Click);
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.LightGreen;
            this.btnGiris.Location = new System.Drawing.Point(416, 121);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(100, 26);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Giriş";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // lblHastaAdi
            // 
            this.lblHastaAdi.AutoSize = true;
            this.lblHastaAdi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHastaAdi.ForeColor = System.Drawing.Color.White;
            this.lblHastaAdi.Location = new System.Drawing.Point(54, 80);
            this.lblHastaAdi.Name = "lblHastaAdi";
            this.lblHastaAdi.Size = new System.Drawing.Size(72, 23);
            this.lblHastaAdi.TabIndex = 4;
            this.lblHastaAdi.Text = "Hasta: -";
            // 
            // txtTcGiris
            // 
            this.txtTcGiris.Location = new System.Drawing.Point(148, 121);
            this.txtTcGiris.Name = "txtTcGiris";
            this.txtTcGiris.Size = new System.Drawing.Size(200, 22);
            this.txtTcGiris.TabIndex = 1;
            // 
            // dataGridRandevular
            // 
            this.dataGridRandevular.AllowUserToAddRows = false;
            this.dataGridRandevular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridRandevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridRandevular.Location = new System.Drawing.Point(33, 178);
            this.dataGridRandevular.Name = "dataGridRandevular";
            this.dataGridRandevular.ReadOnly = true;
            this.dataGridRandevular.RowHeadersWidth = 51;
            this.dataGridRandevular.RowTemplate.Height = 24;
            this.dataGridRandevular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridRandevular.Size = new System.Drawing.Size(906, 280);
            this.dataGridRandevular.TabIndex = 5;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(981, 68);
            this.panelHeader.TabIndex = 6;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblBaslik.Location = new System.Drawing.Point(393, 19);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(156, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Hasta Giriş";
            this.lblBaslik.Click += new System.EventHandler(this.lblBaslik_Click);
            // 
            // HastaGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(981, 605);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.dataGridRandevular);
            this.Controls.Add(this.lblHastaAdi);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.btnRandevuIptal);
            this.Controls.Add(this.txtTcGiris);
            this.Controls.Add(this.lblTc);
            this.Name = "HastaGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Giriş Ekranı";
            this.Load += new System.EventHandler(this.HastaGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRandevular)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblTc;
        private TextBox txtTcGiris;
        private Label lblHastaAdi;
        private Button btnGiris;
        private Button btnRandevuIptal;
        private DataGridView dataGridRandevular;
        private Panel panelHeader;
        private Label lblBaslik;
    }
}

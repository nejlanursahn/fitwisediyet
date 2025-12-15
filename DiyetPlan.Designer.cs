namespace FiteWiseDiyet1
{
    partial class DiyetPlan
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblYas = new System.Windows.Forms.Label();
            this.lblKilo = new System.Windows.Forms.Label();
            this.lblHedef = new System.Windows.Forms.Label();
            this.txtYas = new System.Windows.Forms.TextBox();
            this.txtKilo = new System.Windows.Forms.TextBox();
            this.txtHedef = new System.Windows.Forms.TextBox();
            this.btnPlanOlustur = new System.Windows.Forms.Button();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblBaslik.Location = new System.Drawing.Point(221, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(303, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Diyet Planı Oluşturucu";
            // 
            // lblYas
            // 
            this.lblYas.AutoSize = true;
            this.lblYas.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblYas.Location = new System.Drawing.Point(50, 80);
            this.lblYas.Name = "lblYas";
            this.lblYas.Size = new System.Drawing.Size(34, 16);
            this.lblYas.TabIndex = 1;
            this.lblYas.Text = "Yaş:";
            // 
            // lblKilo
            // 
            this.lblKilo.AutoSize = true;
            this.lblKilo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblKilo.Location = new System.Drawing.Point(50, 120);
            this.lblKilo.Name = "lblKilo";
            this.lblKilo.Size = new System.Drawing.Size(32, 16);
            this.lblKilo.TabIndex = 3;
            this.lblKilo.Text = "Kilo:";
            // 
            // lblHedef
            // 
            this.lblHedef.AutoSize = true;
            this.lblHedef.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblHedef.Location = new System.Drawing.Point(50, 160);
            this.lblHedef.Name = "lblHedef";
            this.lblHedef.Size = new System.Drawing.Size(47, 16);
            this.lblHedef.TabIndex = 5;
            this.lblHedef.Text = "Hedef:";
            // 
            // txtYas
            // 
            this.txtYas.Location = new System.Drawing.Point(120, 75);
            this.txtYas.Name = "txtYas";
            this.txtYas.Size = new System.Drawing.Size(100, 22);
            this.txtYas.TabIndex = 2;
            // 
            // txtKilo
            // 
            this.txtKilo.Location = new System.Drawing.Point(120, 115);
            this.txtKilo.Name = "txtKilo";
            this.txtKilo.Size = new System.Drawing.Size(100, 22);
            this.txtKilo.TabIndex = 4;
            // 
            // txtHedef
            // 
            this.txtHedef.Location = new System.Drawing.Point(120, 155);
            this.txtHedef.Name = "txtHedef";
            this.txtHedef.Size = new System.Drawing.Size(200, 22);
            this.txtHedef.TabIndex = 6;
            // 
            // btnPlanOlustur
            // 
            this.btnPlanOlustur.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnPlanOlustur.Location = new System.Drawing.Point(120, 200);
            this.btnPlanOlustur.Name = "btnPlanOlustur";
            this.btnPlanOlustur.Size = new System.Drawing.Size(150, 30);
            this.btnPlanOlustur.TabIndex = 7;
            this.btnPlanOlustur.Text = "Plan Oluştur";
            this.btnPlanOlustur.Click += new System.EventHandler(this.btnPlanOlustur_Click_1);
            // 
            // txtSonuc
            // 
            this.txtSonuc.Location = new System.Drawing.Point(50, 250);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSonuc.Size = new System.Drawing.Size(500, 300);
            this.txtSonuc.TabIndex = 8;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(943, 68);
            this.panelHeader.TabIndex = 9;
            // 
            // DiyetPlan
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(943, 600);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblYas);
            this.Controls.Add(this.txtYas);
            this.Controls.Add(this.lblKilo);
            this.Controls.Add(this.txtKilo);
            this.Controls.Add(this.lblHedef);
            this.Controls.Add(this.txtHedef);
            this.Controls.Add(this.btnPlanOlustur);
            this.Controls.Add(this.txtSonuc);
            this.Name = "DiyetPlan";
            this.Text = "Diyet Planı";
            this.Load += new System.EventHandler(this.DiyetPlan_Load_1);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblYas;
        private System.Windows.Forms.Label lblKilo;
        private System.Windows.Forms.Label lblHedef;
        private System.Windows.Forms.TextBox txtYas;
        private System.Windows.Forms.TextBox txtKilo;
        private System.Windows.Forms.TextBox txtHedef;
        private System.Windows.Forms.Button btnPlanOlustur;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Panel panelHeader;
    }
}
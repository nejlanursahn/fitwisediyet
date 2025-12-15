using System;
using System.Windows.Forms;
using Mscc.GenerativeAI;

namespace FiteWiseDiyet1
{
    public partial class DiyetPlan : Form
    {
        private const string GEMINI_API_KEY = "AIzaSyBscSDEdXKRFE-Sj0ewz4eY7OG2ZPMMvjs";
        private GoogleAI genAI;
        private Anamenü anaMenu;

        public DiyetPlan(Anamenü anaMenuForm)
        {
            InitializeComponent();
            this.anaMenu = anaMenuForm;
            genAI = new GoogleAI(GEMINI_API_KEY);
            btnPlanOlustur.Click += btnPlanOlustur_Click_1;
            this.Load += DiyetPlan_Load_1;
            this.FormClosing += DiyetPlan_FormClosing;
            AddGeriButton();
        }

        private void DiyetPlan_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (anaMenu != null && !anaMenu.Visible)
            {
                anaMenu.Show();
            }
        }

        private void AddGeriButton()
        {
            Button btnGeri = new Button();
            btnGeri.Text = "GERİ";
            btnGeri.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            btnGeri.FlatAppearance.BorderSize = 0;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnGeri.ForeColor = System.Drawing.Color.White;
            btnGeri.Size = new System.Drawing.Size(120, 40);
            btnGeri.Location = new System.Drawing.Point(650, 550);
            btnGeri.Click += BtnGeri_Click;
            this.Controls.Add(btnGeri);
        }

        private void BtnGeri_Click(object sender, EventArgs e)
        {
            if (anaMenu != null)
            {
                anaMenu.Show();
            }
            this.Close();
        }

        private void DiyetPlan_Load_1(object sender, EventArgs e)
        {
            txtSonuc.Text = "Lütfen bilgilerinizi girin ve 'Plan Oluştur' butonuna tıklayın.";
        }

        private async void btnPlanOlustur_Click_1(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(txtYas.Text) || 
                string.IsNullOrWhiteSpace(txtKilo.Text) || 
                string.IsNullOrWhiteSpace(txtHedef.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtYas.Text, out int yas) || yas <= 0 || yas > 120)
            {
                MessageBox.Show("Lütfen geçerli bir yaş girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtKilo.Text, out double kilo) || kilo <= 0 || kilo > 500)
            {
                MessageBox.Show("Lütfen geçerli bir kilo girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            btnPlanOlustur.Enabled = false;
            txtSonuc.Text = "Diyet planı oluşturuluyor, lütfen bekleyin...";

            try
            {
                
                GenerativeModel model;
                try
                {
                    
                    model = genAI.GenerativeModel(model: Model.Gemini20Flash);
                }
                catch
                {
                    model = genAI.GenerativeModel(model: Model.GeminiPro);
                }
                
                string prompt = $@"Sen profesyonel bir diyetisyensin. Aşağıdaki bilgilere göre detaylı bir diyet planı oluştur:

Yaş: {yas}
Kilo: {kilo} kg
Hedef: {txtHedef.Text}

Lütfen şunları içeren kapsamlı bir diyet planı hazırla:
1. Günlük kalori hedefi
2. Makro besin dağılımı (protein, karbonhidrat, yağ)
3. Haftalık öğün planı (kahvaltı, öğle yemeği, akşam yemeği, ara öğünler)
4. Önerilen besinler ve porsiyon miktarları
5. Kaçınılması gereken besinler
6. Su tüketimi önerileri
7. Genel beslenme ipuçları

Planı Türkçe olarak, net ve anlaşılır bir şekilde sun. Formatı düzenli ve okunabilir yap.";

                var response = await model.GenerateContent(prompt);
                string diyetPlani = response.Text;

                txtSonuc.Text = $"═══════════════════════════════════════\r\n" +
                               $"DİYET PLANI\r\n" +
                               $"═══════════════════════════════════════\r\n\r\n" +
                               $"Yaş: {yas}\r\n" +
                               $"Kilo: {kilo} kg\r\n" +
                               $"Hedef: {txtHedef.Text}\r\n\r\n" +
                               $"═══════════════════════════════════════\r\n" +
                               $"AI ÖNERİSİ:\r\n" +
                               $"═══════════════════════════════════════\r\n\r\n" +
                               $"{diyetPlani}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSonuc.Text = "Diyet planı oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.";
            }
            finally
            {
                btnPlanOlustur.Enabled = true;
            }
        }
    }
}
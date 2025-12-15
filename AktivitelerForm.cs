using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class AktivitelerForm : Form
    {
        private readonly List<AktiviteKayit> aktiviteListesi;
        private PictureBox[] sporGorselleri;
        private readonly Anamenü anaMenu;

        public AktivitelerForm(Anamenü anaMenuForm)
        {
            InitializeComponent();

            this.anaMenu = anaMenuForm;
            aktiviteListesi = new List<AktiviteKayit>();

            this.Load += AktivitelerForm_Load;
            this.FormClosing += AktivitelerForm_FormClosing;

            dtpAktiviteTarihi.Value = DateTime.Now;

            LoadAktiviteler();
        }

        private void AktivitelerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (anaMenu != null)
            {
                anaMenu.Show();
            }
        }

        private void AktivitelerForm_Load(object sender, EventArgs e)
        {
            InitializeSporGorselleri();
        }

        /// <summary>
        /// Designer'da var olan 4 PictureBox'ı (pictureBox1-4) spor görseli olarak ayarlar.
        /// Resimler zaten Designer’da atanmış, burada sadece Tag, Cursor, Click vb. tanımlanıyor.
        /// </summary>
        private void InitializeSporGorselleri()
        {
            sporGorselleri = new[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };
            string[] sporIsimleri = { "Koşu", "Yüzme", "Bisiklet", "Fitness" };
            Image[] gorseller = new Image[4];
            try
            {
                gorseller[0] = Properties.Resources.licensed_image; // Koşu
                gorseller[1] = Properties.Resources.unnamed1;       // Yüzme
                gorseller[2] = Properties.Resources.unnamed__1_;    // Bisiklet
                gorseller[3] = Properties.Resources.unnamed;        // Fitness
            }
            catch { }
            for (int i = 0; i < sporGorselleri.Length; i++)
            {
                var pb = sporGorselleri[i];

                pb.Tag = sporIsimleri[i];          // hangi spor olduğunu tut
                pb.Cursor = Cursors.Hand;
                pb.BorderStyle = BorderStyle.FixedSingle;

                // Arkaplan rengi koyu temayla uyumlu olsun
                pb.BackColor = Color.Transparent;

                // Aynı handler iki kez eklenmesin diye önce çıkarıp sonra ekliyoruz
                pb.Click -= SporGorseli_Click;
                pb.Click += SporGorseli_Click;
            }
        }

        /// <summary>
        /// Spor resimlerinden biri tıklandığında çalışır.
        /// </summary>
        private void SporGorseli_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox pb && pb.Tag is string aktiviteAdi)
            {
                // TextBox'a spor adını yaz
                txtAktiviteAdi.Text = aktiviteAdi;
                txtAktiviteAdi.Focus();

                // Seçilen resmi görsel olarak vurgula
                foreach (var box in sporGorselleri)
                {
                    box.BackColor = Color.Transparent;
                    box.BorderStyle = BorderStyle.FixedSingle;
                }

                pb.BackColor = Color.WhiteSmoke;
                pb.BorderStyle = BorderStyle.Fixed3D;
            }
        }

        private void LoadAktiviteler()
        {
            lstAktiviteler.Items.Clear();

            foreach (var aktivite in aktiviteListesi.OrderByDescending(a => a.Tarih))
            {
                lstAktiviteler.Items.Add(
                    $"{aktivite.Tarih:dd.MM.yyyy HH:mm} - {aktivite.AktiviteAdi} ({aktivite.Sure} dk)"
                );
            }
        }

        private void btnAktiviteEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAktiviteAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSure.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSure.Text, out int sure) || sure <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir süre girin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AktiviteKayit yeniAktivite = new AktiviteKayit
            {
                AktiviteAdi = txtAktiviteAdi.Text.Trim(),
                Sure = sure,
                Tarih = dtpAktiviteTarihi.Value,
                Notlar = txtNotlar.Text.Trim()
            };

            aktiviteListesi.Add(yeniAktivite);
            LoadAktiviteler();

            txtAktiviteAdi.Clear();
            txtSure.Clear();
            txtNotlar.Clear();
            dtpAktiviteTarihi.Value = DateTime.Now;
            txtAktiviteAdi.Focus();
        }

        private void btnRaporOlustur_Click(object sender, EventArgs e)
        {
            if (aktiviteListesi.Count == 0)
            {
                MessageBox.Show("Rapor oluşturmak için en az bir aktivite kaydı olmalıdır!",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rapor = "═══════════════════════════════════════\r\n";
            rapor += "AKTİVİTE RAPORU\r\n";
            rapor += "═══════════════════════════════════════\r\n\r\n";

            var son30Gun = aktiviteListesi.Where(a => a.Tarih >= DateTime.Now.AddDays(-30)).ToList();
            var son7Gun = aktiviteListesi.Where(a => a.Tarih >= DateTime.Now.AddDays(-7)).ToList();

            rapor += $"TOPLAM AKTİVİTE SAYISI: {aktiviteListesi.Count}\r\n";
            rapor += $"SON 30 GÜNDE: {son30Gun.Count} aktivite\r\n";
            rapor += $"SON 7 GÜNDE: {son7Gun.Count} aktivite\r\n\r\n";

            rapor += $"TOPLAM SÜRE: {aktiviteListesi.Sum(a => a.Sure)} dakika\r\n";
            rapor += $"ORTALAMA SÜRE: {aktiviteListesi.Average(a => a.Sure):F1} dakika\r\n\r\n";

            rapor += "═══════════════════════════════════════\r\n";
            rapor += "AKTİVİTE TÜRLERİNE GÖRE DAĞILIM:\r\n";
            rapor += "═══════════════════════════════════════\r\n";

            var aktiviteGruplari = aktiviteListesi
                .GroupBy(a => a.AktiviteAdi)
                .OrderByDescending(g => g.Count());

            foreach (var grup in aktiviteGruplari)
            {
                rapor += $"{grup.Key}: {grup.Count()} kez, Toplam {grup.Sum(a => a.Sure)} dakika\r\n";
            }

            rapor += "\r\n═══════════════════════════════════════\r\n";
            rapor += "SON AKTİVİTELER:\r\n";
            rapor += "═══════════════════════════════════════\r\n";

            foreach (var aktivite in aktiviteListesi.OrderByDescending(a => a.Tarih).Take(10))
            {
                rapor += $"{aktivite.Tarih:dd.MM.yyyy HH:mm} - {aktivite.AktiviteAdi} ({aktivite.Sure} dk)\r\n";
                if (!string.IsNullOrWhiteSpace(aktivite.Notlar))
                {
                    rapor += $"  Not: {aktivite.Notlar}\r\n";
                }
            }

            txtRapor.Text = rapor;
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (anaMenu != null)
            {
                anaMenu.Show();
            }

            this.Close();
        }

        private void txtSure_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
        }

        // Designer'da bağlı kalmış olabileceği için boş bırakıyoruz
        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }

    public class AktiviteKayit
    {
        public string AktiviteAdi { get; set; }
        public int Sure { get; set; }
        public DateTime Tarih { get; set; }
        public string Notlar { get; set; }
    }
}

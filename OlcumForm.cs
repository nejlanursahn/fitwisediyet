using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class OlcumForm : Form
    {
        private List<OlcumKayit> olcumListesi;
        private Anamenü anaMenu;

        public OlcumForm(Anamenü anaMenuForm)
        {
            InitializeComponent();
            this.anaMenu = anaMenuForm;
            olcumListesi = new List<OlcumKayit>();
            this.FormClosing += OlcumForm_FormClosing;
            LoadOlcumler();
        }

        private void OlcumForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (anaMenu != null && !anaMenu.Visible)
            {
                anaMenu.Show();
            }
        }

        private void LoadOlcumler()
        {
            lstOlcumler.Items.Clear();
            foreach (var olcum in olcumListesi.OrderByDescending(o => o.Tarih))
            {
                lstOlcumler.Items.Add($"{olcum.Tarih:dd.MM.yyyy} - Kilo: {olcum.Kilo} kg, Boy: {olcum.Boy} cm, VKİ: {olcum.VKI:F2}");
            }
        }

        private void btnOlcumEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKilo.Text) ||
                string.IsNullOrWhiteSpace(txtBoy.Text))
            {
                MessageBox.Show("Lütfen kilo ve boy bilgilerini girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtKilo.Text, out double kilo) || kilo <= 0 || kilo > 500)
            {
                MessageBox.Show("Lütfen geçerli bir kilo girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtBoy.Text, out double boy) || boy <= 0 || boy > 300)
            {
                MessageBox.Show("Lütfen geçerli bir boy girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // VKİ hesapla
            double vki = kilo / ((boy / 100) * (boy / 100));

            OlcumKayit yeniOlcum = new OlcumKayit
            {
                Tarih = dtpOlcumTarihi.Value,
                Kilo = kilo,
                Boy = boy,
                VKI = vki,
                BelCevresi = string.IsNullOrWhiteSpace(txtBelCevresi.Text) ? 0 : 
                             (double.TryParse(txtBelCevresi.Text, out double bel) ? bel : 0),
                KalcaCevresi = string.IsNullOrWhiteSpace(txtKalcaCevresi.Text) ? 0 : 
                               (double.TryParse(txtKalcaCevresi.Text, out double kalca) ? kalca : 0),
                Notlar = txtNotlar.Text.Trim()
            };

            olcumListesi.Add(yeniOlcum);
            LoadOlcumler();

            txtKilo.Clear();
            txtBoy.Clear();
            txtBelCevresi.Clear();
            txtKalcaCevresi.Clear();
            txtNotlar.Clear();
            dtpOlcumTarihi.Value = DateTime.Now;
            txtKilo.Focus();
        }

        private void btnOlcumSil_Click(object sender, EventArgs e)
        {
            if (lstOlcumler.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ölçümü seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = lstOlcumler.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < olcumListesi.Count)
            {
                DialogResult result = MessageBox.Show(
                    "Bu ölçümü silmek istediğinize emin misiniz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var sortedOlcumler = olcumListesi.OrderByDescending(o => o.Tarih).ToList();
                    var silinecekOlcum = sortedOlcumler[selectedIndex];
                    olcumListesi.Remove(silinecekOlcum);
                    LoadOlcumler();
                }
            }
        }

        private void btnRaporOlustur_Click(object sender, EventArgs e)
        {
            if (olcumListesi.Count == 0)
            {
                MessageBox.Show("Rapor oluşturmak için en az bir ölçüm kaydı olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rapor = "═══════════════════════════════════════\r\n";
            rapor += "ÖLÇÜM RAPORU\r\n";
            rapor += "═══════════════════════════════════════\r\n\r\n";

            var sonOlcum = olcumListesi.OrderByDescending(o => o.Tarih).First();
            var ilkOlcum = olcumListesi.OrderBy(o => o.Tarih).First();

            rapor += $"TOPLAM ÖLÇÜM SAYISI: {olcumListesi.Count}\r\n";
            rapor += $"İLK ÖLÇÜM TARİHİ: {ilkOlcum.Tarih:dd.MM.yyyy}\r\n";
            rapor += $"SON ÖLÇÜM TARİHİ: {sonOlcum.Tarih:dd.MM.yyyy}\r\n\r\n";

            rapor += $"SON ÖLÇÜM:\r\n";
            rapor += $"  Kilo: {sonOlcum.Kilo} kg\r\n";
            rapor += $"  Boy: {sonOlcum.Boy} cm\r\n";
            rapor += $"  VKİ: {sonOlcum.VKI:F2}\r\n";
            if (sonOlcum.BelCevresi > 0)
                rapor += $"  Bel Çevresi: {sonOlcum.BelCevresi} cm\r\n";
            if (sonOlcum.KalcaCevresi > 0)
                rapor += $"  Kalça Çevresi: {sonOlcum.KalcaCevresi} cm\r\n";
            rapor += "\r\n";

            if (olcumListesi.Count > 1)
            {
                double kiloFarki = sonOlcum.Kilo - ilkOlcum.Kilo;
                double vkiFarki = sonOlcum.VKI - ilkOlcum.VKI;
                rapor += $"DEĞİŞİM:\r\n";
                rapor += $"  Kilo Değişimi: {(kiloFarki >= 0 ? "+" : "")}{kiloFarki:F2} kg\r\n";
                rapor += $"  VKİ Değişimi: {(vkiFarki >= 0 ? "+" : "")}{vkiFarki:F2}\r\n\r\n";
            }

            rapor += "═══════════════════════════════════════\r\n";
            rapor += "TÜM ÖLÇÜMLER:\r\n";
            rapor += "═══════════════════════════════════════\r\n";
            foreach (var olcum in olcumListesi.OrderByDescending(o => o.Tarih))
            {
                rapor += $"{olcum.Tarih:dd.MM.yyyy} - Kilo: {olcum.Kilo} kg, VKİ: {olcum.VKI:F2}\r\n";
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

        private void txtKilo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void txtBoy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }
    }

    public class OlcumKayit
    {
        public DateTime Tarih { get; set; }
        public double Kilo { get; set; }
        public double Boy { get; set; }
        public double VKI { get; set; }
        public double BelCevresi { get; set; }
        public double KalcaCevresi { get; set; }
        public string Notlar { get; set; }
    }
}


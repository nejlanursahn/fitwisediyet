using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class RandevuForm : Form
    {
        private List<RandevuKayit> randevuListesi;
        private Anamenü anaMenu;

        public RandevuForm(Anamenü anaMenuForm)
        {
            try
            {
                InitializeComponent();
                this.anaMenu = anaMenuForm;
                randevuListesi = new List<RandevuKayit>();
                this.FormClosing += RandevuForm_FormClosing;
                
                // ComboBox varsayılan seçimi
                if (cmbDiyetisyen != null && cmbDiyetisyen.Items.Count > 0)
                {
                    cmbDiyetisyen.SelectedIndex = 0;
                }
                
                LoadRandevular();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Randevu formu yüklenirken hata oluştu: {ex.Message}\n\nDetay: {ex.StackTrace}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public RandevuForm()
        {
        }

        private void RandevuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (anaMenu != null && !anaMenu.Visible)
            {
                anaMenu.Show();
            }
        }

        private void LoadRandevular()
        {
            lstRandevular.Items.Clear();
            foreach (var randevu in randevuListesi.OrderBy(r => r.Tarih))
            {
                string durum = randevu.Durum == "Aktif" ? "[Aktif]" : randevu.Durum == "Tamamlandı" ? "[Tamamlandı]" : "[İptal]";
                lstRandevular.Items.Add($"{randevu.Tarih:dd.MM.yyyy HH:mm} - {randevu.HastaAdi} - {randevu.Diyetisyen} {durum}");
            }
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHastaAdi.Text) ||
                string.IsNullOrWhiteSpace(cmbDiyetisyen.Text) ||
                dtpRandevuTarihi.Value < DateTime.Now.AddHours(-1))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun ve geçerli bir tarih seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            var ayniSaatteRandevu = randevuListesi.FirstOrDefault(r => 
                r.Tarih.Date == dtpRandevuTarihi.Value.Date &&
                r.Tarih.Hour == dtpRandevuTarihi.Value.Hour &&
                r.Durum == "Aktif");

            if (ayniSaatteRandevu != null)
            {
                MessageBox.Show("Bu saatte zaten bir randevu mevcut!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RandevuKayit yeniRandevu = new RandevuKayit
            {
                Tarih = dtpRandevuTarihi.Value,
                HastaAdi = txtHastaAdi.Text.Trim(),
                Diyetisyen = cmbDiyetisyen.Text,
                Notlar = txtNotlar.Text.Trim(),
                Durum = "Aktif"
            };

            randevuListesi.Add(yeniRandevu);
            LoadRandevular();

            txtHastaAdi.Clear();
            cmbDiyetisyen.SelectedIndex = 0;
            txtNotlar.Clear();
            dtpRandevuTarihi.Value = DateTime.Now.AddDays(1);
            txtHastaAdi.Focus();
        }

        private void btnRandevuIptal_Click(object sender, EventArgs e)
        {
            if (lstRandevular.SelectedItem == null)
            {
                MessageBox.Show("Lütfen iptal etmek istediğiniz randevuyu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = lstRandevular.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < randevuListesi.Count)
            {
                var sortedRandevular = randevuListesi.OrderBy(r => r.Tarih).ToList();
                var secilenRandevu = sortedRandevular[selectedIndex];

                if (secilenRandevu.Durum == "İptal")
                {
                    MessageBox.Show("Bu randevu zaten iptal edilmiş!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"'{secilenRandevu.HastaAdi}' için {secilenRandevu.Tarih:dd.MM.yyyy HH:mm} tarihli randevuyu iptal etmek istediğinize emin misiniz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    secilenRandevu.Durum = "İptal";
                    LoadRandevular();
                }
            }
        }

        private void btnRandevuTamamla_Click(object sender, EventArgs e)
        {
            if (lstRandevular.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tamamlamak istediğiniz randevuyu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = lstRandevular.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < randevuListesi.Count)
            {
                var sortedRandevular = randevuListesi.OrderBy(r => r.Tarih).ToList();
                var secilenRandevu = sortedRandevular[selectedIndex];

                if (secilenRandevu.Durum == "Tamamlandı")
                {
                    MessageBox.Show("Bu randevu zaten tamamlanmış!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                secilenRandevu.Durum = "Tamamlandı";
                LoadRandevular();
                MessageBox.Show("Randevu tamamlandı olarak işaretlendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRaporOlustur_Click(object sender, EventArgs e)
        {
            if (randevuListesi.Count == 0)
            {
                MessageBox.Show("Rapor oluşturmak için en az bir randevu kaydı olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rapor = "═══════════════════════════════════════\r\n";
            rapor += "RANDEVU RAPORU\r\n";
            rapor += "═══════════════════════════════════════\r\n\r\n";

            var aktifRandevular = randevuListesi.Where(r => r.Durum == "Aktif").ToList();
            var tamamlananRandevular = randevuListesi.Where(r => r.Durum == "Tamamlandı").ToList();
            var iptalRandevular = randevuListesi.Where(r => r.Durum == "İptal").ToList();

            rapor += $"TOPLAM RANDEVU SAYISI: {randevuListesi.Count}\r\n";
            rapor += $"  Aktif: {aktifRandevular.Count}\r\n";
            rapor += $"  Tamamlanan: {tamamlananRandevular.Count}\r\n";
            rapor += $"  İptal: {iptalRandevular.Count}\r\n\r\n";

            var bugunRandevular = randevuListesi.Where(r => r.Tarih.Date == DateTime.Now.Date).ToList();
            var buHaftaRandevular = randevuListesi.Where(r => r.Tarih >= DateTime.Now.Date && r.Tarih <= DateTime.Now.AddDays(7)).ToList();

            rapor += $"BUGÜN: {bugunRandevular.Count} randevu\r\n";
            rapor += $"BU HAFTA: {buHaftaRandevular.Count} randevu\r\n\r\n";

            rapor += "═══════════════════════════════════════\r\n";
            rapor += "DİYETİSYENLERE GÖRE DAĞILIM:\r\n";
            rapor += "═══════════════════════════════════════\r\n";
            var diyetisyenGruplari = randevuListesi.GroupBy(r => r.Diyetisyen);
            foreach (var grup in diyetisyenGruplari)
            {
                rapor += $"{grup.Key}: {grup.Count()} randevu\r\n";
            }

            rapor += "\r\n═══════════════════════════════════════\r\n";
            rapor += "YAKLAŞAN RANDEVULAR:\r\n";
            rapor += "═══════════════════════════════════════\r\n";
            var yaklasanRandevular = randevuListesi
                .Where(r => r.Tarih >= DateTime.Now && r.Durum == "Aktif")
                .OrderBy(r => r.Tarih)
                .Take(10);
            
            foreach (var randevu in yaklasanRandevular)
            {
                rapor += $"{randevu.Tarih:dd.MM.yyyy HH:mm} - {randevu.HastaAdi} ({randevu.Diyetisyen})\r\n";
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
    }

    public class RandevuKayit
    {
        public DateTime Tarih { get; set; }
        public string HastaAdi { get; set; }
        public string Diyetisyen { get; set; }
        public string Notlar { get; set; }
        public string Durum { get; set; }
    }
}


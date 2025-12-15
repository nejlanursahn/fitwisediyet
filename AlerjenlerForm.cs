using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FiteWiseDiyet1
{
    public partial class AlerjenlerForm : Form
    {
        // BURASI KRİTİK: Database = Alerjenler
        private readonly string connectionString =
            @"Server=DESKTOP-0JKTV20\SQLEXPRESS;Database=Dbo DiyetOtomasyonu;Integrated Security=True";

        private class Alerjen
        {
            public int AlerjenId { get; set; }
            public string Ad { get; set; }
            public override string ToString()
            {
                return $"{Ad}";// (ID: {AlerjenId})
            }
        }

        private readonly List<Alerjen> alerjenListesi = new List<Alerjen>();
        private readonly Anamenü anaMenu;

        public AlerjenlerForm(Anamenü anaMenuForm)
        {
            anaMenu = anaMenuForm;

            InitializeComponent();

            // Tasarımda ListBox adı lstAlerjenler olacak
            lstAlerjenler.BackColor = Color.White;
            lstAlerjenler.ForeColor = Color.Black;

            this.FormClosing += AlerjenlerForm_FormClosing;

            LoadAlerjenler();
        }

        private void AlerjenlerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (anaMenu != null && !anaMenu.Visible)
            {
                anaMenu.Show();
            }
        }

        /// <summary>
        /// Alerjenler veritabanındaki dbo.Alerjenler tablosundan verileri çeker.
        /// </summary>
        private void LoadAlerjenler()
        {
            try
            {
                alerjenListesi.Clear();
                lstAlerjenler.Items.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT AlerjenId, Ad FROM dbo.Alerjenler ORDER BY Ad";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int alerjenId = Convert.ToInt32(dr["AlerjenId"]);
                            string ad = dr["Ad"].ToString();

                            if (string.IsNullOrWhiteSpace(ad))
                                continue;

                            var alerjen = new Alerjen
                            {
                                AlerjenId = alerjenId,
                                Ad = ad
                            };

                            alerjenListesi.Add(alerjen);
                            lstAlerjenler.Items.Add(alerjen);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Alerjenler yüklenirken bir hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAlerjenEkle_Click(object sender, EventArgs e)
        {
            string yeniAlerjen = txtAlerjenAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniAlerjen))
            {
                MessageBox.Show("Lütfen bir alerjen adı girin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (alerjenListesi.Any(a =>
                    string.Equals(a.Ad, yeniAlerjen, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Bu alerjen zaten listede mevcut!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "INSERT INTO dbo.Alerjenler (Ad) VALUES (@ad)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", yeniAlerjen);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadAlerjenler();

                txtAlerjenAdi.Clear();
                txtAlerjenAdi.Focus();

                MessageBox.Show("Alerjen başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Alerjen eklenirken bir hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAlerjenSil_Click(object sender, EventArgs e)
        {
            if (lstAlerjenler.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz alerjeni seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = lstAlerjenler.SelectedIndex;
            Alerjen secilen = alerjenListesi[index];

            DialogResult result = MessageBox.Show(
                $"'{secilen.Ad}' alerjenini silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "DELETE FROM dbo.Alerjenler WHERE AlerjenId = @AlerjenId";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@AlerjenId", secilen.AlerjenId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadAlerjenler();

                MessageBox.Show("Alerjen başarıyla silindi.", "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Alerjen silinirken bir hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (anaMenu != null)
            {
                anaMenu.Show();
            }
            this.Close();
        }

        private void txtAlerjenAdi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnAlerjenEkle_Click(sender, e);
                e.Handled = true;
            }
        }

        private void btnAlerjenGuncelle_Click(object sender, EventArgs e)
        {
            // Seçilen alerjenin ID'si (örneğin listeden seçildiğinde doldurulacak)
            var seciliAlerjen = (Alerjen)lstAlerjenler.SelectedItem;

            if (seciliAlerjen.AlerjenId == 0)
            {
                MessageBox.Show("Lütfen bir alerjen seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

       //     string yeniAd = txtAlerjenAdi.Text.Trim();
            string yeniAd = Interaction.InputBox(
    "Yeni alerjen adını girin:",
    "Alerjen Güncelle",
    seciliAlerjen.Ad.Trim(),
    -1, -1
);
             if (yeniAd == null || yeniAd == "") return;

            if (string.IsNullOrWhiteSpace(yeniAd))
            {
                MessageBox.Show("Alerjen adı boş olamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Aynı isim var mı kontrol et
            if (alerjenListesi.Any(a =>
                string.Equals(a.Ad, yeniAd, StringComparison.OrdinalIgnoreCase) &&
                a.AlerjenId != seciliAlerjen.AlerjenId))
            {
                MessageBox.Show("Bu alerjen adı zaten mevcut!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "UPDATE dbo.Alerjenler SET Ad = @ad WHERE AlerjenId = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", yeniAd);
                        cmd.Parameters.AddWithValue("@id", seciliAlerjen.AlerjenId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadAlerjenler();
                txtAlerjenAdi.Clear();
                txtAlerjenAdi.Focus();

                MessageBox.Show("Alerjen başarıyla güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Alerjen güncellenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

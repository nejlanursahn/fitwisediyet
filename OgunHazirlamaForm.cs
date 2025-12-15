using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class OgunHazirlamaForm : Form
    {
        // yemek adı kısmında veri çekmeye çalışıyorum
        //tamam nerede çekiyorsun tam olarak kodu var mı yoksa baştan mı kuracağız 
        private readonly string connectionString =
            @"Server=DESKTOP-0JKTV20\SQLEXPRESS;Database=Dbo DiyetOtomasyonu;Integrated Security=True";

        private List<DiyetPlani> diyetPlanlari;
        private DiyetPlani seciliPlan;
        private readonly List<Ogun> ogunListesi = new List<Ogun>();   // ekledik
        private Anamenü anaMenu;

        public OgunHazirlamaForm(Anamenü anaMenuForm)
        {
            InitializeComponent();
            this.anaMenu = anaMenuForm;
            diyetPlanlari = new List<DiyetPlani>();

            this.FormClosing += OgunHazirlamaForm_FormClosing;

            LoadDiyetPlanlariFromDb();   // artık DB’den
        }

        private void OgunHazirlamaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (anaMenu != null && !anaMenu.Visible)
            {
                anaMenu.Show();
            }
        }

    
        private void LoadDiyetPlanlariFromDb()
        {
            diyetPlanlari.Clear();
            cmbDiyetPlani.Items.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                   
                    string sql = "SELECT YemekAdi,.Kalori, Aciklama FROM dbo.DiyetPlanlari ORDER BY Adi";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var plan = new DiyetPlani
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Adi = dr["Adi"].ToString(),
                                Aciklama = dr["Aciklama"].ToString()
                            };

                            diyetPlanlari.Add(plan);
                            cmbDiyetPlani.Items.Add(plan);   // objeyi ekliyoruz
                        }
                    }
                }

                if (cmbDiyetPlani.Items.Count > 0)
                    cmbDiyetPlani.SelectedIndex = 0;

                if (cmbOgunTipi.Items.Count > 0)
                    cmbOgunTipi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Diyet planları yüklenirken hata: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbDiyetPlani_SelectedIndexChanged(object sender, EventArgs e)
        {
            seciliPlan = cmbDiyetPlani.SelectedItem as DiyetPlani;

            if (seciliPlan != null)
            {
                lblPlanAciklama.Text = seciliPlan.Aciklama;
                LoadOgunlerFromDb(seciliPlan.Id);
            }
        }
        //tam olarak nerde istiyosun bunu göstereiyim
        //tamam az çok anladım şimdi olayı bi anlatayım doğru anladıysam söyle ona göre hareket edeyim
        /// <summary>
       
        /// </summary>
        private void LoadOgunlerFromDb(int diyetPlaniId)
        {
            ogunListesi.Clear();
            lstOgunler.Items.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // tablo/kolon adlarını kendi yapına göre ayarla
                    string sql = @"SELECT OgunId, DiyetPlaniId, OgunTipi, YemekAdi, Kalori, Porsiyon, Notlar
                                   FROM dbo.Ogunler
                                   WHERE DiyetPlaniId = @dpId
                                   ORDER BY OgunTipi, YemekAdi";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dpId", diyetPlaniId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                var ogun = new Ogun
                                {
                                    OgunId = Convert.ToInt32(dr["OgunId"]),
                                    DiyetPlaniId = Convert.ToInt32(dr["DiyetPlaniId"]),
                                    OgunTipi = dr["OgunTipi"].ToString(),
                                    YemekAdi = dr["YemekAdi"].ToString(),
                                    Kalori = Convert.ToInt32(dr["Kalori"]),
                                    Porsiyon = dr["Porsiyon"].ToString(),
                                    Notlar = dr["Notlar"].ToString()
                                };

                                ogunListesi.Add(ogun);
                                lstOgunler.Items.Add($"{ogun.OgunTipi} - {ogun.YemekAdi} ({ogun.Kalori} kcal)");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğünler yüklenirken hata: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOgunEkle_Click(object sender, EventArgs e)
        {
            if (seciliPlan == null)
            {
                MessageBox.Show("Lütfen önce bir diyet planı seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbOgunTipi.Text) ||
                string.IsNullOrWhiteSpace(txtYemekAdi.Text) ||
                string.IsNullOrWhiteSpace(txtKalori.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKalori.Text, out int kalori) || kalori <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir kalori değeri girin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"INSERT INTO dbo.Ogunler
                                   (DiyetPlaniId, OgunTipi, YemekAdi, Kalori, Porsiyon, Notlar)
                                   VALUES (@dpId, @ogunTipi, @yemek, @kalori, @porsiyon, @notlar)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dpId", seciliPlan.Id);
                        cmd.Parameters.AddWithValue("@ogunTipi", cmbOgunTipi.Text);
                        cmd.Parameters.AddWithValue("@yemek", txtYemekAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@kalori", kalori);
                        cmd.Parameters.AddWithValue("@porsiyon", txtPorsiyon.Text.Trim());
                        cmd.Parameters.AddWithValue("@notlar", txtOgunNotlari.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                
                LoadOgunlerFromDb(seciliPlan.Id);

                txtYemekAdi.Clear();
                txtKalori.Clear();
                txtPorsiyon.Clear();
                txtOgunNotlari.Clear();
                if (cmbOgunTipi.Items.Count > 0)
                    cmbOgunTipi.SelectedIndex = 0;
                txtYemekAdi.Focus();

                MessageBox.Show("Öğün başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğün eklenirken hata: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOgunSil_Click(object sender, EventArgs e)
        {
            if (lstOgunler.SelectedIndex < 0 || seciliPlan == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz öğünü seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = lstOgunler.SelectedIndex;
            if (index < 0 || index >= ogunListesi.Count)
                return;

            var silinecekOgun = ogunListesi[index];

            var dr = MessageBox.Show(
                "Bu öğünü silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "DELETE FROM dbo.Ogunler WHERE OgunId = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", silinecekOgun.OgunId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadOgunlerFromDb(seciliPlan.Id);

                MessageBox.Show("Öğün silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğün silinirken hata: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void txtKalori_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }

    public class DiyetPlani
    {
        public int Id { get; set; }
        public string Adi { get; set; }
        public string Aciklama { get; set; }

      
        public override string ToString() => Adi;
    }

    public class Ogun
    {
        public int OgunId { get; set; }
        public int DiyetPlaniId { get; set; }

        public string OgunTipi { get; set; }
        public string YemekAdi { get; set; }
        public int Kalori { get; set; }
        public string Porsiyon { get; set; }
        public string Notlar { get; set; }
    }
}

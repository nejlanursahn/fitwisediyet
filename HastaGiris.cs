using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class HastaGiris : Form
    {
        // Veritabanı bağlantı cümlesi
        private string baglantiCumlesi =
            @"Server=DESKTOP-0JKTV20\SQLEXPRESS;Initial Catalog=Dbo DiyetOtomasyonu;Integrated Security=True";

        // Giriş yapan hastanın TC'sini tutmak için
        private string aktifHastaTc;

        public HastaGiris()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(45, 45, 48);
        }

        private void HastaGiris_Load(object sender, EventArgs e)
        {
            dataGridRandevular.DataSource = null;
            lblHastaAdi.Text = "Hasta: -";
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string tc = txtTcGiris.Text.Trim();

            if (string.IsNullOrWhiteSpace(tc))
            {
                MessageBox.Show("Lütfen TC kimlik numaranızı giriniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            aktifHastaTc = tc;
            lblHastaAdi.Text = $"Hasta TC: {tc}";

            RandevulariYukle(tc);
        }

        private void RandevulariYukle(string tc)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    string randevuQuery = @"
                        SELECT Id, Tarih, Diyetisyen, Durum
                        FROM dbo.Randevular
                        WHERE HastaTc = @tc
                        ORDER BY Tarih DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(randevuQuery, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@tc", tc);

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridRandevular.DataSource = dt;

                        if (dt.Columns.Contains("Id"))
                            dataGridRandevular.Columns["Id"].Visible = false;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Bu TC numarasına ait randevu bulunmamaktadır.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevular yüklenirken bir hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRandevuIptal_Click(object sender, EventArgs e)
        {
           
            if (dataGridRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal etmek istediğiniz randevuyu seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            object rawId = dataGridRandevular.SelectedRows[0].Cells["Id"].Value;

          
            if (rawId == null || rawId == DBNull.Value)
            {
                MessageBox.Show("Seçilen satırda geçerli bir Id bulunamadı.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            int secilenId = Convert.ToInt32(rawId);

            DialogResult sonuc = MessageBox.Show(
                "Seçtiğiniz randevuyu iptal etmek istediğinize emin misiniz?",
                "Randevu İptal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    string sql = "UPDATE dbo.Randevular SET Durum = @durum WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@durum", "İptal");
                        cmd.Parameters.AddWithValue("@id", secilenId);
                        cmd.ExecuteNonQuery();
                    }

                    if (!string.IsNullOrEmpty(aktifHastaTc))
                        RandevulariYukle(aktifHastaTc);
                }

                MessageBox.Show("Randevu başarıyla iptal edildi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevu iptali sırasında bir hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {
           
        }
    }
}

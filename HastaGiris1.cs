using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class HastaGiris : Form
    {


        private string baglantiCumlesi =
            @"Server=DESKTOP-0JKTV20\SQLEXPRESS;Database=DiyetOtomasyonu;Integrated Security=True";

        public HastaGiris()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void HastaGiris_Load(object sender, EventArgs e)
        {
            dataGridRandevular.DataSource = null;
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

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    // Hasta kontrolü
                    string hastaQuery = "SELECT Ad, Soyad FROM Hastalar WHERE TcNo = @tc";
                    SqlCommand cmdHasta = new SqlCommand(hastaQuery, conn);
                    cmdHasta.Parameters.AddWithValue("@tc", tc);

                    SqlDataReader dr = cmdHasta.ExecuteReader();

                    if (!dr.Read())
                    {
                        MessageBox.Show("Bu TC numarasına ait hasta bulunamadı.", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dr.Close();
                        return;
                    }

                    string ad = dr["Ad"].ToString();
                    string soyad = dr["Soyad"].ToString();
                    lblHastaAdi.Text = $"Hasta: {ad} {soyad}";
                    dr.Close();

                    // Randevular
                    string randevuQuery = @"
                        SELECT Id, Tarih, Diyetisyen, Durum
                        FROM Randevular
                        WHERE HastaTc = @tc
                        ORDER BY Tarih DESC";

                    SqlDataAdapter da = new SqlDataAdapter(randevuQuery, conn);
                    da.SelectCommand.Parameters.AddWithValue("@tc", tc);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridRandevular.DataSource = dt;
                    if (dt.Columns.Contains("Id"))
                        dataGridRandevular.Columns["Id"].Visible = false;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Bu hastanın kayıtlı randevusu bulunmamaktadır.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı sırasında bir hata oluştu:\n" + ex.Message,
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

            int secilenId = Convert.ToInt32(dataGridRandevular.SelectedRows[0].Cells["Id"].Value);
        }

       
    }
}


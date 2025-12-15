using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class KaloriForm : Form
    {
        private string connectionString = "Server=DESKTOP-0JKTV20\\SQLEXPRESS;Database=Dbo DiyetOtomasyonu;Integrated Security=True";
        private Dictionary<string, (double kalori, double protein, double karbonhidrat, double yag, double lif)> besinBilgileri;

        public KaloriForm()
        {
            InitializeComponent();
            VeritabanindanYemekleriCek();
            btnBesinEkle.Click += BtnBesinEkle_Click;
            btnBesinSil.Click += BtnBesinSil_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKapat.Click += (s, e) => this.Close();
        }

        private void VeritabanindanYemekleriCek()
        {
            besinBilgileri = new Dictionary<string, (double, double, double, double, double)>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                  
                    SqlCommand cmd = new SqlCommand("SELECT BesinAdi, Kalori, Protein, Karbonhidrat, Yag, Lif FROM Besinler", conn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    lstBesinler.Items.Clear();

                    while (dr.Read())
                    {
                        string besinadi = dr["BesinAdi"].ToString();
                        double kalori = Convert.ToDouble(dr["Kalori"]);
                        double protein = Convert.ToDouble(dr["Protein"]);
                        double karbon = Convert.ToDouble(dr["Karbonhidrat"]);
                        double yag = Convert.ToDouble(dr["Yag"]);
                        double lif = Convert.ToDouble(dr["Lif"]);

                        besinBilgileri[besinadi] = (kalori, protein, karbon, yag, lif);
                        lstBesinler.Items.Add(besinadi);
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBesinEkle_Click(object sender, EventArgs e)
        {
            if (lstBesinler.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir besin seçin.");
                return;
            }

            if (!double.TryParse(txtMiktar.Text, out double miktar) || miktar <= 0)
            {
                MessageBox.Show("Geçerli bir miktar girin (gram cinsinden).");
                return;
            }

            string besin = lstBesinler.SelectedItem.ToString();
            lstSecilenBesinler.Items.Add($"{besin} - {miktar} g");

            if (besinBilgileri.TryGetValue(besin, out var bilgi))
            {
                double oran = miktar / 100.0;

                double kalori = bilgi.kalori * oran;
                double protein = bilgi.protein * oran;
                double karbonhidrat = bilgi.karbonhidrat * oran;
                double yag = bilgi.yag * oran;
                double lif = bilgi.lif * oran;

                GuncelleToplamlar(kalori, protein, karbonhidrat, yag, lif);
            }
        }

        private void BtnBesinSil_Click(object sender, EventArgs e)
        {
            if (lstSecilenBesinler.SelectedItem != null)
                lstSecilenBesinler.Items.Remove(lstSecilenBesinler.SelectedItem);
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            lstSecilenBesinler.Items.Clear();
            lblToplamKalori.Text = "Toplam Kalori: 0 kcal";
            lblToplamProtein.Text = "Toplam Protein: 0 g";
            lblToplamKarbonhidrat.Text = "Toplam Karbonhidrat: 0 g";
            lblToplamYag.Text = "Toplam Yağ: 0 g";
            lblToplamLif.Text = "Toplam Lif: 0 g";
        }

        private void GuncelleToplamlar(double kal, double pro, double karb, double yag, double lif)
        {
            double mevcutKal = Al(lblToplamKalori.Text);
            double mevcutPro = Al(lblToplamProtein.Text);
            double mevcutKar = Al(lblToplamKarbonhidrat.Text);
            double mevcutYag = Al(lblToplamYag.Text);
            double mevcutLif = Al(lblToplamLif.Text);

            lblToplamKalori.Text = $"Toplam Kalori: {mevcutKal + kal:0.0} kcal";
            lblToplamProtein.Text = $"Toplam Protein: {mevcutPro + pro:0.0} g";
            lblToplamKarbonhidrat.Text = $"Toplam Karbonhidrat: {mevcutKar + karb:0.0} g";
            lblToplamYag.Text = $"Toplam Yağ: {mevcutYag + yag:0.0} g";
            lblToplamLif.Text = $"Toplam Lif: {mevcutLif + lif:0.0} g";
        }

        private double Al(string text)
        {
            string[] sayilar = Regex.Split(text, @"[^0-9.,]");
            foreach (var s in sayilar)
                if (double.TryParse(s, out double v))
                    return v;
            return 0;
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

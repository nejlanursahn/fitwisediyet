using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class LoginForm : Form
    {
        private ComboBox comboBoxRole = new ComboBox();
        public LoginForm()
        {
            InitializeComponent();
            this.BackColor = System.Drawing.Color.FromArgb(46, 204, 113); 
        }


        private void LoginForm_Load(object sender, EventArgs e)
        {
            object adminRoleIndex = comboBoxRole.Items.Add("Admin");
            comboBoxRole.Items.Add("Diyetisyen");
            comboBoxRole.Items.Add("Hasta");
            comboBoxRole.SelectedIndex = 0;
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string rol = comboBoxRole.SelectedItem.ToString();

            SqlConnection conn = new SqlConnection("Server=DESKTOP-0JKTV20\\SQLEXPRESS;Database=Dbo DiyetOtomasyonu;Integrated Security=True");
            conn.Open();


            string query = "SELECT * FROM Kullanicilar WHERE Email = @kullanici AND Sifre = @sifre AND Rol = 'Admin'";
            SqlCommand command = new SqlCommand(query, conn);

            command.Parameters.AddWithValue("@kullanici", kullanici);
            command.Parameters.AddWithValue("@sifre", sifre);

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read()) // Kayıt bulundu mu?
                {
                    MessageBox.Show("Giriş başarılı!", "FitWise Diyet", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Anamenü ana = new Anamenü();
                    ana.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı, şifre veya rol hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtKullaniciAdi_Enter(object sender, EventArgs e)
        {
            if (txtKullaniciAdi.Text == "Kullanıcı Adı veya E-posta")
                txtKullaniciAdi.Text = "";
        }

        private void txtKullaniciAdi_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
                txtKullaniciAdi.Text = "Kullanıcı Adı veya E-posta";
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtKullaniciAdi_TextChanged(object sender, EventArgs e)
        {
                    }
    }
}

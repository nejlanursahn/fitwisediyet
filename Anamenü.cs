using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FiteWiseDiyet1
{
    public partial class Anamenü : Form
    {
        public RandevuForm RandevuForm { get; private set; }

        public Anamenü()
        {
            InitializeComponent();
        }

        private void btnHastaKayit_Click(object sender, EventArgs e)
        {
            Hastakayit hastaKayitForm = new Hastakayit();
            hastaKayitForm.ShowDialog();
           // this.Hide();
        }

        private void btnKaloriHesaplayici_Click(object sender, EventArgs e)
        {
            KaloriForm kaloriForm = new KaloriForm();
            kaloriForm.Show();
            this.Hide();
        }

        private void btnHastaGiris_Click(object sender, EventArgs e)
        {
            HastaGiris hastaGirisForm = new HastaGiris();
            hastaGirisForm.ShowDialog();
           /// this.Hide();
        }

        private void btnDiyetPlani_Click(object sender, EventArgs e)
        {
            DiyetPlan diyetForm = new DiyetPlan(this);
            diyetForm.Show();
            this.Hide();
        }

        private void btnRandevuForm_Click(object sender, EventArgs e)
        {
            RandevuForm = new RandevuForm(this);
            RandevuForm.Show();
            this.Hide();
        }

        private void btnOlcum_Click(object sender, EventArgs e)
        {
            OlcumForm olcumForm = new OlcumForm(this);
            olcumForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                AlerjenlerForm alerjenlerForm = new AlerjenlerForm(this);
                alerjenlerForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Alerjenler formu açılırken hata oluştu: {ex.Message}\n\nDetay: {ex.StackTrace}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AktivitelerForm aktivitelerForm = new AktivitelerForm(this);
            aktivitelerForm.Show();
            this.Hide();
        }

        private void btnOgunHazirlama_Click(object sender, EventArgs e)
        {
            OgunHazirlamaForm ogunHazirlamaForm = new OgunHazirlamaForm(this);
            ogunHazirlamaForm.Show();
            this.Hide();
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

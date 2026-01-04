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

namespace HastaneOtomasyonu
{
    public partial class FrmDoktorGiris : Form
    {
        sql_baglantisi bgl = new sql_baglantisi();
        public FrmDoktorGiris()
        {
            InitializeComponent();
        }

        private void txtTC_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            // Doktorlar tablosunda bu TC ve Şifre var mı diye kontrol ediyoruz
            SqlCommand komut = new SqlCommand("Select * From Tbl_Doktorlar where DoktorTC=@p1 and DoktorSifre=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", txtTC.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);
            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // Eğer bilgiler doğruysa
            {
                FrmDoktorDetay fr = new FrmDoktorDetay();
                fr.doktorTC = txtTC.Text; // Doktorun TC'sini detay sayfasına aktarıyoruz
                fr.Show();
                this.Hide();
            }
            else // Bilgiler yanlışsa
            {
                MessageBox.Show("Hatalı TC veya Şifre", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            bgl.baglanti().Close();
        }

        private void FrmDoktorGiris_Load(object sender, EventArgs e)
        {

        }

        private void FrmDoktorGiris_MinimumSizeChanged(object sender, EventArgs e)
        {

        }
    }
}

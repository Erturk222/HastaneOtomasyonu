using HastaneOtomasyonu;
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
    public partial class FrmSekreterGiris : Form
    {
        public FrmSekreterGiris()
        {
            InitializeComponent();
        }

        sql_baglantisi bgl = new sql_baglantisi();
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Select * From Tbl_Sekreter where SekreterTC=@p1 and SekreterSifre=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", mskTc.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                // Eğer kullanıcı varsa Sekreter Detay formuna git
                FrmSekreterDetay frs = new FrmSekreterDetay();
                frs.sekretertc = mskTc.Text; // TC'yi diğer forma taşıyoruz
                frs.Show();
                this.Hide(); // Giriş formunu gizle
            }
            else
            {
                MessageBox.Show("Hatalı TC veya Şifre");
            }
            bgl.baglanti().Close();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cmbBrans_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnGirisYap_Click_1(object sender, EventArgs e)
        {
            // Önce bağlantıyı açıyoruz
            SqlCommand komut = new SqlCommand("Select * From Tbl_Sekreter where SekreterTC=@p1 and SekreterSifre=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", mskTc.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);
            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // Eğer veritabanında bu bilgiler varsa
            {
                FrmSekreterDetay frs = new FrmSekreterDetay();
                frs.sekretertc = mskTc.Text;
                frs.Show(); // Detay formunu aç
                this.Hide(); // Giriş formunu gizle
            }
            else
            {
                MessageBox.Show("Hatalı TC veya Şifre! Lütfen kontrol ediniz.");
            }
            bgl.baglanti().Close();
        }
    }
}

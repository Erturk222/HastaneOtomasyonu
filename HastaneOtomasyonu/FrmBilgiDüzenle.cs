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
    public partial class FrmBilgiDüzenle : Form
    {
        sql_baglantisi bgl = new sql_baglantisi();
        public string TCno; // HastaDetay formundan gelecek TC
        public FrmBilgiDüzenle()
        {
            InitializeComponent();
        }

        private void FrmBilgiDüzenle_Load(object sender, EventArgs e)
        {
            mskTc.Text = TCno; // Ana ekrandan gelen TC'yi buraya yazdık
            SqlCommand komut = new SqlCommand("Select * From Tbl_Hastalar where HastaTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", mskTc.Text);
            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                txtAd.Text = dr["HastaAd"].ToString();
                txtSoyad.Text = dr["HastaSoyad"].ToString();
                txtSifre.Text = dr["HastaSifre"].ToString(); // Sayı yerine isim kullandık, hata vermez
            }
            bgl.baglanti().Close();
        }

        private void mskTc_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}

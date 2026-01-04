using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.SqlClient; // En üste eklemeyi unutma

namespace HastaneOtomasyonu
{
   
    public partial class FrmHastaKayit : Form
    {
       

        public FrmHastaKayit()
        {
            InitializeComponent();
        }

        // Bağlantı köprümüzü buraya koyduk
        sql_baglantisi bgl = new sql_baglantisi();

        private void label1_Click(object sender, EventArgs e)
        {
            // Bu kısım sende vardı, boş kalabilir
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Bu kısım sende vardı, boş kalabilir
        }

        private void FrmHastaKayit_Load(object sender, EventArgs e)
        {
            // Form açıldığında yapılacak bir şey varsa buraya yazılır
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Veritabanında SADECE olan sütunları yazıyoruz:
            SqlCommand komut = new SqlCommand("insert into Tbl_Hastalar (HastaAd, HastaSoyad, HastaTC, HastaSifre) values (@p1,@p2,@p3,@p4)", bgl.baglanti());

            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", mskTc.Text);
            komut.Parameters.AddWithValue("@p4", txtSifre.Text);

            komut.ExecuteNonQuery(); // Şimdi hata vermeyecek ve tabloya veriyi kaydedecek
            bgl.baglanti().Close();

            MessageBox.Show("Kaydınız Başarıyla Tamamlandı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
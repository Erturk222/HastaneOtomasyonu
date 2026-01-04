using System;
using System.Data;
using System.Data.SqlClient; // SQL kütüphanesini ekledik

namespace HastaneOtomasyonu
{
    class sql_baglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\HastaneVeri.mdf;Integrated Security=True");
            if (baglan.State == ConnectionState.Open) // Eğer açıksa önce kapat
            {
                baglan.Close();
            }
            baglan.Open(); // Sonra temiz bir şekilde aç
            return baglan;
        }
    }
}
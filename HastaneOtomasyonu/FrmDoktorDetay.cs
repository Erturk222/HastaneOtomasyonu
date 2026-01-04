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

namespace HastaneOtomasyonu
{
    public partial class FrmDoktorDetay : Form
    {
        // HATAYI ÇÖZECEK SATIR BURASI:
        public string doktorTC;
        public FrmDoktorDetay()
        {
            InitializeComponent();
        }

        sql_baglantisi bgl = new sql_baglantisi();
        public string tc; // Giriş formundan taşınacak TC

        private void FrmDoktorDetay_Load(object sender, EventArgs e)
        {
            lblTC.Text = tc;

            // Doktor Ad Soyad Çekme
            SqlCommand komut = new SqlCommand("Select DoktorAd, DoktorSoyad From Tbl_Doktorlar where DoktorTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", lblTC.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                lblAdSoyad.Text = dr[0] + " " + dr[1];
            }
            bgl.baglanti().Close();

            // Randevu Listesini Çekme
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_Randevular where RandevuDoktor='" + lblAdSoyad.Text + "'", bgl.baglanti());
            da.Fill(dt);
            dataGridView2.DataSource = dt;
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView2.SelectedCells[0].RowIndex;
            // 7. sütun (şikayet) RichTextBox'a aktarılır
            rchSikayet.Text = dataGridView2.Rows[secilen].Cells[7].Value.ToString();
        }

        private void btnBilgiDuzenle_Click(object sender, EventArgs e)
        {
            // Diğer formdan nesne türetiyoruz
            FrmDoktorBilgiDuzenle fr = new FrmDoktorBilgiDuzenle();

            // Senin eklediğin TCNO değişkenine buradaki TC'yi gönderiyoruz
            fr.TCNO = lblTC.Text;

            fr.Show();
        }

        private void btnDuyurular_Click(object sender, EventArgs e)
        {
            FrmDuyurular fr = new FrmDuyurular();
            fr.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
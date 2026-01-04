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
    public partial class FrmSekreterDetay : Form
    {
        public FrmSekreterDetay()
        {
            InitializeComponent();
        }

        public string sekretertc;
        sql_baglantisi bgl = new sql_baglantisi();

        void verileriGetir()
        {
            // Branşları Listele
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select * from Tbl_Branslar", bgl.baglanti());
            da1.Fill(dt1);
            dgvBranslar.DataSource = dt1;

            // Doktorları Listele
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("Select (DoktorAd + ' ' + DoktorSoyad) as 'Doktorlar', DoktorBrans from Tbl_Doktorlar", bgl.baglanti());
            da2.Fill(dt2);
            dgvDoktorlar.DataSource = dt2;
        }

        private void FrmSekreterDetay_Load(object sender, EventArgs e)
        {
            lblTC.Text = sekretertc;

            // Sekreter Ad Soyad Çekme
            SqlCommand komut1 = new SqlCommand("Select SekreterAdSoyad From Tbl_Sekreter where SekreterTC=@p1", bgl.baglanti());
            komut1.Parameters.AddWithValue("@p1", lblTC.Text);
            SqlDataReader dr1 = komut1.ExecuteReader();
            while (dr1.Read()) { lblAdSoyad.Text = dr1[0].ToString(); }
            bgl.baglanti().Close();

            // Branşları ComboBox'a Aktarma
            SqlCommand komut2 = new SqlCommand("Select BransAd From Tbl_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read()) { cmbBrans.Items.Add(dr2[0]); }
            bgl.baglanti().Close();

            verileriGetir();
        }

        private void cmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoktor.Items.Clear();
            SqlCommand komut = new SqlCommand("Select DoktorAd, DoktorSoyad From Tbl_Doktorlar where DoktorBrans=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", cmbBrans.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read()) { cmbDoktor.Items.Add(dr[0] + " " + dr[1]); }
            bgl.baglanti().Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Tbl_Randevular (RandevuTarih, RandevuSaat, RandevuBrans, RandevuDoktor) values (@r1, @r2, @r3, @r4)", bgl.baglanti());
            komut.Parameters.AddWithValue("@r1", mskTarih.Text);
            komut.Parameters.AddWithValue("@r2", mskSaat.Text);
            komut.Parameters.AddWithValue("@r3", cmbBrans.Text);
            komut.Parameters.AddWithValue("@r4", cmbDoktor.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Randevu Kaydedildi");
            verileriGetir();
        }

        private void btnDuyuruOlustur_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Tbl_Duyurular (duyuru) values (@d1)", bgl.baglanti());
            komut.Parameters.AddWithValue("@d1", rchDuyuru.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Duyuru Oluşturuldu");
            rchDuyuru.Clear();
        }

        private void btnDoktorPanel_Click(object sender, EventArgs e) { new FrmDoktorPaneli().Show(); }
        private void btnBransPanel_Click(object sender, EventArgs e) { new FrmBrans().Show(); }
        private void btnRandevuListe_Click(object sender, EventArgs e) { new FrmRandevuListesi().Show(); }
        private void btnDuyurular_Click(object sender, EventArgs e) { new FrmDuyurular().Show(); }
    }
}
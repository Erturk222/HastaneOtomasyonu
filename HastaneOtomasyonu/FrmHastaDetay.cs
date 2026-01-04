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
    // BURASI ÇOK ÖNEMLİ: Sınıf adı 'FrmHastaDetay' olmalı, 'lblTC' değil!
    public partial class FrmHastaDetay : Form
    {
        public FrmHastaDetay()
        {
            InitializeComponent();
        }

        public string tc; // Girişten gelen TC'yi tutar
        sql_baglantisi bgl = new sql_baglantisi();
        string randevuid;

        private void FrmHastaDetay_Load(object sender, EventArgs e)
        {
            lblTC.Text = tc;

            // 1. Ad Soyad Çekme
            SqlCommand komut = new SqlCommand("Select HastaAd, HastaSoyad From Tbl_Hastalar where HastaTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", lblTC.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                lblAdSoyad.Text = dr[0] + " " + dr[1];
            }
            bgl.baglanti().Close();

            // 2. Randevu Geçmişini Çekme (Sadece bu hastanın TC'sine ait olanlar)
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_Randevular where HastaTC=" + tc, bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            // 3. Branşları ComboBox'a Çekme
            SqlCommand komut2 = new SqlCommand("Select BransAd From Tbl_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                cmbBrans.Items.Add(dr2[0]);
            }
            bgl.baglanti().Close();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void lblTC_Click(object sender, EventArgs e)
        {

        }

        private void cmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoktor.Items.Clear(); // Önceki seçimden kalan doktorları temizle

            SqlCommand komut = new SqlCommand("Select DoktorAd, DoktorSoyad From Tbl_Doktorlar where DoktorBrans=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", cmbBrans.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cmbDoktor.Items.Add(dr[0] + " " + dr[1]);
            }
            bgl.baglanti().Close();

            DataTable dt = new DataTable();
            // Durumu 0 (boş) olan ve seçilen branş ile doktora ait randevuları getirir
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_Randevular where RandevuBrans='" + cmbBrans.Text + "'" + " and RandevuDoktor='" + cmbDoktor.Text + "' and RandevuDurum=0", bgl.baglanti());
            da.Fill(dt);
            dataGridView2.DataSource = dt;
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            // Randevuyu güncelliyoruz: Hasta TC'sini kaydedip randevuyu dolu (True) yapıyoruz
            SqlCommand komut = new SqlCommand("Update Tbl_Randevular set RandevuDurum=1, HastaTC=@p1, HastaSikayet=@p2 where Randevuid=@p3", bgl.baglanti());

            komut.Parameters.AddWithValue("@p1", lblTC.Text);
            komut.Parameters.AddWithValue("@p2", rchSikayet.Text); // Şikayet yazdığın yerin Name'i rchSikayet olmalı
            komut.Parameters.AddWithValue("@p3", txtid.Text); // Randevu id'sini yazdığın kutunun Name'i txtid olmalı

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            MessageBox.Show("Randevu Alındı", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView2.SelectedCells[0].RowIndex;
            // Tablodaki 0. hücrede bulunan Randevuid'yi değişkene atıyoruz
            randevuid = dataGridView2.Rows[secilen].Cells[0].Value.ToString();

        }

        private void lnkBilgiDuzenle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Bilgi Düzenleme formunu hafızaya alıyoruz
            FrmBilgiDüzenle fr = new FrmBilgiDüzenle();

            // ÖNEMLİ: Karşı formdaki TCno değişkenine, bu ekrandaki TC'yi gönderiyoruz
            fr.TCno = lblTC.Text;

            fr.Show();
        }
    }
}
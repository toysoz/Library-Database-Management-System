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

namespace KutuphaneVTYS
{
    public partial class Sorgula : Form
    {
        static string connString = ("connString");
        SqlConnection conn = new SqlConnection(connString);
        string sorgu = "";
        string id = "";
        int secenek;

        public Sorgula()
        {
            InitializeComponent();
            islemComboBox.Items.Add("En Popüler Kitaplar");
            islemComboBox.Items.Add("En Popüler Türler");
            islemComboBox.Items.Add("En Popüler Edebiyatlar");
            islemComboBox.Items.Add("En Popüler Yazarlar");
            islemComboBox.Items.Add("Türlere Göre Kitaplar");
            islemComboBox.Items.Add("Yazarlara Göre Kitaplar");
            islemComboBox.Items.Add("Ödünç İşlemlerine Göre Kitaplar");
            sorguPanel.Visible = false;
        }

        private void islemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (islemComboBox.SelectedItem.ToString())
            {
                case "En Popüler Kitaplar":
                    sorgu = "SELECT k.Kitap_Adi AS 'Kitap Adı', CONCAT(y.Ad, ' ', y.Soyad) AS 'Yazarı', t.Tur_Adi AS 'Türü', COUNT(o.Kitap_ID) AS 'Ödünç Alınma Sayısı' FROM Kitaplar k JOIN Odunc_Islemleri o ON k.Kitap_ID = o.Kitap_ID JOIN Turler t ON t.Tur_ID = k.Tur_ID JOIN Yazarlar y ON y.Yazar_ID = k.Yazar_ID GROUP BY k.Kitap_Adi, y.Ad, y.Soyad, t.Tur_Adi ORDER BY COUNT(o.Kitap_ID) DESC";
                    secenek = 1;
                    sorguPanel.Visible = false;
                    break;
                case "En Popüler Türler":
                    sorgu = "SELECT t.Tur_Adi as 'Tür', CAST(t.Aciklama AS NVARCHAR(MAX)) AS 'Açıklama', COUNT(k.Kitap_ID) AS 'Ödünç Alınan Kitap Sayısı' FROM Odunc_Islemleri i JOIN Kitaplar k ON i.Kitap_ID = k.Kitap_ID JOIN Turler t ON t.Tur_ID = k.Tur_ID GROUP BY t.Tur_ID, t.Tur_Adi, CAST(t.Aciklama AS NVARCHAR(MAX)) ORDER BY COUNT(k.Kitap_ID) DESC;";
                    secenek = 1;
                    sorguPanel.Visible = false;
                    break;
                case "En Popüler Edebiyatlar":
                    sorgu = "SELECT y1.Ulke AS 'Ülke', COUNT(DISTINCT y2.Yazar_ID) AS 'Toplam Yazar Sayısı', COUNT(DISTINCT o.Kitap_ID) AS 'Ödünç Alınan Kitap Sayısı' FROM Yazarlar y1 LEFT JOIN Kitaplar k ON y1.Yazar_ID = k.Yazar_ID LEFT JOIN Odunc_Islemleri o ON k.Kitap_ID = o.Kitap_ID LEFT JOIN Yazarlar y2 ON y1.Ulke = y2.Ulke GROUP BY y1.Ulke ORDER BY COUNT(DISTINCT o.Kitap_ID) DESC";
                    secenek = 1;
                    sorguPanel.Visible = false;
                    break;
                case "En Popüler Yazarlar":
                    sorgu = "SELECT CONCAT(y.Ad, ' ', y.Soyad) AS 'Yazar Adı', y.Ulke AS 'Ülkesi', COUNT(o.Kitap_ID) AS 'Ödünç Alınan Kitap Sayısı' FROM Odunc_Islemleri o JOIN Kitaplar k ON o.Kitap_ID = k.Kitap_ID JOIN Yazarlar y ON k.Yazar_ID = y.Yazar_ID GROUP BY y.Yazar_ID, y.Ad, y.Soyad,y.Ulke ORDER BY COUNT(o.Kitap_ID) DESC";
                    secenek = 1;
                    sorguPanel.Visible = false;
                    break;
                case "Türlere Göre Kitaplar":
                    sorgu = "SELECT t.Tur_ID AS 'Tür ID', t.Tur_Adi AS 'Türler', COUNT(k.Kitap_ID) AS 'Türe Ait Kitap Sayısı' FROM Kitaplar k JOIN Turler t ON k.Tur_ID=t.Tur_ID GROUP BY t.Tur_ID, t.Tur_Adi ORDER BY COUNT(k.Kitap_ID) DESC";
                    secenek = 1;
                    KayitlariListele();
                    secenek = 2;
                    sorguPanel.Visible = true;
                    break;
                case "Yazarlara Göre Kitaplar":
                    sorgu = "SELECT y.Yazar_ID AS 'Yazar ID', CONCAT(y.Ad,' ',y.Soyad) AS 'Yazar Adı', COUNT(k.Kitap_ID) AS 'Kitap Sayısı' FROM Kitaplar k JOIN Yazarlar y ON k.Yazar_ID=y.Yazar_ID GROUP BY y.Yazar_ID, y.Ad, y.Soyad ORDER BY COUNT(k.Kitap_ID) DESC";
                    secenek = 1;
                    KayitlariListele();
                    secenek = 3;
                    sorguPanel.Visible = true;
                    break;
                case "Ödünç İşlemlerine Göre Kitaplar":
                    sorgu = "SELECT u.Uye_ID AS 'Üye ID', CONCAT(u.Ad,' ',u.Soyad) AS 'Üye Adı', COUNT(o.Kitap_ID) AS 'Ödünç Aldığı Kitap Sayısı' FROM Odunc_Islemleri o JOIN Uyeler u ON o.Uye_ID=u.Uye_ID JOIN Kitaplar k ON o.Kitap_ID=k.Kitap_ID GROUP BY u.Uye_ID,u.Ad,u.Soyad ORDER BY COUNT(o.Kitap_ID) DESC";
                    secenek = 1;
                    KayitlariListele();
                    secenek = 4;
                    sorguPanel.Visible = true;
                    break;
            }
            KayitlariListele();
        }

        public void KayitlariListele()
        {
            try
            {
                conn.Open();

                if(secenek ==1)
                {
                    DataTable dt1 = VeriyiFiltrele();
                    dataGridView1.DataSource = dt1;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                else if(secenek == 2 || secenek == 3 || secenek == 4)
                {
                    DataTable dt2 = VeriyiFiltrele();
                    dataGridView2.DataSource = dt2;
                    dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private DataTable VeriyiFiltrele()
        {
            string query = "";
            switch (secenek)
            {
                case 1:
                    query = sorgu;
                    break;

                case 2:
                    query = "SELECT k.Kitap_Adi AS 'Kitap Adı', CONCAT(y.Ad, ' ', y.Soyad) AS 'Yazarı', k.Yayin_Tarihi AS 'Yayın Tarihi' FROM Kitaplar k JOIN Turler t ON k.Tur_ID = t.Tur_ID JOIN Yazarlar y ON y.Yazar_ID = k.Yazar_ID WHERE t.Tur_ID = @id ORDER BY k.Kitap_Adi";
                    break;

                case 3:
                    query = "SELECT k.Kitap_Adi AS 'Kitap Adı', t.Tur_Adi AS 'Türü', k.Yayin_Tarihi AS 'Yayın Tarihi' FROM Kitaplar k JOIN Yazarlar y ON k.Yazar_ID = y.Yazar_ID JOIN Turler t ON k.Tur_ID=t.Tur_ID WHERE y.Yazar_ID=@id ORDER BY k.Kitap_Adi";
                    break;

                case 4:
                    query = "SELECT k.Kitap_Adi AS 'Kitap Adı' , o.Alis_Tarihi AS 'Ödünç Alındığı Tarih', o.Iade_Durumu AS 'İade Edildi Mi?' FROM Kitaplar k JOIN Odunc_Islemleri o ON k.Kitap_ID = o.Kitap_ID JOIN Turler t ON k.Tur_ID = t.Tur_ID JOIN Yazarlar y ON k.Yazar_ID = y.Yazar_ID WHERE o.Uye_ID = @id ORDER BY k.Kitap_Adi";
                    break;
            }

            SqlCommand command = new SqlCommand(query, conn);

            if (secenek == 2 || secenek == 3 || secenek == 4)
            {
                command.Parameters.AddWithValue("@id", id);
            }
       

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            return dataTable;
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                switch (secenek)
                {
                    case 2:
                        id = dataGridView1.Rows[e.RowIndex].Cells["Tür ID"].Value?.ToString() ?? string.Empty;
                        break;
                    case 3:
                        id = dataGridView1.Rows[e.RowIndex].Cells["Yazar ID"].Value?.ToString() ?? string.Empty;
                        break;
                    case 4:
                        id = dataGridView1.Rows[e.RowIndex].Cells["Üye ID"].Value?.ToString() ?? string.Empty;
                        break;
                    default:
                        break;
                }

                KayitlariListele();
            }
        }

        private void GeriBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

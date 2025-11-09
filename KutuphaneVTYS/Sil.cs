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
    public partial class Sil : Form
    {
        static string baglantiString = ("connString");
        SqlConnection baglanti = new SqlConnection(baglantiString);

        string tabloAdi = "";
        string ozellik = "";
        string kosul = "";

        public Sil()
        {
            InitializeComponent();
            islemComboBox.Items.Add("Üye Sil");
            islemComboBox.Items.Add("Kitap Sil");
            islemComboBox.Items.Add("Yazar Sil");
            islemComboBox.Items.Add("Tür Sil");
            islemComboBox.Items.Add("Ödünç İşlemi Sil");
        }

        private void islemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (islemComboBox.SelectedItem.ToString())
            {
                case "Üye Sil":
                    tabloAdi = "Uyeler";
                    ozellik = "Ad";
                    silLbl.Text = "Üye Sil";
                    break;
                case "Kitap Sil":
                    tabloAdi = "Kitaplar";
                    ozellik = "Kitap_Adi";
                    silLbl.Text = "Kitap Sil";
                    break;
                case "Yazar Sil":
                    tabloAdi = "Yazarlar";
                    ozellik = "Ad";
                    silLbl.Text = "Yazar Sil";
                    break;
                case "Tür Sil":
                    tabloAdi = "Turler";
                    ozellik = "Tur_Adi";
                    silLbl.Text = "Tür Sil";
                    break;
                case "Ödünç İşlemi Sil":
                    tabloAdi = "Odunc_Islemleri";
                    ozellik = "Uye_ID";
                    silLbl.Text = "Ödünç İşlemi Sil";
                    break;
            }
            KayitlariListele();
        }

        public void KayitlariListele()
        {
            try
            {
                if (string.IsNullOrEmpty(kosul)) 
                {
                    baglanti.Open();
                    string getir = $"Select * from {tabloAdi}";
                    SqlCommand komut = new SqlCommand(getir, baglanti);
                    SqlDataAdapter ad = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    dataGridView1.DataSource = dt;
                }

                else
                {
                    baglanti.Open();
                    string getir = $"Select * from {tabloAdi} where {ozellik} like @param";
                    SqlCommand komut = new SqlCommand(getir, baglanti);
                    komut.Parameters.AddWithValue("@param", "%" + kosul + "%");
                    SqlDataAdapter ad = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu!\n " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                {
                    baglanti.Close();
                }
            }
        }

        private void araTxt_TextChanged(object sender, EventArgs e)
        {
            kosul = araTxt.Text.Trim();
            KayitlariListele();
        }

        public void KayitSil(string kolon, object silinecek)
        {
            try
            {
                baglanti.Open();
                string sil = $"DELETE FROM {tabloAdi} WHERE {kolon} = @param";
                SqlCommand komut = new SqlCommand(sil, baglanti);
                komut.Parameters.AddWithValue("@param", silinecek);
                int rowsAffected = komut.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    MessageBox.Show("Silme işlemi gerçekleştirilemedi. Belirtilen kayıt bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu!\n " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                {
                    baglanti.Close();
                }
            }
        }

        public void KayitSil(string kolon, object silinecek, string kolon2, object silinecek2)
        {
            try
            {
                baglanti.Open();
                string sil = $"DELETE FROM {tabloAdi} WHERE {kolon} = @param AND {kolon2} = @param2";
                SqlCommand komut = new SqlCommand(sil, baglanti);
                komut.Parameters.AddWithValue("@param", silinecek);
                komut.Parameters.AddWithValue("@param2", silinecek2);
                int rowsAffected = komut.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    MessageBox.Show("Silme işlemi gerçekleştirilemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
                else
                {
                    MessageBox.Show("Seçili kayıtlar silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu!\n " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                {
                    baglanti.Close();
                }
            }
        }


        private void GeriBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void KayitSilBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    if (MessageBox.Show("Seçili kayıtları silmek istediğinizden emin misiniz?", "Silinecek", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (tabloAdi == "Odunc_Islemleri")
                        {
                            foreach (DataGridViewRow drow in dataGridView1.SelectedRows)
                            {
                                int id1 = Convert.ToInt32(drow.Cells[0].Value);
                                int id2 = Convert.ToInt32(drow.Cells[1].Value);
                                string kolonAdi1 = dataGridView1.Columns[drow.Cells[0].ColumnIndex].Name;
                                string kolonAdi2 = dataGridView1.Columns[drow.Cells[1].ColumnIndex].Name;
                                KayitSil(kolonAdi1, id1, kolonAdi2, id2);
                            }
                        }
                        else
                        {
                            foreach (DataGridViewRow drow in dataGridView1.SelectedRows)
                            {
                                int id = Convert.ToInt32(drow.Cells[0].Value);
                                string kolonAdi = dataGridView1.Columns[drow.Cells[0].ColumnIndex].Name;
                                KayitSil(kolonAdi, id);
                            }
                        }
                    }
                }
                else if (dataGridView1.SelectedCells.Count > 0)
                {
                    if (MessageBox.Show("Seçili kayıtları silmek istediğinizden emin misiniz?", "Silinecek", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        foreach (DataGridViewCell selectedCell in dataGridView1.SelectedCells)
                        {
                            string kolonAdi = selectedCell.OwningColumn.Name;
                            object hucreDegeri = selectedCell.Value;
                            if (hucreDegeri != null)
                            {
                                KayitSil(kolonAdi, hucreDegeri);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek istediğiniz kayıtları seçiniz.");
                }
                KayitlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu!\n " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

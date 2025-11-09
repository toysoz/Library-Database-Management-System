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
    public partial class Ekle : Form
    {

        static string connString = ("connString");
        SqlConnection conn = new SqlConnection(connString);


        string tabloAdi1 = "";
        string tabloAdi2 = "";
        string ozellik1 = "";
        string ozellik2 = "";
        string kosul1 = "";
        string kosul2 = "";

        public Ekle()
        {
            InitializeComponent();

            islemComboBox.Items.Add("Üye Ekle");
            islemComboBox.Items.Add("Kitap Ekle");
            islemComboBox.Items.Add("Yazar Ekle");
            islemComboBox.Items.Add("Tür Ekle");
            islemComboBox.Items.Add("Ödünç İşlemi Ekle");
            yardımcıPanel.Visible = false;
        }

        private void islemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            kayitPanel.Controls.Clear();

            switch (islemComboBox.SelectedItem.ToString())
            {
                case "Üye Ekle":
                    ekleLbl.Text = "Üye Ekle";
                    yardımcıPanel.Visible = false;
                    UyeEkleFormuOlustur();
                    break;

                case "Kitap Ekle":
                    ekleLbl.Text = "Kitap Ekle";
                    tabloAdi1 = "Yazarlar";
                    ozellik1 = "Ad";
                    tabloAdi2 = "Turler";
                    ozellik2 = "Tur_Adi";
                    yardımcıPanel.Visible = true;
                    KayitlariListele();
                    KitapEkleFormuOlustur();
                    break;

                case "Yazar Ekle":
                    ekleLbl.Text = "Yazar Ekle";
                    yardımcıPanel.Visible = false;
                    YazarEkleFormuOlustur();
                    break;

                case "Tür Ekle":
                    ekleLbl.Text = "Tür Ekle";
                    yardımcıPanel.Visible = false;
                    TurEkleFormuOlustur();
                    break;

                case "Ödünç İşlemi Ekle":
                    ekleLbl.Text = "Ödünç İşlemi Ekle";
                    tabloAdi1 = "Uyeler";
                    ozellik1 = "Ad";
                    tabloAdi2 = "Kitaplar";
                    ozellik2 = "Kitap_Adi";
                    yardımcıPanel.Visible = true;
                    KayitlariListele();
                    OduncIslemiEkleFormuOlustur();
                    break;
            }
        }

        public void KayitlariListele()
        {
            try
            {
                conn.Open();

                DataTable dt1 = VeriyiFiltrele(tabloAdi1, ozellik1, kosul1);
                dataGridView1.DataSource = dt1;

                DataTable dt2 = VeriyiFiltrele(tabloAdi2, ozellik2, kosul2);
                dataGridView2.DataSource = dt2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu!\n " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private DataTable VeriyiFiltrele(string tabloAdi, string ozellik, string kosul)
        {
            string query;
            if (string.IsNullOrEmpty(kosul))
            {
                query = $"SELECT * FROM {tabloAdi}";
            }
            else
            {
                query = $"SELECT * FROM {tabloAdi} WHERE {ozellik} LIKE @param";
            }

            SqlCommand command = new SqlCommand(query, conn);
            if (!string.IsNullOrEmpty(kosul))
            {
                command.Parameters.AddWithValue("@param", "%" + kosul + "%");
            }

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            return dataTable;
        }



        private void OduncIslemiEkleFormuOlustur()
        {
            araTxt1.Text = "";
            araTxt2.Text = "";

            Label uyeIdLbl = new Label { Text = "Üye ID:", Top = 20, Left = 10, Width = 100, TextAlign=ContentAlignment.MiddleRight};
            TextBox uyeIdTxt = new TextBox { Top = 20, Left = 120, Width = 210};

            Label kitapIdLbl = new Label { Text = "Kitap ID:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox kitapIdTxt = new TextBox { Top = 60, Left = 120, Width = 210, Height = 100 };

            Label alisTarihiLbl = new Label { Text = "Alış Tarihi:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            DateTimePicker alisTarihiSec = new DateTimePicker { Top = 100, Left = 120, Width = 210, Height = 100 };
            alisTarihiSec.Format = DateTimePickerFormat.Custom;
            alisTarihiSec.CustomFormat = "yyyy-MM-dd";

            Custom_Classes.CustomButton btnKaydet = new Custom_Classes.CustomButton { Text = "Kaydet", Top = 140, Left = 120, Cursor = Cursors.Hand, BackColor = Color.CornflowerBlue, Width = 210, Height = 50, BorderRadius=100 };

            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(uyeIdTxt.Text) || string.IsNullOrEmpty(kitapIdTxt.Text))
                {
                    MessageBox.Show("Lütfen ilgili alanları doldurunuz!");
                }

                else
                {
                    string uyeId = uyeIdTxt.Text.Trim();
                    string kitapId = kitapIdTxt.Text.Trim();
                    DateTime alisTarihi = alisTarihiSec.Value;
                    string iadeDurumu = "Hayır";

                    try
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();

                            string kayit = "INSERT INTO Odunc_Islemleri (Uye_ID, Kitap_ID, Alis_Tarihi, Iade_Durumu) VALUES (@uye_ID, @kitap_ID, @alis_tarihi, @iade_durumu)";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@uye_ID", uyeId);
                            komut.Parameters.AddWithValue("@kitap_ID", kitapId);
                            komut.Parameters.AddWithValue("@alis_tarihi", alisTarihi);
                            komut.Parameters.AddWithValue("@iade_durumu", iadeDurumu);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt eklendi.");
                        }
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show("Bir hata oluştu: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            };

            kayitPanel.Controls.Add(uyeIdLbl);
            kayitPanel.Controls.Add(uyeIdTxt);
            kayitPanel.Controls.Add(kitapIdLbl);
            kayitPanel.Controls.Add(kitapIdTxt);
            kayitPanel.Controls.Add(alisTarihiLbl);
            kayitPanel.Controls.Add(alisTarihiSec);
            kayitPanel.Controls.Add(btnKaydet);
        }

        private void YazarEkleFormuOlustur()
        {
            Label yazarAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign=ContentAlignment.MiddleRight };
            TextBox yazarAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210 };

            Label yazarSoyadiLbl = new Label { Text = "Soyad:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarSoyadiTxt = new TextBox { Top = 60, Left = 120, Width = 210, Height = 100 };


            Label yazarUlkeLbl = new Label { Text = "Doğum Yeri:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarUlkeTxt = new TextBox { Top = 100, Left = 120, Width = 210, Height = 100 };

            Custom_Classes.CustomButton btnKaydet = new Custom_Classes.CustomButton { Text = "Kaydet", Top = 140, Left = 120, Cursor = Cursors.Hand, BackColor = Color.CornflowerBlue, Width = 210, Height = 50, BorderRadius = 100 };

            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(yazarAdiTxt.Text) || string.IsNullOrEmpty(yazarSoyadiTxt.Text) || string.IsNullOrEmpty(yazarUlkeTxt.Text))
                {
                    MessageBox.Show("Lütfen ilgili alanları doldurunuz!");
                }

                else
                {
                    string yazarAdi = yazarAdiTxt.Text.Trim();
                    string yazarSoyadi = yazarSoyadiTxt.Text.Trim();
                    string yazarUlke = yazarUlkeTxt.Text.Trim();

                    try
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();

                            string kayit = "INSERT INTO Yazarlar (Ad, Soyad, Ulke) VALUES (@ad, @soyad, @ulke)";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@ad", yazarAdi);
                            komut.Parameters.AddWithValue("@soyad", yazarSoyadi);
                            komut.Parameters.AddWithValue("@ulke", yazarUlke);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt eklendi.");
                        }
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show("Bir hata oluştu: " + ex.Message);
                    }

                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            };

            kayitPanel.Controls.Add(yazarAdiLbl);
            kayitPanel.Controls.Add(yazarAdiTxt);
            kayitPanel.Controls.Add(yazarSoyadiLbl);
            kayitPanel.Controls.Add(yazarSoyadiTxt);
            kayitPanel.Controls.Add(yazarUlkeLbl);
            kayitPanel.Controls.Add(yazarUlkeTxt);
            kayitPanel.Controls.Add(btnKaydet);
        }

        private void KitapEkleFormuOlustur()
        {
            araTxt1.Text = "";
            araTxt2.Text = "";

            Label kitapAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox kitapAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210 };

            Label yazarIdLbl = new Label { Text = "Yazar ID:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarIdTxt = new TextBox { Top = 60, Left = 120, Width = 210};

            Label turIdLbl = new Label { Text = "Tur ID:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox turIdTxt = new TextBox { Top = 100, Left = 120, Width = 210};

            Label yayinTarihiLbl = new Label { Text = "Yayın Tarihi:", Top = 140, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yayinTarihiTxt = new TextBox { Top = 140, Left = 120, Width = 210};

            Custom_Classes.CustomButton btnKaydet = new Custom_Classes.CustomButton { Text = "Kaydet", Top = 180, Left = 120, Cursor = Cursors.Hand, BackColor = Color.CornflowerBlue, Width = 210, Height = 50, BorderRadius = 100 };

            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(kitapAdiTxt.Text) || string.IsNullOrEmpty(yazarIdTxt.Text) || string.IsNullOrEmpty(turIdTxt.Text) || string.IsNullOrEmpty(yayinTarihiTxt.Text))
                {
                    MessageBox.Show("Lütfen ilgili alanları doldurunuz!");
                }
                else
                {
                    string kitapAdi = kitapAdiTxt.Text.Trim();
                    string yazarId = yazarIdTxt.Text.Trim();
                    string turId = turIdTxt.Text.Trim();
                    string yayinTarihi = yayinTarihiTxt.Text.Trim();

                    try
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();

                            string kayit = "INSERT INTO Kitaplar (Kitap_Adi, Yazar_ID, Tur_ID, Yayin_Tarihi) VALUES (@ad, @yazarID, @turID, @yayin_tarihi)";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@ad", kitapAdi);
                            komut.Parameters.AddWithValue("@yazarID", yazarId);
                            komut.Parameters.AddWithValue("@turID", turId);
                            komut.Parameters.AddWithValue("@yayin_tarihi", yayinTarihi);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt eklendi.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bir hata oluştu: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            };
            kayitPanel.Controls.Add(kitapAdiLbl);
            kayitPanel.Controls.Add(kitapAdiTxt);
            kayitPanel.Controls.Add(yazarIdLbl);
            kayitPanel.Controls.Add(yazarIdTxt);
            kayitPanel.Controls.Add(turIdLbl);
            kayitPanel.Controls.Add(turIdTxt);
            kayitPanel.Controls.Add(yayinTarihiLbl);
            kayitPanel.Controls.Add(yayinTarihiTxt);
            kayitPanel.Controls.Add(btnKaydet);
        }

        private void UyeEkleFormuOlustur()
        {
            Label uyeAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox uyeAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210 };

            Label uyeSoyadiLbl = new Label { Text = "Soyad:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox uyeSoyadiTxt = new TextBox { Top = 60, Left = 120, Width = 210 };

            Label telefonLbl = new Label { Text = "Telefon:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox telefonTxt = new TextBox { Top = 100, Left = 120, Width = 210 };

            Label emailLbl = new Label { Text = "Email:", Top = 140, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox emailTxt = new TextBox { Top = 140, Left = 120, Width = 210 };

            Label adresLbl = new Label { Text = "Adres:", Top = 180, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox adresTxt = new TextBox { Top = 180, Left = 120, Width = 210, Height = 100, Multiline = true };

            Custom_Classes.CustomButton btnKaydet = new Custom_Classes.CustomButton { Text = "Kaydet", Top = 280, Left = 120, Cursor = Cursors.Hand, BackColor = Color.CornflowerBlue, Width = 210, Height = 50, BorderRadius = 100 };

            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(uyeAdiTxt.Text) || string.IsNullOrEmpty(uyeSoyadiTxt.Text) || string.IsNullOrEmpty(telefonTxt.Text) ||
                    string.IsNullOrEmpty(emailTxt.Text) || string.IsNullOrEmpty(adresTxt.Text))
                {
                    MessageBox.Show("Lütfen ilgili alanları doldurunuz!");
                }
                else
                {
                    string uyeAdi = uyeAdiTxt.Text.Trim();
                    string uyeSoyadi = uyeSoyadiTxt.Text.Trim();
                    string uyeTelefon = telefonTxt.Text.Trim();
                    DateTime uyelikTarihi = DateTime.Now;
                    string uyeEmail = emailTxt.Text.Trim();
                    string uyeAdres = adresTxt.Text.Trim();

                    try
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();

                            string kayit = "INSERT INTO Uyeler (Ad, Soyad, Telefon, Email, Uyelik_Tarihi, Adres) VALUES (@ad, @soyad, @telefon, @email, @uyelik_tarihi, @adres)";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@ad", uyeAdi);
                            komut.Parameters.AddWithValue("@soyad", uyeSoyadi);
                            komut.Parameters.AddWithValue("@telefon", uyeTelefon);
                            komut.Parameters.AddWithValue("@email", uyeEmail);
                            komut.Parameters.AddWithValue("@uyelik_tarihi", uyelikTarihi);
                            komut.Parameters.AddWithValue("@adres", uyeAdres);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt eklendi.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bir hata oluştu: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            };

            kayitPanel.Controls.Add(uyeAdiLbl);
            kayitPanel.Controls.Add(uyeAdiTxt);
            kayitPanel.Controls.Add(uyeSoyadiLbl);
            kayitPanel.Controls.Add(uyeSoyadiTxt);
            kayitPanel.Controls.Add(telefonLbl);
            kayitPanel.Controls.Add(telefonTxt);
            kayitPanel.Controls.Add(emailLbl);
            kayitPanel.Controls.Add(emailTxt);
            kayitPanel.Controls.Add(adresLbl);
            kayitPanel.Controls.Add(adresTxt);
            kayitPanel.Controls.Add(btnKaydet);
        }

        private void TurEkleFormuOlustur()
        {
            Label turAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox turAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210 };

            Label aciklamaLbl = new Label { Text = "Açıklama:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox aciklamaTxt = new TextBox { Top = 60, Left = 120, Width = 210, Height = 100, Multiline = true };

            Custom_Classes.CustomButton btnKaydet = new Custom_Classes.CustomButton { Text = "Kaydet", Top = 180, Left = 120, Cursor = Cursors.Hand, BackColor = Color.CornflowerBlue, Width = 210, Height = 50, BorderRadius = 100 };

            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(turAdiTxt.Text) || string.IsNullOrEmpty(aciklamaTxt.Text))
                {
                    MessageBox.Show("Lütfen ilgili alanları doldurunuz!");
                }
                else
                {
                    string turAdi = turAdiTxt.Text.Trim();
                    string aciklamaYazi = aciklamaTxt.Text.Trim();

                    try
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                            string kayit = "INSERT INTO Turler (Tur_Adi, Aciklama) VALUES (@TurAdi, @Aciklama)";
                            SqlCommand komut = new SqlCommand(kayit, conn);
                            komut.Parameters.AddWithValue("@TurAdi", turAdi);
                            komut.Parameters.AddWithValue("@Aciklama", aciklamaYazi);
                            komut.ExecuteNonQuery();
                            MessageBox.Show("Kayıt eklendi.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bir hata oluştu: " + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            };

            kayitPanel.Controls.Add(turAdiLbl);
            kayitPanel.Controls.Add(turAdiTxt);
            kayitPanel.Controls.Add(aciklamaLbl);
            kayitPanel.Controls.Add(aciklamaTxt);
            kayitPanel.Controls.Add(btnKaydet);
        }

        private void araTxt1_TextChanged(object sender, EventArgs e)
        {
            kosul1 = araTxt1.Text.Trim();
            KayitlariListele();
        }

        private void araTxt2_TextChanged(object sender, EventArgs e)
        {
            kosul2 = araTxt2.Text.Trim();
            KayitlariListele();
        }

        private void GeriBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

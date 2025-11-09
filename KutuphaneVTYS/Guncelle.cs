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
    public partial class Guncelle : Form
    {
        static string connString = ("connString");
        SqlConnection conn = new SqlConnection(connString);

        string tabloAdi = "";
        string ozellik = "";
        string kosul = "";
        string id = "0";
        string id2 = "0";
        public Guncelle()
        {
            InitializeComponent();

            islemComboBox.Items.Add("Üye Güncelle");
            islemComboBox.Items.Add("Kitap Güncelle");
            islemComboBox.Items.Add("Yazar Güncelle");
            islemComboBox.Items.Add("Tür Güncelle");
            islemComboBox.Items.Add("Ödünç İşlemi Güncelle");
        }

        private void islemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            guncellePanel.Controls.Clear();
            switch (islemComboBox.SelectedItem.ToString())
            {
                case "Üye Güncelle":
                    tabloAdi = "Uyeler";
                    ozellik = "Ad";
                    baslikLbl.Text = "Üye Güncelle";
                    UyeGuncelleFormuOlustur();
                    break;
                case "Kitap Güncelle":
                    tabloAdi = "Kitaplar";
                    ozellik = "Kitap_Adi";
                    baslikLbl.Text = "Kitap Güncelle";
                    KitapGuncelleFormuOlustur();
                    break;
                case "Yazar Güncelle":
                    tabloAdi = "Yazarlar";
                    ozellik = "Ad";
                    baslikLbl.Text = "Yazar Güncelle";
                    YazarGuncelleFormuOlustur();
                    break;
                case "Tür Güncelle":
                    tabloAdi = "Turler";
                    ozellik = "Tur_Adi";
                    baslikLbl.Text = "Tür Güncelle";
                    TurGuncelleFormuOlustur();
                    break;
                case "Ödünç İşlemi Güncelle":
                    tabloAdi = "Odunc_Islemleri";
                    ozellik = "Uye_ID";
                    baslikLbl.Text = "Ödünç İşlemi Güncelle";
                    OduncIslemiGuncelleFormuOlustur();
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
                    conn.Open();
                    string getir = $"Select * from {tabloAdi}";
                    SqlCommand komut = new SqlCommand(getir, conn);
                    SqlDataAdapter ad = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    dataGridView1.DataSource = dt;
                }

                else
                {
                    conn.Open();
                    string getir = $"Select * from {tabloAdi} where {ozellik} like @param";
                    SqlCommand komut = new SqlCommand(getir, conn);
                    komut.Parameters.AddWithValue("@param", "%" + kosul + "%");
                    SqlDataAdapter ad = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    ad.Fill(dt);
                    dataGridView1.DataSource = dt;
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

        private void araTxt_TextChanged(object sender, EventArgs e)
        {
            kosul = araTxt.Text.Trim();
            KayitlariListele();
        }

        private void OduncIslemiGuncelleFormuOlustur()
        {
            araTxt.Text = "";

            Label uyeIdLbl = new Label { Text = "Üye ID:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox uyeIdTxt = new TextBox { Top = 20, Left = 120, Width = 210, Name="uyeIdTxt" };

            Label kitapIdLbl = new Label { Text = "Kitap ID:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox kitapIdTxt = new TextBox { Top = 60, Left = 120, Width = 210, Height = 100, Name = "kitapIdTxt" };

            Label alisTarihiLbl = new Label { Text = "Alış Tarihi:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            DateTimePicker alisTarihiSec = new DateTimePicker { Top = 100, Left = 120, Width = 210, Height = 100, Name = "alisTarihiSec" };
            alisTarihiSec.Format = DateTimePickerFormat.Custom;
            alisTarihiSec.CustomFormat = "yyyy-MM-dd";

            Label iadeTarihiLbl = new Label { Text = "İade Tarihi:", Top = 140, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            DateTimePicker iadeTarihiSec = new DateTimePicker { Top = 140, Left = 120, Width = 210, Height = 100, Name = "iadeTarihiSec" };
            iadeTarihiSec.Format = DateTimePickerFormat.Custom;
            iadeTarihiSec.CustomFormat = "yyyy-MM-dd";

            Custom_Classes.CustomButton btnKaydet = new Custom_Classes.CustomButton { Text = "Kaydet", Top = 180, Left = 120, Cursor = Cursors.Hand, BackColor = Color.CornflowerBlue, Width = 210, Height = 50, BorderRadius = 100 };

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
                    DateTime iadeTarihi = iadeTarihiSec.Value;
                    string iadeDurumu = "Evet";

                    try
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();

                            string kayit = "Update Odunc_Islemleri set Uye_ID=@uye_ID, Kitap_ID=@kitap_ID, Alis_Tarihi=@alis_tarihi, Iade_Tarihi=@iade_tarihi, Iade_Durumu=@iade_durumu where Uye_ID=@uyeID and Kitap_ID=@kitapID";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@uye_ID", uyeId);
                            komut.Parameters.AddWithValue("@kitap_ID", kitapId);
                            komut.Parameters.AddWithValue("@alis_tarihi", alisTarihi);
                            komut.Parameters.AddWithValue("@iade_tarihi", iadeTarihi);
                            komut.Parameters.AddWithValue("@iade_durumu", iadeDurumu);
                            komut.Parameters.AddWithValue("@uyeID", id);
                            komut.Parameters.AddWithValue("@kitapID", id2);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt güncellendi.");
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
                    KayitlariListele();
                }
            };

            guncellePanel.Controls.Add(uyeIdLbl);
            guncellePanel.Controls.Add(uyeIdTxt);
            guncellePanel.Controls.Add(kitapIdLbl);
            guncellePanel.Controls.Add(kitapIdTxt);
            guncellePanel.Controls.Add(alisTarihiLbl);
            guncellePanel.Controls.Add(alisTarihiSec);
            guncellePanel.Controls.Add(iadeTarihiLbl);
            guncellePanel.Controls.Add(iadeTarihiSec);
            guncellePanel.Controls.Add(btnKaydet);
        }

        private void YazarGuncelleFormuOlustur()
        {
            araTxt.Text = "";

            Label yazarAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210, Name = "yazarAdiTxt" };

            Label yazarSoyadiLbl = new Label { Text = "Soyad:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarSoyadiTxt = new TextBox { Top = 60, Left = 120, Width = 210, Height = 100, Name = "yazarSoyadiTxt" };


            Label yazarUlkeLbl = new Label { Text = "Doğum Yeri:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarUlkeTxt = new TextBox { Top = 100, Left = 120, Width = 210, Height = 100, Name = "yazarUlkeTxt" };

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

                            string kayit = "Update Yazarlar set Ad=@ad, Soyad=@soyad, Ulke=@ulke where Yazar_ID=@yazarID";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@ad", yazarAdi);
                            komut.Parameters.AddWithValue("@soyad", yazarSoyadi);
                            komut.Parameters.AddWithValue("@ulke", yazarUlke);
                            komut.Parameters.AddWithValue("@yazarID", id);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt güncellendi.");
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
                    KayitlariListele();
                }
            };

            guncellePanel.Controls.Add(yazarAdiLbl);
            guncellePanel.Controls.Add(yazarAdiTxt);
            guncellePanel.Controls.Add(yazarSoyadiLbl);
            guncellePanel.Controls.Add(yazarSoyadiTxt);
            guncellePanel.Controls.Add(yazarUlkeLbl);
            guncellePanel.Controls.Add(yazarUlkeTxt);
            guncellePanel.Controls.Add(btnKaydet);
        }

        private void KitapGuncelleFormuOlustur()
        {
            araTxt.Text = "";

            Label kitapAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox kitapAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210, Name = "kitapAdiTxt" };

            Label yazarIdLbl = new Label { Text = "Yazar ID:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yazarIdTxt = new TextBox { Top = 60, Left = 120, Width = 210, Name = "yazarIdTxt" };

            Label turIdLbl = new Label { Text = "Tur ID:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox turIdTxt = new TextBox { Top = 100, Left = 120, Width = 210, Name = "turIdTxt" };

            Label yayinTarihiLbl = new Label { Text = "Yayın Tarihi:", Top = 140, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox yayinTarihiTxt = new TextBox { Top = 140, Left = 120, Width = 210, Name = "yayinTarihiTxt" };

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

                            string kayit = "Update Kitaplar set Kitap_Adi=@ad, Yazar_ID=@yazarID, Tur_ID=@turID, Yayin_Tarihi=@yayin_tarihi where Kitap_ID=@kitapID";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@ad", kitapAdi);
                            komut.Parameters.AddWithValue("@yazarID", yazarId);
                            komut.Parameters.AddWithValue("@turID", turId);
                            komut.Parameters.AddWithValue("@yayin_tarihi", yayinTarihi);
                            komut.Parameters.AddWithValue("@kitapID", id);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt güncellendi.");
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
                    KayitlariListele();
                }
            };
            guncellePanel.Controls.Add(kitapAdiLbl);
            guncellePanel.Controls.Add(kitapAdiTxt);
            guncellePanel.Controls.Add(yazarIdLbl);
            guncellePanel.Controls.Add(yazarIdTxt);
            guncellePanel.Controls.Add(turIdLbl);
            guncellePanel.Controls.Add(turIdTxt);
            guncellePanel.Controls.Add(yayinTarihiLbl);
            guncellePanel.Controls.Add(yayinTarihiTxt);
            guncellePanel.Controls.Add(btnKaydet);
        }

        private void UyeGuncelleFormuOlustur()
        {
            araTxt.Text = "";

            Label uyeAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox uyeAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210, Name = "uyeAdiTxt" };

            Label uyeSoyadiLbl = new Label { Text = "Soyad:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox uyeSoyadiTxt = new TextBox { Top = 60, Left = 120, Width = 210, Name = "uyeSoyadiTxt" };

            Label telefonLbl = new Label { Text = "Telefon:", Top = 100, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox telefonTxt = new TextBox { Top = 100, Left = 120, Width = 210, Name = "telefonTxt" };

            Label emailLbl = new Label { Text = "Email:", Top = 140, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox emailTxt = new TextBox { Top = 140, Left = 120, Width = 210, Name = "emailTxt" };

            Label adresLbl = new Label { Text = "Adres:", Top = 180, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox adresTxt = new TextBox { Top = 180, Left = 120, Width = 210, Height = 100, Multiline = true, Name = "adresTxt" };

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

                            string kayit = "Update Uyeler set Ad=@ad, Soyad=@soyad, Telefon=@telefon, Email=@email, Uyelik_Tarihi=@uyelik_tarihi, Adres=@adres where Uye_ID=@id";
                            SqlCommand komut = new SqlCommand(kayit, conn);

                            komut.Parameters.AddWithValue("@ad", uyeAdi);
                            komut.Parameters.AddWithValue("@soyad", uyeSoyadi);
                            komut.Parameters.AddWithValue("@telefon", uyeTelefon);
                            komut.Parameters.AddWithValue("@email", uyeEmail);
                            komut.Parameters.AddWithValue("@uyelik_tarihi", uyelikTarihi);
                            komut.Parameters.AddWithValue("@adres", uyeAdres);
                            komut.Parameters.AddWithValue("@id", id);
                            komut.ExecuteNonQuery();

                            MessageBox.Show("Kayıt güncellendi.");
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
                    KayitlariListele();
                }
            };

            guncellePanel.Controls.Add(uyeAdiLbl);
            guncellePanel.Controls.Add(uyeAdiTxt);
            guncellePanel.Controls.Add(uyeSoyadiLbl);
            guncellePanel.Controls.Add(uyeSoyadiTxt);
            guncellePanel.Controls.Add(telefonLbl);
            guncellePanel.Controls.Add(telefonTxt);
            guncellePanel.Controls.Add(emailLbl);
            guncellePanel.Controls.Add(emailTxt);
            guncellePanel.Controls.Add(adresLbl);
            guncellePanel.Controls.Add(adresTxt);
            guncellePanel.Controls.Add(btnKaydet);
        }

        private void TurGuncelleFormuOlustur()
        {
            araTxt.Text = "";

            Label turAdiLbl = new Label { Text = "Ad:", Top = 20, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox turAdiTxt = new TextBox { Top = 20, Left = 120, Width = 210, Name = "turAdiTxt" };

            Label aciklamaLbl = new Label { Text = "Açıklama:", Top = 60, Left = 10, Width = 100, TextAlign = ContentAlignment.MiddleRight };
            TextBox aciklamaTxt = new TextBox { Top = 60, Left = 120, Width = 210, Height = 100, Multiline = true, Name = "aciklamaTxt" };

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
                            string kayit = "Update Turler set Tur_Adi=@TurAdi, Aciklama=@Aciklama where Tur_ID = @id";
                            SqlCommand komut = new SqlCommand(kayit, conn);
                            komut.Parameters.AddWithValue("@TurAdi", turAdi);
                            komut.Parameters.AddWithValue("@Aciklama", aciklamaYazi);
                            komut.Parameters.AddWithValue("@id", id);
                            komut.ExecuteNonQuery();
                            MessageBox.Show("Kayıt Güncellendi.");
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
                    KayitlariListele();
                }
            };

            guncellePanel.Controls.Add(turAdiLbl);
            guncellePanel.Controls.Add(turAdiTxt);
            guncellePanel.Controls.Add(aciklamaLbl);
            guncellePanel.Controls.Add(aciklamaTxt);
            guncellePanel.Controls.Add(btnKaydet);
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                switch (islemComboBox.SelectedItem.ToString())
                {
                    case "Üye Güncelle":
                        string uyeAdi = dataGridView1.Rows[e.RowIndex].Cells["Ad"].Value?.ToString() ?? string.Empty;
                        string uyeSoyadi = dataGridView1.Rows[e.RowIndex].Cells["Soyad"].Value?.ToString() ?? string.Empty;
                        string uyeTelefon = dataGridView1.Rows[e.RowIndex].Cells["Telefon"].Value?.ToString() ?? string.Empty;
                        string uyeEmail = dataGridView1.Rows[e.RowIndex].Cells["Email"].Value?.ToString() ?? string.Empty;
                        string uyeAdres = dataGridView1.Rows[e.RowIndex].Cells["Adres"].Value?.ToString() ?? string.Empty;
                        id = dataGridView1.Rows[e.RowIndex].Cells["Uye_ID"].Value?.ToString() ?? string.Empty;

                        foreach (Control control in guncellePanel.Controls)
                        {
                            if (control is TextBox textBox)
                            {
                                if (textBox.Name == "uyeAdiTxt")
                                {
                                    textBox.Text = uyeAdi;
                                }
                                else if (textBox.Name == "uyeSoyadiTxt")
                                {
                                    textBox.Text = uyeSoyadi;
                                }
                                else if (textBox.Name == "telefonTxt")
                                {
                                    textBox.Text = uyeTelefon;
                                }
                                else if (textBox.Name == "emailTxt")
                                {
                                    textBox.Text = uyeEmail;
                                }
                                else if (textBox.Name == "adresTxt")
                                {
                                    textBox.Text = uyeAdres;
                                }
                            }
                        }

                        break;

                    case "Kitap Güncelle":
                        string kitapAdi = dataGridView1.Rows[e.RowIndex].Cells["Kitap_Adi"].Value?.ToString() ?? string.Empty;
                        string yazarID = dataGridView1.Rows[e.RowIndex].Cells["Yazar_ID"].Value?.ToString() ?? string.Empty;
                        string turID = dataGridView1.Rows[e.RowIndex].Cells["Tur_ID"].Value?.ToString() ?? string.Empty;
                        string yayinTarihi = dataGridView1.Rows[e.RowIndex].Cells["Yayin_Tarihi"].Value?.ToString() ?? string.Empty;
                        id = dataGridView1.Rows[e.RowIndex].Cells["Kitap_ID"].Value?.ToString() ?? string.Empty;

                        foreach (Control control in guncellePanel.Controls)
                        {
                            if (control is TextBox textBox)
                            {
                                if (textBox.Name == "kitapAdiTxt")
                                {
                                    textBox.Text = kitapAdi;
                                }
                                else if (textBox.Name == "yazarIdTxt")
                                {
                                    textBox.Text = yazarID;
                                }
                                else if (textBox.Name == "turIdTxt")
                                {
                                    textBox.Text = turID;
                                }
                                else if (textBox.Name == "yayinTarihiTxt")
                                {
                                    textBox.Text = yayinTarihi;
                                }
                            }
                        }
                        break;

                    case "Yazar Güncelle":
                        string yazarAdi = dataGridView1.Rows[e.RowIndex].Cells["Ad"].Value?.ToString() ?? string.Empty;
                        string yazarSoyadi = dataGridView1.Rows[e.RowIndex].Cells["Soyad"].Value?.ToString() ?? string.Empty;
                        string yazarUlke = dataGridView1.Rows[e.RowIndex].Cells["Ulke"].Value?.ToString() ?? string.Empty;
                        id = dataGridView1.Rows[e.RowIndex].Cells["Yazar_ID"].Value?.ToString() ?? string.Empty;

                        foreach (Control control in guncellePanel.Controls)
                        {
                            if (control is TextBox textBox)
                            {
                                if (textBox.Name == "yazarAdiTxt")
                                {
                                    textBox.Text = yazarAdi;
                                }
                                else if (textBox.Name == "yazarSoyadiTxt")
                                {
                                    textBox.Text = yazarSoyadi;
                                }
                                else if (textBox.Name == "yazarUlkeTxt")
                                {
                                    textBox.Text = yazarUlke;
                                }
                            }
                        }
                        break;

                    case "Tür Güncelle":
                        string turAdi = dataGridView1.Rows[e.RowIndex].Cells["Tur_Adi"].Value?.ToString() ?? string.Empty;
                        string aciklama = dataGridView1.Rows[e.RowIndex].Cells["Aciklama"].Value?.ToString() ?? string.Empty;
                        id = dataGridView1.Rows[e.RowIndex].Cells["Tur_ID"].Value?.ToString() ?? string.Empty;
                        foreach (Control control in guncellePanel.Controls)
                        {
                            if (control is TextBox textBox)
                            {
                                if (textBox.Name == "turAdiTxt")
                                {
                                    textBox.Text = turAdi;
                                }
                                else if (textBox.Name == "aciklamaTxt")
                                {
                                    textBox.Text = aciklama;
                                }
                            }
                        }

                        break;

                    case "Ödünç İşlemi Güncelle":
                        string uyeID = dataGridView1.Rows[e.RowIndex].Cells["Uye_ID"].Value?.ToString() ?? string.Empty;
                        string kitapID = dataGridView1.Rows[e.RowIndex].Cells["Kitap_ID"].Value?.ToString() ?? string.Empty;
                        DateTime? alisTarihi = dataGridView1.Rows[e.RowIndex].Cells["Alis_Tarihi"].Value as DateTime?;
                        DateTime? iadeTarihi = dataGridView1.Rows[e.RowIndex].Cells["Iade_Tarihi"].Value as DateTime?;
                        string iadeDurumu = dataGridView1.Rows[e.RowIndex].Cells["Iade_Durumu"].Value?.ToString() ?? string.Empty;
                        id = dataGridView1.Rows[e.RowIndex].Cells["Kitap_ID"].Value?.ToString() ?? string.Empty;
                        id2 = dataGridView1.Rows[e.RowIndex].Cells["Kitap_ID"].Value?.ToString() ?? string.Empty;
                        foreach (Control control in guncellePanel.Controls)
                        {
                            if (control is TextBox textBox)
                            {
                                if (textBox.Name == "uyeIdTxt")
                                {
                                    textBox.Text = uyeID;
                                }
                                else if (textBox.Name == "kitapIdTxt")
                                {
                                    textBox.Text = kitapID;
                                }
                            }

                            else if (control is DateTimePicker dateTimePicker)
                            {
                                if (dateTimePicker.Name == "alisTarihiSec")
                                {
                                    dateTimePicker.Value = alisTarihi ?? DateTime.Now;
                                }
                                else if (dateTimePicker.Name == "iadeTarihiSec")
                                {
                                    dateTimePicker.Value = iadeTarihi ?? DateTime.Now; ;
                                }
                            }
                        }
                        break;
                }
            }
        }

        private void GeriBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

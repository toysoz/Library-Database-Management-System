using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace KutuphaneVTYS
{
    public partial class Form1 : Form
    {
        SqlConnection conn;
        SqlDataReader dataRead;
        SqlCommand command;
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            passwordTxt.PasswordChar = '●';
        }

        private void GirisYap_Click(object sender, EventArgs e)
        {
            string user = usernameTxt.Text;
            string password = passwordTxt.Text;
            string connString = "connString";
            conn = new SqlConnection(connString);
            command = new SqlCommand();
            conn.Open();
            command.Connection = conn;
            command.CommandText = "Select * from Calisanlar where Kullanici_Adi='" + usernameTxt.Text +
                "' and Sifre='" + passwordTxt.Text + "'";
            dataRead = command.ExecuteReader();
            if (dataRead.Read())
            {
                Form2 AdminEkrani = new Form2(user);
                AdminEkrani.StartPosition = FormStartPosition.Manual;
                AdminEkrani.Location = this.Location;
                AdminEkrani.Show();
                this.Hide();
                conn.Close();
            }

            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre girdiniz.\nLütfen tekrar deneyiniz", "Giriş Yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}

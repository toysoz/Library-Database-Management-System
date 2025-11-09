using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneVTYS
{
    public partial class Form2 : Form
    {
        string username;
        public Form2(string user)
        {
            InitializeComponent();
            username = user;
            welcomeLbl.Text = "Hoşgeldin " + username + "!";
        }

        private void FormKapandi(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void EkleBtn_Click(object sender, EventArgs e)
        {
            Ekle EkleForm = new Ekle();
            EkleForm.StartPosition = FormStartPosition.Manual;
            EkleForm.Location = this.Location;
            EkleForm.Show();
            EkleForm.FormClosed += FormKapandi;
            this.Hide();
        }

        private void SorgulaBtn_Click(object sender, EventArgs e)
        {
            Sorgula SorguForm = new Sorgula();
            SorguForm.StartPosition = FormStartPosition.Manual;
            SorguForm.Location = this.Location;
            SorguForm.Show();
            SorguForm.FormClosed += FormKapandi;
            this.Hide();
        }

        private void GuncelleBtn_Click(object sender, EventArgs e)
        {
            Guncelle GuncelleForm = new Guncelle();
            GuncelleForm.StartPosition = FormStartPosition.Manual;
            GuncelleForm.Location = this.Location;
            GuncelleForm.Show();
            GuncelleForm.FormClosed += FormKapandi;
            this.Hide();
        }

        private void SilBtn_Click(object sender, EventArgs e)
        {
            Sil SilForm = new Sil();
            SilForm.StartPosition = FormStartPosition.Manual;
            SilForm.Location = this.Location;
            SilForm.Show();
            SilForm.FormClosed += FormKapandi;
            this.Hide();
        }
    }
}

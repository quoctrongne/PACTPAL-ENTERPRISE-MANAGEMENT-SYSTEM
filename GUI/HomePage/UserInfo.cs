using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.HomePage
{
    public partial class UserInfo : Form
    {
        public UserInfo(string username)
        {
            InitializeComponent();

            txtName.ReadOnly = true;
            txtBirthDay.ReadOnly = true;
            txtGender.ReadOnly = true;
            txtPhoneNum.ReadOnly = true;
            txtAddress.ReadOnly = true;

            LoadData(DAO.Account.getUserInfo(username));
        }
        private void LoadData(string[] text)
        {
            txtName.Text = text[0];
            txtBirthDay.Text = text[1];
            txtGender.Text = text[2];
            txtPhoneNum.Text = text[3];
            txtAddress.Text = text[4];
        }
        private void btnHomepage_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

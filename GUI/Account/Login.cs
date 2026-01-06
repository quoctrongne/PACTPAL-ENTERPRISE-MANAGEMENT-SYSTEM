using AppCNPM.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppCNPM.BLL.Account;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Configuration;
namespace AppCNPM.GUI.Account
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            LoadFirst();
        }
        // LoadFirst
        private void LoadFirst()
        {
            txtPassword.UseSystemPasswordChar = true;
            lblCountDown.Visible = false;
            //label1.Text = DAO._ConnectSQL.GetConnectionString("SQLExpress");
        }

        // Event Open HomePage
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (BLL.Account.Login.handleLogin(txtUsername.Text.Trim(), txtPassword.Text.Trim()) == true)
            {
                GUI.HomePage.HomePage frm = new GUI.HomePage.HomePage(txtUsername.Text.Trim());
                frm.Show();
                frm.FormClosed += FormHomePage_Closed;
                this.Hide();
            }
        }
        // SHowPass
        private void chkShowpass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowpass.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }
        // Event Open ForGet
        private void llblForgotpass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GUI.Account.ForgetPass frm = new GUI.Account.ForgetPass();
            frm.Show();
            frm.FormClosed += FormForgetPass_Closed;
            this.Hide();
        }

        // Event Close ForgetPass
        private void FormForgetPass_Closed(object sender, EventArgs e)
        {
            this.Show();
        }
        // Event Close HomePage
        private void FormHomePage_Closed(object sender, EventArgs e)
        {
            this.Show();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Account
{
    public partial class ForgetPass : Form
    {
        int codeOTP = 0;
        public ForgetPass()
        {
            InitializeComponent();
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSendOtp_Click(object sender, EventArgs e)
        {
            codeOTP=BLL.Account.ForgetPass.sendOTPToEmail(txtEmail.Text.Trim());
            if (codeOTP == 0)
            {
                txtEmail.Text = "";
                txtOtp.Text = "";
            }
        }

        private void btnAuthetic_Click(object sender, EventArgs e)
        {
            if (codeOTP==0)
            {
                txtEmail.Text = "";
                txtOtp.Text = "";
                return;
            }

            if (BLL.Account.ForgetPass.AuthenticationOTP(txtEmail.Text.Trim(), int.Parse(txtOtp.Text.Trim()), codeOTP))
            {
                this.Close();
            }
            else
            {
                MessageBox.Show("Gửi Không Thành Công");
            }
        }
    }

}

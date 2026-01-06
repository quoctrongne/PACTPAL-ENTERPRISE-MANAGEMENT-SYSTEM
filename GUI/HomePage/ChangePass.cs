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
    public partial class ChangePass : Form
    {
        private string username;
        public ChangePass(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            if(BLL.HomePage.ChangePass.handleChangePass(username, txtOldPass.Text.Trim(), txtNewPass.Text.Trim(), txtConfirm.Text.Trim()))
            {
                this.Close();
            }
        }
    }
}

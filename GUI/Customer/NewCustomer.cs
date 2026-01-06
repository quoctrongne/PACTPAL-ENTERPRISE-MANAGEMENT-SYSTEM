using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Customer
{
    public partial class NewCustomer : Form
    {
        private string EmpID;
        public NewCustomer(string username)
        {
            EmpID = username;
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddCus_Click(object sender, EventArgs e)
        {
            if (BLL.Customer.Customer.addCustomer(EmpID, txtCusName.Text.Trim(), txtCCCD.Text.Trim(), txtPhoneNum.Text.Trim(), txtAddress.Text.Trim()))
            {
                this.Close();
            }
        }
    }
}

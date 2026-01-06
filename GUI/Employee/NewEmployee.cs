using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppCNPM.BLL.Employee;
namespace AppCNPM.GUI.Employee
{
    public partial class NewEmployee : Form
    {
        public NewEmployee()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnExit.Visible = false;
            btnAdd.Visible = false;
           if( BLL.Employee.Employee.addEmployee(txtName.Text, txtRole.Text, txtGroup.Text, txtPhone.Text, txtAddress.Text, txtEmail.Text, txtCCCD.Text)){
                this.Close();
           }
            btnAdd.Visible = true;
            btnExit.Visible = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

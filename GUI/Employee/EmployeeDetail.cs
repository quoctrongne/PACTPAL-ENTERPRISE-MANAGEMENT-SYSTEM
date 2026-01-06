using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Employee
{
    public partial class EmployeeDetail : Form
    {
        private DTO.Employee Employee;
        private string Role;
        private bool checkChange = false;
        public EmployeeDetail(DTO.Employee emp,string Role)
        {
            this.Employee = emp;
            this.Role = Role;
            
            InitializeComponent();
            if (Role != "Quản Lý")
            {
                btnChange.Visible = false;
                btnRemove.Visible = false;
            }
            loadData(Employee);
            lockPanel();
        }

        private void lockPanel()
        {
            txtEmployeeID.Enabled = false;
            txtEmployeeName.Enabled = false;
            txtEmail.Enabled = false;
            txtAddress.Enabled = false;
            txtCCCD.Enabled = false;
            txtGroup.Enabled = false;
            txtPhoneNum.Enabled = false;
            txtRole.Enabled = false;
        }
        private void unLockPanle()
        {
            txtEmployeeName.Enabled = true;
            txtEmail.Enabled = true;
            txtAddress.Enabled = true;
            txtCCCD.Enabled = true;
            txtGroup.Enabled = true;
            txtPhoneNum.Enabled = true;
            txtRole.Enabled = true;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            GUI.Employee.ChangeRoleEmployee ce = new GUI.Employee.ChangeRoleEmployee(txtEmployeeID.Text, txtGroup.Text);
            ce.FormClosed += (sender, e) => 
            {
                this.Close();
            };
            ce.Show();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (!checkChange)
            {
                MessageBox.Show("Đã mở khoá thay đổi", "Thông Báo");
                unLockPanle();
                checkChange = true;

            }
            else
            {
                checkChange = false;

                DTO.Employee newEmployee = Employee;
                newEmployee.Name = txtEmployeeName.Text.Trim();
                newEmployee.Email = txtEmail.Text.Trim();
                newEmployee.Address = txtAddress.Text.Trim();
                newEmployee.CCCD = txtCCCD.Text.Trim();
                newEmployee.Group = txtGroup.Text.Trim();
                newEmployee.Role = txtRole.Text.Trim();
                newEmployee.Group = txtGroup.Text.Trim();

                if (BLL.Employee.Employee.changeEmployee(newEmployee))
                {
                    loadData(newEmployee);
                }
                else
                {
                    loadData(Employee);
                }
                lockPanel();
            }

        }
        private void loadData(DTO.Employee e)
        {
            txtEmployeeID.Text = e.ID;
            txtEmployeeName.Text = e.Name;
            txtEmail.Text = e.Email;
            txtAddress.Text = e.Address;
            txtCCCD.Text = e.CCCD;
            txtGroup.Text = e.Group;
            txtPhoneNum.Text = e.Phone;
            txtRole.Text = e.Role;
        }
    }
}

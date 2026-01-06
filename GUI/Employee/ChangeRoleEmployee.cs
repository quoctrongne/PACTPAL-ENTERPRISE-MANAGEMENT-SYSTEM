using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace AppCNPM.GUI.Employee
{
    public partial class ChangeRoleEmployee : Form
    {
        private string group;
        private string username;
        private LinkedList<string> ListEmployeeChange;
        public ChangeRoleEmployee(string username, string group)
        {
            this.group = group;
            this.username = username;
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            ListEmployeeChange = DAO.Employee.getEmployees(group, username);
            for (int i = 0; i < ListEmployeeChange.Count; i++)
            {
                cbbEm.Items.Add(ListEmployeeChange.ElementAt(i));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            DialogResult = MessageBox.Show("Bạn có chắc muốn chuyển hết khách hàng vào nhân viên " + cbbEm.SelectedItem.ToString() + " này không?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (DialogResult == DialogResult.Yes)
            {
                if (DAO.Employee.setRoleEmployeeOnDB(cbbEm.SelectedItem.ToString(), username))
                {
                    if (DAO.Employee.removeEmployeeOnDB(username))
                    {
                        MessageBox.Show("Đã xóa hoàn tất", "Thông Báo");
                    }
                }
            }
            else
            {
                 MessageBox.Show("Đã Hủy","Thông Báo");
            }
            this.Close();
        }
    }
}

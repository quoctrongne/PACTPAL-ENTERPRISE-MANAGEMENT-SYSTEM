using AppCNPM.DAO;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Employee;

public partial class Employee : Form
{
    string username;
    string role;
    int Height = int.Parse(ConfigurationManager.AppSettings["FontSize"]);
    LinkedList<DTO.Employee> ListEmployee = new LinkedList<DTO.Employee>();
    public Employee(string username, string role)
    {
        this.username = username;
        this.role = role;
        InitializeComponent();
        LoadFirst();
    }
    private void LoadFirst()
    {
        decentralizationRole();

        cbbFilter.Items.Clear();
        cbbFilter.Items.Add("Mã Tăng");
        cbbFilter.Items.Add("Mã Giảm");
        cbbFilter.Items.Add("Tên A->Z");
        cbbFilter.Items.Add("Tên Z->A");
        cbbFilter.SelectedItem = "Mã Tăng";

        LoadData();
    }
    private void decentralizationRole()
    {
        if (this.role == "Quản Lý")
        {
            lblTilte.Text += " " + this.role;
            btnAddEmployee.Visible = true;
        }
        else
        {
            lblTilte.Text += " Nhóm " + DAO.Account.getElementUser(username, "Nhom");
            btnAddEmployee.Visible = false;

        }
    }
    private void LoadData()
    {
        pnlEmployee.Controls.Clear();
        ListEmployee = BLL.Employee.Employee.getListEmployee(this.username, cbbFilter.SelectedItem.ToString(), txtSearch.Text.Trim());
        pnlEmployee.BorderStyle = BorderStyle.FixedSingle;

        for (int i = 0; i < ListEmployee.Count; i++)
        {
            pnlEmployee.Controls.Add(makePanel(ListEmployee.ElementAt(i), i));
        }
    }
    private Panel makePanel(DTO.Employee employee, int y)
    {
        Panel panel = new Panel();

        panel.Size = new System.Drawing.Size(1060, Height);
        panel.Location = new System.Drawing.Point(0, y * Height);
        panel.BackColor = System.Drawing.Color.Lavender;

        panel.Controls.Add(makeLabel(employee, employee.ID, 10, Height * 35 / 100));
        panel.Controls.Add(makeLabel(employee, employee.Name, 150, Height * 35 / 100));
        panel.Controls.Add(makeLabel(employee, employee.Phone, 500, Height * 35 / 100));
        panel.Controls.Add(makeLabel(employee, employee.Address, 750, Height * 35 / 100));

        panel.Click += (sender, e) => { Click_Employye(employee); };

        return panel;
    }
    // Tạo Các Label Chứa dự liệu
    private Label makeLabel(DTO.Employee employee, string text, int x, int y)
    {
        Label label = new Label();

        label.Text = text;
        label.AutoSize = true;
        label.Location = new System.Drawing.Point(x, y);
        label.BackColor = System.Drawing.Color.Lavender;
        label.ForeColor = Color.Black;
        label.Font = new System.Drawing.Font("Segoe UI", 12 * Height / 80, FontStyle.Regular);
        label.Click += (sender, e) => { Click_Employye(employee); };

        return label;
    }
    // Chi Tiết Nhân Sự
    private void Click_Employye(DTO.Employee employee)
    {
        GUI.Employee.EmployeeDetail frm = new GUI.Employee.EmployeeDetail(employee, this.role);
        frm.FormClosed += (sender, e) => { LoadData(); this.Show(); };
        frm.Show();
        this.Hide();

    }
    private void btnAddEmployee_Click(object sender, EventArgs e)
    {
        GUI.Employee.NewEmployee frm = new GUI.Employee.NewEmployee();
        frm.FormClosed += (sender, e) => { LoadData(); this.Show(); };
        frm.Show();
        this.Hide();
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        LoadData();
    }

    private void cbbFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadData();

    }
    private void btnStatistical_Click_1(object sender, EventArgs e)
    {

        DataTable dt = BLL.Employee.Staticstical.getTableStaticstical(ListEmployee, dtpTimeBegin.Value, dtpTimeEnd.Value);
        dgvStatistical.DataSource = dt;
        dgvStatistical.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }
}

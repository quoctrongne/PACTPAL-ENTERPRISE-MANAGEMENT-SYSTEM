using AppCNPM.GUI.Card;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AppCNPM.GUI.HomePage
{
    public partial class HomePage : Form
    {

        private Form CurrentFormChild;
        private Button CurentButton;
        private string username;
        private string role;
        private string name;
        public HomePage(string username)
        {
            this.username = username;
            role = DAO.Account.getElementUser(username, "ChucVu");
            this.name = DAO.Account.getElementUser(username, "TenNhanVien");
            InitializeComponent();
            LoadFirst();

        }
        private void LoadFirst()
        {
            decentralizationRole();
            LoadDataSummaryContract();

            CurentButton = btnHomepage;
            panel1.Visible = false;

            lblRole.Text = role;
            lblName.Text = name;

            lblWelcome.Text += name.Split(" ")[name.Split(" ").Length-1];



        }
        // Decentralization Roles
        private void decentralizationRole()
        {
            if (this.role == "Quản Lý")
            {

            }
            else if (this.role == "Trưởng Phòng")
            {

            }
            else if (this.role == "Nhân Viên")
            {
                btnEmployee.Click -= btnEmployee_Click;
                btnEmployee.ForeColor = Color.White;
                btnEmployee.BackColor = Color.Lavender;
            }
            else
            {

            }
        }
        // Trans Color Button
        private void changeColorButton(Button btn)
        {
            if (btn == CurentButton)
            {
                return;
            }
            btn.BackColor = Color.CornflowerBlue;
            btn.ForeColor = Color.White;
            CurentButton.BackColor = Color.Transparent;
            CurentButton.ForeColor = Color.Gray;
            CurentButton = btn;
            panel1.Visible = false;

        }
        // Trans Form
        private void openChildForm(Form ChildForm)
        {
            if (CurrentFormChild != null)
            {
                CurrentFormChild.Close();
            }
            CurrentFormChild = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ChildForm);
            pnlContent.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();

        }
        // Form Login
        private void btnHomepage_Click(object sender, EventArgs e)
        {
            if (CurrentFormChild != null)
            {
                CurrentFormChild.Close();
            }
            changeColorButton(btnHomepage);
        }
        // Form Contract
        private void btnContract_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI.Contract.Contract(username, role));
            changeColorButton(btnContract);
        }
        //Form Customer
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI.Customer.Customer(username, role));
            changeColorButton(btnCustomer);
        }
        // Form Card
        private void btnCard_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI.Card.CardType(username, role));
            changeColorButton(btnCard);
        }
        // Form Report
        private void btnReport_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI.Report.Report(username, role));
            changeColorButton(btnReport);
        }
        //Form Employee
        private void btnEmployee_Click(object sender, EventArgs e)
        {
            if (role == "Nhân Viên")
            {
                MessageBox.Show("Bạn không đủ quyền truy cập", "Thông Báo");
            }
            else
            {
                openChildForm(new GUI.Employee.Employee(username, role));
                changeColorButton(btnEmployee);
            }

        }
        // Form Event
        private void btnEvent_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI.Event.Event(role));
            changeColorButton(btnEvent);
        }
        // Hide
        private void btnDropdown_Click(object sender, EventArgs e)
        {
            if (panel1.Visible)
            {
                panel1.Visible = false;
            }
            else
            {
                panel1.Visible = true;
            }
        }

        // Drop Infor User

        // Form Info
        private void btnInfo_Click(object sender, EventArgs e)
        {
            this.Hide();
            GUI.HomePage.UserInfo frm = new GUI.HomePage.UserInfo(username);
            frm.Show();
            frm.FormClosed += FormUserInfo_Closed;
        }
        private void FormUserInfo_Closed(object sender, EventArgs e)
        {
            this.Show();
        }

        // Form ChangePass
        private void btnChangePass_Click(object sender, EventArgs e)
        {
            GUI.HomePage.ChangePass frm = new GUI.HomePage.ChangePass(username);
            frm.Show();
            frm.FormClosed += FormChangePass_Closed;
        }
        private void FormChangePass_Closed(object sender, EventArgs e)
        {
            this.Show();
        }

        // Form Logout
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadDataSummaryContract()
        {
            lblMonth.Text = "Hồ Sơ Tháng " + DateTime.Now.Month.ToString();
            txtSumContract.Text = DAO.Contract.getNewCon(username).ToString();
            txtSumCustomer.Text = DAO.Contract.getNewCus(username).ToString();
            txtSumCard.Text = DAO.Contract.getNewCard(username).ToString();
            txtExpContract.Text = DAO.Contract.getExcon(username).ToString();
            txtRev.Text = DAO.Contract.getRev(username).ToString();
            txtRe_Si.Text = DAO.Contract.getRe_Si(username).ToString();

        }
    }
}

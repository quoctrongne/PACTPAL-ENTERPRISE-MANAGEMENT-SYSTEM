using Irony.Parsing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Customer
{
    public partial class Customer : Form
    {

        private string username;
        private string role;
        private LinkedList<DTO.Customer> ListCustomer;
        private int HegitPanel = int.Parse(ConfigurationManager.AppSettings["FontSize"]);
        public Customer(string username,string role)
        {
            this.username = username;
            this.role = role;
            InitializeComponent();
            LoadFirst();
        }
        private void LoadFirst()
        {
            cbbFilter.Items.Clear();
            cbbFilter.Items.Add("Mã Tăng");
            cbbFilter.Items.Add("Mã Giảm");
            cbbFilter.Items.Add("Đã Ký");
            cbbFilter.Items.Add("Chưa Ký");
            cbbFilter.Items.Add("Bronze");
            cbbFilter.Items.Add("Silver");
            cbbFilter.Items.Add("Gold");
            cbbFilter.Items.Add("Platinum");
            cbbFilter.SelectedItem = "Mã Tăng";
        }
        private void LoadData()
        {
            pnlCus.Controls.Clear();
            ListCustomer = BLL.Customer.Customer.getCustomers(username, cbbFilter.SelectedItem.ToString(), txtSearch.Text.Trim());
            for (int i = 0; i < ListCustomer.Count; i++)
            {
                pnlCus.Controls.Add(makePanel(ListCustomer.ElementAt(i), i));
            }
        }
        private static Color GetColorForRank(string rank)
        {
            switch (rank)
            {
                case "Platium":
                    return Color.FromArgb(111, 176, 154);
                case "Gold":
                    return Color.LightYellow;
                case "Silver":
                    return Color.Silver;
                default:
                    return Color.FromArgb(234, 194, 187);
            }
        }
        private Panel makePanel(DTO.Customer customer, int y)
        {
            Panel panel = new Panel();

            panel.Size = new System.Drawing.Size(1060, HegitPanel);
            panel.Location = new System.Drawing.Point(0, y * HegitPanel);
            
            panel.BackColor = GetColorForRank(customer.Rank);

            panel.Controls.Add(makeLabel(customer, customer.ID, 10, HegitPanel*35/100));
            panel.Controls.Add(makeLabel(customer, customer.Name, 250, HegitPanel * 35 / 100));
            panel.Controls.Add(makeLabel(customer, customer.Phone, 550, HegitPanel * 35 / 100));
            panel.Controls.Add(makeLabel(customer, customer.State, 850, HegitPanel * 35 / 100));

            panel.Click += (sender, e) => { Click_CustomerDetail(customer); };

            return panel;
        }
        // Tạo Các Label Chứa dự liệu
        private Label makeLabel(DTO.Customer customer, string text, int x, int y)
        {
            Label label = new Label();

            label.Text = text;
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, y);
            label.BackColor = GetColorForRank(customer.Rank);
            label.Font = new System.Drawing.Font("Sogeo UI", 12*HegitPanel/80, FontStyle.Regular);
            label.ForeColor = Color.Black;

            label.Click += (sender, e) => { Click_CustomerDetail(customer); };

            return label;
        }
        // Chi Tiết Nhân Sự
        private void Click_CustomerDetail(DTO.Customer customer)
        {
            GUI.Customer.CustomerDetail frm = new GUI.Customer.CustomerDetail(customer, role);
            frm.FormClosed += (sender, e) => { LoadData(); };
            frm.Show();

        }
        private void btnAddCus_Click(object sender, EventArgs e)
        {
            GUI.Customer.NewCustomer frm = new GUI.Customer.NewCustomer(username);
            frm.FormClosed += (sender, e) => { LoadData(); };
            frm.Show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();

        }

        private void cbbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}

using ClosedXML.Excel;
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
    public partial class CustomerDetail : Form
    {
        private DTO.Customer newCustomer = new DTO.Customer();
        private DTO.Customer customer;
        private bool checkChange = false;
        private int Height = int.Parse(ConfigurationManager.AppSettings["FontSize"]);
        private string typeDate = ConfigurationManager.AppSettings["TypeDate"];
        private string role;
        public CustomerDetail(DTO.Customer cus, string role)
        {
            this.role = role;
            customer = cus;
            InitializeComponent();
            loadData(customer);
            LoadDataContract(customer.ID);
            lockPanel();
            if (role != "Quản Lý")
            {
                btnRemoveCus.Visible = false;
            }

        }
        private void lockPanel()
        {
            txtCusID.Enabled = false;
            txtCusName.Enabled = false;
            txtCCCD.Enabled = false;
            txtPhoneNum.Enabled = false;
            txtAddress.Enabled = false;
            txtRank.Enabled = false;
        }
        private void unLockPanel()
        {
            txtCusName.Enabled = true;
            txtCCCD.Enabled = true;
            txtPhoneNum.Enabled = true;
            txtAddress.Enabled = true;

            txtAddress.ReadOnly = false;
            txtPhoneNum.ReadOnly = false;
            txtCCCD.ReadOnly = false;
            txtCusName.ReadOnly = false;
        }
        private void loadData(DTO.Customer c)
        {
            txtCusID.Text = c.ID;
            txtCusName.Text = c.Name;
            txtAddress.Text = c.Address;
            txtCCCD.Text = c.CCCD;
            txtPhoneNum.Text = c.Phone;
            txtRank.Text = c.Rank;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRemoveCus_Click(object sender, EventArgs e)
        {
            if (BLL.Customer.Customer.removeCustomer(customer.ID))
            {
                this.Close();
            }
        }

        private void btnChangeCus_Click(object sender, EventArgs e)
        {
            if (!checkChange)
            {
                MessageBox.Show("Đã mở khoá thay đổi", "Thông Báo");
                unLockPanel();
                checkChange = true;

            }
            else
            {
                newCustomer.Name = txtCusName.Text.Trim();
                newCustomer.CCCD = txtCCCD.Text.Trim();
                newCustomer.Phone = txtPhoneNum.Text.Trim();
                newCustomer.Address = txtAddress.Text.Trim();

                newCustomer.ID = customer.ID;
                newCustomer.Rank = customer.Rank;
                newCustomer.State = customer.State;
                newCustomer.EmpID = customer.EmpID;

                if (BLL.Customer.Customer.changeCustomer(newCustomer))
                {
                    loadData(newCustomer);
                }
                else
                {
                    loadData(customer);
                }
                lockPanel();
                checkChange = false;
            }
        }
        private void LoadDataContract(string CustomerID)
        {
            pnlContract.Controls.Clear();
            pnlContract.BorderStyle = BorderStyle.FixedSingle;
            LinkedList<DTO.Contract> ListContract = DAO.Contract.getContractOnDB(CustomerID);
            for (int i = 0; i < ListContract.Count; i++)
            {
                pnlContract.Controls.Add(makePanel(ListContract.ElementAt(i), i));
            }
        }
        private Panel makePanel(DTO.Contract contract, int y)
        {
            Panel panel = new Panel();

            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Size = new System.Drawing.Size(pnlContract.Width, Height);
            panel.Location = new System.Drawing.Point(0, y * Height);
            if (contract.State.ToLower() == "còn thời hạn")
            {
                panel.BackColor = Color.LightGreen;
            }
            else if (contract.State.ToLower() == "sắp hết hạn")
            {
                panel.BackColor = Color.LightYellow;
            }
            else if (contract.State.ToLower() == "hết hạn")
            {
                panel.BackColor = Color.LightPink;
            }

            panel.Controls.Add(makeLabel(contract, contract.ID, 10, Height * 35 / 100));
            panel.Controls.Add(makeLabel(contract, contract.CustomerName, 150, Height * 35 / 100));
            panel.Controls.Add(makeLabel(contract, contract.SignDay.ToString(typeDate), 500, Height * 35 / 100));
            panel.Controls.Add(makeLabel(contract, contract.ExpDay.ToString(typeDate), 750, Height * 35 / 100));

            panel.Click += (sender, e) => { Click_ContractMini(contract); };

            return panel;
        }
        // Tạo Các Label Chứa dự liệu
        private Label makeLabel(DTO.Contract contract, string text, int x, int y)
        {
            Label label = new Label();

            label.Text = text;
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, y);

            if (contract.State == "Còn thời hạn")
            {
                label.BackColor = Color.LightGreen;
            }
            else if (contract.State == "Sắp hết hạn")
            {
                label.BackColor = Color.LightYellow;
            }
            else if (contract.State == "Hết hạn")
            {
                label.BackColor = Color.LightPink;
            }

            label.ForeColor = Color.Black;
            label.Font = new System.Drawing.Font("Segoe UI", 12 * Height / 80, FontStyle.Regular);
            label.Click += (sender, e) => { Click_ContractMini(contract); };

            return label;
        }
        private void Click_ContractMini(DTO.Contract contract)
        {
            GUI.Contract.ContractDetail frm = new GUI.Contract.ContractDetail(contract, this.role);
            frm.FormClosed += (sender, e) => { LoadDataContract(customer.ID); this.Show(); };
            frm.Show();
            this.Hide();

        }

        private void btnAddContract_Click(object sender, EventArgs e)
        {
            GUI.Contract.NewContract frm = new GUI.Contract.NewContract(customer.ID);
            frm.Show();
            frm.FormClosed += (sender, e) =>
            {
                loadData(customer);
                LoadDataContract(customer.ID);
            };
        }
    }
}

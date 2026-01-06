using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using static System.Windows.Forms.AxHost;
namespace AppCNPM.GUI.Contract
{
    public partial class Contract : Form
    {
        private string username;
        private string role;
        private int Height = int.Parse(ConfigurationManager.AppSettings["FontSize"]);
        private string typeDate = ConfigurationManager.AppSettings["typeDate"];
        private LinkedList<DTO.Contract> ListContract;

        public Contract(string username, string role)
        {
            this.username = username;
            this.role = role;
            InitializeComponent();
            LoadFirst();

        }
        private void LoadFirst()
        {
            ListContract = new LinkedList<DTO.Contract>();

            cbbFilter.Items.Clear();
            cbbFilter.Items.Add("Mã Tăng");
            cbbFilter.Items.Add("Mã Giảm");
            cbbFilter.Items.Add("Ngày Ký Kết Sớm Nhất");
            cbbFilter.Items.Add("Ngày Ký Kết Trễ Nhất");
            cbbFilter.Items.Add("Ngày Hết Hạn Sớm Nhất");
            cbbFilter.Items.Add("Ngày Hết Trễ Nhất");
            cbbFilter.Items.Add("Còn thời hạn");
            cbbFilter.Items.Add("Sắp hết hạn");
            cbbFilter.Items.Add("Hết hạn");
            cbbFilter.SelectedItem = "Mã Tăng";
        }
        private void LoadData()
        {
            pnlContract.Controls.Clear();
            ListContract = BLL.Contract.Contract.getListContract(this.username, cbbFilter.SelectedItem.ToString(), txtSearch.Text.Trim());
            pnlContract.BorderStyle = BorderStyle.FixedSingle;

            for (int i = 0; i < ListContract.Count; i++)
            {
                pnlContract.Controls.Add(makePanel(ListContract.ElementAt(i), i));
            }
        }
        private Panel makePanel(DTO.Contract contract, int y)
        {
            Panel panel = new Panel();

            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Size = new System.Drawing.Size(1060, Height);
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

            panel.Click += (sender, e) => { Click_Contract(contract); };

            return panel;
        }
        // Tạo Các Label Chứa dự liệu
        private Label makeLabel(DTO.Contract contract, string text, int x, int y)
        {
            Label label = new Label();

            label.Text = text;
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, y);

            if (contract.State.ToLower() == "còn thời hạn")
            {
                label.BackColor = Color.LightGreen;
            }
            else if (contract.State.ToLower() == "sắp hết hạn")
            {
                label.BackColor = Color.LightYellow;
            }
            else if (contract.State.ToLower() == "hết hạn")
            {
                label.BackColor = Color.LightPink;
            }

            label.ForeColor = Color.Black;
            label.Font = new System.Drawing.Font("Segoe UI", 12 * Height / 80, FontStyle.Regular);
            label.Click += (sender, e) => { Click_Contract(contract); };

            return label;
        }
        // Chi Tiết Nhân Sự
        private void Click_Contract(DTO.Contract contract)
        {
            GUI.Contract.ContractDetail frm = new GUI.Contract.ContractDetail(contract, this.role);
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
    }
}

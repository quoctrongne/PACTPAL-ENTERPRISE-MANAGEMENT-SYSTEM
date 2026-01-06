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

namespace AppCNPM.GUI.Contract
{
    public partial class ContractDetail : Form
    {
        int Height = int.Parse(ConfigurationManager.AppSettings["FontSize"]);
        private DTO.Contract contract;
        private DTO.Contract newContract;
        private string role;
        private bool checkChange = false;

        public ContractDetail(DTO.Contract contract, string role)
        {
            this.role = role;
            this.contract = contract;
            InitializeComponent();

            loadData(contract);
            lockPanel();

            if (role != "Quản Lý")
            {
                btnRemove.Visible = false;
            }
        }

        private void lockPanel()
        {
            txtContractID.Enabled = false;
            txtCusID.Enabled = false;
            txtCusName.Enabled = false;
            dtpSignDay.Enabled = false;
            dtpExpDay.Enabled = false;
            txtSumAmount.Enabled = false;
        }
        private void unLockPanle()
        {
            dtpSignDay.Enabled = true;
            dtpExpDay.Enabled = true;
            txtSumAmount.Enabled = true;
        }
        private void loadData(DTO.Contract c)
        {
            txtCusName.Text = c.CustomerName;
            txtContractID.Text = c.ID;
            txtCusID.Text = c.CusID;
            dtpSignDay.Value = c.SignDay;
            dtpExpDay.Value = c.ExpDay;
            txtSumAmount.Text = c.TotalPrice;
            LoadDataCard(c.ID);
        }
        private void btnRemove_Click_1(object sender, EventArgs e)
        {
            if (BLL.Contract.Contract.removeContract(contract.ID, role))
            {
                this.Close();
            }
        }
        private void btnChange_Click_1(object sender, EventArgs e)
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
                DTO.Contract c = contract;

                if (BLL.Contract.Contract.changeContract(c, dtpSignDay.Value,dtpExpDay.Value,txtSumAmount.Text))
                {

                }
                else
                {
                    loadData(contract);
                }
                lockPanel();
            }
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadDataCard(string ContractID)
        {
            pnlCards.Controls.Clear();
            LinkedList<LinkedList<string>> ListCard_Contract = DAO.Card.getCard_ContractOnDB(ContractID);
            for (int i = 0; i < ListCard_Contract.Count; i++)
            {
                PanelOfCard_Contract(ListCard_Contract.ElementAt(i), i * Height / 2);
            }
        }
        private void PanelOfCard_Contract(LinkedList<string> List,int y)
        {

            Panel panel = new Panel();
            panel.BackColor = Color.Lavender;
            panel.Location = new Point(0, y);
            panel.Size = new Size(650, Height/2);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Tag = List.ElementAt(0);

            Label lblCardType = new Label();
            lblCardType.Text = "Loại: " + List.ElementAt(1);
            lblCardType.Font = new Font("Segoe UI", 13*Height/80, FontStyle.Regular);
            lblCardType.Location = new Point(5, 0);
            lblCardType.AutoSize = true;

            Label lblDiscount = new Label();
            lblDiscount.Text = "KM: " + List.ElementAt(2) + "%";
            lblDiscount.Font = new Font("Segoe UI", 13 * Height / 80, FontStyle.Regular);
            lblDiscount.Location = new Point(pnlCards.Width / 3,0);
            lblDiscount.AutoSize = true;
            lblDiscount.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            Label lblQuantity = new Label();
            lblQuantity.Text = "SL:" + List.ElementAt(3);
            lblQuantity.Font = new Font("Segoe UI", 13 * Height / 80, FontStyle.Regular);
            lblQuantity.Location = new Point(pnlCards.Width * 2 / 3, 0);
            lblQuantity.AutoSize = true;
            lblQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            panel.Controls.Add(lblCardType);
            panel.Controls.Add(lblDiscount);
            panel.Controls.Add(lblQuantity);

            if (role == "Quản Lý")
            {
                Label cross = new Label();
                Button btnCross = new Button();
                btnCross.Text = "x";
                btnCross.Font = new Font("Segoe UI", 13 * Height / 80, FontStyle.Bold);
                btnCross.Location = new Point(pnlCards.Width - 75, -3);
                btnCross.AutoSize = true;
                btnCross.Tag = List.ElementAt(1);
                btnCross.BackColor = Color.RoyalBlue;
                btnCross.ForeColor = Color.White;
                btnCross.Click += (sender, e) => { if (BLL.Card.Card.removerCard_Contract(List.ElementAt(0))) { loadData(contract); LoadDataCard(contract.ID); }; };
                panel.Controls.Add(btnCross);
            }

            pnlCards.Controls.Add(panel);
        }
    }
}

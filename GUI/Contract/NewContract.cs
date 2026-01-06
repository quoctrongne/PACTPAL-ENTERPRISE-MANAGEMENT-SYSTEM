using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace AppCNPM.GUI.Contract
{
    public partial class NewContract : Form
    {
        private LinkedList<string> listCard = new LinkedList<string>();
        private string CustomerID;
        private string newContractID;
        private int Height = int.Parse(ConfigurationManager.AppSettings["FontSize"]);
        public NewContract(string customer)
        {
            this.CustomerID = customer;
            newContractID = DAO.Contract.getNewContractID();
            InitializeComponent();
            LoadDataCard(customer);
            dtpExp.Value = DateTime.Now;
            dtpSign.Value = DateTime.Now;

        }

        private void btnAddCard_Click(object sender, EventArgs e)
        {
            GUI.Contract.NewCardInContract frm = new GUI.Contract.NewCardInContract(newContractID);
            frm.Show();
            frm.FormClosed += (sender, e) => { LoadDataCard(newContractID); };

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (listCard.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm thẻ","Thông Báo");
                return ;
            }
            if (BLL.Contract.Contract.addContract(newContractID,CustomerID,dtpSign.Value,dtpExp.Value,txtSumAmount.Text))
            {
                this.Close();
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Bạn có chắc muốn hủy không", "Thông Báo", MessageBoxButtons.YesNo);
            if (DialogResult == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void LoadDataCard(string ContractID)
        {
            pnlCards.Controls.Clear();
            listCard = new LinkedList<string>();
            LinkedList<LinkedList<string>> ListCard_Contract = DAO.Card.getCard_ContractOnDB(ContractID);
            for (int i = 0; i < ListCard_Contract.Count; i++)
            {
                listCard.AddLast(ListCard_Contract.ElementAt(i).ElementAt(0));
                PanelOfCard_Contract(ListCard_Contract.ElementAt(i), i * Height);
            }
        }
        private void PanelOfCard_Contract(LinkedList<string> List, int y)
        {

            Panel panel = new Panel();
            panel.BackColor = Color.Lavender;
            panel.Location = new Point(0, y);
            panel.Size = new Size(1083, Height);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Tag = List.ElementAt(0);

            Label lblCardType = new Label();
            lblCardType.Text = "Loại: " + List.ElementAt(1);
            lblCardType.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            lblCardType.Location = new Point(5, 0);
            lblCardType.AutoSize = true;

            Label lblDiscount = new Label();
            lblDiscount.Text = "KM: " + List.ElementAt(2) + "%";
            lblDiscount.Font = new Font("Segoe UI", 13 *Height/80, FontStyle.Regular);
            lblDiscount.Location = new Point(pnlCards.Width / 3, 0);
            lblDiscount.AutoSize = true;
            lblDiscount.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            Label lblQuantity = new Label();
            lblQuantity.Text = "SL:" + List.ElementAt(3);
            lblQuantity.Font = new Font("Segoe UI", 13 * Height / 80, FontStyle.Regular);
            lblQuantity.Location = new Point(pnlCards.Width * 2 / 3, 0);
            lblQuantity.AutoSize = true;
            lblQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Top;


            Label cross = new Label();
            Button btnCross = new Button();
            btnCross.Text = "x";
            btnCross.Font = new Font("Segoe UI", 13 * Height / 80, FontStyle.Bold);
            btnCross.Location = new Point(pnlCards.Width - 75, -3);
            btnCross.AutoSize = true;
            btnCross.Tag = List.ElementAt(1);
            btnCross.BackColor = Color.RoyalBlue;
            btnCross.ForeColor = Color.White;
            btnCross.Click += (sender, e) => { if (BLL.Card.Card.removerCard_Contract(List.ElementAt(0))) { LoadDataCard(newContractID); }; };

            panel.Controls.Add(lblCardType);
            panel.Controls.Add(lblDiscount);
            panel.Controls.Add(lblQuantity);
            panel.Controls.Add(btnCross);

            pnlCards.Controls.Add(panel);
        }
    }
}

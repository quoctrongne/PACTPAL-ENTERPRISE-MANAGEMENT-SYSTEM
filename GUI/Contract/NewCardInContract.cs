using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Contract
{
    public partial class NewCardInContract : Form
    {
        private LinkedList<DTO.Card> ListCard;
        private string ContractID;
        public NewCardInContract(string ContractID)
        {
            this.ContractID = ContractID;
            ListCard = DAO.Card.getTypeCardOnDB();
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            for (int i = 0; i < ListCard.Count; i++)
            {
                cbbCardType.Items.Add(ListCard.ElementAt(i).Type);
            }
            if (ListCard.Count > 0) 
            {
                cbbCardType.SelectedItem = ListCard.ElementAt(0).Type;
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (BLL.Card.Card.addCard_Contract(txtQuantity.Text.Trim(),txtDiscount.Text.Trim(), cbbCardType.SelectedItem.ToString(), ContractID))
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

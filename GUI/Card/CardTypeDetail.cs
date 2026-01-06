using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace AppCNPM.GUI.Card
{
    public partial class CardTypeDetail : Form
    {
        private DTO.Card c = new DTO.Card();
        private DTO.Card card;
        private string role;
        private string oldCard;
        private bool checkchange = false;
        public CardTypeDetail(DTO.Card card, string role)
        {
            this.card = card;
            this.role = role;
            oldCard = card.Type;
            InitializeComponent();
            if (role != "Quản Lý")
            {
                btnChangeCard.Visible = false;
                btnRemoveCard.Visible = false;
            }
            lockPanel();
            LoadData(card);
        }
        private void LoadData(DTO.Card card)
        {
            txtCardType.Text = card.Type;
            txtDes.Text = card.Des;
            loadCardImageOnPicBox(card.Image);
        }
        private void loadCardImageOnPicBox(byte[] img)
        {
            if (img != null)
            {
                using (MemoryStream ms = new MemoryStream(img))
                {
                    picCard.Image = Image.FromStream(ms);
                }
            }
        }
        private void lockPanel()
        {
            txtCardType.Enabled = false;
            txtDes.Enabled = false;
            btnLoadCard.Visible = false;
        }
        private void unLockPanel()
        {
            txtCardType.Enabled = true;
            txtDes.Enabled = true;
            btnLoadCard.Visible = true;
        }
        private void btnLoadCard_Click(object sender, EventArgs e)
        {
            c.Image = BLL.LoadImage.loadImageDevice();
            if (c.Image != null )
            {
                loadCardImageOnPicBox(c.Image);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRemoveCard_Click(object sender, EventArgs e)
        {
            if (BLL.Card.Card.removeCard(card.Type))
            {
                this.Close();
            }
        }

        private void btnChangeCard_Click(object sender, EventArgs e)
        {
            if (!checkchange)
            {
                MessageBox.Show("Đã mở khóa thay đổi.", "Thông Báo");
                checkchange = true;
                unLockPanel();
            }
            else
            {
                c.Type = txtCardType.Text.Trim();
                c.Des = txtDes.Text.Trim();
                if (BLL.Card.Card.changeCard(c, oldCard))
                {

                }
                else
                {
                    LoadData(card);
                    loadCardImageOnPicBox(card.Image);
                }
                checkchange = false;
                lockPanel();
            }
        }
    }
}

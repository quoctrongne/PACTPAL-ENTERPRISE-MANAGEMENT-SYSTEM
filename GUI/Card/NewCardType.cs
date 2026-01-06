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
    public partial class NewCardType : Form
    {
        byte[] NewImage;
        public NewCardType()
        {
            InitializeComponent();
        }

        private void btnCancelCard_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddCard_Click(object sender, EventArgs e)
        {
            if (BLL.Card.Card.addCardOnDB(txtCardType.Text, txtDes.Text, NewImage))
            {
                this.Close();
            }
        }

        private void btnLoadCard_Click(object sender, EventArgs e)
        {
            NewImage = BLL.LoadImage.loadImageDevice();
            if (NewImage != null)
            {
                using (MemoryStream ms = new MemoryStream(NewImage))
                {
                    picCard.Image = Image.FromStream(ms);

                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Event
{
    public partial class NewEvent : Form
    {
        byte[] NewEventImage = null;
        public NewEvent()
        {
            InitializeComponent();

            dtpStartDay.Value = DateTime.Now;
            dtpEndDay.Value = DateTime.Now;
        }
        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            
            if (txtEventName.Text.Trim() == "" || txtDes.Text == "")
            {
                MessageBox.Show("Vui lòng không để trống thông tin", "Thông Báo");
                return;
            }
            if (BLL.Event.Event.addEventOnDB(txtEventName.Text, txtDes.Text , dtpStartDay.Value, dtpEndDay.Value, NewEventImage))
            {
                this.Close();
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            NewEventImage = BLL.LoadImage.loadImageDevice();
            if (NewEventImage != null)
            using (MemoryStream ms = new MemoryStream(NewEventImage))
            {
                picEvent.Image = Image.FromStream(ms);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

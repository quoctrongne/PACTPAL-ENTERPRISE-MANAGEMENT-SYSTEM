using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace AppCNPM.GUI.Event
{
    public partial class EventDetail : Form
    {
        private DTO.Event events;
        private string role;
        private bool check;
        private byte[] EventImage;
        private byte[] NewEventImage;
        public EventDetail(DTO.Event events, string role)
        {
            this.role = role;
            this.events = events;
            this.check = false;
            this.EventImage = DAO.Event.getEventImageOnDB(events.ID);
            InitializeComponent();
            decentralizationRole();
            LoadData();
            lockPanel();
            loadEventImageOnPicBox(EventImage);

        }
        private void loadEventImageOnPicBox(byte[] img)
        {
            if (img != null)
            {
                using (MemoryStream ms = new MemoryStream(img))
                {
                    picEvent.Image = Image.FromStream(ms);
                }
            }
            
        }
        private void decentralizationRole()
        {
            if (role != "Quản Lý")
            {
                btnChangeEvent.Visible = false;
                btnDeleteEvent.Visible = false;
            }
            else
            {
                btnChangeEvent.Visible = true;
                btnDeleteEvent.Visible = true;
            }
        }
        private void LoadData()
        {
            txtEventName.Text = events.Name;
            dtpStartDay.Value = events.StartDay;
            dtpEndDay.Value = events.EndDay;
            txtDes.Text = events.Des;
        }
        private void lockPanel()
        {
            txtEventName.Enabled = false;
            txtDes.Enabled = false;
            dtpStartDay.Enabled = false;
            dtpEndDay.Enabled = false;
            btnLoadImage.Visible = false;
        }
        private void unLockPanel()
        {
            txtEventName.Enabled = true;
            txtDes.Enabled = true;
            dtpStartDay.Enabled = true;
            dtpEndDay.Enabled = true;
            btnLoadImage.Visible = true;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChangeEvent_Click_1(object sender, EventArgs e)
        {
            if (check == false)
            {
                unLockPanel();
                check = true;
                MessageBox.Show("Đã cho phép thay đổi thông tin");
            }
            else
            {

                    lockPanel();
                if (txtEventName.Text.Trim() == "" || txtDes.Text == "")
                {
                    MessageBox.Show("Vui lòng không để trống thông tin", "Thông Báo");
                    return;
                }
                DTO.Event newEvent = new DTO.Event();
                newEvent.ID = events.ID;
                newEvent.Name = txtEventName.Text.Trim();
                newEvent.Des = txtDes.Text.Trim();
                newEvent.StartDay = dtpStartDay.Value;
                newEvent.EndDay = dtpEndDay.Value;
                newEvent.Image = NewEventImage;
                if (BLL.Event.Event.updateEvent(newEvent))
                {
                    //txtEventName.Text = events.Name;
                    //txtDes.Text = events.Des;
                    //dtpStartDay.Value = events.StartDay;
                    //dtpEndDay.Value = events.EndDay;
                    loadEventImageOnPicBox(NewEventImage);
                }
                else
                {
                    LoadData();
                    loadEventImageOnPicBox(EventImage);
                }
                check = false;

            }
        }
        private void btnDeleteEvent_Click_1(object sender, EventArgs e)
        {
            if (BLL.Event.Event.removeEvent(events.ID))
            {
                this.Close();
            }
        }
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            NewEventImage = BLL.LoadImage.loadImageDevice();
            loadEventImageOnPicBox(NewEventImage);
        }
    }
}

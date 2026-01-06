using AppCNPM.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Event
{
    public partial class Event : Form
    {
        private int HeightPanelEvent = 120;
        private string role;
        LinkedList<DTO.Event> ListEvent;

        public Event(string role)
        {
            this.role = role;
            InitializeComponent();
            LoadFirst();
        }

        // Load First
        private void LoadFirst()
        {
            decentralizationRole();
            cbbFilter.Items.Clear();
            cbbFilter.Items.Add("Mã Tăng");
            cbbFilter.Items.Add("Mã Giảm");
            cbbFilter.Items.Add("Ngày Bắt Đầu Sớm Nhất");
            cbbFilter.Items.Add("Ngày Bắt Đầu Trễ Nhất");
            cbbFilter.Items.Add("Ngày Kết Thúc Sớm Nhất");
            cbbFilter.Items.Add("Ngày Kết Thúc Trễ Nhất");
            cbbFilter.SelectedItem = "Mã Tăng";
            btnNewEvent.Location = new Point(273, 113);

            LoadData();
        }
        // decentralization Role
        private void decentralizationRole()
        {
            if (role != "Quản Lý")
            {
                btnNewEvent.Visible = false;
            }
        }
        // Load Full Event 
        private void LoadData()
        {
            pnlListEvent.Controls.Clear();
            ListEvent = DAO.Event.getEventsNonImageOnDB(cbbFilter.SelectedItem.ToString(), txtSearch.Text);
            for (int i = 0; i < ListEvent.Count; i++)
            {
                pnlListEvent.Controls.Add(makePanel(ListEvent.ElementAt(i), i * HeightPanelEvent));
            }


        }
        // Make Panel
        private Panel makePanel(DTO.Event events, int y)
        {
            Panel Panel = new Panel();
            Panel.Location = new Point(0, y);
            Panel.Size = new Size(1060, HeightPanelEvent);
            Panel.BackColor = Color.Lavender;
            Panel.Text = "OK";
            Panel.BorderStyle = BorderStyle.FixedSingle;
            Panel.Controls.Add(makeLabel(events));
            Panel.Click += (sender, e) => LoadEventClick(sender, e, events);

            return Panel;
        }
        private System.Windows.Forms.Label makeLabel(DTO.Event events)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = events.Name;
            label.Font = label.Font = new Font("Segoe UI", HeightPanelEvent * 12 / 100, FontStyle.Regular);
            label.Location = new System.Drawing.Point(25, HeightPanelEvent * 35 / 100);
            label.AutoSize = true;
            label.Click += (sender, e) => LoadEventClick(sender, e, events);
            return label;
        }
        private void LoadEventClick(object sender, EventArgs e, DTO.Event events)
        {
            GUI.Event.EventDetail frm = new GUI.Event.EventDetail(events, this.role);
            frm.Closed += (sender, e) => { LoadData(); };
            frm.Show();
        }
        private void btnNewEvent_Click(object sender, EventArgs e)
        {
            GUI.Event.NewEvent frm = new GUI.Event.NewEvent();
            frm.Closed += (sender, e) => { LoadData(); };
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

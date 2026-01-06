using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.BLL.Event
{
    internal class Event
    {
        public static bool addEventOnDB(string EventName, string EventDes, DateTime StartDay, DateTime EndDay, byte[] EventImage)
        {
            if (StartDay > EndDay)
            {
                MessageBox.Show("Ngày bắt đầu phải trước ngày kết thúc", "Thông Báo");
                return false;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thêm sự kiện này không ?", "Xác Nhận", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                DTO.Event events = new DTO.Event();
                string NewEventID = "SK" + (int.Parse(DAO.Event.getNewEventID().Replace("SK", "0")) + 1).ToString("D4");
                events.ID = NewEventID;
                events.Name = EventName;
                events.Des = EventDes;
                events.StartDay = StartDay;
                events.EndDay = EndDay;
                events.Image = EventImage;
                if (DAO.Event.addNewEvenOnDB(events))
                {
                    MessageBox.Show("Đã thêm sự kiện thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Thêm sự kiện thất bại");
            }
            return false;
        }
        public static bool updateEvent(DTO.Event events)
        {
            
            if (events.StartDay > events.EndDay)
            {
                MessageBox.Show("Ngày bắt đầu phải trước ngày kết thúc", "Thông Báo");
                return false;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muôn thay đổi sự kiện này không ?", "Xác Nhận", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                if (DAO.Event.updateEventToDB(events))
                {
                    MessageBox.Show("Đã thay đổi sự kiện thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Thay đổi sự kiện thất bại");

            }
            return false;
        }
        public static bool removeEvent(string EventID)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sự kiện không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Event.removeEventOnDB(EventID))
                {
                    MessageBox.Show("Đã xóa sự kiện thành công","Thông Báo");
                    return true;
                }
                MessageBox.Show("Xóa sự kiện thất bại");
            }
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.DTO
{
    public class Event
    {
        public string ID;
        public string Name;
        public DateTime StartDay;
        public DateTime EndDay;
        public string Des;
        public byte[] Image;
        public Event()
        {

        }
        public Event(string EventID, string EventName, DateTime StartDay, DateTime EndDay, string EventDes, byte[] EventImage)
        {
            this.ID = EventID;
            this.Name = EventName;
            this.StartDay = StartDay;
            this.EndDay = EndDay;
            this.Des = EventDes;
            this.Image = EventImage;
        }
    }
}

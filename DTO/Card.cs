using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.DTO
{
    public class Card
    {
        public string Type;
        public string Des;
        public byte[] Image;

        public Card()
        {

        }
        public Card(string t,string d, byte[] i)
        {
            this.Type = t;
            this.Des = d;
            this.Image = i;
        }
    }
}

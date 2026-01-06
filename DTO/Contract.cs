using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.DTO
{
    public class Contract
    {
        public string ID;
        public string CusID;
        public DateTime SignDay;
        public DateTime ExpDay;
        public string State;
        public string CustomerName;
        public string TotalPrice;
        public Contract(string iD, string cusID, DateTime signDay, DateTime expDay, string state, string customerName, string totalPrice)
        {
            ID = iD;
            CusID = cusID;
            SignDay = signDay;
            ExpDay = expDay;
            State = state;
            CustomerName = customerName;
            TotalPrice = totalPrice;
        }

        public Contract() 
        {
            
        }
    }
}

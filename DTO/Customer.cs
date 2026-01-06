using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.DTO
{
    public class Customer
    {
        public string ID;
        public string Name;
        public string Phone;
        public string Address;
        public string State;
        public string CCCD;
        public string Rank;
        public string EmpID;
        public Customer()
        {
            
        }
        public Customer(string iD, string name, string phone, string address, string state, string cCCD, string rank, string empID)
        {
            ID = iD;
            Name = name;
            Phone = phone;
            Address = address;
            State = state;
            CCCD = cCCD;
            Rank = rank;
            EmpID = empID;
        }
    }
}

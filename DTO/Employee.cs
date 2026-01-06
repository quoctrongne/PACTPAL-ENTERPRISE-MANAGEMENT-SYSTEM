using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.DTO
{
    public class Employee
    {
        public string ID;
        public string Name;
        public string Role;
        public string Group;
        public string Email;
        public string Gender;
        public string Phone;
        public string Address;
        public DateTime BoD;
        public string CCCD;
        public Employee()
        {

        }
        public Employee(string id, string name, string role,string group, string email, string gender, string phone, string address, DateTime BoD, string cccd)
        {
            this.ID = id;
            this.Name = name;
            this.Role = role;
            this.Group = group;
            this.Email = email;
            this.Gender = gender;
            this.Address = address;
            this.Phone = phone;
            this.BoD = BoD;
            this.CCCD = cccd;
        }
    }
}

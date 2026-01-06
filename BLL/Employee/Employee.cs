using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.BLL.Employee
{
    internal class Employee
    {
        public static LinkedList<DTO.Employee> getListEmployee(string username, string Sort, string Search)
        {
            string Group = DAO.Account.getElementUser(username, "Nhom");
            string Role = DAO.Account.getElementUser(username, "ChucVu");
            return DAO.Employee.getListEmployeeOnDB(username, Role, Group, Sort, Search);
        }
        public static bool addEmployee(string  username, string role, string group,string phone,string address,string email,string cccd)
        {
            if (username == "" || role == "" || group == "" ||phone == "" || address == "" || cccd == "" || email == "")
            {
                MessageBox.Show("Vui lòng nhập đủ các dữ liệu.", "Thông Báo");
                return false;
            }
            if (role != "Nhân Viên")
            {
                if (role != "Trưởng Nhóm")
                {
                    if (role != "Quản Lý")
                    {
                        MessageBox.Show("Chức vụ chỉ có thể là 'Nhân Viên', 'Trưởng Nhóm', 'Quản Lý' .", "Thông Báo");
                        return false;
                    }
                }
            }
            if (role == "Quản Lý")
            {
                group = "0";
            }
            if (phone.Length > 10 && int.TryParse(phone, out int intValue))
            {
                MessageBox.Show("Không định dạng được số điện thoại, vui lòng nhập dưới 10 các ký tự số.","Thông Báo");
                return false;
            }
            if (address.Length > 50)
            {
                MessageBox.Show("Vui lòng nhập địa chỉ dưới 50 ký tự.","Thông Báo");
                return false;
            }
            if (email.IndexOf("@") == -1)
            {
                MessageBox.Show("Không định dạng được email");
                return false;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thêm nhân sự mới không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (DAO.Account.checkEmailDB("email"))
                {
                    MessageBox.Show("Email đã tồn tại.", "Thông Báo");
                    return false;
                }
                string pass = new Random().Next(100000, 1000000).ToString();
                if (!BLL.Account.ForgetPass.sendPassToEmailNonRandom(email, pass))
                {
                    return false;
                }
                DTO.Employee employee = new DTO.Employee();
                employee.ID = DAO.Employee.getNewEmployeeID();
                if (employee.ID == "")
                {
                    MessageBox.Show("Mã nhân sự tạo mới bị lỗi.", "Thông Báo");
                    return false;
                }
                employee.Name = username;
                employee.Role = role;
                employee.Group = group;
                employee.Phone = phone;
                employee.Address = address;
                employee.Email = email;
                employee.CCCD = cccd;


                if (!DAO.Employee.InsertAccountToDB(employee.ID, pass, email))
                {
                    MessageBox.Show("Lỗi tạo tài khoản");
                    return false;
                }

                if (!DAO.Employee.InsertEmployeeToDB(employee))
                {
                    MessageBox.Show("Lỗi tạo nhân sự");
                    return false;
                }
                MessageBox.Show("Đã thêm tài khoản thành công", "Thông Báo");
                return true;
            }
            return false;
        }
        public static bool removeEmployee(string EmployeeID)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Employee.removeEmployeeOnDB(EmployeeID))
                {
                    MessageBox.Show("Đã xóa nhân viên thành công", "Thông Báo");
                    return true;
                }
            }
            return false;
        }
        public static bool changeEmployee(DTO.Employee employee)
        {
            if (employee.Role != "Nhân Viên")
            {
                if (employee.Role != "Trưởng Nhóm")
                {
                    if (employee.Role != "Quản Lý")
                    {
                        MessageBox.Show("Chức vụ chỉ có thể là 'Nhân Viên', 'Trưởng Nhóm', 'Quản Lý' .", "Thông Báo");
                        return false;
                    }
                }
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thay đổi không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Employee.changeEmployeeOnDB(employee))
                {
                    MessageBox.Show("Đã thay đổi thành công", "Thông Báo");
                    return true;
                }
            }
            return false;
        }
    }
}

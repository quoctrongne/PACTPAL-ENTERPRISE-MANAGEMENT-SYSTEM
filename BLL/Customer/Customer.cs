using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AppCNPM.BLL.Customer
{
    public class Customer
    {
        public static LinkedList<DTO.Customer> getCustomers(string EmpID, string sort, string search)
        {
            LinkedList<DTO.Customer> ListCustomer = DAO.Customer.getCustomerOnDB(EmpID, sort, search);
            return ListCustomer;
        }
        public static bool addCustomer(string EmpID,string name,string cccd, string phone, string address)
        {
            if (name == "" || cccd == "" || phone == "" || address == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo");
                return false;
            }
            DTO.Customer customer = new DTO.Customer();
            customer.ID = DAO.Customer.getNewCustomerID();
            customer.Name = name;
            customer.Phone = phone;
            customer.Address = address;
            customer.State = "Chưa Ký";
            customer.CCCD = cccd;
            customer.Rank = "Bronze";
            customer.EmpID = EmpID;
            
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thêm nhân sự mới không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (DAO.Customer.addCustomerOnDB(customer))
                {
                    MessageBox.Show("Thêm thành công", "Thông Báo");
                    return true;
                }
            }
            MessageBox.Show("Thêm thất bại", "Thông Báo");
            return false;
        }
        public static bool changeCustomer(DTO.Customer customer)
        {
            if (customer.Name == "" || customer.Address == "" || customer.CCCD == "" || customer.Phone == "")
            {
                MessageBox.Show("Vui lòng không để trống thông tin", "Thông Báo");
                return false;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thêm nhân sự mới không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (DAO.Customer.changeCustomerOnDB(customer))
                {
                    MessageBox.Show("Đã thay đổi thanh công", "Thông Báo");
                    return true;
                }
            }
            MessageBox.Show("Thay đổi thất bại", "Thông Báo");
            return false;
        }
        public static bool removeCustomer(string customerId)
        {
            if (DAO.Contract.countConstractOfCustomerOnDB(customerId) > 0)
            {
                MessageBox.Show("Khách hàng vẫn còn hợp đồng.", "Thông Báo");
                return false;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa khách hàng không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Customer.removCustomerOnDB(customerId))
                {
                    MessageBox.Show("Đã xóa khách hàng thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Xóa khách hàng thất bại");
            }
            return false;
        }
    }
}

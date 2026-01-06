using AppCNPM.DAO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.BLL.Contract
{
    internal class Contract
    {
        public static LinkedList<DTO.Contract> getListContract(string username, string sort, string search)
        {
            return DAO.Contract.getContractOnDB(username, sort, search);
        }
        public static bool changeContract(DTO.Contract contract, DateTime SignDate, DateTime ExpDate, string TotalPrice)
        {
            try
            {
                int ex = int.Parse(TotalPrice);
            }
            catch
            {
                MessageBox.Show("Không định dạng được kiểu số", "Thông Báo");
                return false;
            }

            if (SignDate > ExpDate)
            {
                MessageBox.Show("Ngày ký kết phải trước ngày hết hạn", "Thông Báo");
                return false;
            }
            contract.TotalPrice = TotalPrice;
            contract.SignDay = SignDate;
            contract.ExpDay = ExpDate;
            contract.TotalPrice = TotalPrice;

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thay đổi hợp đồng không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Contract.changeContractOnDB(contract))
                {
                    MessageBox.Show("Đã thay đổi hợp đồng thành công", "Thông Báo");
                    return true;
                }
            }
            return false;
        }
        public static bool removeContract(string ContractID,string role)
        {
            if (role != "Quản Lý")
            {
                MessageBox.Show("Bạn có quyền xóa hợp đồng","Thông Báo");
                return false;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hợp đồng không", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Contract.removeContractOnDB(ContractID))
                {
                    MessageBox.Show("Đã xóa hợp đồng thành công", "Thông Báo");
                    return true;
                }
            }
            return false;
        }
        public static bool addContract(string ContractID, string CustomerID, DateTime SignDate, DateTime ExpDate, string TotalPrice)
        {
            if (TotalPrice == "")
            {
                MessageBox.Show("Vui lòng không để trống thông tin", "Thông Báo");
                return false;
            }
            if (SignDate > ExpDate) 
            {
                MessageBox.Show("Ngày ký kết không được sau ngày hết hạn", "Thông Báo");
                return false;
            }
            DTO.Contract contract = new DTO.Contract();
            contract.ID = ContractID;
            contract.CusID = CustomerID;
            contract.TotalPrice = TotalPrice;
            contract.SignDay = SignDate;
            contract.ExpDay = ExpDate;
            if ((ExpDate.Date < DateTime.Now))
            {
                contract.State = "Hết hạn";
            }
            else if ((ExpDate.Date-DateTime.Now).TotalDays<=30)
            {
                contract.State = "Sắp hết hạn";
            }
            else
            {
                contract.State = "Còn thời hạn";

            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thêm hợp đồng không", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Contract.addContractOnDB(contract))
                {
                    MessageBox.Show("Đã thêm hợp đồng thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Thêm hợp đồng thất bại", "Thông Báo");
            }
            return false;
        }
    }
}
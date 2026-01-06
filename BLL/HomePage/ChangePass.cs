using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.BLL.HomePage
{
    internal class ChangePass
    {
        public static bool handleChangePass(string username, string OldPass, string NewPass, string ConfirmPass)
        {
            if (!DAO.Account.checkAccountPassword(username, OldPass))
            {
                MessageBox.Show("Mật khẩu cũ chưa đúng", "Thông Báo");
                return false;
            }
            if (NewPass.Length < 8)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 8 ký tự", "Thông Báo");
                return false;

            }
            if (!Regex.IsMatch(NewPass, "^[a-zA-Z0-9]*$"))
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 1 ký tự số chữ và chữ in hoa", "Thông Báo");
                return false;
            }
            if (NewPass != ConfirmPass)
            {
                MessageBox.Show("Mật khẩu xác nhận chưa đúng", "Thông Báo");
                return false;
            }
            DAO.Account.updatePassword(username, NewPass);
            MessageBox.Show("Thay đổi mật khẩu thành công", "Thông Báo");
            return true;
        }
    }
}

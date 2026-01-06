using AppCNPM.GUI.Card;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCNPM.DAO;
using DocumentFormat.OpenXml.Office2010.CustomUI;

namespace AppCNPM.BLL.Card
{
    internal class Card
    {
        public static bool changeCard(DTO.Card card,string oldCard)
        {
            var result = MessageBox.Show("Xác Nhận Thay Đổi", "Thông báo", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Card.changeCardOnDB(card, oldCard))
                {
                    MessageBox.Show("Đã thay đổi thẻ thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Thay đổi thẻ thất bại !", "Thông Báo");
            }
            return false;
        }
        public static bool addCardOnDB(string name , string des , byte[] image)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thêm sự kiện này không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (name == "" || des == "")
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin","Thông Báo");
                return false;
            }
            if (result == DialogResult.Yes)
            {
                if (DAO.Card.addNewCardOnDB(name, des, image))
                {
                    MessageBox.Show("Đã thêm thẻ mới thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Thêm thẻ thất bại");

            }
            return false;
        }
        public static bool removeCard(string cardName)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa thẻ không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Card.removeCardOnDB(cardName))
                {
                    MessageBox.Show("Đã xóa thẻ thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Xóa thẻ thất bại");
            }
            return false;
        }
        public static void DeleteCardNotInContracts()
        {
            SqlConnection connection = _ConnectSQL.GetSqlConnection();
            {
                connection.Open();
                string query = @" DELETE FROM The_HopDong  WHERE MaHopDong NOT IN (SELECT MaHopDong FROM HopDong)";
                SqlCommand command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }
        public static bool removerCard_Contract(string CardID)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa thẻ "+ CardID + " không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Card.removeCard_ContractOnDB(CardID))
                {
                    MessageBox.Show("Đã xóa thẻ "+ CardID + " thành công", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Xóa thẻ thất bại");
            }
            return false;
        }
        public static bool addCard_Contract(string Amount, string Discount, string typeCard, string ContractID)
        {
            if (Amount == "" || Discount == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông Báo");
                return false;
            }
            string CardID = DAO.Card.getNewCardIDOnDB();
            try
            {
                if (int.Parse(Discount) < 0)
                {
                    Discount = (int.Parse(Discount) * -1).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không định dạng được kiểu số của Mức Giá Giảm "+ex, "Thông Báo");
                return false;
            }
            try
            {
                if (int.Parse(Amount) < 0)
                {
                    Amount = (int.Parse(Amount)*-1).ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Không định dạng được kiểu số của Số Lượng Thẻ"+ ex, "Thông Báo");
                return false;

            }

            DialogResult result = MessageBox.Show("Bạn có chắc muốn thêm thẻ cho khách hàng không ?", "Xác Nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (DAO.Card.addCard_ContractOnDB(CardID, Amount, Discount, typeCard, ContractID))
                {
                    MessageBox.Show("Thêm thẻ thành công cho khách hàng", "Thông Báo");
                    return true;
                }
                MessageBox.Show("Thêm thẻ thất bại");
            }
            return false;
        }
    }
}

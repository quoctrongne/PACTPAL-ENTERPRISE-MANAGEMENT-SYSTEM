using AppCNPM.GUI.Card;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppCNPM.DAO
{
    internal class Card
    {
        public static LinkedList<DTO.Card> getTypeCardOnDB()
        {
            LinkedList<DTO.Card> ListCard = new LinkedList<DTO.Card>();
            int j = 0;
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM LoaiThe";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string type = reader["LoaiThe"].ToString();
                        string des = reader["MoTa"].ToString();
                        if (!string.IsNullOrEmpty(type))
                        {
                            DTO.Card card = new DTO.Card();
                            card.Type = type;
                            card.Des = des;
                            card.Image = null;
                            if (reader["HinhAnh"] != DBNull.Value)
                            {
                                card.Image = (byte[])reader["HinhAnh"];
                            }
                            ListCard.AddLast(card);
                            j++;
                        }
                    }
                    reader.Close();
                    con.Close();
                }
                return ListCard;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi "+ex,"Lỗi");
                return ListCard;
            }
            
        }
        public static string getNewCardIDOnDB()
        {
            try
            {
                DataTable dataTable = new DataTable();

                using (SqlConnection connection = _ConnectSQL.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM The_HopDong";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                    if (dataTable.Rows.Count <= 0)
                    {
                        return "THE0001";
                    }
                }
                return "THE" + (int.Parse(dataTable.Rows[dataTable.Rows.Count - 1]["MaThe"].ToString().Replace("THE", "0"))+1).ToString("D4");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return null;
            }

        }
        public static bool changeCardOnDB(DTO.Card card,string oldCard)
        {
            try
            {
                using(SqlConnection  con = _ConnectSQL.GetSqlConnection())
                {
                    var result = MessageBox.Show("Xác Nhận Thay Đổi", "Thông báo", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        string updateQuery = "UPDATE LoaiThe SET LoaiThe = @NewLoaiThe, MoTa = @MotaThe, HinhAnh = @HinhAnh WHERE LoaiThe = @LoaiTheCu";
                        con.Open();
                        
                        SqlCommand cmd = new SqlCommand(updateQuery, con);
                        cmd.Parameters.AddWithValue("@NewLoaiThe", card.Type);
                        cmd.Parameters.AddWithValue("@MotaThe", card.Des);
                        cmd.Parameters.AddWithValue("@HinhAnh", SqlDbType.Image).Value = new SqlBytes(card.Image);
                        cmd.Parameters.AddWithValue("@LoaiTheCu", oldCard);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        
                        con.Close() ;
                        return true;
                    }
                    return false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return false;
            }
        }
        public static bool addNewCardOnDB(string name,string des, byte[] image)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO LoaiThe (LoaiThe, Mota) VALUES (@Value1, @Value2)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Value1", name);
                        cmd.Parameters.AddWithValue("@Value2", des);
                        cmd.ExecuteNonQuery();
                        if (image != null)
                        {
                            query = "UPDATE LoaiThe SET HinhAnh = @Value1 WHERE LoaiThe = @Value2";
                            using (SqlCommand cmd2 = new SqlCommand(query, conn))
                            {
                                cmd2.Parameters.Add("@Value1", SqlDbType.Image).Value = new SqlBytes(image);
                                cmd2.Parameters.AddWithValue("@Value2", name);
                                cmd2.ExecuteNonQuery();
                            }
                        }
                    }
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return false;
            }
        }
        public static bool removeCardOnDB(string CardName)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    MessageBox.Show(CardName);
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM LoaiThe WHERE LoaiThe = @Value1", conn))
                    {
                        command.Parameters.AddWithValue("@Value1", CardName);
                        command.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
        public static LinkedList<LinkedList<string>> getCard_ContractOnDB(string ContractID)
        {
            LinkedList<LinkedList<string>> ListCard_Contract = new LinkedList < LinkedList<string>>();
            LinkedList<string> element;
            try
            {
                using (SqlConnection connection = _ConnectSQL.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM The_HopDong where MaHopDong = '" + ContractID + "'";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    for (int i=0;i< dataTable.Rows.Count; i++)
                    {
                        element = new LinkedList<string>();

                        element.AddLast(dataTable.Rows[i]["MaThe"].ToString());
                        element.AddLast(dataTable.Rows[i]["LoaiThe"].ToString());
                        element.AddLast(dataTable.Rows[i]["MucGiamGia"].ToString());
                        element.AddLast(dataTable.Rows[i]["SoLuong"].ToString());
                        element.AddLast(dataTable.Rows[i]["MaHopDong"].ToString());

                        ListCard_Contract.AddLast(element);
                    }
                }
                return ListCard_Contract;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex,"Lỗi");
                return ListCard_Contract;
            }
        }
        public static bool removeCard_ContractOnDB(string CardID)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM The_HopDong WHERE MaThe = @Value1", conn))
                    {
                        command.Parameters.AddWithValue("@Value1", CardID);
                        command.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
        public static bool addCard_ContractOnDB(string CardID,string Amount,string Discount, string typeCard, string ContractID)
        {
            
            try
            {
                using (SqlConnection conn = _ConnectSQL.GetSqlConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO The_HopDong (MaThe, SoLuong ,MucGiamGia, LoaiThe, MaHopDong) VALUES (@MaThe, @SoLuong, @MucKhuyenMai, @LoaiThe, @MaHopDong)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaThe", CardID);
                    cmd.Parameters.AddWithValue("@SoLuong", Amount);
                    cmd.Parameters.AddWithValue("@MucKhuyenMai", Discount);
                    cmd.Parameters.AddWithValue("@LoaiThe", typeCard);
                    cmd.Parameters.AddWithValue("@MaHopDong", ContractID);
                    cmd.ExecuteNonQuery();

                    conn.Close();
                }
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return false;
            }
        }
    }
}

using AppCNPM.GUI.Customer;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AppCNPM.DAO
{
    internal class Customer
    {
        public static string getCusNameOfCusOnDB(string CustomerID)
        {
            try
            {
                DataTable dataTable = new DataTable();

                using (SqlConnection connection = _ConnectSQL.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM KhachHang WHERE MaKhachHang = '" + CustomerID + "'";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        return dataTable.Rows[0]["TenKhachHang"].ToString();
                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }
        public static LinkedList<DTO.Customer> getCustomerOnDB(string username, string sort, string search)
        {
            LinkedList<DTO.Customer> ListCustomer = new LinkedList<DTO.Customer>();
            DTO.Customer cus;
            string role = DAO.Account.getElementUser(username, "ChucVu");
            try
            {
                string query = "SELECT * FROM KhachHang, NhanVien WHERE KhachHang.MaNhanVien = NhanVien.MaNhanVien";

                if (search != "")
                {
                    query += " AND TenKhachHang LIKE N'%" + search + "%'";
                }
                if (sort == "Mã Tăng")
                {
                    // Mã Tăng
                    query += " ORDER BY MaKhachHang ASC";
                }
                else if (sort == "Mã Giảm")
                {
                    query += " ORDER BY MaKhachHang DESC";
                }
                else if (sort == "Bronze" || sort == "Silver" || sort == "Gold" || sort == "Platinum")
                {
                    query += "AND Hang = '" + sort + "'";
                }
                else if (sort == "Đã Ký")
                {
                    query += "AND TinhTrang = N'Đã Ký'";
                }
                else if (sort == "Chưa Ký")
                {
                    query += "AND TinhTrang != N'Đã Ký'";
                }
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dataTable = new DataTable();
                    sda.Fill(dataTable);

                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        cus = new DTO.Customer();
                        if (role == "Quản Lý" || dataTable.Rows[i]["MaNhanVien"].ToString() == username)
                        {
                            cus.ID = dataTable.Rows[i]["MaKhachHang"].ToString();
                            cus.Name = dataTable.Rows[i]["TenKhachHang"].ToString();
                            cus.CCCD = dataTable.Rows[i]["CCCD"].ToString();
                            cus.EmpID = dataTable.Rows[i]["MaNhanVien"].ToString();
                            cus.Phone = dataTable.Rows[i]["SoDienThoai"].ToString();
                            cus.Address = dataTable.Rows[i]["DiaChi"].ToString();
                            cus.State = dataTable.Rows[i]["TinhTrang"].ToString();
                            UpdateRank(cus.ID);
                            cus.Rank = dataTable.Rows[i]["Hang"].ToString();
                            ListCustomer.AddLast(cus);
                        }

                    }
                    return ListCustomer;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return new LinkedList<DTO.Customer>();
            }
        }
        public static void UpdateRank(string cusID)
        {
            string rank = "";
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM HopDong WHERE MaKhachHang = '" + cusID + "' ";
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dataTable = new DataTable();
                    sda.Fill(dataTable);

                    if (dataTable.Rows.Count >= 15)
                    {
                        SqlDataAdapter dal = new SqlDataAdapter("UPDATE KhachHang SET Hang = N'Platium' WHERE MaKhachHang = '" + cusID + "'", con);
                        DataTable dt1 = new DataTable();
                        dal.Fill(dt1);
                    }
                    else if (dataTable.Rows.Count >= 10)
                    {
                        SqlDataAdapter dal = new SqlDataAdapter("UPDATE KhachHang SET Hang = N'Gold' WHERE MaKhachHang = '" + cusID + "'", con);
                        DataTable dt1 = new DataTable();
                        dal.Fill(dt1);

                    }
                    else if (dataTable.Rows.Count >= 5)
                    {
                        SqlDataAdapter dal = new SqlDataAdapter("UPDATE KhachHang SET Hang = N'Silver' WHERE MaKhachHang = '" + cusID + "'", con);
                        DataTable dt1 = new DataTable();
                        dal.Fill(dt1);

                    }
                    else
                    {
                        SqlDataAdapter dal = new SqlDataAdapter("UPDATE KhachHang SET Hang = N'Bronze' WHERE MaKhachHang = '" + cusID + "'", con);
                        DataTable dt1 = new DataTable();
                        dal.Fill(dt1);

                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        public static string getNewCustomerID()
        {
            string query = "SELECT * FROM KhachHang";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();
                    if (dataTable.Rows.Count == 0)
                    {
                        return "KH0001";
                    }
                    string id = dataTable.Rows[dataTable.Rows.Count - 1]["MaKhachHang"].ToString();
                    id = id.Replace("KH", "0");
                    int num = int.Parse(id) + 1;
                    id = "KH" + (num.ToString("D4"));
                    return id;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }
        public static bool addCustomerOnDB(DTO.Customer cus)
        {
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    string insertQuery = "INSERT INTO KhachHang (MaKhachHang, TenKhachHang, SoDienThoai, DiaChi, TinhTrang, CCCD, Hang, MaNhanVien) VALUES (@Value1, @Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8)";

                    using (SqlCommand command = new SqlCommand(insertQuery, con))
                    {
                        // Thêm tham số vào câu lệnh SQL
                        command.Parameters.AddWithValue("@Value1", cus.ID);
                        command.Parameters.AddWithValue("@Value2", cus.Name);
                        command.Parameters.AddWithValue("@Value3", cus.Phone);
                        command.Parameters.AddWithValue("@Value4", cus.Address);
                        command.Parameters.AddWithValue("@Value5", cus.State);
                        command.Parameters.AddWithValue("@Value6", cus.CCCD);
                        command.Parameters.AddWithValue("@Value7", cus.Rank);
                        command.Parameters.AddWithValue("@Value8", cus.EmpID);

                        command.ExecuteNonQuery();
                    }
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return false;
            }
        }
        public static bool changeCustomerOnDB(DTO.Customer customer)
        {
            try
            {
                string query = "UPDATE KhachHang SET TenKhachHang = @Value1, SoDienThoai = @Value2, DiaChi = @Value3, TinhTrang = @Value4, CCCD = @Value5,  Hang = @Value6 WHERE MaKhachHang = @Value7";

                using (SqlConnection conn = _ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Value1", customer.Name);
                        cmd.Parameters.AddWithValue("@Value2", customer.Phone);
                        cmd.Parameters.AddWithValue("@Value3", customer.Address);
                        cmd.Parameters.AddWithValue("@Value4", customer.State);
                        cmd.Parameters.AddWithValue("@Value5", customer.CCCD);
                        cmd.Parameters.AddWithValue("@Value6", customer.Rank);
                        cmd.Parameters.AddWithValue("@Value7", customer.ID);
                        cmd.ExecuteNonQuery();
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return false;
            }
        }
        public static bool removCustomerOnDB(string CustomerID)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM KhachHang WHERE MaKhachHang = @Value1", conn))
                    {
                        command.Parameters.AddWithValue("@Value1", CustomerID);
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
    }
}

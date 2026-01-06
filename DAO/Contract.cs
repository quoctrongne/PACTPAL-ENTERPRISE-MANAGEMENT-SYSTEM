using AppCNPM.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AppCNPM.DAO
{
    internal class Contract
    {
        // Lấy Số Hợp Đồng Mới
        public static int getNewCon(string username)
        {
            string query;
            DataTable dataTable = new DataTable();
            SqlConnection con = _ConnectSQL.GetSqlConnection();
            try
            {
                con.Open();
                DateTime startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                DateTime endDay = DateTime.Now.Date;
                query = @"
                SELECT MaHopDong as 'Mã Hợp Đồng', KhachHang.TenKhachHang as 'Tên Khách Hàng'
                FROM HopDong
                INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                WHERE KhachHang.MaNhanVien = '" + username + "' AND HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
                sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
                sda.Fill(dataTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                con.Close();
            }
            return dataTable.Rows.Count;
        }
        // Lấy Tổng Số Khách Hàng Mới
        public static int getNewCus(string username)
        {
            string query;
            DataTable dataTable = new DataTable();
            SqlConnection con = _ConnectSQL.GetSqlConnection();
            try
            {
                con.Open();
                DateTime startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                DateTime endDay = DateTime.Now.Date;
                query = @"SELECT  KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
                FROM HopDong , KhachHang
                WHERE NgayKyKet >= @StartDay AND NgayKyKet <= @EndDay AND HopDong.MaKhachHang = KhachHang.MaKhachHang
                AND KhachHang.MaKhachHang NOT IN (SELECT KH.MaKhachHang FROM HopDong as HD, KhachHang as KH WHERE HD.NgayKyKet < @StartDay AND HD.MaKhachHang = KH.MaKhachHang) AND KhachHang.MaNhanVien = '" + username + "' group by KhachHang.MaKhachHang, KhachHang.TenKhachHang ";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
                sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
                sda.Fill(dataTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                con.Close();
            }
            return dataTable.Rows.Count;
        }
        /// Lấy Số Tổng Số Thẻ Mới
        public static int getNewCard(string username)
        {
            string query;
            DataTable dataTable = new DataTable();
            SqlConnection con = _ConnectSQL.GetSqlConnection();
            try
            {
                con.Open();
                DateTime startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                DateTime endDay = DateTime.Now.Date;
                query = @"
                SELECT SUM(The_HopDong.SoLuong) AS TongSoLuong
                FROM The_HopDong
                INNER JOIN HopDong ON The_HopDong.MaHopDong = HopDong.MaHopDong
                INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                AND KhachHang.MaNhanVien = '" + username + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
                sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
                sda.Fill(dataTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["TongSoLuong"] != DBNull.Value)
            {
                return Convert.ToInt32(dataTable.Rows[0]["TongSoLuong"]);
            }
            else
            {
                return 0;
            }
        }
        // Lấy tổng Doanh Thu
        public static BigInteger getRev(string username)
        {
            BigInteger totalRevenue = 0;
            string query;
            using (SqlConnection con = _ConnectSQL.GetSqlConnection())
            {
                con.Open();
                DateTime startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                DateTime endDay = DateTime.Now.Date;
                query = @"
                    SELECT SUM(TongTien) AS TongTien
                    FROM HopDong
                    INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                    WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                    AND KhachHang.MaNhanVien = '" + username + "'";

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@StartDay", startDay);
                command.Parameters.AddWithValue("@EndDay", endDay);
                object result = command.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    totalRevenue = Convert.ToInt64(result);
                }
            }
            return totalRevenue;
        }

        // Lấy hợp đồng tái tí
        public static int getRe_Si(string username)
        {
            string query;
            DataTable dataTable = new DataTable();
            SqlConnection con = _ConnectSQL.GetSqlConnection();
            try
            {
                con.Open();
                DateTime startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                DateTime endDay = DateTime.Now.Date;
                query = @"
                SELECT KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
                FROM KhachHang
                INNER JOIN HopDong ON KhachHang.MaKhachHang = HopDong.MaKhachHang
                WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                AND KhachHang.MaKhachHang IN (
                    SELECT HD.MaKhachHang
                    FROM HopDong AS HD
                    WHERE HD.NgayHetHan >= @StartDay AND HD.NgayHetHan <= @EndDay AND HD.TrangThai = N'Hết hạn' 
                )     AND KhachHang.MaNhanVien = '" + username + "' group by KhachHang.MaKhachHang, KhachHang.TenKhachHang";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
                sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
                sda.Fill(dataTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                con.Close();
            }
            return dataTable.Rows.Count;
        }
        // Lấy số hợp đồng hết hạn
        public static int getExcon(string username)
        {
            string query;
            DataTable dataTable = new DataTable();
            SqlConnection con = _ConnectSQL.GetSqlConnection();
            try
            {
                con.Open();
                DateTime startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                DateTime endDay = DateTime.Now.Date;
                query = "SELECT MaHopDong as 'Mã Hợp Đồng', KhachHang.TenKhachHang as 'Tên Khách Hàng' FROM HopDong INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang WHERE NgayHetHan >= @StartDay AND NgayHetHan <= @EndDay AND TrangThai = N'Hết hạn' AND KhachHang.MaNhanVien = '" + username + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
                sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
                sda.Fill(dataTable);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                con.Close();
            }
            return dataTable.Rows.Count;
        }

        // ĐẾM SÔ HỢP ĐỒNG 
        public static int countConstractOfCustomerOnDB(string maKH)
        {
            SqlConnection con = _ConnectSQL.GetSqlConnection();
            String querry = "Select * from HopDong where MaKhachHang = '" + maKH + "'  ";
            SqlDataAdapter sda = new SqlDataAdapter(querry, con);
            DataTable dataTable = new DataTable();
            sda.Fill(dataTable);
            return dataTable.Rows.Count;
        }



        public static LinkedList<DTO.Contract> getContractOnDB(string username,string sort, string search)
        {
            string role = DAO.Account.getElementUser(username, "ChucVu");
            LinkedList<DTO.Contract> ListContract = new LinkedList<DTO.Contract>();
            DTO.Contract contract;
            string query = "";
            if (role == "Quản Lý")
            {
                query = "SELECT * FROM HopDong HD, KhachHang KH WHERE HD.MaKhachHang = KH.MaKhachHang";
            }
            else
            {
                query = "SELECT * FROM HopDong HD, KhachHang KH WHERE HD.MaKhachHang = KH.MaKhachHang AND KH.MaNhanVien = '"+username+"'";
            }
            if (search != "")
            {
                query += " AND HD.TenKhachHang LIKE N'%" + search + "%'";
            }
            if (sort == "Còn thời hạn" || sort == "Sắp hết hạn" || sort == "Hết hạn")
            {
                // Thời Hạn
                query += " AND HD.TrangThai = N'" + sort + "'";
            }
            else if (sort == "Mã Tăng")
            {
                // Mã Tăng
                query += " ORDER BY HD.MaHopDong ASC";
            }
            else if (sort == "Mã Giảm")
            {
                // Mã Giảm
                query += " ORDER BY HD.MaHopDong DESC";
            }
            else if (sort == "Ngày Ký Kết Sớm Nhất")
            {
                // Ngày 
                query += " ORDER BY NgayKyKet ASC";
            }
            else if (sort == "Ngày Ký Kết Trễ Nhất")
            {
                // Ngày Bắt Đầu Sớm Nhất
                query += " ORDER BY NgayKyKet DESC";
            }
            else if (sort == "Ngày Hết Hạn Sớm Nhất")
            {
                // Ngày 
                query += " ORDER BY NgayHetHan ASC";
            }
            else if (sort == "Ngày Hết Hạn Trễ Nhất")
            {
                // Ngày Bắt Đầu Sớm Nhất
                query += " ORDER BY NgayHetHan DESC";
            }
            try 
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dataTable = new DataTable();
                    sda.Fill(dataTable);

                    //lblChao.Text += " OK";
                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        contract = new DTO.Contract();
                        contract.ID = dataTable.Rows[i]["MaHopDong"].ToString().Trim();
                        contract.CusID = dataTable.Rows[i]["MaKhachHang"].ToString().Trim();
                        contract.SignDay = DateTime.Parse(dataTable.Rows[i]["NgayKyKet"].ToString());
                        contract.ExpDay = DateTime.Parse(dataTable.Rows[i]["NgayHetHan"].ToString());
                        contract.State = dataTable.Rows[i]["TrangThai"].ToString().Trim();
                        contract.CustomerName = dataTable.Rows[i]["TenKhachHang"].ToString().Trim();
                        contract.TotalPrice = dataTable.Rows[i]["TongTien"].ToString().Trim();
                        ListContract.AddLast(contract);
                    }
                    con.Close();
                    return ListContract;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return ListContract;
            }
        }
        public static LinkedList<DTO.Contract> getContractOnDB(string CustomerID)
        {
            LinkedList<DTO.Contract> ListContract = new LinkedList<DTO.Contract>();
            DTO.Contract contract;
            string query = "SELECT * FROM HopDong WHERE MaKhachHang = '"+ CustomerID + "'";
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dataTable = new DataTable();
                    sda.Fill(dataTable);

                    //lblChao.Text += " OK";
                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        contract = new DTO.Contract();
                        contract.ID = dataTable.Rows[i]["MaHopDong"].ToString().Trim();
                        contract.CusID = dataTable.Rows[i]["MaKhachHang"].ToString().Trim();
                        contract.SignDay = DateTime.Parse(dataTable.Rows[i]["NgayKyKet"].ToString());
                        contract.ExpDay = DateTime.Parse(dataTable.Rows[i]["NgayHetHan"].ToString());
                        contract.State = dataTable.Rows[i]["TrangThai"].ToString().Trim();
                        contract.CustomerName = dataTable.Rows[i]["TenKhachHang"].ToString().Trim();
                        contract.TotalPrice = dataTable.Rows[i]["TongTien"].ToString().Trim();
                        ListContract.AddLast(contract);
                    }
                    con.Close();
                    return ListContract;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return ListContract;
            }
        }
        public static bool changeContractOnDB(DTO.Contract contract)
        {
            try
            {
                string query = "UPDATE HopDong SET NgayKyKet = @Value1, NgayHetHan = @Value2, TongTien = @Value3 WHERE MaHopDong = @Value4";

                using (SqlConnection conn = _ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Value1", contract.SignDay);
                        cmd.Parameters.AddWithValue("@Value2", contract.ExpDay);
                        cmd.Parameters.AddWithValue("@Value3", contract.TotalPrice);
                        cmd.Parameters.AddWithValue("@Value4", contract.ID);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return false;
            }
        }
        public static bool removeContractOnDB(string ContractID)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM HopDong WHERE MaHopDong = @Value1", conn))
                    {
                        command.Parameters.AddWithValue("@Value1", ContractID);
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
        public static string getNewContractID()
        {
            try
            {
                DataTable dataTable = new DataTable();

                using (SqlConnection connection = _ConnectSQL.GetSqlConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM HopDong";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                    if (dataTable.Rows.Count <= 0)
                    {
                        return "HD0001";
                    }
                }
                return "HD" + (int.Parse(dataTable.Rows[dataTable.Rows.Count - 1]["MaHopDong"].ToString().Replace("HD", "0"))+1).ToString("D4");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }
        public static bool addContractOnDB(DTO.Contract contract)
        {
            int i = 0;
            try
            {
                using (SqlConnection conn = _ConnectSQL.GetSqlConnection())
                {
                    conn.Open();

                    string query = "INSERT INTO HopDong (MaHopDong, MaKhachHang,NgayKyKet, NgayHetHan, TrangThai,TenKhachHang, TongTien) VALUES (@MaHopDong, @MaKhachHang, @NgayKyKet, @NgayHetHan, @TrangThai,@TenKhachHang, @TongTien)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaHopDong", contract.ID);
                    cmd.Parameters.AddWithValue("@MaKhachHang", contract.CusID);
                    cmd.Parameters.AddWithValue("@NgayKyKet", contract.SignDay);
                    cmd.Parameters.AddWithValue("@NgayHetHan", contract.ExpDay);
                    cmd.Parameters.AddWithValue("@TrangThai", contract.State);
                    cmd.Parameters.AddWithValue("@TenKhachHang", DAO.Customer.getCusNameOfCusOnDB(contract.CusID));
                    cmd.Parameters.AddWithValue("@TongTien", contract.TotalPrice);

                    i = cmd.ExecuteNonQuery();
                    conn.Close();
                }
                DAO.Customer.UpdateRank(contract.CusID);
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

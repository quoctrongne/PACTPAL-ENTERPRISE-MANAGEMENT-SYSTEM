using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Numerics;

namespace AppCNPM.DAO
{
    internal class Report
    {
        public static DataTable getNewCon(string username, string role,DateTime StartDay,DateTime EndDay)
        {
            string query;
            DataTable dataTable = new DataTable();

            try
            {
                using(SqlConnection con = DAO._ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    if (role.ToLower() == "quản lý")
                    {
                        query = "SELECT MaHopDong as 'Mã Hợp Đồng', TenKhachHang as 'Tên Khách Hàng' FROM HopDong WHERE NgayKyKet >= @StartDay AND NgayKyKet <= @EndDay";
                    }
                    else if (role.ToLower() == "nhân viên")
                    {
                        query = @"
                        SELECT MaHopDong as 'Mã Hợp Đồng', KhachHang.TenKhachHang as 'Tên Khách Hàng'
                        FROM HopDong
                        INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                        WHERE KhachHang.MaNhanVien = '" + username + "' AND HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay";
                    }
                    else
                    {
                        query = @"
                        SELECT MaHopDong as 'Mã Hợp Đồng', KhachHang.TenKhachHang as 'Tên Khách Hàng'
                        FROM HopDong
                        INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                        INNER JOIN NhanVien ON KhachHang.MaNhanVien = NhanVien.MaNhanVien
                        WHERE NhanVien.[Nhom] = '" + DAO.Account.getElementUser(username,"Nhom") + "' AND HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay";
                    }
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    sda.SelectCommand.Parameters.AddWithValue("@StartDay", StartDay);
                    sda.SelectCommand.Parameters.AddWithValue("@EndDay", EndDay);
                    sda.Fill(dataTable);

                    con.Close();
                }

            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ nếu có
                Console.WriteLine("Lỗi DAO.Report.getNewContractOnDB(): " + ex.Message,"Lỗi");
            }
            return dataTable;
        }
        public static DataTable getExCon(string username,string role,DateTime startDay, DateTime endDay)
        {
            string query;
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection con = DAO._ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    if (role.ToLower() == "quản lý")
                    {
                        query = "SELECT MaHopDong as 'Mã Hợp Đồng', TenKhachHang as 'Tên Khách Hàng'  FROM HopDong WHERE NgayHetHan >= @StartDay AND NgayHetHan <= @EndDay AND TrangThai = N'Hết hạn'";
                    }
                    else if (role.ToLower() == "nhân viên")
                    {
                        query = "SELECT MaHopDong as 'Mã Hợp Đồng', KhachHang.TenKhachHang as 'Tên Khách Hàng' FROM HopDong INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang WHERE NgayHetHan >= @StartDay AND NgayHetHan <= @EndDay AND TrangThai = N'Hết hạn' AND KhachHang.MaNhanVien = '" + username + "'";
                    }
                    else
                    {
                        query = @"
                SELECT MaHopDong as 'Mã Hợp Đồng', KhachHang.TenKhachHang as 'Tên Khách Hàng'
                FROM HopDong
                INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                INNER JOIN NhanVien ON KhachHang.MaNhanVien = NhanVien.MaNhanVien
                WHERE NhanVien.[Nhom] = '" + DAO.Account.getElementUser(username, "Nhom") + "'  AND HopDong.NgayHetHan >= @StartDay AND HopDong.NgayHetHan <= @EndDay  AND HopDong.TrangThai = N'Hết hạn'";
                    }
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
                    sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
                    sda.Fill(dataTable);
                    con.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi DAO.Report.getExpContract(): " + ex.Message,"Lỗi");

            }
            return dataTable;
        }
        public static DataTable getNewCus(string username, string role,DateTime startDay, DateTime endDay)
        {
            SqlConnection con = DAO._ConnectSQL.GetSqlConnection();
            
            con.Open();
            string query;
            if (role.ToLower() == "quản lý")
            {
                query = @"SELECT KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
            FROM HopDong , KhachHang
            WHERE NgayKyKet >= @StartDay AND NgayKyKet <= @EndDay AND HopDong.MaKhachHang = KhachHang.MaKhachHang
            AND KhachHang.MaKhachHang NOT IN (SELECT KH.MaKhachHang FROM HopDong as HD, KhachHang as KH WHERE HD.NgayKyKet < @StartDay AND HD.MaKhachHang = KH.MaKhachHang) group by KhachHang.MaKhachHang, KhachHang.TenKhachHang ";
            }
            else if (role.ToLower() == "nhân viên")
            {
                query = @"SELECT  KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
            FROM HopDong , KhachHang
            WHERE NgayKyKet >= @StartDay AND NgayKyKet <= @EndDay AND HopDong.MaKhachHang = KhachHang.MaKhachHang
            AND KhachHang.MaKhachHang NOT IN (SELECT KH.MaKhachHang FROM HopDong as HD, KhachHang as KH WHERE HD.NgayKyKet < @StartDay AND HD.MaKhachHang = KH.MaKhachHang) AND KhachHang.MaNhanVien = '" + username + "' group by KhachHang.MaKhachHang, KhachHang.TenKhachHang ";
            }
            else
            {
                query = @" SELECT  KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
            FROM HopDong 
            INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
            INNER JOIN NhanVien ON KhachHang.MaNhanVien = NhanVien.MaNhanVien
            WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
            AND NhanVien.[Nhom] = '" + DAO.Account.getElementUser(username,"Nhom") + "' AND KhachHang.MaKhachHang NOT IN (SELECT KH.MaKhachHang FROM HopDong AS HD INNER JOIN KhachHang AS KH ON HD.MaKhachHang = KH.MaKhachHang WHERE HD.NgayKyKet < @StartDay) group by KhachHang.MaKhachHang, KhachHang.TenKhachHang";

            }

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.Parameters.AddWithValue("@StartDay", startDay);
            sda.SelectCommand.Parameters.AddWithValue("@EndDay", endDay);
            DataTable dataTable = new DataTable();
            sda.Fill(dataTable);
            con.Close();
            return dataTable;
        }
        public static BigInteger getRev(string username, string role, DateTime startDay, DateTime endDay)
        {
            BigInteger totalRevenue = 0;

            using (SqlConnection con = DAO._ConnectSQL.GetSqlConnection())

            {
                con.Open();
                string query;
                if (role.ToLower() == "quản lý")
                {
                    query = @"SELECT SUM(TongTien) AS TongTien 
                        FROM HopDong 
                        WHERE NgayKyKet >= @StartDay AND NgayKyKet <= @EndDay";
                }
                else if (role.ToLower() == "nhân viên")
                {
                    query = @"
                        SELECT SUM(TongTien) AS TongTien
                        FROM HopDong
                        INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                        WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                        AND KhachHang.MaNhanVien = '" + username + "'";
                }
                else
                {
                    query = @"
                        SELECT SUM(TongTien) AS TongTien
                        FROM HopDong
                        INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                        INNER JOIN NhanVien ON KhachHang.MaNhanVien = NhanVien.MaNhanVien
                        WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                        AND NhanVien.[Nhom] = '" + DAO.Account.getElementUser(username, "Nhom") + "'";
                }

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
        public static int getNewCard(string username, string role, DateTime startDay, DateTime endDay)
        {
            int totalCard = 0;

            using (SqlConnection con = DAO._ConnectSQL.GetSqlConnection())
            {
                con.Open();
                string query;
                if (role.ToLower() == "quản lý")
                {
                    query = @"SELECT SUM(SoLuong) AS TongSoLuong
                        FROM The_HopDong
                        INNER JOIN HopDong ON The_HopDong.MaHopDong = HopDong.MaHopDong
                        WHERE NgayKyKet >= @StartDay AND NgayKyKet <= @EndDay";
                }
                else if (role.ToLower() == "nhân viên")
                {
                    query = @"
                        SELECT SUM(The_HopDong.SoLuong) AS TongSoLuong
                        FROM The_HopDong
                        INNER JOIN HopDong ON The_HopDong.MaHopDong = HopDong.MaHopDong
                        INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                        WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                        AND KhachHang.MaNhanVien = '" + username + "'";
                }
                else
                {
                    query = @"
                        SELECT SUM(The_HopDong.SoLuong) AS TongSoLuong
                        FROM The_HopDong
                        INNER JOIN HopDong ON The_HopDong.MaHopDong = HopDong.MaHopDong
                        INNER JOIN KhachHang ON HopDong.MaKhachHang = KhachHang.MaKhachHang
                        INNER JOIN NhanVien ON KhachHang.MaNhanVien = NhanVien.MaNhanVien
                        WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                        AND NhanVien.[Nhom] = '" + DAO.Account.getElementUser(username, "Nhom") + "'";
                }


                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@StartDay", startDay);
                command.Parameters.AddWithValue("@EndDay", endDay);

                object result = command.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    totalCard = Convert.ToInt32(result);
                }
            }

            return totalCard;
        }
        public static DataTable GetRe_Si(string username, string role, DateTime startDay, DateTime endDay)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = DAO._ConnectSQL.GetSqlConnection())
            {
                con.Open();
                string query;
                if (role.ToLower() == "quản lý")
                {
                    query = @"
                SELECT KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
                FROM KhachHang
                INNER JOIN HopDong ON KhachHang.MaKhachHang = HopDong.MaKhachHang
                WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                AND KhachHang.MaKhachHang IN (
                    SELECT HD.MaKhachHang
                    FROM HopDong AS HD
                    WHERE HD.NgayHetHan >= @StartDay AND HD.NgayHetHan <= @EndDay AND HD.TrangThai = N'Hết hạn' 
                ) group by KhachHang.MaKhachHang, KhachHang.TenKhachHang";
                }
                else if (role.ToLower() == "nhân viên")
                {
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
                }
                else
                {
                    query = @"
                SELECT KhachHang.MaKhachHang as 'Mã Khách Hàng',  KhachHang.TenKhachHang as 'Tên Khách Hàng'
                FROM KhachHang
                INNER JOIN HopDong ON KhachHang.MaKhachHang = HopDong.MaKhachHang
                INNER JOIN NhanVien ON KhachHang.MaNhanVien = NhanVien.MaNhanVien
                WHERE HopDong.NgayKyKet >= @StartDay AND HopDong.NgayKyKet <= @EndDay 
                AND KhachHang.MaKhachHang IN (
                    SELECT HD.MaKhachHang
                    FROM HopDong AS HD
                    WHERE HD.NgayHetHan >= @StartDay AND HD.NgayHetHan <= @EndDay AND HD.TrangThai = N'Hết hạn' 
                )    AND NhanVien.[Nhom] = '" + DAO.Account.getElementUser(username, "Nhom") + "'group by KhachHang.MaKhachHang, KhachHang.TenKhachHang";
                }


                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@StartDay", startDay);
                command.Parameters.AddWithValue("@EndDay", endDay);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    dataTable.Load(reader);
                }
            }
            return dataTable;
        }
    }
}

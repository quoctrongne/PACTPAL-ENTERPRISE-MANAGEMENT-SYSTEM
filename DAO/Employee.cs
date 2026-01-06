using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace AppCNPM.DAO
{
    internal class Employee
    {
        public static LinkedList<DTO.Employee> getListEmployeeOnDB(string username, string role, string group, string sort, string search)
        {
            LinkedList<DTO.Employee> ListEmployee = new LinkedList<DTO.Employee>();
            DTO.Employee employ;

            string query = "SELECT * FROM NhanVien";
            if (search != "")
            {
                query += " WHERE TenNhanVien LIKE N'%" + search + "%'";
            }
            if (sort == "Mã Tăng")
            {
                // Mã Tăng
                query += " ORDER BY MaNhanVien ASC";
            }
            else if (sort == "Mã Giảm")
            {
                // Mã Giảm
                query += " ORDER BY MaNhanVien DESC";
            }
            else if (sort == "Tên A->Z")
            {
                // Ngày Bắt Đầu Sớm Nhất
                query += "ORDER BY TenNhanVien ASC";
            }
            else if (sort == "Tên Z->A")
            {
                // Ngày Bắt Đầu Sớm Nhất
                query += "ORDER BY TenNhanVien DESC";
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
                        employ = new DTO.Employee();
                        if (role == "Quản Lý" || dataTable.Rows[i]["Nhom"].ToString() == group)
                        {
                            employ.ID = dataTable.Rows[i]["MaNhanVien"].ToString().Trim();
                            employ.Name = dataTable.Rows[i]["TenNhanVien"].ToString().Trim();
                            employ.Role = dataTable.Rows[i]["ChucVu"].ToString().Trim();
                            employ.Group = dataTable.Rows[i]["Nhom"].ToString().Trim();
                            employ.Email = dataTable.Rows[i]["Email"].ToString().Trim();
                            employ.Gender = dataTable.Rows[i]["GioiTinh"].ToString().Trim();
                            employ.Phone = dataTable.Rows[i]["SoDienThoai"].ToString().Trim();
                            employ.Address = dataTable.Rows[i]["DiaChi"].ToString().Trim();
                            employ.BoD = DateTime.Parse(dataTable.Rows[i]["NgaySinh"].ToString());
                            employ.CCCD = dataTable.Rows[i]["CCCD"].ToString().Trim();
                            ListEmployee.AddLast(employ);
                        }
                    }
                    con.Close();
                    return ListEmployee;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return new LinkedList<DTO.Employee>();
            }
        }
        public static bool InsertEmployeeToDB(DTO.Employee employee)
        {
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    string insertQuery = "INSERT INTO NhanVien (MaNhanVien, TenNhanVien, ChucVu, Nhom, Email, GioiTinh, SoDienThoai, DiaChi, NgaySinh, CCCD) VALUES (@Value1, @Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8, @Value9, @Value10)";

                    using (SqlCommand command = new SqlCommand(insertQuery, con))
                    {
                        // Thêm tham số vào câu lệnh SQL
                        command.Parameters.AddWithValue("@Value1", employee.ID);
                        command.Parameters.AddWithValue("@Value2", employee.Name);
                        command.Parameters.AddWithValue("@Value3", employee.Role);
                        command.Parameters.AddWithValue("@Value4", employee.Group);
                        command.Parameters.AddWithValue("@Value5", employee.Email);
                        command.Parameters.AddWithValue("@Value6", "nam");
                        command.Parameters.AddWithValue("@Value7", employee.Phone);
                        command.Parameters.AddWithValue("@Value8", employee.Address);
                        command.Parameters.AddWithValue("@Value9", "1/1/2004");
                        command.Parameters.AddWithValue("@Value10", employee.CCCD);

                        // Thực thi câu lệnh INSERT
                        command.ExecuteNonQuery();
                    }
                    con.Close();
                    return true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi " + ex, "Lỗi");
                return false;
            }
        }
        public static bool InsertAccountToDB(string IDs, string pass, string email)
        {
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    string insertQuery = "INSERT INTO TaiKhoan (TaiKhoan, MatKhau, Email, SoDangNhapSai) VALUES (@TaiKhoan, @MatKhau, @Email, @SoDangNhapSai)";

                    using (SqlCommand command = new SqlCommand(insertQuery, con))
                    {
                        // Thêm tham số vào câu lệnh SQL
                        command.Parameters.AddWithValue("@TaiKhoan", IDs);
                        command.Parameters.AddWithValue("@MatKhau", pass);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@SoDangNhapSai", "0");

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
        public static string getNewEmployeeID()
        {
            string query = "SELECT * FROM NhanVien";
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
                        return "NS0001";
                    }
                    string id = dataTable.Rows[dataTable.Rows.Count - 1]["MaNhanVien"].ToString();
                    id = id.Replace("NS", "0");
                    int num = int.Parse(id)+1;
                    id = "NS"+(num.ToString("D4"));
                    return id;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }
        public static bool removeEmployeeOnDB(string id)
        {       
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM NhanVien WHERE MaNhanVien = @EmployeeID", conn))
                    {
                        command.Parameters.AddWithValue("@EmployeeID", id);
                        command.ExecuteNonQuery();
                    }
                    using (SqlCommand command = new SqlCommand("DELETE FROM TaiKhoan WHERE TaiKhoan = @EmployeeID", conn))
                    {
                        command.Parameters.AddWithValue("@EmployeeID", id);
                        command.ExecuteNonQuery();
                    }
                    conn.Close();
                    return true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
        public static bool changeEmployeeOnDB(DTO.Employee employee) 
        {
            try
            {
                string query = "UPDATE NhanVien SET TenNhanVien = @EmployeeName, ChucVu = @EmployeeRole, Nhom = @EmployeeGroup, Email = @EmployeeEmail , SoDienThoai = @EmployeePhone ,DiaChi = @EmployeeAddress ,CCCD = @EmployeeCCCD WHERE MaNhanVien = @EmployeeID";

                using (SqlConnection conn = _ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", employee.ID);
                        cmd.Parameters.AddWithValue("@EmployeeName", employee.Name);
                        cmd.Parameters.AddWithValue("@EmployeeRole", employee.Role);
                        cmd.Parameters.AddWithValue("@EmployeeGroup", employee.Group);
                        cmd.Parameters.AddWithValue("@EmployeeEmail", employee.Email);
                        cmd.Parameters.AddWithValue("@EmployeePhone", employee.Phone);
                        cmd.Parameters.AddWithValue("@EmployeeAddress", employee.Address);
                        cmd.Parameters.AddWithValue("@EmployeeCCCD", employee.CCCD);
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
        // Số hợp đồng
        public static int getNumContractUser(string user, DateTime beginTime, DateTime endTime)
        {
            string query = "SELECT KH.MaNhanVien, HD.MaHopDong, HD.TongTien " +
                "FROM NhanVien NV, KhachHang KH, HopDong HD " +
                "WHERE NV.MaNhanVien = KH.MaNhanVien  " +
                "AND NV.MaNhanVien = '" + user + "' " +
                "AND KH.MaKhachHang = HD.MaKhachHang " +
                "AND HD.NgayKyKet >= '" + beginTime.Date.ToString("yyyy/MM/dd") + "'" +
                "AND HD.NgayKyKet <= '" + endTime.Date.ToString("yyyy/MM/dd") + "'";
            int numOfCon;
            using (SqlConnection con = _ConnectSQL.GetSqlConnection())
            {
                con.Open();

                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dataTable = new DataTable();
                sda.Fill(dataTable);
                numOfCon = dataTable.Rows.Count;

                con.Close();
            }
            return numOfCon;
        }

        // Nhận Lương KPI Của Các User
        public static float getUserSalaryPKI(string user, DateTime beginTime, DateTime endTime)
        {
            string query = "SELECT KH.MaNhanVien, HD.MaHopDong, HD.TongTien " +
                    "FROM NhanVien NV, KhachHang KH, HopDong HD " +
                    "WHERE NV.MaNhanVien = KH.MaNhanVien  " +
                    "AND NV.MaNhanVien = '" + user + "' " +
                    "AND KH.MaKhachHang = HD.MaKhachHang " +
                    "AND HD.NgayKyKet >= '" + beginTime.Date.ToString("yyyy/MM/dd") + "'" +
                    "AND HD.NgayKyKet <= '" + endTime.Date.ToString("yyyy/MM/dd") + "'";

            int numOfCon = getNumContractUser(user, beginTime, endTime);
            float commisson = BLL.Employee.Staticstical.getRose(numOfCon);
            float salaryKPI = 0f;

            using (SqlConnection con = _ConnectSQL.GetSqlConnection())
            {
                con.Open();

                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dataTable = new DataTable();
                sda.Fill(dataTable);

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    salaryKPI += float.Parse(dataTable.Rows[i]["TongTien"].ToString()) * commisson;
                }

                con.Close();
            }
            return salaryKPI;
        }


        /////
        ///
        public static LinkedList<string> getEmployees(string group, string username)
        {
            LinkedList<string> list = new LinkedList<string>();
            try
            {
                using (SqlConnection con = DAO._ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    string query = "Select MaNhanVien From NhanVien where Nhom = '" + group + "'";
                    SqlCommand command = new SqlCommand(query, con);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    foreach (DataRow row in dataTable.Rows)
                    {

                        string maNhanVien = row["MaNhanVien"].ToString();
                        if (maNhanVien != username)
                        {
                            list.AddLast(maNhanVien);
                        }
                    }
                    con.Close();
                    return list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return new LinkedList<string>();
            }
        }
        public static bool setRoleEmployeeOnDB(string newEmpID, string oldEmpID)
        {
            try
            {
                string query = "UPDATE KhachHang SET MaNhanVien = @MaNhanVien WHERE MaNhanVien = @MaNhanVienCu";
                using (SqlConnection connection = DAO._ConnectSQL.GetSqlConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MaNhanVien", newEmpID);
                        command.Parameters.AddWithValue("@MaNhanVienCu", oldEmpID);
                        command.ExecuteNonQuery();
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
    }
}

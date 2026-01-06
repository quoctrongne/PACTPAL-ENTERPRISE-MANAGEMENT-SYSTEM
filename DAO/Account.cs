using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace AppCNPM.DAO
{
    internal class Account
    {
        // Kiểm tra có tồn tại Account không
        public static bool checkAccountUsername(string username)
        {
            string query = "SELECT * FROM TaiKhoan WHERE TaiKhoan = '" + username + "';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();

                    if (dataTable.Rows.Count > 0)
                    {
                        return true;
                    }
                    return false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
        public static bool checkAccountPassword(string username, string password)
        {
            string query = "SELECT * FROM TaiKhoan WHERE TaiKhoan = '" + username + "' AND MatKhau = '" + password + "';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();

                    if (dataTable.Rows.Count > 0)
                    {
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
        public static int getNumLoginLose(string username)
        {
            int LoginLose = 0;
            string query = "SELECT * FROM TaiKhoan WHERE TaiKhoan = '" + username + "';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();
                    return LoginLose = int.Parse(dataTable.Rows[0]["SoDangNhapSai"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return 0;
            }
        } 
        public static void increaseNumLoginLose(string username,int numLoginLose)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("UPDATE TaiKhoan SET SoDangNhapSai = @SoDangNhapSai WHERE TaiKhoan = @username", conn))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@SoDangNhapSai", numLoginLose + 1);
                        command.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
            }
        }

        public static void resetNumLoginLose(string username)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("UPDATE TaiKhoan SET SoDangNhapSai = @SoDangNhapSai WHERE TaiKhoan = @username", conn))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@SoDangNhapSai", 0);
                        command.ExecuteNonQuery();
                    }
                    conn.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
            }
        }


        

        public static bool checkEmailDB(string email)
        {
            string query = "SELECT * FROM TaiKhoan WHERE Email = '" + email + "';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();

                    if (dataTable.Rows.Count > 0)
                    {
                        return true;
                    }
                }
                return false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
        public static string getUserFormEmail(string email)
        {
            string query = "SELECT * FROM TaiKhoan WHERE Email = '" + email + "';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();

                    if (dataTable.Rows.Count > 0)
                    {
                        return (dataTable.Rows[0]["TaiKhoan"]).ToString();
                    }
                    return "";

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }
        public static bool updateNewPass(string email, string password)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE Email = @email", conn))
                    {
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@MatKhau", password);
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
        public static string[] getUserInfo(string username) 
        {
            string[] text = new string[5];
            string query = "SELECT * FROM NhanVien WHERE MaNhanVien = '"+username+"';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();

                    if (dataTable.Rows.Count > 0)
                    {
                        text[0] = dataTable.Rows[0]["TenNhanVien"].ToString();
                        text[1] = DateTime.Parse(dataTable.Rows[0]["NgaySinh"].ToString()).ToString(ConfigurationManager.AppSettings["typeDate"]);
                        text[2] = dataTable.Rows[0]["GioiTinh"].ToString();
                        text[3] = dataTable.Rows[0]["SoDienThoai"].ToString();
                        text[4] = dataTable.Rows[0]["DiaChi"].ToString();
                        return text;
                    }
                    MessageBox.Show("Không tìm thấy user: " + username, "Thông Báo");
                    return text;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return text;
            }
        }
        public static bool updatePassword(string username, string password)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE TaiKhoan = @username", conn))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@MatKhau", password);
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
        public static string getElementUser(string username, string col)
        {
            string query = "SELECT "+col+" FROM NhanVien WHERE MaNhanVien = '" + username + "';";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();
                    return (dataTable.Rows[0][col]).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }


        ////////
        ///
        public static bool setNumLogin(string username,int num)
        {
            try
            {
                using (SqlConnection con = _ConnectSQL.GetSqlConnection())
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("UPDATE TaiKhoan SET SoDangNhapSai = @wrongTime WHERE TaiKhoan = @username", con))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@wrongTime", num);
                        command.ExecuteNonQuery();
                    }
                    con.Close();
                }
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return false;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using System.Collections;
using System.Data.SqlTypes;
using System.Configuration;

namespace AppCNPM.DAO
{
    internal class Event
    {
        public static LinkedList<DTO.Event> getEventsNonImageOnDB(string TypeSort, string TextSearch)
        {
            LinkedList<DTO.Event> ListEvent = new LinkedList<DTO.Event>();
            string query = "SELECT MaSuKien,TenSuKien,NgayBatDau,NgayKetThuc,MoTa FROM SuKien";
            
            if (TextSearch != "")
            {
                query+= " WHERE TenSuKien LIKE N'%"+ TextSearch +"%'";
            }
            if (TypeSort == "Mã Tăng")
            {
                // Mã Tăng
                query += " ORDER BY MaSuKien ASC";
            }
            else if(TypeSort == "Mã Giảm")
            {
                // Mã Giảm
                query += " ORDER BY MaSuKien DESC";
            }
            else if (TypeSort == "Ngày Bắt Đầu Sớm Nhất")
            {
                // Ngày Bắt Đầu Sớm Nhất
                query += " ORDER BY NgayBatDau ASC";
            }
            else if (TypeSort == "Ngày Bắt Đầu Trễ Nhất")
            {
                // Ngày Bắt Đầu Trễ Nhất
                query += " ORDER BY NgayBatDau DESC";
            }
            else if (TypeSort == "Ngày Kết Thúc Sớm Nhất")
            {
                // Ngày Kết Thúc Sớm Nhất
                query += " ORDER BY NgayKetThuc ASC";
            }
            else if (TypeSort == "Ngày Kết Thúc Trễ Nhất")
            {
                // Ngày Kết Thúc Trễ Nhất
                query += " ORDER BY NgayKetThuc DESC";
            }
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();
                    int size = dataTable.Rows.Count;
                    if (size > 0)
                    {
                        for(int i = 0; i < size; i++)
                        {
                            DTO.Event e = new DTO.Event();
                            e.ID = dataTable.Rows[i]["MaSuKien"].ToString();
                            e.Name = dataTable.Rows[i]["TenSuKien"].ToString();
                            e.StartDay = DateTime.Parse(dataTable.Rows[i]["NgayBatDau"].ToString());
                            e.EndDay = DateTime.Parse(dataTable.Rows[i]["NgayKetThuc"].ToString());
                            e.Des = dataTable.Rows[i]["MoTa"].ToString();
                            ListEvent.AddLast(e);
                        }
                    }
                    return ListEvent;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return ListEvent;
            }
        }
        public static bool removeEventOnDB(string EventID)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM SuKien WHERE MaSuKien = @EventID", conn))
                    {
                        command.Parameters.AddWithValue("@EventID", EventID);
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
        public static string getNewEventID()
        {
            string query = "SELECT * FROM SuKien";
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.Fill(dataTable);
                    conn.Close();
                    return dataTable.Rows[dataTable.Rows.Count - 1]["MaSuKien"].ToString();
                }
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex, "Lỗi");
                return "";
            }
        }
        public static bool addNewEvenOnDB(DTO.Event events)
        {
            try
            {
                using (SqlConnection conn = DAO._ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO SuKien (MaSuKien, TenSuKien,NgayBatDau, NgayKetThuc, Mota) VALUES (@MaSK, @TenSK, @NgayBD, @NgayKT, @Mota)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSK", events.ID);
                        cmd.Parameters.AddWithValue("@TenSK", events.Name);
                        cmd.Parameters.AddWithValue("@NgayBD", events.StartDay.ToString("MM/dd/yyyy"));//ConfigurationManager.AppSettings["TypeDate"]
                        cmd.Parameters.AddWithValue("@NgayKT", events.EndDay.ToString("MM/dd/yyyy"));
                        cmd.Parameters.AddWithValue("@Mota", events.Des);
                        cmd.ExecuteNonQuery();
                    }

                    if (events.Image != null)
                    {
                        query = "UPDATE SuKien SET HinhSK = @EventImage WHERE MaSuKien = @EventID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@EventID", events.ID);
                            cmd.Parameters.Add("@EventImage", SqlDbType.Image).Value = new SqlBytes(events.Image);
                            cmd.ExecuteNonQuery();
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
        public static bool updateEventToDB(DTO.Event events)
        {
            try
            {
                int i=0;
                string query = "UPDATE SuKien SET TenSuKien = @EventName, NgayBatDau = @StartDay, NgayKetThuc = @EndDay, Mota = @EventDes WHERE MaSuKien = @EventID";
                using (SqlConnection conn = _ConnectSQL.GetSqlConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EventName", events.Name);
                        cmd.Parameters.AddWithValue("@StartDay", events.StartDay.ToString("MM/dd/yyyy"));
                        cmd.Parameters.AddWithValue("@EndDay", events.EndDay.ToString("MM/dd/yyyy"));
                        cmd.Parameters.AddWithValue("@EventDes", events.Des);
                        cmd.Parameters.AddWithValue("@EventID", events.ID);
                        i = cmd.ExecuteNonQuery();

                    }
                    if (events.Image != null)
                    {
                        query = "UPDATE SuKien SET HinhSK = @EventImage WHERE MaSuKien = @EventID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@EventID", events.ID);
                            cmd.Parameters.Add("@EventImage", SqlDbType.Image).Value = new SqlBytes(events.Image);
                            i += cmd.ExecuteNonQuery();
                        }
                    }
                    if (i == 0)
                    {
                        return false;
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
        public static byte[] getEventImageOnDB(string EventID)
        {
            try
            {
                string query = "SELECT HinhSK FROM SuKien WHERE MaSuKien = @EventID";
                using (SqlConnection connection = DAO._ConnectSQL.GetSqlConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EventID",EventID);
                        object result = command.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            connection.Close();
                            return (byte[])result;
                        }
                        connection.Close();
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return null;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.DAO
{
    public static class _ConnectSQL
    {
        //private static string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Data\Project\Code_Cs\CNPM\AppCNPM\QuanLyHopDong.mdf;Integrated Security=True";
        private static string[] keys = { "SQLLocal", "SQLExpress" };
        public static string GetConnectionString(string typeSQL)
        {
            string @DataDirectory = AppDomain.CurrentDomain.BaseDirectory.Replace(@"\bin\Release\net8.0-windows\", @"\").Replace(@"\bin\Debug\net8.0-windows\", @"\");
            string @connectionString = ConfigurationManager.AppSettings[typeSQL];
            @connectionString = @connectionString.Replace(@"[DataDirectory]", @DataDirectory);
            return @connectionString;
        }
        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(GetConnectionString(keys[0]));
        }
    }
}

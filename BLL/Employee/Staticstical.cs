using AppCNPM.DAO;
using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.BLL.Employee
{
    internal class Staticstical
    {
        public static DataTable getTableStaticstical(LinkedList<DTO.Employee> ListEmployee,DateTime StartDay, DateTime EndDay)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã Nhân Viên", typeof(string));
            dt.Columns.Add("Số Hợp Đồng", typeof(int));
            dt.Columns.Add("Lương KPI", typeof(float));
            dt.Columns.Add("Mức Hoa Hồng", typeof(string));


            for (int i = 0; i < ListEmployee.Count; i++)
            {
                string user = ListEmployee.ElementAt(i).ID;
                int numOfCon = DAO.Employee.getNumContractUser(user, StartDay, EndDay);
                if (numOfCon == 0)
                {
                    continue;
                }
                float commission = getRose(numOfCon);
                float salaryKPI = DAO.Employee.getUserSalaryPKI(user, StartDay, EndDay);
                dt.Rows.Add(user, numOfCon, salaryKPI, (commission*100).ToString() + "%");

            }
            return dt;
        }

        // Nhận % hoa hồng
        public static float getRose(int numContract)
        {
            float[,] Com = { { 0, 14, 0.1f }, { 15, 24, 0.15f }, { 25, 34, 0.2f }, { 35, 40, 0.25f } };
            float com = 0.0f;
            for (int i = 0; i < Com.GetLength(0); i++)
            {
                if ((int)Com[i, 0] <= numContract && numContract <= (int)Com[i, 1])
                {
                    com = Com[i, 2];
                }
            }
            return com;
        }

    }
}

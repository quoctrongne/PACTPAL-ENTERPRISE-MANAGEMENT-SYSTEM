using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCNPM.BLL.Report
{
    internal class Report
    {
        // Hàm để thiết lập nội dung và định dạng cho một bảng dữ liệu
        public static IXLWorksheet SetupWorksheet(IXLWorksheet worksheet, string title, string count, DataGridView dataGridView)
        {
            // Đặt tiêu đề và nội dung cho bảng dữ liệu
            worksheet.Cell(1, 1).Value = title;
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 13;
            worksheet.Cell(2, 1).Value = "Total: " + count;

            // Đặt dữ liệu từ DataGridView vào bảng Excel
            worksheet.Cell(3, 1).InsertTable(dataGridView.DataSource as DataTable);

            // Điều chỉnh kích thước cột để vừa với nội dung
            worksheet.Columns().AdjustToContents();
            return worksheet;
        }

        // Hàm để thiết lập nội dung cho bảng thống kê Revenue và New Cards
        public static IXLWorksheet SetupRevAndCardWorksheet(IXLWorksheet worksheet, string revenue, string cards)
        {
            // Đặt tiêu đề và nội dung cho bảng thống kê Revenue và New Cards
            worksheet.Cell(1, 1).Value = "Doanh Thu";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 13;
            worksheet.Cell(1, 2).Value = revenue;


            worksheet.Cell(2, 1).Value = "Số Lượng Thẻ";
            worksheet.Cell(2, 1).Style.Font.Bold = true;
            worksheet.Cell(2, 1).Style.Font.FontSize = 13;
            worksheet.Cell(2, 2).Value = cards;
            worksheet.Columns().AdjustToContents();

            return worksheet;
        }
    }
}

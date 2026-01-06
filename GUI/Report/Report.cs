using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCNPM.GUI.Report
{
    public partial class Report : Form
    {
        private string username;
        private string role;
        public Report(string username,string role)
        {
            this.username = username;
            this.role = role;
            InitializeComponent();
            dtpStart.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now;
        }

        private void btnStatistical_Click(object sender, EventArgs e)
        {
            txtNewCus.Text = DAO.Report.getNewCus(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date).Rows.Count.ToString();
            dgvNewCus.DataSource = DAO.Report.getNewCus(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date);

            txtConEx.Text = DAO.Report.getExCon(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date).Rows.Count.ToString();
            dgvExCon.DataSource = DAO.Report.getExCon(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date);
            txtReve.Text = DAO.Report.getRev(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date).ToString();
            txtCard.Text = DAO.Report.getNewCard(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date).ToString();
            
            txtConReSi.Text = DAO.Report.GetRe_Si(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date).Rows.Count.ToString();
            dgvRe_Si.DataSource = DAO.Report.GetRe_Si(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date);

            txtNewCon.Text = DAO.Report.getNewCon(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date).Rows.Count.ToString();
            dgvNewCon.DataSource = DAO.Report.getNewCon(this.username, this.role, dtpStart.Value.Date, dtpEnd.Value.Date);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo SaveFileDialog để cho phép người dùng chọn vị trí và tên tệp Excel
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;

                // Nếu người dùng chọn vị trí và tên tệp Excel
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = saveFileDialog.FileName;

                    // Tạo một workbook mới
                    using (var workbook = new XLWorkbook())
                    {
                        // Bảng thống kê New Customers
                        var worksheetNewCus = workbook.Worksheets.Add("Khách Hàng Mới");
                        SetupWorksheet(worksheetNewCus, "Khách Hàng Mới", txtNewCus.Text, dgvNewCus);

                        // Bảng thống kê Expired Contracts
                        var worksheetExCon = workbook.Worksheets.Add("Hợp Đồng Hết Hạn");
                        SetupWorksheet(worksheetExCon, "Hợp Đồng Hết Hạn", txtConEx.Text, dgvExCon);

                        // Bảng thống kê Re-signed Contracts
                        var worksheetReSi = workbook.Worksheets.Add("Khách Hàng Tái Kí");
                        SetupWorksheet(worksheetReSi, "Khách Hàng Tái Kí", txtConReSi.Text, dgvRe_Si);

                        // Bảng thống kê New Contracts
                        var worksheetNewCon = workbook.Worksheets.Add("Hợp Đồng Mới");
                        SetupWorksheet(worksheetNewCon, "Hợp Đồng Mới", txtNewCon.Text, dgvNewCon);


                        // Bảng thống kê Revenue và New Cards
                        var worksheetRevAndCard = workbook.Worksheets.Add("Doanh Thu và Số Lượng Thẻ");
                        SetupRevAndCardWorksheet(worksheetRevAndCard, txtReve.Text, txtCard.Text);

                        // Lưu workbook ra file Excel
                        workbook.SaveAs(fileName);
                        MessageBox.Show("Dữ liệu đã được xuất ra file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi xuất file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Hàm để thiết lập nội dung và định dạng cho một bảng dữ liệu
        private void SetupWorksheet(IXLWorksheet worksheet, string title, string count, DataGridView dataGridView)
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
        }

        // Hàm để thiết lập nội dung cho bảng thống kê Revenue và New Cards
        private void SetupRevAndCardWorksheet(IXLWorksheet worksheet, string revenue, string cards)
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
        }
    }
}

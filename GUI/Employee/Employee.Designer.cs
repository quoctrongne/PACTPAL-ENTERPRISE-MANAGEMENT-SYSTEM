namespace AppCNPM.GUI.Employee
{
    partial class Employee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelContainer = new Panel();
            pnlMenu = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAddEmployee = new Button();
            panel1 = new Panel();
            lblSalary = new Label();
            dgvStatistical = new DataGridView();
            btnStatistical = new Button();
            dtpTimeEnd = new DateTimePicker();
            dtpTimeBegin = new DateTimePicker();
            cbbFilter = new ComboBox();
            lblTilte = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlEmployee = new Panel();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panelContainer.SuspendLayout();
            pnlMenu.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatistical).BeginInit();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.AccessibleName = "";
            panelContainer.BackColor = Color.White;
            panelContainer.Controls.Add(pnlMenu);
            panelContainer.Controls.Add(btnAddEmployee);
            panelContainer.Controls.Add(panel1);
            panelContainer.Controls.Add(dgvStatistical);
            panelContainer.Controls.Add(btnStatistical);
            panelContainer.Controls.Add(dtpTimeEnd);
            panelContainer.Controls.Add(dtpTimeBegin);
            panelContainer.Controls.Add(cbbFilter);
            panelContainer.Controls.Add(lblTilte);
            panelContainer.Controls.Add(txtSearch);
            panelContainer.Controls.Add(btnSearch);
            panelContainer.Controls.Add(pnlEmployee);
            panelContainer.Location = new Point(-1, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1110, 1053);
            panelContainer.TabIndex = 96;
            // 
            // pnlMenu
            // 
            pnlMenu.AccessibleName = "";
            pnlMenu.AutoScroll = true;
            pnlMenu.BackColor = Color.RoyalBlue;
            pnlMenu.Controls.Add(label4);
            pnlMenu.Controls.Add(label3);
            pnlMenu.Controls.Add(label2);
            pnlMenu.Controls.Add(label1);
            pnlMenu.Location = new Point(28, 155);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(1060, 57);
            pnlMenu.TabIndex = 96;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(150, 12);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(106, 28);
            label4.TabIndex = 111;
            label4.Text = "Họ Và Tên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(750, 12);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(80, 28);
            label3.TabIndex = 110;
            label3.Text = "Địa Chỉ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(500, 14);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 109;
            label2.Text = "Số Điện Thoại";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(10, 12);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(71, 28);
            label1.TabIndex = 108;
            label1.Text = "Mã Số";
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.BackColor = Color.RoyalBlue;
            btnAddEmployee.FlatStyle = FlatStyle.Flat;
            btnAddEmployee.Font = new Font("Segoe UI", 12F);
            btnAddEmployee.ForeColor = Color.White;
            btnAddEmployee.Location = new Point(253, 83);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(135, 40);
            btnAddEmployee.TabIndex = 107;
            btnAddEmployee.Text = "Thêm";
            btnAddEmployee.UseVisualStyleBackColor = false;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(lblSalary);
            panel1.ForeColor = Color.Black;
            panel1.Location = new Point(28, 676);
            panel1.Name = "panel1";
            panel1.Size = new Size(1060, 45);
            panel1.TabIndex = 106;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSalary.ForeColor = Color.White;
            lblSalary.Location = new Point(421, 7);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(190, 28);
            lblSalary.TabIndex = 104;
            lblSalary.Text = "Thống Kê Hoa Hồng";
            // 
            // dgvStatistical
            // 
            dgvStatistical.BackgroundColor = Color.Lavender;
            dgvStatistical.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStatistical.Location = new Point(28, 790);
            dgvStatistical.Name = "dgvStatistical";
            dgvStatistical.RowHeadersWidth = 51;
            dgvStatistical.Size = new Size(1060, 230);
            dgvStatistical.TabIndex = 105;
            // 
            // btnStatistical
            // 
            btnStatistical.BackColor = SystemColors.Window;
            btnStatistical.Font = new Font("Segoe UI", 12F);
            btnStatistical.ForeColor = Color.Navy;
            btnStatistical.Location = new Point(955, 727);
            btnStatistical.Name = "btnStatistical";
            btnStatistical.Size = new Size(133, 49);
            btnStatistical.TabIndex = 103;
            btnStatistical.Text = "Thống Kê";
            btnStatistical.UseVisualStyleBackColor = false;
            btnStatistical.Click += btnStatistical_Click_1;
            // 
            // dtpTimeEnd
            // 
            dtpTimeEnd.CalendarFont = new Font("Segoe UI", 9F);
            dtpTimeEnd.Font = new Font("Segoe UI", 12F);
            dtpTimeEnd.Location = new Point(389, 737);
            dtpTimeEnd.Name = "dtpTimeEnd";
            dtpTimeEnd.Size = new Size(343, 34);
            dtpTimeEnd.TabIndex = 102;
            // 
            // dtpTimeBegin
            // 
            dtpTimeBegin.CalendarFont = new Font("Segoe UI", 9F);
            dtpTimeBegin.Font = new Font("Segoe UI", 12F);
            dtpTimeBegin.Location = new Point(28, 737);
            dtpTimeBegin.Name = "dtpTimeBegin";
            dtpTimeBegin.Size = new Size(335, 34);
            dtpTimeBegin.TabIndex = 101;
            // 
            // cbbFilter
            // 
            cbbFilter.BackColor = Color.RoyalBlue;
            cbbFilter.Font = new Font("Segoe UI", 12F);
            cbbFilter.ForeColor = Color.White;
            cbbFilter.FormattingEnabled = true;
            cbbFilter.Location = new Point(30, 87);
            cbbFilter.Name = "cbbFilter";
            cbbFilter.Size = new Size(205, 36);
            cbbFilter.TabIndex = 100;
            cbbFilter.SelectedIndexChanged += cbbFilter_SelectedIndexChanged;
            // 
            // lblTilte
            // 
            lblTilte.AutoSize = true;
            lblTilte.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTilte.ForeColor = Color.Navy;
            lblTilte.Location = new Point(25, 10);
            lblTilte.Margin = new Padding(5, 0, 5, 0);
            lblTilte.Name = "lblTilte";
            lblTilte.Size = new Size(171, 50);
            lblTilte.TabIndex = 99;
            lblTilte.Text = "Nhân Sự";
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.RoyalBlue;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(770, 89);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 36);
            txtSearch.TabIndex = 96;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 13F);
            btnSearch.Location = new Point(970, 87);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 40);
            btnSearch.TabIndex = 97;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlEmployee
            // 
            pnlEmployee.AccessibleName = "";
            pnlEmployee.AutoScroll = true;
            pnlEmployee.BackColor = SystemColors.Control;
            pnlEmployee.Location = new Point(28, 211);
            pnlEmployee.Name = "pnlEmployee";
            pnlEmployee.Size = new Size(1060, 441);
            pnlEmployee.TabIndex = 95;
            // 
            // Employee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(1112, 1053);
            Controls.Add(panelContainer);
            Name = "Employee";
            Text = "Employee";
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatistical).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Button btnAddEmployee;
        private Panel panel1;
        private Label lblSalary;
        private DataGridView dgvStatistical;
        private Button btnStatistical;
        private DateTimePicker dtpTimeEnd;
        private DateTimePicker dtpTimeBegin;
        private ComboBox cbbFilter;
        private Label lblTilte;
        private TextBox txtSearch;
        private Button btnSearch;
        private Panel pnlEmployee;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel pnlMenu;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}
namespace AppCNPM.GUI.Report
{
    partial class Report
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            btnStatistical = new Button();
            label2 = new Label();
            label1 = new Label();
            dtpEnd = new DateTimePicker();
            dtpStart = new DateTimePicker();
            lblTitle = new Label();
            PanelContent = new Panel();
            dgvRe_Si = new DataGridView();
            dgvNewCus = new DataGridView();
            dgvExCon = new DataGridView();
            dgvNewCon = new DataGridView();
            txtNewCon = new TextBox();
            txtNewCus = new TextBox();
            txtReve = new TextBox();
            btnExcel = new Button();
            txtCard = new TextBox();
            txtConReSi = new TextBox();
            txtConEx = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            PanelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRe_Si).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvNewCus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvExCon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvNewCon).BeginInit();
            SuspendLayout();
            // 
            // btnStatistical
            // 
            btnStatistical.BackColor = Color.RoyalBlue;
            btnStatistical.FlatStyle = FlatStyle.Flat;
            btnStatistical.Font = new Font("Segoe UI", 12F);
            btnStatistical.ForeColor = Color.White;
            btnStatistical.Location = new Point(945, 77);
            btnStatistical.Name = "btnStatistical";
            btnStatistical.Size = new Size(132, 42);
            btnStatistical.TabIndex = 94;
            btnStatistical.Text = "Thống Kê";
            btnStatistical.UseVisualStyleBackColor = false;
            btnStatistical.Click += btnStatistical_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(294, 88);
            label2.Name = "label2";
            label2.Size = new Size(57, 31);
            label2.TabIndex = 93;
            label2.Text = "Đến";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(39, 86);
            label1.Name = "label1";
            label1.Size = new Size(48, 31);
            label1.TabIndex = 92;
            label1.Text = "Từ ";
            // 
            // dtpEnd
            // 
            dtpEnd.CalendarFont = new Font("Segoe UI", 15F);
            dtpEnd.CustomFormat = "dd/MM/yyyy";
            dtpEnd.Font = new Font("Segoe UI", 14F);
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(357, 80);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(191, 39);
            dtpEnd.TabIndex = 91;
            // 
            // dtpStart
            // 
            dtpStart.CalendarFont = new Font("Segoe UI", 15F);
            dtpStart.CustomFormat = "dd/MM/yyyy";
            dtpStart.Font = new Font("Segoe UI", 14F);
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(93, 80);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(195, 39);
            dtpStart.TabIndex = 90;
            dtpStart.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.MidnightBlue;
            lblTitle.Location = new Point(36, 8);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(165, 50);
            lblTitle.TabIndex = 89;
            lblTitle.Text = "Báo Cáo";
            // 
            // PanelContent
            // 
            PanelContent.BackColor = Color.GhostWhite;
            PanelContent.Controls.Add(dgvRe_Si);
            PanelContent.Controls.Add(dgvNewCus);
            PanelContent.Controls.Add(dgvExCon);
            PanelContent.Controls.Add(dgvNewCon);
            PanelContent.Controls.Add(txtNewCon);
            PanelContent.Controls.Add(txtNewCus);
            PanelContent.Controls.Add(txtReve);
            PanelContent.Controls.Add(btnExcel);
            PanelContent.Controls.Add(txtCard);
            PanelContent.Controls.Add(txtConReSi);
            PanelContent.Controls.Add(txtConEx);
            PanelContent.Controls.Add(label8);
            PanelContent.Controls.Add(label7);
            PanelContent.Controls.Add(label6);
            PanelContent.Controls.Add(label5);
            PanelContent.Controls.Add(label4);
            PanelContent.Controls.Add(label3);
            PanelContent.Location = new Point(36, 136);
            PanelContent.Name = "PanelContent";
            PanelContent.Size = new Size(1041, 1314);
            PanelContent.TabIndex = 95;
            // 
            // dgvRe_Si
            // 
            dgvRe_Si.AllowUserToDeleteRows = false;
            dgvRe_Si.AllowUserToResizeColumns = false;
            dgvRe_Si.AllowUserToResizeRows = false;
            dgvRe_Si.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRe_Si.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvRe_Si.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.RoyalBlue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 15F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRe_Si.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRe_Si.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 13F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRe_Si.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRe_Si.Location = new Point(11, 998);
            dgvRe_Si.Name = "dgvRe_Si";
            dgvRe_Si.RowHeadersWidth = 51;
            dgvRe_Si.Size = new Size(1007, 186);
            dgvRe_Si.TabIndex = 94;
            // 
            // dgvNewCus
            // 
            dgvNewCus.AllowUserToDeleteRows = false;
            dgvNewCus.AllowUserToResizeColumns = false;
            dgvNewCus.AllowUserToResizeRows = false;
            dgvNewCus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNewCus.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvNewCus.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.RoyalBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 15F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvNewCus.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvNewCus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 13F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvNewCus.DefaultCellStyle = dataGridViewCellStyle4;
            dgvNewCus.Location = new Point(11, 706);
            dgvNewCus.Name = "dgvNewCus";
            dgvNewCus.RowHeadersWidth = 51;
            dgvNewCus.Size = new Size(1007, 186);
            dgvNewCus.TabIndex = 93;
            // 
            // dgvExCon
            // 
            dgvExCon.AllowUserToDeleteRows = false;
            dgvExCon.AllowUserToResizeColumns = false;
            dgvExCon.AllowUserToResizeRows = false;
            dgvExCon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExCon.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvExCon.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.RoyalBlue;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 15F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvExCon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvExCon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 13F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvExCon.DefaultCellStyle = dataGridViewCellStyle6;
            dgvExCon.Location = new Point(11, 395);
            dgvExCon.Name = "dgvExCon";
            dgvExCon.RowHeadersWidth = 51;
            dgvExCon.Size = new Size(1007, 186);
            dgvExCon.TabIndex = 92;
            // 
            // dgvNewCon
            // 
            dgvNewCon.AllowUserToDeleteRows = false;
            dgvNewCon.AllowUserToResizeColumns = false;
            dgvNewCon.AllowUserToResizeRows = false;
            dgvNewCon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNewCon.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvNewCon.BackgroundColor = Color.Gainsboro;
            dgvNewCon.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.RoyalBlue;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 15F);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvNewCon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvNewCon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 13F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvNewCon.DefaultCellStyle = dataGridViewCellStyle8;
            dgvNewCon.Location = new Point(11, 97);
            dgvNewCon.Name = "dgvNewCon";
            dgvNewCon.RowHeadersWidth = 51;
            dgvNewCon.Size = new Size(1007, 186);
            dgvNewCon.TabIndex = 91;
            // 
            // txtNewCon
            // 
            txtNewCon.BackColor = Color.Lavender;
            txtNewCon.BorderStyle = BorderStyle.FixedSingle;
            txtNewCon.Font = new Font("Segoe UI", 16F);
            txtNewCon.Location = new Point(11, 48);
            txtNewCon.Name = "txtNewCon";
            txtNewCon.ReadOnly = true;
            txtNewCon.Size = new Size(300, 43);
            txtNewCon.TabIndex = 90;
            // 
            // txtNewCus
            // 
            txtNewCus.BackColor = Color.Lavender;
            txtNewCus.BorderStyle = BorderStyle.FixedSingle;
            txtNewCus.Font = new Font("Segoe UI", 16F);
            txtNewCus.Location = new Point(11, 657);
            txtNewCus.Name = "txtNewCus";
            txtNewCus.ReadOnly = true;
            txtNewCus.Size = new Size(1007, 43);
            txtNewCus.TabIndex = 89;
            // 
            // txtReve
            // 
            txtReve.BackColor = Color.Lavender;
            txtReve.BorderStyle = BorderStyle.FixedSingle;
            txtReve.Font = new Font("Segoe UI", 16F);
            txtReve.Location = new Point(718, 47);
            txtReve.Name = "txtReve";
            txtReve.ReadOnly = true;
            txtReve.Size = new Size(300, 43);
            txtReve.TabIndex = 88;
            // 
            // btnExcel
            // 
            btnExcel.BackColor = Color.White;
            btnExcel.Font = new Font("Segoe UI", 14F);
            btnExcel.ForeColor = Color.Navy;
            btnExcel.Location = new Point(883, 1215);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(135, 51);
            btnExcel.TabIndex = 87;
            btnExcel.Text = "Xuất Excel";
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += btnExcel_Click;
            // 
            // txtCard
            // 
            txtCard.BackColor = Color.Lavender;
            txtCard.BorderStyle = BorderStyle.FixedSingle;
            txtCard.Font = new Font("Segoe UI", 16F);
            txtCard.Location = new Point(365, 48);
            txtCard.Name = "txtCard";
            txtCard.ReadOnly = true;
            txtCard.Size = new Size(300, 43);
            txtCard.TabIndex = 86;
            // 
            // txtConReSi
            // 
            txtConReSi.BackColor = Color.Lavender;
            txtConReSi.BorderStyle = BorderStyle.FixedSingle;
            txtConReSi.Font = new Font("Segoe UI", 16F);
            txtConReSi.Location = new Point(11, 949);
            txtConReSi.Name = "txtConReSi";
            txtConReSi.ReadOnly = true;
            txtConReSi.Size = new Size(1007, 43);
            txtConReSi.TabIndex = 85;
            // 
            // txtConEx
            // 
            txtConEx.BackColor = Color.Lavender;
            txtConEx.BorderStyle = BorderStyle.FixedSingle;
            txtConEx.Font = new Font("Segoe UI", 16F);
            txtConEx.Location = new Point(11, 346);
            txtConEx.Name = "txtConEx";
            txtConEx.ReadOnly = true;
            txtConEx.Size = new Size(1007, 43);
            txtConEx.TabIndex = 83;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Navy;
            label8.Location = new Point(11, 610);
            label8.Name = "label8";
            label8.Size = new Size(226, 31);
            label8.TabIndex = 82;
            label8.Text = "Số Khách Hàng Mới";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(11, 915);
            label7.Name = "label7";
            label7.Size = new Size(241, 31);
            label7.TabIndex = 81;
            label7.Text = "Số Khách Hàng Tái Kí";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(718, 13);
            label6.Name = "label6";
            label6.Size = new Size(193, 31);
            label6.TabIndex = 80;
            label6.Text = "Tổng Doanh Thu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(365, 12);
            label5.Name = "label5";
            label5.Size = new Size(147, 31);
            label5.TabIndex = 79;
            label5.Text = "Tổng Số Thẻ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(11, 312);
            label4.Name = "label4";
            label4.Size = new Size(253, 31);
            label4.TabIndex = 78;
            label4.Text = "Số Hợp Đồng Hết Hạn";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(5, 14);
            label3.Name = "label3";
            label3.Size = new Size(207, 31);
            label3.TabIndex = 77;
            label3.Text = "Số Hợp Đồng Mới";
            // 
            // Report
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(1112, 727);
            Controls.Add(PanelContent);
            Controls.Add(btnStatistical);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(lblTitle);
            Name = "Report";
            Text = "Report";
            PanelContent.ResumeLayout(false);
            PanelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRe_Si).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvNewCus).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvExCon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvNewCon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStatistical;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpEnd;
        private DateTimePicker dtpStart;
        private Label lblTitle;
        private Panel PanelContent;
        private DataGridView dgvRe_Si;
        private DataGridView dgvNewCus;
        private DataGridView dgvExCon;
        private DataGridView dgvNewCon;
        private TextBox txtNewCon;
        private TextBox txtNewCus;
        private TextBox txtReve;
        private Button btnExcel;
        private TextBox txtCard;
        private TextBox txtConReSi;
        private TextBox txtConEx;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
    }
}
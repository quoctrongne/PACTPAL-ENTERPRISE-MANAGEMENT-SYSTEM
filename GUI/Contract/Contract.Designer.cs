namespace AppCNPM.GUI.Contract
{
    partial class Contract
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
            label3 = new Label();
            lblTitle = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel1 = new Panel();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            pnlContract = new Panel();
            cbbFilter = new ComboBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 15F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(530, 12);
            label3.Name = "label3";
            label3.Size = new Size(150, 35);
            label3.TabIndex = 3;
            label3.Text = "Ngày Ký Kết";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(24, 18);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(201, 50);
            lblTitle.TabIndex = 106;
            lblTitle.Text = "Hợp Đồng";
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(29, 173);
            panel1.Name = "panel1";
            panel1.Size = new Size(1060, 60);
            panel1.TabIndex = 103;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 15F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(795, 12);
            label4.Name = "label4";
            label4.Size = new Size(172, 35);
            label4.TabIndex = 4;
            label4.Text = "Ngày Hết Hạn";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(5, 12);
            label1.Name = "label1";
            label1.Size = new Size(174, 35);
            label1.TabIndex = 1;
            label1.Text = "Mã Hợp Đồng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 15F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(265, 12);
            label2.Name = "label2";
            label2.Size = new Size(195, 35);
            label2.TabIndex = 2;
            label2.Text = "Tên Khách Hàng";
            // 
            // pnlContract
            // 
            pnlContract.AutoScroll = true;
            pnlContract.BackColor = Color.White;
            pnlContract.BorderStyle = BorderStyle.FixedSingle;
            pnlContract.Location = new Point(29, 233);
            pnlContract.Name = "pnlContract";
            pnlContract.Size = new Size(1060, 480);
            pnlContract.TabIndex = 104;
            // 
            // cbbFilter
            // 
            cbbFilter.BackColor = Color.RoyalBlue;
            cbbFilter.Font = new Font("Segoe UI", 12F);
            cbbFilter.ForeColor = Color.White;
            cbbFilter.FormattingEnabled = true;
            cbbFilter.Items.AddRange(new object[] { "Còn thời hạn", "Sắp hết hạn", "Hết hạn" });
            cbbFilter.Location = new Point(29, 95);
            cbbFilter.Name = "cbbFilter";
            cbbFilter.Size = new Size(205, 36);
            cbbFilter.TabIndex = 108;
            cbbFilter.SelectedIndexChanged += cbbFilter_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 12F);
            btnSearch.ForeColor = Color.Navy;
            btnSearch.Location = new Point(984, 91);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 40);
            btnSearch.TabIndex = 107;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.RoyalBlue;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.Location = new Point(769, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 36);
            txtSearch.TabIndex = 105;
            // 
            // Contract
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1112, 730);
            Controls.Add(lblTitle);
            Controls.Add(panel1);
            Controls.Add(pnlContract);
            Controls.Add(cbbFilter);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Name = "Contract";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Contract";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label lblTitle;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panel1;
        private Label label4;
        private Label label1;
        private Label label2;
        private Panel pnlContract;
        private ComboBox cbbFilter;
        private Button btnSearch;
        private TextBox txtSearch;
    }
}
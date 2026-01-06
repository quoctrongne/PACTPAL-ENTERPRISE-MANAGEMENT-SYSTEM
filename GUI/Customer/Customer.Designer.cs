namespace AppCNPM.GUI.Customer
{
    partial class Customer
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
            pnlCus = new Panel();
            lblTitle = new Label();
            btnSearch = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel1 = new Panel();
            label4 = new Label();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtSearch = new TextBox();
            btnAddCus = new Button();
            cbbFilter = new ComboBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCus
            // 
            pnlCus.AutoScroll = true;
            pnlCus.BackColor = Color.White;
            pnlCus.BackgroundImageLayout = ImageLayout.Center;
            pnlCus.BorderStyle = BorderStyle.FixedSingle;
            pnlCus.Location = new Point(29, 231);
            pnlCus.Name = "pnlCus";
            pnlCus.Size = new Size(1060, 480);
            pnlCus.TabIndex = 106;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(24, 16);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(231, 50);
            lblTitle.TabIndex = 103;
            lblTitle.Text = "Khách Hàng";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 13F);
            btnSearch.ForeColor = Color.Navy;
            btnSearch.Location = new Point(969, 93);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 40);
            btnSearch.TabIndex = 105;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(29, 171);
            panel1.Name = "panel1";
            panel1.Size = new Size(1060, 60);
            panel1.TabIndex = 107;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 15F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(795, 12);
            label4.Name = "label4";
            label4.Size = new Size(131, 35);
            label4.TabIndex = 4;
            label4.Text = "Tình Trạng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(5, 12);
            label1.Name = "label1";
            label1.Size = new Size(192, 35);
            label1.TabIndex = 1;
            label1.Text = "Mã Khách Hàng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 15F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(530, 12);
            label3.Name = "label3";
            label3.Size = new Size(169, 35);
            label3.TabIndex = 3;
            label3.Text = "Số Điện Thoai";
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
            // txtSearch
            // 
            txtSearch.BackColor = Color.RoyalBlue;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(769, 95);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 36);
            txtSearch.TabIndex = 104;
            // 
            // btnAddCus
            // 
            btnAddCus.BackColor = Color.RoyalBlue;
            btnAddCus.FlatStyle = FlatStyle.Flat;
            btnAddCus.Font = new Font("Segoe UI", 12F);
            btnAddCus.ForeColor = Color.White;
            btnAddCus.ImageAlign = ContentAlignment.TopRight;
            btnAddCus.Location = new Point(252, 89);
            btnAddCus.Name = "btnAddCus";
            btnAddCus.Size = new Size(135, 40);
            btnAddCus.TabIndex = 109;
            btnAddCus.Text = "Thêm ";
            btnAddCus.TextImageRelation = TextImageRelation.ImageAboveText;
            btnAddCus.UseVisualStyleBackColor = false;
            btnAddCus.Click += btnAddCus_Click;
            // 
            // cbbFilter
            // 
            cbbFilter.BackColor = Color.RoyalBlue;
            cbbFilter.Font = new Font("Segoe UI", 12F);
            cbbFilter.ForeColor = Color.White;
            cbbFilter.FormattingEnabled = true;
            cbbFilter.Items.AddRange(new object[] { "Bronze", "Silver", "Gold", "Platium", "Đã Ký", "Chưa Ký" });
            cbbFilter.Location = new Point(30, 91);
            cbbFilter.Name = "cbbFilter";
            cbbFilter.Size = new Size(205, 36);
            cbbFilter.TabIndex = 108;
            cbbFilter.SelectedIndexChanged += cbbFilter_SelectedIndexChanged;
            // 
            // Customer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1112, 726);
            Controls.Add(pnlCus);
            Controls.Add(lblTitle);
            Controls.Add(btnSearch);
            Controls.Add(panel1);
            Controls.Add(txtSearch);
            Controls.Add(btnAddCus);
            Controls.Add(cbbFilter);
            Name = "Customer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCus;
        private Label lblTitle;
        private Button btnSearch;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panel1;
        private Label label4;
        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox txtSearch;
        private Button btnAddCus;
        private ComboBox cbbFilter;
    }
}
namespace AppCNPM.GUI.Customer
{
    partial class CustomerDetail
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
            lblTitle = new Label();
            btnAddContract = new Button();
            pnlContract = new Panel();
            panel3 = new Panel();
            lblConTitle = new Label();
            btnChangeCus = new Button();
            btnRemoveCus = new Button();
            panel1 = new Panel();
            btnExit = new Button();
            txtCusID = new TextBox();
            txtCusName = new TextBox();
            txtCCCD = new TextBox();
            txtRank = new TextBox();
            txtPhoneNum = new TextBox();
            txtAddress = new TextBox();
            lblCusID = new Label();
            lblCusName = new Label();
            lblCCCD = new Label();
            lblPhoneNum = new Label();
            lblAddress = new Label();
            lblRank = new Label();
            panel2 = new Panel();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.AliceBlue;
            lblTitle.Location = new Point(349, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(410, 50);
            lblTitle.TabIndex = 94;
            lblTitle.Text = "Thông tin Khách Hàng";
            // 
            // btnAddContract
            // 
            btnAddContract.BackColor = Color.White;
            btnAddContract.Font = new Font("Segoe UI", 12F);
            btnAddContract.ForeColor = Color.MidnightBlue;
            btnAddContract.Location = new Point(97, 925);
            btnAddContract.Margin = new Padding(0);
            btnAddContract.Name = "btnAddContract";
            btnAddContract.Size = new Size(225, 60);
            btnAddContract.TabIndex = 113;
            btnAddContract.Text = "Thêm Hợp Đồng";
            btnAddContract.UseVisualStyleBackColor = false;
            btnAddContract.Click += btnAddContract_Click;
            // 
            // pnlContract
            // 
            pnlContract.AutoScroll = true;
            pnlContract.Location = new Point(97, 989);
            pnlContract.Margin = new Padding(3, 4, 3, 4);
            pnlContract.Name = "pnlContract";
            pnlContract.Size = new Size(1147, 296);
            pnlContract.TabIndex = 111;
            // 
            // panel3
            // 
            panel3.BackColor = Color.RoyalBlue;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblConTitle);
            panel3.Location = new Point(97, 855);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1147, 66);
            panel3.TabIndex = 113;
            // 
            // lblConTitle
            // 
            lblConTitle.AutoSize = true;
            lblConTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConTitle.ForeColor = Color.WhiteSmoke;
            lblConTitle.Location = new Point(387, 7);
            lblConTitle.Name = "lblConTitle";
            lblConTitle.Size = new Size(373, 50);
            lblConTitle.TabIndex = 111;
            lblConTitle.Text = "Các Hợp Đồng Đã Kí";
            // 
            // btnChangeCus
            // 
            btnChangeCus.BackColor = Color.RoyalBlue;
            btnChangeCus.Font = new Font("Segoe UI", 12F);
            btnChangeCus.ForeColor = SystemColors.ButtonHighlight;
            btnChangeCus.Location = new Point(764, 777);
            btnChangeCus.Name = "btnChangeCus";
            btnChangeCus.Size = new Size(225, 60);
            btnChangeCus.TabIndex = 109;
            btnChangeCus.Text = "Thay Đổi";
            btnChangeCus.UseVisualStyleBackColor = false;
            btnChangeCus.Click += btnChangeCus_Click;
            // 
            // btnRemoveCus
            // 
            btnRemoveCus.BackColor = Color.White;
            btnRemoveCus.Font = new Font("Segoe UI", 12F);
            btnRemoveCus.ForeColor = Color.Navy;
            btnRemoveCus.Location = new Point(511, 777);
            btnRemoveCus.Name = "btnRemoveCus";
            btnRemoveCus.Size = new Size(225, 60);
            btnRemoveCus.TabIndex = 108;
            btnRemoveCus.Text = "Xóa Khách Hàng";
            btnRemoveCus.UseVisualStyleBackColor = false;
            btnRemoveCus.Click += btnRemoveCus_Click;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnAddContract);
            panel1.Controls.Add(pnlContract);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(btnChangeCus);
            panel1.Controls.Add(btnRemoveCus);
            panel1.Controls.Add(txtCusID);
            panel1.Controls.Add(txtCusName);
            panel1.Controls.Add(txtCCCD);
            panel1.Controls.Add(txtRank);
            panel1.Controls.Add(txtPhoneNum);
            panel1.Controls.Add(txtAddress);
            panel1.Controls.Add(lblCusID);
            panel1.Controls.Add(lblCusName);
            panel1.Controls.Add(lblCCCD);
            panel1.Controls.Add(lblPhoneNum);
            panel1.Controls.Add(lblAddress);
            panel1.Controls.Add(lblRank);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(40, 20);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1320, 1392);
            panel1.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 12F);
            btnExit.ForeColor = Color.Navy;
            btnExit.Location = new Point(1014, 777);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(225, 60);
            btnExit.TabIndex = 114;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // txtCusID
            // 
            txtCusID.BackColor = Color.Lavender;
            txtCusID.BorderStyle = BorderStyle.FixedSingle;
            txtCusID.Font = new Font("Segoe UI", 16F);
            txtCusID.Location = new Point(101, 131);
            txtCusID.Name = "txtCusID";
            txtCusID.ReadOnly = true;
            txtCusID.Size = new Size(1138, 43);
            txtCusID.TabIndex = 107;
            // 
            // txtCusName
            // 
            txtCusName.BackColor = Color.Lavender;
            txtCusName.BorderStyle = BorderStyle.FixedSingle;
            txtCusName.Font = new Font("Segoe UI", 16F);
            txtCusName.Location = new Point(101, 242);
            txtCusName.Name = "txtCusName";
            txtCusName.ReadOnly = true;
            txtCusName.Size = new Size(1138, 43);
            txtCusName.TabIndex = 106;
            // 
            // txtCCCD
            // 
            txtCCCD.BackColor = Color.Lavender;
            txtCCCD.BorderStyle = BorderStyle.FixedSingle;
            txtCCCD.Font = new Font("Segoe UI", 16F);
            txtCCCD.Location = new Point(101, 362);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.ReadOnly = true;
            txtCCCD.Size = new Size(1138, 43);
            txtCCCD.TabIndex = 105;
            // 
            // txtRank
            // 
            txtRank.BackColor = Color.Lavender;
            txtRank.BorderStyle = BorderStyle.FixedSingle;
            txtRank.Font = new Font("Segoe UI", 16F);
            txtRank.Location = new Point(101, 705);
            txtRank.Name = "txtRank";
            txtRank.ReadOnly = true;
            txtRank.Size = new Size(1138, 43);
            txtRank.TabIndex = 103;
            // 
            // txtPhoneNum
            // 
            txtPhoneNum.BackColor = Color.Lavender;
            txtPhoneNum.BorderStyle = BorderStyle.FixedSingle;
            txtPhoneNum.Font = new Font("Segoe UI", 16F);
            txtPhoneNum.Location = new Point(101, 472);
            txtPhoneNum.Name = "txtPhoneNum";
            txtPhoneNum.ReadOnly = true;
            txtPhoneNum.Size = new Size(1138, 43);
            txtPhoneNum.TabIndex = 102;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.Lavender;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 16F);
            txtAddress.Location = new Point(101, 587);
            txtAddress.Name = "txtAddress";
            txtAddress.ReadOnly = true;
            txtAddress.Size = new Size(1138, 43);
            txtAddress.TabIndex = 101;
            // 
            // lblCusID
            // 
            lblCusID.AutoSize = true;
            lblCusID.Font = new Font("Segoe UI", 13F);
            lblCusID.Location = new Point(97, 93);
            lblCusID.Name = "lblCusID";
            lblCusID.Size = new Size(171, 30);
            lblCusID.TabIndex = 100;
            lblCusID.Text = "Mã Khách Hàng:";
            // 
            // lblCusName
            // 
            lblCusName.AutoSize = true;
            lblCusName.Font = new Font("Segoe UI", 13F);
            lblCusName.Location = new Point(97, 204);
            lblCusName.Name = "lblCusName";
            lblCusName.Size = new Size(174, 30);
            lblCusName.TabIndex = 99;
            lblCusName.Text = "Tên Khách Hàng:";
            // 
            // lblCCCD
            // 
            lblCCCD.AutoSize = true;
            lblCCCD.Font = new Font("Segoe UI", 13F);
            lblCCCD.Location = new Point(101, 318);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(73, 30);
            lblCCCD.TabIndex = 98;
            lblCCCD.Text = "CCCD:";
            // 
            // lblPhoneNum
            // 
            lblPhoneNum.AutoSize = true;
            lblPhoneNum.Font = new Font("Segoe UI", 13F);
            lblPhoneNum.Location = new Point(101, 428);
            lblPhoneNum.Name = "lblPhoneNum";
            lblPhoneNum.Size = new Size(152, 30);
            lblPhoneNum.TabIndex = 96;
            lblPhoneNum.Text = "Số Điện Thoại:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 13F);
            lblAddress.Location = new Point(101, 549);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(86, 30);
            lblAddress.TabIndex = 95;
            lblAddress.Text = "Địa Chỉ:";
            // 
            // lblRank
            // 
            lblRank.AutoSize = true;
            lblRank.Font = new Font("Segoe UI", 13F);
            lblRank.Location = new Point(97, 667);
            lblRank.Name = "lblRank";
            lblRank.Size = new Size(70, 30);
            lblRank.TabIndex = 94;
            lblRank.Text = "Hạng:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Controls.Add(lblTitle);
            panel2.Location = new Point(101, 20);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1138, 65);
            panel2.TabIndex = 112;
            // 
            // CustomerDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1422, 977);
            Controls.Add(panel1);
            Name = "CustomerDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CustomerDetail";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Button btnAddContract;
        private Panel pnlContract;
        private Panel panel3;
        private Label lblConTitle;
        private Button btnChangeCus;
        private Button btnRemoveCus;
        private Panel panel1;
        private Button btnExit;
        private TextBox txtCusID;
        private TextBox txtCusName;
        private TextBox txtCCCD;
        private TextBox txtRank;
        private TextBox txtPhoneNum;
        private TextBox txtAddress;
        private Label lblCusID;
        private Label lblCusName;
        private Label lblCCCD;
        private Label lblPhoneNum;
        private Label lblAddress;
        private Label lblRank;
        private Panel panel2;
    }
}
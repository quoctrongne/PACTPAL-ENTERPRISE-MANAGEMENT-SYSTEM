namespace AppCNPM.GUI.Employee
{
    partial class EmployeeDetail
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
            label1 = new Label();
            panel1 = new Panel();
            lblTitle = new Label();
            txtCCCD = new TextBox();
            btnRemove = new Button();
            btnChange = new Button();
            txtGroup = new TextBox();
            txtEmployeeName = new TextBox();
            txtRole = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox();
            txtPhoneNum = new TextBox();
            lblTenNV = new Label();
            lblChucVu = new Label();
            lblNhom = new Label();
            lblSDT = new Label();
            lblDiaChi = new Label();
            lblEmail = new Label();
            btnExit = new Button();
            txtEmployeeID = new TextBox();
            lblEmployeeID = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F);
            label1.Location = new Point(308, 629);
            label1.Name = "label1";
            label1.Size = new Size(75, 31);
            label1.TabIndex = 152;
            label1.Text = "CCCD:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(308, 121);
            panel1.Name = "panel1";
            panel1.Size = new Size(806, 52);
            panel1.TabIndex = 151;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Control;
            lblTitle.Location = new Point(213, 2);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(382, 50);
            lblTitle.TabIndex = 115;
            lblTitle.Text = "Thông tin Nhân Viên";
            // 
            // txtCCCD
            // 
            txtCCCD.BackColor = Color.Lavender;
            txtCCCD.BorderStyle = BorderStyle.FixedSingle;
            txtCCCD.Font = new Font("Segoe UI", 14F);
            txtCCCD.Location = new Point(491, 629);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(623, 39);
            txtCCCD.TabIndex = 153;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.White;
            btnRemove.Font = new Font("Segoe UI", 14F);
            btnRemove.ForeColor = Color.Navy;
            btnRemove.Location = new Point(491, 694);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(171, 60);
            btnRemove.TabIndex = 150;
            btnRemove.Text = "Xóa";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnChange
            // 
            btnChange.BackColor = Color.RoyalBlue;
            btnChange.FlatStyle = FlatStyle.Flat;
            btnChange.Font = new Font("Segoe UI", 14F);
            btnChange.ForeColor = SystemColors.ButtonHighlight;
            btnChange.Location = new Point(705, 694);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(198, 60);
            btnChange.TabIndex = 149;
            btnChange.Text = "Thay Đổi";
            btnChange.UseVisualStyleBackColor = false;
            btnChange.Click += btnChange_Click;
            // 
            // txtGroup
            // 
            txtGroup.BackColor = Color.Lavender;
            txtGroup.BorderStyle = BorderStyle.FixedSingle;
            txtGroup.Font = new Font("Segoe UI", 14F);
            txtGroup.Location = new Point(491, 375);
            txtGroup.Name = "txtGroup";
            txtGroup.Size = new Size(623, 39);
            txtGroup.TabIndex = 148;
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.BackColor = Color.Lavender;
            txtEmployeeName.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeName.Font = new Font("Segoe UI", 14F);
            txtEmployeeName.Location = new Point(491, 257);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.Size = new Size(623, 39);
            txtEmployeeName.TabIndex = 147;
            // 
            // txtRole
            // 
            txtRole.BackColor = Color.Lavender;
            txtRole.BorderStyle = BorderStyle.FixedSingle;
            txtRole.Font = new Font("Segoe UI", 14F);
            txtRole.Location = new Point(491, 314);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(623, 39);
            txtRole.TabIndex = 146;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.Lavender;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 14F);
            txtEmail.Location = new Point(491, 563);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(623, 39);
            txtEmail.TabIndex = 145;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.Lavender;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 14F);
            txtAddress.Location = new Point(491, 494);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(623, 39);
            txtAddress.TabIndex = 144;
            // 
            // txtPhoneNum
            // 
            txtPhoneNum.BackColor = Color.Lavender;
            txtPhoneNum.BorderStyle = BorderStyle.FixedSingle;
            txtPhoneNum.Font = new Font("Segoe UI", 14F);
            txtPhoneNum.Location = new Point(491, 437);
            txtPhoneNum.Name = "txtPhoneNum";
            txtPhoneNum.Size = new Size(623, 39);
            txtPhoneNum.TabIndex = 143;
            // 
            // lblTenNV
            // 
            lblTenNV.AutoSize = true;
            lblTenNV.Font = new Font("Segoe UI", 13.8F);
            lblTenNV.Location = new Point(308, 257);
            lblTenNV.Name = "lblTenNV";
            lblTenNV.Size = new Size(166, 31);
            lblTenNV.TabIndex = 140;
            lblTenNV.Text = "Tên Nhân Viên:";
            // 
            // lblChucVu
            // 
            lblChucVu.AutoSize = true;
            lblChucVu.Font = new Font("Segoe UI", 13.8F);
            lblChucVu.Location = new Point(308, 318);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Size = new Size(104, 31);
            lblChucVu.TabIndex = 139;
            lblChucVu.Text = "Chức Vụ:";
            // 
            // lblNhom
            // 
            lblNhom.AutoSize = true;
            lblNhom.Font = new Font("Segoe UI", 13.8F);
            lblNhom.Location = new Point(308, 380);
            lblNhom.Name = "lblNhom";
            lblNhom.Size = new Size(82, 31);
            lblNhom.TabIndex = 138;
            lblNhom.Text = "Nhóm:";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 13.8F);
            lblSDT.Location = new Point(308, 437);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(159, 31);
            lblSDT.TabIndex = 137;
            lblSDT.Text = "Số Điện Thoại:";
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI", 13.8F);
            lblDiaChi.Location = new Point(308, 500);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(92, 31);
            lblDiaChi.TabIndex = 136;
            lblDiaChi.Text = "Địa Chỉ:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 13.8F);
            lblEmail.Location = new Point(308, 563);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(75, 31);
            lblEmail.TabIndex = 135;
            lblEmail.Text = "Email:";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 14F);
            btnExit.ForeColor = Color.Navy;
            btnExit.Location = new Point(943, 694);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(171, 60);
            btnExit.TabIndex = 154;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.BackColor = Color.Lavender;
            txtEmployeeID.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeID.Font = new Font("Segoe UI", 14F);
            txtEmployeeID.Location = new Point(491, 196);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.Size = new Size(623, 39);
            txtEmployeeID.TabIndex = 156;
            // 
            // lblEmployeeID
            // 
            lblEmployeeID.AutoSize = true;
            lblEmployeeID.Font = new Font("Segoe UI", 13.8F);
            lblEmployeeID.Location = new Point(308, 196);
            lblEmployeeID.Name = "lblEmployeeID";
            lblEmployeeID.Size = new Size(164, 31);
            lblEmployeeID.TabIndex = 155;
            lblEmployeeID.Text = "Mã Nhân Viên:";
            // 
            // EmployeeDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(txtEmployeeID);
            Controls.Add(lblEmployeeID);
            Controls.Add(btnExit);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(txtCCCD);
            Controls.Add(btnRemove);
            Controls.Add(btnChange);
            Controls.Add(txtGroup);
            Controls.Add(txtEmployeeName);
            Controls.Add(txtRole);
            Controls.Add(txtEmail);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneNum);
            Controls.Add(lblTenNV);
            Controls.Add(lblChucVu);
            Controls.Add(lblNhom);
            Controls.Add(lblSDT);
            Controls.Add(lblDiaChi);
            Controls.Add(lblEmail);
            Name = "EmployeeDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EmployeeDetail";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label lblTitle;
        private TextBox txtCCCD;
        private Button btnRemove;
        private Button btnChange;
        private TextBox txtGroup;
        private TextBox txtEmployeeName;
        private TextBox txtRole;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtPhoneNum;
        private Label lblTenNV;
        private Label lblChucVu;
        private Label lblNhom;
        private Label lblSDT;
        private Label lblDiaChi;
        private Label lblEmail;
        private Button btnExit;
        private TextBox txtEmployeeID;
        private Label lblEmployeeID;
    }
}
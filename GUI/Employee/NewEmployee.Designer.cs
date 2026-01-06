namespace AppCNPM.GUI.Employee
{
    partial class NewEmployee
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
            txtCCCD = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            lblThemThongTinNhanVien = new Label();
            btnAdd = new Button();
            btnExit = new Button();
            txtGroup = new TextBox();
            txtName = new TextBox();
            txtRole = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox();
            txtPhone = new TextBox();
            lblName = new Label();
            lblRole = new Label();
            lblGroup = new Label();
            lblPhone = new Label();
            lblAddress = new Label();
            lblEmail = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtCCCD
            // 
            txtCCCD.BackColor = Color.Lavender;
            txtCCCD.BorderStyle = BorderStyle.FixedSingle;
            txtCCCD.Font = new Font("Segoe UI", 14F);
            txtCCCD.Location = new Point(486, 685);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(623, 39);
            txtCCCD.TabIndex = 130;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F);
            label1.Location = new Point(314, 693);
            label1.Name = "label1";
            label1.Size = new Size(75, 31);
            label1.TabIndex = 129;
            label1.Text = "CCCD:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(lblThemThongTinNhanVien);
            panel1.ForeColor = SystemColors.ControlLightLight;
            panel1.Location = new Point(322, 157);
            panel1.Name = "panel1";
            panel1.Size = new Size(787, 50);
            panel1.TabIndex = 128;
            // 
            // lblThemThongTinNhanVien
            // 
            lblThemThongTinNhanVien.AutoSize = true;
            lblThemThongTinNhanVien.BackColor = Color.RoyalBlue;
            lblThemThongTinNhanVien.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblThemThongTinNhanVien.ForeColor = SystemColors.Control;
            lblThemThongTinNhanVien.Location = new Point(173, 0);
            lblThemThongTinNhanVien.Name = "lblThemThongTinNhanVien";
            lblThemThongTinNhanVien.Size = new Size(490, 50);
            lblThemThongTinNhanVien.TabIndex = 80;
            lblThemThongTinNhanVien.Text = "Thêm Thông tin Nhân Viên";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.RoyalBlue;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 14F);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(762, 760);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(161, 59);
            btnAdd.TabIndex = 127;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 14F);
            btnExit.ForeColor = Color.Navy;
            btnExit.Location = new Point(955, 760);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(154, 59);
            btnExit.TabIndex = 126;
            btnExit.Text = "Hủy";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // txtGroup
            // 
            txtGroup.BackColor = Color.Lavender;
            txtGroup.BorderStyle = BorderStyle.FixedSingle;
            txtGroup.Font = new Font("Segoe UI", 14F);
            txtGroup.Location = new Point(486, 384);
            txtGroup.Name = "txtGroup";
            txtGroup.Size = new Size(623, 39);
            txtGroup.TabIndex = 125;
            // 
            // txtName
            // 
            txtName.BackColor = Color.Lavender;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 14F);
            txtName.Location = new Point(486, 236);
            txtName.Name = "txtName";
            txtName.Size = new Size(623, 39);
            txtName.TabIndex = 124;
            // 
            // txtRole
            // 
            txtRole.BackColor = Color.Lavender;
            txtRole.BorderStyle = BorderStyle.FixedSingle;
            txtRole.Font = new Font("Segoe UI", 14F);
            txtRole.Location = new Point(486, 310);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(623, 39);
            txtRole.TabIndex = 123;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.Lavender;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 14F);
            txtEmail.Location = new Point(486, 608);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(623, 39);
            txtEmail.TabIndex = 122;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.Lavender;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 14F);
            txtAddress.Location = new Point(486, 537);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(623, 39);
            txtAddress.TabIndex = 121;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.Lavender;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 14F);
            txtPhone.Location = new Point(486, 459);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(623, 39);
            txtPhone.TabIndex = 120;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 13.8F);
            lblName.Location = new Point(314, 236);
            lblName.Name = "lblName";
            lblName.Size = new Size(166, 31);
            lblName.TabIndex = 119;
            lblName.Text = "Tên Nhân Viên:";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 13.8F);
            lblRole.Location = new Point(314, 310);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(104, 31);
            lblRole.TabIndex = 118;
            lblRole.Text = "Chức Vụ:";
            // 
            // lblGroup
            // 
            lblGroup.AutoSize = true;
            lblGroup.Font = new Font("Segoe UI", 13.8F);
            lblGroup.Location = new Point(314, 382);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(82, 31);
            lblGroup.TabIndex = 117;
            lblGroup.Text = "Nhóm:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 13.8F);
            lblPhone.Location = new Point(314, 467);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(159, 31);
            lblPhone.TabIndex = 116;
            lblPhone.Text = "Số Điện Thoại:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 13.8F);
            lblAddress.Location = new Point(314, 545);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(92, 31);
            lblAddress.TabIndex = 115;
            lblAddress.Text = "Địa Chỉ:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 13.8F);
            lblEmail.Location = new Point(314, 611);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(75, 31);
            lblEmail.TabIndex = 114;
            lblEmail.Text = "Email:";
            // 
            // NewEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(txtCCCD);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(btnAdd);
            Controls.Add(btnExit);
            Controls.Add(txtGroup);
            Controls.Add(txtName);
            Controls.Add(txtRole);
            Controls.Add(txtEmail);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(lblName);
            Controls.Add(lblRole);
            Controls.Add(lblGroup);
            Controls.Add(lblPhone);
            Controls.Add(lblAddress);
            Controls.Add(lblEmail);
            Name = "NewEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NewEmployee";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCCCD;
        private Label label1;
        private Panel panel1;
        private Label lblThemThongTinNhanVien;
        private Button btnAdd;
        private Button btnExit;
        private TextBox txtGroup;
        private TextBox txtName;
        private TextBox txtRole;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private Label lblName;
        private Label lblRole;
        private Label lblGroup;
        private Label lblPhone;
        private Label lblAddress;
        private Label lblEmail;
    }
}
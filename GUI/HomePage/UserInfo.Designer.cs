namespace AppCNPM.GUI.HomePage
{
    partial class UserInfo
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
            panel1 = new Panel();
            btnHomepage = new Button();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtPhoneNum = new TextBox();
            txtGender = new TextBox();
            txtBirthDay = new TextBox();
            txtName = new TextBox();
            lblBirthDay = new Label();
            lblGender = new Label();
            lblPhoneNum = new Label();
            lblName = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnHomepage);
            panel1.Controls.Add(txtAddress);
            panel1.Controls.Add(lblAddress);
            panel1.Controls.Add(txtPhoneNum);
            panel1.Controls.Add(txtGender);
            panel1.Controls.Add(txtBirthDay);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(lblBirthDay);
            panel1.Controls.Add(lblGender);
            panel1.Controls.Add(lblPhoneNum);
            panel1.Controls.Add(lblName);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(259, 125);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(664, 503);
            panel1.TabIndex = 3;
            // 
            // btnHomepage
            // 
            btnHomepage.BackColor = Color.RoyalBlue;
            btnHomepage.FlatAppearance.BorderColor = Color.White;
            btnHomepage.FlatAppearance.BorderSize = 0;
            btnHomepage.FlatAppearance.MouseOverBackColor = Color.LightSteelBlue;
            btnHomepage.FlatStyle = FlatStyle.Flat;
            btnHomepage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHomepage.ForeColor = Color.White;
            btnHomepage.Location = new Point(505, 443);
            btnHomepage.Margin = new Padding(5);
            btnHomepage.Name = "btnHomepage";
            btnHomepage.Size = new Size(139, 39);
            btnHomepage.TabIndex = 26;
            btnHomepage.Text = "Thoát";
            btnHomepage.UseVisualStyleBackColor = false;
            btnHomepage.Click += btnHomepage_Click;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.Lavender;
            txtAddress.BorderStyle = BorderStyle.None;
            txtAddress.Font = new Font("Segoe UI", 15F);
            txtAddress.Location = new Point(262, 355);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(316, 34);
            txtAddress.TabIndex = 17;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 16F);
            lblAddress.Location = new Point(68, 355);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(109, 37);
            lblAddress.TabIndex = 16;
            lblAddress.Text = "Địa Chỉ:";
            // 
            // txtPhoneNum
            // 
            txtPhoneNum.BackColor = Color.Lavender;
            txtPhoneNum.BorderStyle = BorderStyle.None;
            txtPhoneNum.Font = new Font("Segoe UI", 15F);
            txtPhoneNum.Location = new Point(262, 298);
            txtPhoneNum.Name = "txtPhoneNum";
            txtPhoneNum.Size = new Size(316, 34);
            txtPhoneNum.TabIndex = 15;
            // 
            // txtGender
            // 
            txtGender.BackColor = Color.Lavender;
            txtGender.BorderStyle = BorderStyle.None;
            txtGender.Font = new Font("Segoe UI", 15F);
            txtGender.Location = new Point(262, 239);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(316, 34);
            txtGender.TabIndex = 14;
            // 
            // txtBirthDay
            // 
            txtBirthDay.BackColor = Color.Lavender;
            txtBirthDay.BorderStyle = BorderStyle.None;
            txtBirthDay.Font = new Font("Segoe UI", 15F);
            txtBirthDay.Location = new Point(262, 180);
            txtBirthDay.Name = "txtBirthDay";
            txtBirthDay.Size = new Size(316, 34);
            txtBirthDay.TabIndex = 13;
            // 
            // txtName
            // 
            txtName.BackColor = Color.Lavender;
            txtName.BorderStyle = BorderStyle.None;
            txtName.Font = new Font("Segoe UI", 15F);
            txtName.Location = new Point(262, 122);
            txtName.Name = "txtName";
            txtName.Size = new Size(316, 34);
            txtName.TabIndex = 12;
            // 
            // lblBirthDay
            // 
            lblBirthDay.AutoSize = true;
            lblBirthDay.Font = new Font("Segoe UI", 16F);
            lblBirthDay.Location = new Point(68, 184);
            lblBirthDay.Name = "lblBirthDay";
            lblBirthDay.Size = new Size(144, 37);
            lblBirthDay.TabIndex = 6;
            lblBirthDay.Text = "Ngày Sinh:";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 16F);
            lblGender.Location = new Point(68, 239);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(130, 37);
            lblGender.TabIndex = 5;
            lblGender.Text = "Giới Tính:";
            // 
            // lblPhoneNum
            // 
            lblPhoneNum.AutoSize = true;
            lblPhoneNum.Font = new Font("Segoe UI", 16F);
            lblPhoneNum.Location = new Point(68, 299);
            lblPhoneNum.Name = "lblPhoneNum";
            lblPhoneNum.Size = new Size(188, 37);
            lblPhoneNum.TabIndex = 4;
            lblPhoneNum.Text = "Số Điện Thoại:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 16F);
            lblName.Location = new Point(68, 123);
            lblName.Name = "lblName";
            lblName.Size = new Size(139, 37);
            lblName.TabIndex = 3;
            lblName.Text = "Họ và Tên:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(155, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(383, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thông Tin Cá Nhân";
            // 
            // UserInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.Bg;
            ClientSize = new Size(1182, 753);
            Controls.Add(panel1);
            Name = "UserInfo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UserInfo";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtAddress;
        private Label lblAddress;
        private TextBox txtPhoneNum;
        private TextBox txtGender;
        private TextBox txtBirthDay;
        private TextBox txtName;
        private Label lblBirthDay;
        private Label lblGender;
        private Label lblPhoneNum;
        private Label lblName;
        private Label lblTitle;
        private Button btnHomepage;
    }
}
namespace AppCNPM.GUI.Account
{
    partial class ForgetPass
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
            btnSendOtp = new Button();
            txtOtp = new TextBox();
            btnBackToLogin = new Button();
            btnAuthetic = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblAssign = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(btnSendOtp);
            panel1.Controls.Add(txtOtp);
            panel1.Controls.Add(btnBackToLogin);
            panel1.Controls.Add(btnAuthetic);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblAssign);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(301, 60);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(598, 611);
            panel1.TabIndex = 0;
            // 
            // btnSendOtp
            // 
            btnSendOtp.FlatStyle = FlatStyle.Popup;
            btnSendOtp.Font = new Font("Segoe UI", 15F);
            btnSendOtp.Location = new Point(442, 359);
            btnSendOtp.Name = "btnSendOtp";
            btnSendOtp.Size = new Size(125, 52);
            btnSendOtp.TabIndex = 17;
            btnSendOtp.Text = "Gửi OTP";
            btnSendOtp.UseVisualStyleBackColor = true;
            btnSendOtp.Click += btnSendOtp_Click;
            // 
            // txtOtp
            // 
            txtOtp.BorderStyle = BorderStyle.FixedSingle;
            txtOtp.Font = new Font("Segoe UI", 15F);
            txtOtp.Location = new Point(32, 359);
            txtOtp.Multiline = true;
            txtOtp.Name = "txtOtp";
            txtOtp.Size = new Size(379, 52);
            txtOtp.TabIndex = 16;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = SystemColors.ControlLightLight;
            btnBackToLogin.FlatStyle = FlatStyle.System;
            btnBackToLogin.Font = new Font("Segoe UI", 14F);
            btnBackToLogin.ForeColor = Color.Navy;
            btnBackToLogin.Location = new Point(32, 514);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(535, 50);
            btnBackToLogin.TabIndex = 15;
            btnBackToLogin.Text = "Quay Lại Đăng Nhập";
            btnBackToLogin.UseVisualStyleBackColor = false;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // btnAuthetic
            // 
            btnAuthetic.BackColor = Color.Navy;
            btnAuthetic.FlatStyle = FlatStyle.Popup;
            btnAuthetic.Font = new Font("Segoe UI", 14F);
            btnAuthetic.ForeColor = SystemColors.ButtonFace;
            btnAuthetic.Location = new Point(32, 442);
            btnAuthetic.Name = "btnAuthetic";
            btnAuthetic.Size = new Size(535, 56);
            btnAuthetic.TabIndex = 14;
            btnAuthetic.Text = "Xác Thực";
            btnAuthetic.UseVisualStyleBackColor = false;
            btnAuthetic.Click += btnAuthetic_Click;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 15F);
            txtEmail.Location = new Point(32, 262);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(535, 55);
            txtEmail.TabIndex = 13;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 15F);
            lblEmail.Location = new Point(32, 224);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(75, 35);
            lblEmail.TabIndex = 12;
            lblEmail.Text = "Email";
            // 
            // lblAssign
            // 
            lblAssign.AutoSize = true;
            lblAssign.Font = new Font("Segoe UI", 15F);
            lblAssign.Location = new Point(32, 135);
            lblAssign.Name = "lblAssign";
            lblAssign.Size = new Size(556, 70);
            lblAssign.TabIndex = 11;
            lblAssign.Text = "Vui lòng nhập email đã liên kết với tài khoản để  \r\nkhôi phục mật khẩu!";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(32, 66);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(317, 54);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Quên Mật Khẩu";
            // 
            // ForgetPass
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.Bg;
            ClientSize = new Size(1182, 753);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ForgetPass";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quên Mật Khẩu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnBackToLogin;
        private Button btnAuthetic;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblAssign;
        private Label lblTitle;
        private Button btnSendOtp;
        private TextBox txtOtp;
    }
}
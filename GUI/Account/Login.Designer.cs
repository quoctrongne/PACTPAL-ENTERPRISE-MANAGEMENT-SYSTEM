namespace AppCNPM.GUI.Account
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPassword = new TextBox();
            label2 = new Label();
            chkShowpass = new CheckBox();
            llblForgotpass = new LinkLabel();
            label1 = new Label();
            btnLogin = new Button();
            txtUsername = new TextBox();
            lblTitle = new Label();
            Rectangle = new PictureBox();
            label3 = new Label();
            lblCountDown = new Label();
            ((System.ComponentModel.ISupportInitialize)Rectangle).BeginInit();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 15F);
            txtPassword.Location = new Point(667, 342);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(337, 41);
            txtPassword.TabIndex = 30;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(666, 316);
            label2.Name = "label2";
            label2.Size = new Size(87, 23);
            label2.TabIndex = 29;
            label2.Text = "Mật Khẩu";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // chkShowpass
            // 
            chkShowpass.AutoSize = true;
            chkShowpass.BackColor = Color.White;
            chkShowpass.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowpass.Location = new Point(666, 402);
            chkShowpass.Name = "chkShowpass";
            chkShowpass.Size = new Size(169, 27);
            chkShowpass.TabIndex = 28;
            chkShowpass.Text = "Hiển thị mật khẩu";
            chkShowpass.UseVisualStyleBackColor = false;
            chkShowpass.CheckedChanged += chkShowpass_CheckedChanged;
            // 
            // llblForgotpass
            // 
            llblForgotpass.AutoSize = true;
            llblForgotpass.BackColor = Color.White;
            llblForgotpass.Cursor = Cursors.Hand;
            llblForgotpass.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            llblForgotpass.LinkColor = Color.RoyalBlue;
            llblForgotpass.Location = new Point(862, 402);
            llblForgotpass.Name = "llblForgotpass";
            llblForgotpass.Size = new Size(144, 23);
            llblForgotpass.TabIndex = 27;
            llblForgotpass.TabStop = true;
            llblForgotpass.Text = "Quên Mật Khẩu ?";
            llblForgotpass.LinkClicked += llblForgotpass_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(667, 231);
            label1.Name = "label1";
            label1.Size = new Size(88, 23);
            label1.TabIndex = 26;
            label1.Text = "Tài Khoản";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.RoyalBlue;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(666, 520);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(337, 52);
            btnLogin.TabIndex = 25;
            btnLogin.Text = "Đăng Nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 15F);
            txtUsername.Location = new Point(667, 257);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(337, 41);
            txtUsername.TabIndex = 24;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(734, 156);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 46);
            lblTitle.TabIndex = 23;
            lblTitle.Text = "Đăng Nhập";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // Rectangle
            // 
            Rectangle.AccessibleRole = AccessibleRole.IpAddress;
            Rectangle.BackColor = Color.White;
            Rectangle.Location = new Point(609, 103);
            Rectangle.Name = "Rectangle";
            Rectangle.Size = new Size(449, 545);
            Rectangle.TabIndex = 21;
            Rectangle.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(667, 463);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 31;
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblCountDown
            // 
            lblCountDown.AutoSize = true;
            lblCountDown.BackColor = Color.White;
            lblCountDown.FlatStyle = FlatStyle.Flat;
            lblCountDown.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountDown.Location = new Point(667, 460);
            lblCountDown.Name = "lblCountDown";
            lblCountDown.Size = new Size(18, 20);
            lblCountDown.TabIndex = 32;
            lblCountDown.Text = "0";
            lblCountDown.TextAlign = ContentAlignment.TopCenter;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.Bg;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1182, 753);
            Controls.Add(lblCountDown);
            Controls.Add(label3);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(chkShowpass);
            Controls.Add(llblForgotpass);
            Controls.Add(label1);
            Controls.Add(btnLogin);
            Controls.Add(txtUsername);
            Controls.Add(lblTitle);
            Controls.Add(Rectangle);
            DoubleBuffered = true;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)Rectangle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private LinkLabel llblForgotpass;
        private TextBox txtPassword;
        private Label label2;
        private CheckBox chkShowpass;
        private Label label1;
        private Button btnLogin;
        private TextBox txtUsername;
        private Label lblTitle;
        private PictureBox Rectangle;
        private Label label3;
        private Label lblCountDown;
    }
}
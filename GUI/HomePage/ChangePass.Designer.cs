namespace AppCNPM.GUI.HomePage
{
    partial class ChangePass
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            btnCancel = new Button();
            btnChangePass = new Button();
            label6 = new Label();
            label5 = new Label();
            label1 = new Label();
            txtConfirm = new TextBox();
            txtNewPass = new TextBox();
            txtOldPass = new TextBox();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnChangePass);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtConfirm);
            panel1.Controls.Add(txtNewPass);
            panel1.Controls.Add(txtOldPass);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(246, 63);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(691, 626);
            panel1.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 12F);
            btnCancel.Location = new Point(468, 475);
            btnCancel.Margin = new Padding(0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(141, 60);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Huỷ";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnChangePass
            // 
            btnChangePass.BackColor = Color.RoyalBlue;
            btnChangePass.FlatStyle = FlatStyle.Flat;
            btnChangePass.Font = new Font("Segoe UI", 12F);
            btnChangePass.ForeColor = Color.White;
            btnChangePass.Location = new Point(271, 475);
            btnChangePass.Margin = new Padding(0);
            btnChangePass.Name = "btnChangePass";
            btnChangePass.Size = new Size(175, 60);
            btnChangePass.TabIndex = 23;
            btnChangePass.Text = "Đổi Mật Khẩu";
            btnChangePass.UseVisualStyleBackColor = false;
            btnChangePass.Click += btnChangePass_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F);
            label6.Location = new Point(100, 362);
            label6.Name = "label6";
            label6.Size = new Size(160, 35);
            label6.TabIndex = 22;
            label6.Text = "Xác Nhận Lại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(100, 259);
            label5.Name = "label5";
            label5.Size = new Size(171, 35);
            label5.TabIndex = 21;
            label5.Text = "Mật Khẩu Mới";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(100, 159);
            label1.Name = "label1";
            label1.Size = new Size(157, 35);
            label1.TabIndex = 20;
            label1.Text = "Mật Khẩu Cũ";
            // 
            // txtConfirm
            // 
            txtConfirm.Font = new Font("Segoe UI", 15F);
            txtConfirm.Location = new Point(100, 400);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(509, 41);
            txtConfirm.TabIndex = 19;
            // 
            // txtNewPass
            // 
            txtNewPass.Font = new Font("Segoe UI", 15F);
            txtNewPass.Location = new Point(100, 297);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(509, 41);
            txtNewPass.TabIndex = 18;
            // 
            // txtOldPass
            // 
            txtOldPass.Font = new Font("Segoe UI", 15F);
            txtOldPass.Location = new Point(100, 197);
            txtOldPass.Name = "txtOldPass";
            txtOldPass.Size = new Size(509, 41);
            txtOldPass.TabIndex = 14;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(100, 80);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(282, 54);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Đổi Mật Khẩu";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ChangePass
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.Bg;
            ClientSize = new Size(1182, 753);
            Controls.Add(panel1);
            Name = "ChangePass";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thay Đổi Mật Khẩu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnCancel;
        private Button btnChangePass;
        private Label label6;
        private Label label5;
        private Label label1;
        private TextBox txtConfirm;
        private TextBox txtNewPass;
        private TextBox txtOldPass;
        private Label lblTitle;
        private ErrorProvider errorProvider1;
    }
}
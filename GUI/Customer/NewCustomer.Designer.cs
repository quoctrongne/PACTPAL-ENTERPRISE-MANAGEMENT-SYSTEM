namespace AppCNPM.GUI.Customer
{
    partial class NewCustomer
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
            btnCancel = new Button();
            btnAddCus = new Button();
            txtCusName = new TextBox();
            txtCCCD = new TextBox();
            txtPhoneNum = new TextBox();
            txtAddress = new TextBox();
            lblCusName = new Label();
            lblCCCD = new Label();
            lblPhoneNum = new Label();
            lblAddress = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            lblTitle = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 14F);
            btnCancel.ForeColor = Color.Navy;
            btnCancel.Location = new Point(1135, 629);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(174, 65);
            btnCancel.TabIndex = 109;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnAddCus
            // 
            btnAddCus.BackColor = Color.RoyalBlue;
            btnAddCus.Font = new Font("Segoe UI", 14F);
            btnAddCus.ForeColor = SystemColors.ButtonHighlight;
            btnAddCus.Location = new Point(919, 629);
            btnAddCus.Name = "btnAddCus";
            btnAddCus.Size = new Size(170, 65);
            btnAddCus.TabIndex = 108;
            btnAddCus.Text = "Thêm";
            btnAddCus.UseVisualStyleBackColor = false;
            btnAddCus.Click += btnAddCus_Click;
            // 
            // txtCusName
            // 
            txtCusName.BackColor = Color.WhiteSmoke;
            txtCusName.Font = new Font("Segoe UI", 14F);
            txtCusName.Location = new Point(122, 170);
            txtCusName.Name = "txtCusName";
            txtCusName.Size = new Size(1187, 39);
            txtCusName.TabIndex = 106;
            // 
            // txtCCCD
            // 
            txtCCCD.BackColor = Color.WhiteSmoke;
            txtCCCD.Font = new Font("Segoe UI", 14F);
            txtCCCD.Location = new Point(122, 287);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(1187, 39);
            txtCCCD.TabIndex = 105;
            // 
            // txtPhoneNum
            // 
            txtPhoneNum.BackColor = Color.WhiteSmoke;
            txtPhoneNum.Font = new Font("Segoe UI", 14F);
            txtPhoneNum.Location = new Point(122, 404);
            txtPhoneNum.Name = "txtPhoneNum";
            txtPhoneNum.Size = new Size(1187, 39);
            txtPhoneNum.TabIndex = 102;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.WhiteSmoke;
            txtAddress.Font = new Font("Segoe UI", 14F);
            txtAddress.Location = new Point(122, 532);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(1187, 39);
            txtAddress.TabIndex = 101;
            // 
            // lblCusName
            // 
            lblCusName.AutoSize = true;
            lblCusName.Font = new Font("Segoe UI", 18F);
            lblCusName.Location = new Point(122, 126);
            lblCusName.Name = "lblCusName";
            lblCusName.Size = new Size(238, 41);
            lblCusName.TabIndex = 99;
            lblCusName.Text = "Tên Khách Hàng:";
            // 
            // lblCCCD
            // 
            lblCCCD.AutoSize = true;
            lblCCCD.Font = new Font("Segoe UI", 18F);
            lblCCCD.Location = new Point(122, 234);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(101, 41);
            lblCCCD.TabIndex = 98;
            lblCCCD.Text = "CCCD:";
            // 
            // lblPhoneNum
            // 
            lblPhoneNum.AutoSize = true;
            lblPhoneNum.Font = new Font("Segoe UI", 18F);
            lblPhoneNum.Location = new Point(122, 360);
            lblPhoneNum.Name = "lblPhoneNum";
            lblPhoneNum.Size = new Size(209, 41);
            lblPhoneNum.TabIndex = 96;
            lblPhoneNum.Text = "Số Điện Thoại:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 18F);
            lblAddress.Location = new Point(122, 488);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(119, 41);
            lblAddress.TabIndex = 95;
            lblAddress.Text = "Địa Chỉ:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnAddCus);
            panel1.Controls.Add(txtCusName);
            panel1.Controls.Add(txtCCCD);
            panel1.Controls.Add(txtPhoneNum);
            panel1.Controls.Add(txtAddress);
            panel1.Controls.Add(lblCusName);
            panel1.Controls.Add(lblCCCD);
            panel1.Controls.Add(lblPhoneNum);
            panel1.Controls.Add(lblAddress);
            panel1.Location = new Point(1, 80);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1421, 817);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Controls.Add(lblTitle);
            panel2.Location = new Point(122, 36);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1187, 65);
            panel2.TabIndex = 113;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.AliceBlue;
            lblTitle.Location = new Point(419, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(339, 50);
            lblTitle.TabIndex = 94;
            lblTitle.Text = "Thêm Khách Hàng";
            // 
            // NewCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(panel1);
            Name = "NewCustomer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NewCustomer";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCancel;
        private Button btnAddCus;
        private TextBox txtCusName;
        private TextBox txtCCCD;
        private TextBox txtPhoneNum;
        private TextBox txtAddress;
        private Label lblCusName;
        private Label lblCCCD;
        private Label lblPhoneNum;
        private Label lblAddress;
        private Panel panel1;
        private Panel panel2;
        private Label lblTitle;
    }
}
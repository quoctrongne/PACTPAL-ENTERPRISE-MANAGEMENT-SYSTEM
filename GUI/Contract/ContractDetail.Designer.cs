namespace AppCNPM.GUI.Contract
{
    partial class ContractDetail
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
            panel3 = new Panel();
            lblTitle = new Label();
            pnlCards = new Panel();
            txtSumAmount = new TextBox();
            lblSumAmount = new Label();
            btnRemove = new Button();
            btnChange = new Button();
            txtContractID = new TextBox();
            txtCusID = new TextBox();
            txtCusName = new TextBox();
            lblCards = new Label();
            lblExpDate = new Label();
            lblSignDate = new Label();
            lblCusName = new Label();
            lblCusID = new Label();
            lblContractID = new Label();
            panel1 = new Panel();
            dtpExpDay = new DateTimePicker();
            dtpSignDay = new DateTimePicker();
            btnExit = new Button();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.BackColor = Color.RoyalBlue;
            panel3.Controls.Add(lblTitle);
            panel3.ForeColor = Color.RoyalBlue;
            panel3.Location = new Point(113, 77);
            panel3.Name = "panel3";
            panel3.Size = new Size(1027, 67);
            panel3.TabIndex = 123;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.AliceBlue;
            lblTitle.Location = new Point(348, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(380, 50);
            lblTitle.TabIndex = 103;
            lblTitle.Text = "Thông tin Hợp Đồng";
            // 
            // pnlCards
            // 
            pnlCards.AutoScroll = true;
            pnlCards.BackColor = Color.WhiteSmoke;
            pnlCards.BorderStyle = BorderStyle.FixedSingle;
            pnlCards.Location = new Point(491, 525);
            pnlCards.Name = "pnlCards";
            pnlCards.Size = new Size(650, 352);
            pnlCards.TabIndex = 122;
            // 
            // txtSumAmount
            // 
            txtSumAmount.BackColor = Color.Lavender;
            txtSumAmount.BorderStyle = BorderStyle.FixedSingle;
            txtSumAmount.Font = new Font("Segoe UI", 14F);
            txtSumAmount.Location = new Point(113, 740);
            txtSumAmount.Name = "txtSumAmount";
            txtSumAmount.Size = new Size(321, 39);
            txtSumAmount.TabIndex = 121;
            // 
            // lblSumAmount
            // 
            lblSumAmount.AutoSize = true;
            lblSumAmount.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            lblSumAmount.Location = new Point(110, 696);
            lblSumAmount.Name = "lblSumAmount";
            lblSumAmount.Size = new Size(127, 31);
            lblSumAmount.TabIndex = 120;
            lblSumAmount.Text = "Tổng Tiền:";
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.White;
            btnRemove.Font = new Font("Segoe UI", 12F);
            btnRemove.ForeColor = Color.Navy;
            btnRemove.Location = new Point(491, 913);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(185, 64);
            btnRemove.TabIndex = 119;
            btnRemove.Text = "Xóa Hợp Đồng";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click_1;
            // 
            // btnChange
            // 
            btnChange.BackColor = Color.RoyalBlue;
            btnChange.Font = new Font("Segoe UI", 12F);
            btnChange.ForeColor = SystemColors.ButtonHighlight;
            btnChange.Location = new Point(729, 913);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(188, 64);
            btnChange.TabIndex = 118;
            btnChange.Text = "Thay Đổi";
            btnChange.UseVisualStyleBackColor = false;
            btnChange.Click += btnChange_Click_1;
            // 
            // txtContractID
            // 
            txtContractID.BackColor = Color.Lavender;
            txtContractID.BorderStyle = BorderStyle.FixedSingle;
            txtContractID.Font = new Font("Segoe UI", 14F);
            txtContractID.Location = new Point(116, 205);
            txtContractID.Name = "txtContractID";
            txtContractID.Size = new Size(1027, 39);
            txtContractID.TabIndex = 115;
            // 
            // txtCusID
            // 
            txtCusID.BackColor = Color.Lavender;
            txtCusID.BorderStyle = BorderStyle.FixedSingle;
            txtCusID.Font = new Font("Segoe UI", 14F);
            txtCusID.Location = new Point(116, 298);
            txtCusID.Name = "txtCusID";
            txtCusID.Size = new Size(1025, 39);
            txtCusID.TabIndex = 114;
            // 
            // txtCusName
            // 
            txtCusName.BackColor = Color.Lavender;
            txtCusName.BorderStyle = BorderStyle.FixedSingle;
            txtCusName.Font = new Font("Segoe UI", 14F);
            txtCusName.Location = new Point(116, 401);
            txtCusName.Name = "txtCusName";
            txtCusName.Size = new Size(1025, 39);
            txtCusName.TabIndex = 113;
            // 
            // lblCards
            // 
            lblCards.AutoSize = true;
            lblCards.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCards.Location = new Point(491, 476);
            lblCards.Name = "lblCards";
            lblCards.Size = new Size(153, 31);
            lblCards.TabIndex = 110;
            lblCards.Text = "Các Loại Thẻ:";
            // 
            // lblExpDate
            // 
            lblExpDate.AutoSize = true;
            lblExpDate.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            lblExpDate.Location = new Point(113, 588);
            lblExpDate.Name = "lblExpDate";
            lblExpDate.Size = new Size(171, 31);
            lblExpDate.TabIndex = 109;
            lblExpDate.Text = "Ngày Hết Hạn:";
            // 
            // lblSignDate
            // 
            lblSignDate.AutoSize = true;
            lblSignDate.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            lblSignDate.Location = new Point(110, 476);
            lblSignDate.Name = "lblSignDate";
            lblSignDate.Size = new Size(146, 31);
            lblSignDate.TabIndex = 107;
            lblSignDate.Text = "Ngày Kí Kết:";
            // 
            // lblCusName
            // 
            lblCusName.AutoSize = true;
            lblCusName.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            lblCusName.Location = new Point(116, 357);
            lblCusName.Name = "lblCusName";
            lblCusName.Size = new Size(193, 31);
            lblCusName.TabIndex = 106;
            lblCusName.Text = "Tên Khách Hàng:";
            // 
            // lblCusID
            // 
            lblCusID.AutoSize = true;
            lblCusID.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            lblCusID.Location = new Point(113, 254);
            lblCusID.Name = "lblCusID";
            lblCusID.Size = new Size(190, 31);
            lblCusID.TabIndex = 105;
            lblCusID.Text = "Mã Khách Hàng:";
            // 
            // lblContractID
            // 
            lblContractID.AutoSize = true;
            lblContractID.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            lblContractID.Location = new Point(113, 161);
            lblContractID.Name = "lblContractID";
            lblContractID.Size = new Size(171, 31);
            lblContractID.TabIndex = 104;
            lblContractID.Text = "Mã Hợp Đồng:";
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Controls.Add(btnRemove);
            panel1.Controls.Add(dtpExpDay);
            panel1.Controls.Add(dtpSignDay);
            panel1.Controls.Add(btnChange);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(pnlCards);
            panel1.Controls.Add(txtSumAmount);
            panel1.Controls.Add(lblSumAmount);
            panel1.Controls.Add(txtContractID);
            panel1.Controls.Add(txtCusID);
            panel1.Controls.Add(txtCusName);
            panel1.Controls.Add(lblCards);
            panel1.Controls.Add(lblExpDate);
            panel1.Controls.Add(lblSignDate);
            panel1.Controls.Add(lblCusName);
            panel1.Controls.Add(lblCusID);
            panel1.Controls.Add(lblContractID);
            panel1.Location = new Point(85, -30);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1252, 1134);
            panel1.TabIndex = 2;
            // 
            // dtpExpDay
            // 
            dtpExpDay.CalendarFont = new Font("Segoe UI", 18F);
            dtpExpDay.CustomFormat = "dd/MM/yyyy";
            dtpExpDay.Font = new Font("Segoe UI", 16F);
            dtpExpDay.Format = DateTimePickerFormat.Custom;
            dtpExpDay.Location = new Point(113, 636);
            dtpExpDay.Name = "dtpExpDay";
            dtpExpDay.Size = new Size(218, 43);
            dtpExpDay.TabIndex = 126;
            dtpExpDay.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // dtpSignDay
            // 
            dtpSignDay.CalendarFont = new Font("Segoe UI", 18F);
            dtpSignDay.CustomFormat = "dd/MM/yyyy";
            dtpSignDay.Font = new Font("Segoe UI", 16F);
            dtpSignDay.Format = DateTimePickerFormat.Custom;
            dtpSignDay.Location = new Point(113, 525);
            dtpSignDay.Name = "dtpSignDay";
            dtpSignDay.Size = new Size(218, 43);
            dtpSignDay.TabIndex = 125;
            dtpSignDay.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 12F);
            btnExit.ForeColor = Color.Navy;
            btnExit.Location = new Point(955, 913);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(185, 64);
            btnExit.TabIndex = 124;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click_1;
            // 
            // ContractDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(panel1);
            Name = "ContractDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ContractDetail";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Label lblTitle;
        private Panel pnlCards;
        private TextBox txtSumAmount;
        private Label lblSumAmount;
        private Button btnRemove;
        private Button btnChange;
        private TextBox txtContractID;
        private TextBox txtCusID;
        private TextBox txtCusName;
        private Label lblCards;
        private Label lblExpDate;
        private Label lblSignDate;
        private Label lblCusName;
        private Label lblCusID;
        private Label lblContractID;
        private Panel panel1;
        private Button btnExit;
        private DateTimePicker dtpExpDay;
        private DateTimePicker dtpSignDay;
    }
}
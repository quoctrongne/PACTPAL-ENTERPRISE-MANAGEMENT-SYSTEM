namespace AppCNPM.GUI.Contract
{
    partial class NewContract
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
            dtpSign = new DateTimePicker();
            dtpExp = new DateTimePicker();
            txtSumAmount = new TextBox();
            lblSumAmount = new Label();
            btnAddCard = new Button();
            pnlCards = new Panel();
            btnAdd = new Button();
            btnCancel = new Button();
            lblCards = new Label();
            lblExpDate = new Label();
            lblSignDate = new Label();
            panel3 = new Panel();
            lblTitle = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dtpSign);
            panel1.Controls.Add(dtpExp);
            panel1.Controls.Add(txtSumAmount);
            panel1.Controls.Add(lblSumAmount);
            panel1.Controls.Add(btnAddCard);
            panel1.Controls.Add(pnlCards);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(lblCards);
            panel1.Controls.Add(lblExpDate);
            panel1.Controls.Add(lblSignDate);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(188, 30);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1046, 916);
            panel1.TabIndex = 1;
            // 
            // dtpSign
            // 
            dtpSign.CalendarFont = new Font("Segoe UI", 18F);
            dtpSign.CustomFormat = "dd/MM/yyyy";
            dtpSign.Font = new Font("Segoe UI", 16F);
            dtpSign.Format = DateTimePickerFormat.Custom;
            dtpSign.Location = new Point(4, 133);
            dtpSign.Name = "dtpSign";
            dtpSign.Size = new Size(218, 43);
            dtpSign.TabIndex = 141;
            dtpSign.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // dtpExp
            // 
            dtpExp.CalendarFont = new Font("Segoe UI", 18F);
            dtpExp.CustomFormat = "dd/MM/yyyy";
            dtpExp.Font = new Font("Segoe UI", 16F);
            dtpExp.Format = DateTimePickerFormat.Custom;
            dtpExp.Location = new Point(3, 232);
            dtpExp.Name = "dtpExp";
            dtpExp.Size = new Size(218, 43);
            dtpExp.TabIndex = 139;
            dtpExp.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // txtSumAmount
            // 
            txtSumAmount.BackColor = Color.Lavender;
            txtSumAmount.BorderStyle = BorderStyle.FixedSingle;
            txtSumAmount.Font = new Font("Segoe UI", 15F);
            txtSumAmount.ForeColor = SystemColors.WindowText;
            txtSumAmount.Location = new Point(4, 331);
            txtSumAmount.Name = "txtSumAmount";
            txtSumAmount.Size = new Size(1037, 41);
            txtSumAmount.TabIndex = 135;
            // 
            // lblSumAmount
            // 
            lblSumAmount.AutoSize = true;
            lblSumAmount.Font = new Font("Segoe UI", 14F);
            lblSumAmount.Location = new Point(-1, 296);
            lblSumAmount.Name = "lblSumAmount";
            lblSumAmount.Size = new Size(122, 32);
            lblSumAmount.TabIndex = 134;
            lblSumAmount.Text = "Tổng Tiền";
            // 
            // btnAddCard
            // 
            btnAddCard.BackColor = Color.RoyalBlue;
            btnAddCard.FlatStyle = FlatStyle.Flat;
            btnAddCard.Font = new Font("Segoe UI", 12F);
            btnAddCard.ForeColor = SystemColors.ButtonHighlight;
            btnAddCard.Location = new Point(0, 442);
            btnAddCard.Name = "btnAddCard";
            btnAddCard.Size = new Size(154, 43);
            btnAddCard.TabIndex = 131;
            btnAddCard.Text = "Thêm Thẻ";
            btnAddCard.UseVisualStyleBackColor = false;
            btnAddCard.Click += btnAddCard_Click;
            // 
            // pnlCards
            // 
            pnlCards.BorderStyle = BorderStyle.FixedSingle;
            pnlCards.Location = new Point(3, 491);
            pnlCards.Name = "pnlCards";
            pnlCards.Size = new Size(1038, 304);
            pnlCards.TabIndex = 132;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.RoyalBlue;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 14F);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(658, 824);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(201, 56);
            btnAdd.TabIndex = 130;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.Font = new Font("Segoe UI", 14F);
            btnCancel.ForeColor = Color.Navy;
            btnCancel.Location = new Point(896, 827);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(144, 53);
            btnCancel.TabIndex = 129;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblCards
            // 
            lblCards.AutoSize = true;
            lblCards.Font = new Font("Segoe UI", 18F);
            lblCards.Location = new Point(0, 398);
            lblCards.Name = "lblCards";
            lblCards.Size = new Size(192, 41);
            lblCards.TabIndex = 124;
            lblCards.Text = "Các Loại Thẻ:";
            // 
            // lblExpDate
            // 
            lblExpDate.AutoSize = true;
            lblExpDate.Font = new Font("Segoe UI", 14F);
            lblExpDate.Location = new Point(0, 197);
            lblExpDate.Name = "lblExpDate";
            lblExpDate.Size = new Size(170, 32);
            lblExpDate.TabIndex = 123;
            lblExpDate.Text = "Ngày Hết Hạn:";
            // 
            // lblSignDate
            // 
            lblSignDate.AutoSize = true;
            lblSignDate.Font = new Font("Segoe UI", 14F);
            lblSignDate.Location = new Point(3, 98);
            lblSignDate.Name = "lblSignDate";
            lblSignDate.Size = new Size(144, 32);
            lblSignDate.TabIndex = 122;
            lblSignDate.Text = "Ngày Kí Kết:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.RoyalBlue;
            panel3.Controls.Add(lblTitle);
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(1037, 79);
            panel3.TabIndex = 133;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(284, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(488, 50);
            lblTitle.TabIndex = 119;
            lblTitle.Text = "Thêm Thông tin Hợp Đồng";
            // 
            // NewContract
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(panel1);
            Name = "NewContract";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NewContract";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtSumAmount;
        private Label lblSumAmount;
        private Button btnAddCard;
        private Panel pnlCards;
        private Button btnAdd;
        private Button btnCancel;
        private Label lblCards;
        private Label lblExpDate;
        private Label lblSignDate;
        private Panel panel3;
        private Label lblTitle;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dtpSignDay;
        private DateTimePicker dtpExp;
        private DateTimePicker dtpSign;
    }
}
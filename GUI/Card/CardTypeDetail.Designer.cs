namespace AppCNPM.GUI.Card
{
    partial class CardTypeDetail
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
            btnLoadCard = new Button();
            picCard = new PictureBox();
            panel2 = new Panel();
            btnExit = new Button();
            pnlTTThe = new Panel();
            lblThongTinThe = new Label();
            btnChangeCard = new Button();
            btnRemoveCard = new Button();
            txtDes = new TextBox();
            lblMoTa = new Label();
            lblLoaiThe = new Label();
            txtCardType = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard).BeginInit();
            panel2.SuspendLayout();
            pnlTTThe.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(btnLoadCard);
            panel1.Controls.Add(picCard);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-62, -28);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1473, 1033);
            panel1.TabIndex = 3;
            // 
            // btnLoadCard
            // 
            btnLoadCard.BackColor = Color.RoyalBlue;
            btnLoadCard.FlatStyle = FlatStyle.Flat;
            btnLoadCard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLoadCard.ForeColor = SystemColors.Window;
            btnLoadCard.Location = new Point(88, 707);
            btnLoadCard.Name = "btnLoadCard";
            btnLoadCard.Size = new Size(597, 67);
            btnLoadCard.TabIndex = 27;
            btnLoadCard.Text = "Tải ảnh lên";
            btnLoadCard.UseVisualStyleBackColor = false;
            btnLoadCard.Visible = false;
            btnLoadCard.Click += btnLoadCard_Click;
            // 
            // picCard
            // 
            picCard.BackColor = SystemColors.ScrollBar;
            picCard.Location = new Point(88, 71);
            picCard.Name = "picCard";
            picCard.Size = new Size(597, 615);
            picCard.SizeMode = PictureBoxSizeMode.Zoom;
            picCard.TabIndex = 26;
            picCard.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnExit);
            panel2.Controls.Add(pnlTTThe);
            panel2.Controls.Add(btnChangeCard);
            panel2.Controls.Add(btnRemoveCard);
            panel2.Controls.Add(txtDes);
            panel2.Controls.Add(lblMoTa);
            panel2.Controls.Add(lblLoaiThe);
            panel2.Controls.Add(txtCardType);
            panel2.Location = new Point(705, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(738, 942);
            panel2.TabIndex = 25;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 14F);
            btnExit.ForeColor = Color.Navy;
            btnExit.Location = new Point(540, 853);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(167, 69);
            btnExit.TabIndex = 115;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pnlTTThe
            // 
            pnlTTThe.BackColor = Color.RoyalBlue;
            pnlTTThe.Controls.Add(lblThongTinThe);
            pnlTTThe.Location = new Point(24, 19);
            pnlTTThe.Margin = new Padding(3, 4, 3, 4);
            pnlTTThe.Name = "pnlTTThe";
            pnlTTThe.Size = new Size(683, 77);
            pnlTTThe.TabIndex = 114;
            // 
            // lblThongTinThe
            // 
            lblThongTinThe.AutoSize = true;
            lblThongTinThe.BackColor = Color.RoyalBlue;
            lblThongTinThe.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblThongTinThe.ForeColor = SystemColors.Window;
            lblThongTinThe.Location = new Point(227, 16);
            lblThongTinThe.Name = "lblThongTinThe";
            lblThongTinThe.Size = new Size(265, 50);
            lblThongTinThe.TabIndex = 23;
            lblThongTinThe.Text = "Thông tin Thẻ";
            // 
            // btnChangeCard
            // 
            btnChangeCard.BackColor = Color.RoyalBlue;
            btnChangeCard.FlatStyle = FlatStyle.Flat;
            btnChangeCard.Font = new Font("Segoe UI", 14F);
            btnChangeCard.ForeColor = SystemColors.ButtonHighlight;
            btnChangeCard.Location = new Point(155, 853);
            btnChangeCard.Name = "btnChangeCard";
            btnChangeCard.Size = new Size(188, 69);
            btnChangeCard.TabIndex = 29;
            btnChangeCard.Text = "Thay Đổi";
            btnChangeCard.UseVisualStyleBackColor = false;
            btnChangeCard.Click += btnChangeCard_Click;
            // 
            // btnRemoveCard
            // 
            btnRemoveCard.BackColor = Color.White;
            btnRemoveCard.Font = new Font("Segoe UI", 14F);
            btnRemoveCard.ForeColor = Color.Navy;
            btnRemoveCard.Location = new Point(358, 853);
            btnRemoveCard.Name = "btnRemoveCard";
            btnRemoveCard.Size = new Size(167, 69);
            btnRemoveCard.TabIndex = 28;
            btnRemoveCard.Text = "Xóa Thẻ";
            btnRemoveCard.UseVisualStyleBackColor = false;
            btnRemoveCard.Click += btnRemoveCard_Click;
            // 
            // txtDes
            // 
            txtDes.BackColor = Color.Lavender;
            txtDes.Font = new Font("Segoe UI", 14F);
            txtDes.Location = new Point(24, 268);
            txtDes.Multiline = true;
            txtDes.Name = "txtDes";
            txtDes.Size = new Size(683, 553);
            txtDes.TabIndex = 27;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 18F);
            lblMoTa.Location = new Point(24, 224);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(109, 41);
            lblMoTa.TabIndex = 26;
            lblMoTa.Text = "Mô Tả:";
            // 
            // lblLoaiThe
            // 
            lblLoaiThe.AutoSize = true;
            lblLoaiThe.Font = new Font("Segoe UI", 18F);
            lblLoaiThe.Location = new Point(24, 119);
            lblLoaiThe.Name = "lblLoaiThe";
            lblLoaiThe.Size = new Size(136, 41);
            lblLoaiThe.TabIndex = 25;
            lblLoaiThe.Text = "Loại Thẻ:";
            // 
            // txtCardType
            // 
            txtCardType.BackColor = Color.Lavender;
            txtCardType.Font = new Font("Segoe UI", 14F);
            txtCardType.Location = new Point(24, 163);
            txtCardType.Name = "txtCardType";
            txtCardType.Size = new Size(683, 39);
            txtCardType.TabIndex = 24;
            // 
            // CardTypeDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(panel1);
            Name = "CardTypeDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CardTypeDetail";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCard).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlTTThe.ResumeLayout(false);
            pnlTTThe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnLoadCard;
        private PictureBox picCard;
        private Panel panel2;
        private Panel pnlTTThe;
        private Label lblThongTinThe;
        private Button btnChangeCard;
        private Button btnRemoveCard;
        private TextBox txtDes;
        private Label lblMoTa;
        private Label lblLoaiThe;
        private TextBox txtCardType;
        private Button btnExit;
    }
}
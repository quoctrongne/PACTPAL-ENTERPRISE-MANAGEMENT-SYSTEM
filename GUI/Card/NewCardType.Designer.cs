namespace AppCNPM.GUI.Card
{
    partial class NewCardType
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
            picCard = new PictureBox();
            panel1 = new Panel();
            btnLoadCard = new Button();
            panel2 = new Panel();
            pnlTTThe = new Panel();
            lblTitle = new Label();
            btnCancelCard = new Button();
            btnAddCard = new Button();
            txtDes = new TextBox();
            lblDes = new Label();
            lblCardType = new Label();
            txtCardType = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picCard).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlTTThe.SuspendLayout();
            SuspendLayout();
            // 
            // picCard
            // 
            picCard.BackColor = SystemColors.ActiveBorder;
            picCard.Location = new Point(92, 62);
            picCard.Name = "picCard";
            picCard.Size = new Size(585, 728);
            picCard.SizeMode = PictureBoxSizeMode.Zoom;
            picCard.TabIndex = 30;
            picCard.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLoadCard);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(picCard);
            panel1.Location = new Point(-57, -26);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1537, 1029);
            panel1.TabIndex = 2;
            // 
            // btnLoadCard
            // 
            btnLoadCard.BackColor = Color.RoyalBlue;
            btnLoadCard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLoadCard.ForeColor = SystemColors.Window;
            btnLoadCard.Location = new Point(92, 814);
            btnLoadCard.Name = "btnLoadCard";
            btnLoadCard.Size = new Size(585, 84);
            btnLoadCard.TabIndex = 31;
            btnLoadCard.Text = "Tải ảnh lên";
            btnLoadCard.UseVisualStyleBackColor = false;
            btnLoadCard.Click += btnLoadCard_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(pnlTTThe);
            panel2.Controls.Add(btnCancelCard);
            panel2.Controls.Add(btnAddCard);
            panel2.Controls.Add(txtDes);
            panel2.Controls.Add(lblDes);
            panel2.Controls.Add(lblCardType);
            panel2.Controls.Add(txtCardType);
            panel2.Location = new Point(701, 38);
            panel2.Name = "panel2";
            panel2.Size = new Size(750, 919);
            panel2.TabIndex = 25;
            // 
            // pnlTTThe
            // 
            pnlTTThe.BackColor = Color.RoyalBlue;
            pnlTTThe.Controls.Add(lblTitle);
            pnlTTThe.Location = new Point(15, 24);
            pnlTTThe.Margin = new Padding(3, 4, 3, 4);
            pnlTTThe.Name = "pnlTTThe";
            pnlTTThe.Size = new Size(732, 77);
            pnlTTThe.TabIndex = 115;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.RoyalBlue;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Window;
            lblTitle.Location = new Point(184, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(381, 50);
            lblTitle.TabIndex = 23;
            lblTitle.Text = "Thêm Thông Tin Thẻ";
            // 
            // btnCancelCard
            // 
            btnCancelCard.BackColor = Color.White;
            btnCancelCard.Font = new Font("Segoe UI", 14F);
            btnCancelCard.ForeColor = Color.Navy;
            btnCancelCard.Location = new Point(590, 853);
            btnCancelCard.Name = "btnCancelCard";
            btnCancelCard.Size = new Size(160, 66);
            btnCancelCard.TabIndex = 29;
            btnCancelCard.Text = "Hủy";
            btnCancelCard.UseVisualStyleBackColor = false;
            btnCancelCard.Click += btnCancelCard_Click;
            // 
            // btnAddCard
            // 
            btnAddCard.BackColor = Color.RoyalBlue;
            btnAddCard.FlatStyle = FlatStyle.Flat;
            btnAddCard.Font = new Font("Segoe UI", 14F);
            btnAddCard.ForeColor = SystemColors.ButtonHighlight;
            btnAddCard.Location = new Point(376, 853);
            btnAddCard.Name = "btnAddCard";
            btnAddCard.Size = new Size(167, 66);
            btnAddCard.TabIndex = 28;
            btnAddCard.Text = "Thêm";
            btnAddCard.UseVisualStyleBackColor = false;
            btnAddCard.Click += btnAddCard_Click;
            // 
            // txtDes
            // 
            txtDes.BackColor = Color.Lavender;
            txtDes.Font = new Font("Segoe UI", 14F);
            txtDes.Location = new Point(157, 228);
            txtDes.Multiline = true;
            txtDes.Name = "txtDes";
            txtDes.Size = new Size(593, 553);
            txtDes.TabIndex = 27;
            // 
            // lblDes
            // 
            lblDes.AutoSize = true;
            lblDes.Font = new Font("Segoe UI", 18F);
            lblDes.Location = new Point(15, 228);
            lblDes.Name = "lblDes";
            lblDes.Size = new Size(109, 41);
            lblDes.TabIndex = 26;
            lblDes.Text = "Mô Tả:";
            // 
            // lblCardType
            // 
            lblCardType.AutoSize = true;
            lblCardType.Font = new Font("Segoe UI", 18F);
            lblCardType.Location = new Point(15, 122);
            lblCardType.Name = "lblCardType";
            lblCardType.Size = new Size(136, 41);
            lblCardType.TabIndex = 25;
            lblCardType.Text = "Loại Thẻ:";
            // 
            // txtCardType
            // 
            txtCardType.BackColor = Color.Lavender;
            txtCardType.Font = new Font("Segoe UI", 14F);
            txtCardType.Location = new Point(157, 124);
            txtCardType.Name = "txtCardType";
            txtCardType.Size = new Size(590, 39);
            txtCardType.TabIndex = 24;
            // 
            // NewCardType
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(panel1);
            Name = "NewCardType";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NewCardType";
            ((System.ComponentModel.ISupportInitialize)picCard).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlTTThe.ResumeLayout(false);
            pnlTTThe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picCard;
        private Panel panel1;
        private Button btnLoadCard;
        private Panel panel2;
        private Panel pnlTTThe;
        private Label lblTitle;
        private Button btnCancelCard;
        private Button btnAddCard;
        private TextBox txtDes;
        private Label lblDes;
        private Label lblCardType;
        private TextBox txtCardType;
    }
}
namespace AppCNPM.GUI.Event
{
    partial class EventDetail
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
            pnlEventDetail = new Panel();
            btnExit = new Button();
            btnLoadImage = new Button();
            dtpEndDay = new DateTimePicker();
            dtpStartDay = new DateTimePicker();
            picEvent = new PictureBox();
            btnDeleteEvent = new Button();
            btnChangeEvent = new Button();
            lblEndDay = new Label();
            lblStartDay = new Label();
            btnHuy = new Button();
            btnDangBai = new Button();
            txtDes = new TextBox();
            txtEventName = new TextBox();
            lblDes = new Label();
            lblEventName = new Label();
            pnlEventDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEvent).BeginInit();
            SuspendLayout();
            // 
            // pnlEventDetail
            // 
            pnlEventDetail.Controls.Add(btnExit);
            pnlEventDetail.Controls.Add(btnLoadImage);
            pnlEventDetail.Controls.Add(dtpEndDay);
            pnlEventDetail.Controls.Add(dtpStartDay);
            pnlEventDetail.Controls.Add(picEvent);
            pnlEventDetail.Controls.Add(btnDeleteEvent);
            pnlEventDetail.Controls.Add(btnChangeEvent);
            pnlEventDetail.Controls.Add(lblEndDay);
            pnlEventDetail.Controls.Add(lblStartDay);
            pnlEventDetail.Controls.Add(btnHuy);
            pnlEventDetail.Controls.Add(btnDangBai);
            pnlEventDetail.Controls.Add(txtDes);
            pnlEventDetail.Controls.Add(txtEventName);
            pnlEventDetail.Controls.Add(lblDes);
            pnlEventDetail.Controls.Add(lblEventName);
            pnlEventDetail.Location = new Point(1, 1);
            pnlEventDetail.Margin = new Padding(3, 4, 3, 4);
            pnlEventDetail.Name = "pnlEventDetail";
            pnlEventDetail.Size = new Size(1420, 975);
            pnlEventDetail.TabIndex = 3;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.Navy;
            btnExit.Location = new Point(1210, 885);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(174, 66);
            btnExit.TabIndex = 105;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnLoadImage
            // 
            btnLoadImage.BackColor = Color.RoyalBlue;
            btnLoadImage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoadImage.ForeColor = Color.White;
            btnLoadImage.Location = new Point(1210, 329);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(174, 44);
            btnLoadImage.TabIndex = 104;
            btnLoadImage.Text = "Tải Ảnh";
            btnLoadImage.UseVisualStyleBackColor = false;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // dtpEndDay
            // 
            dtpEndDay.CalendarFont = new Font("Segoe UI", 18F);
            dtpEndDay.CustomFormat = "dd/MM/yyyy";
            dtpEndDay.Font = new Font("Segoe UI", 16F);
            dtpEndDay.Format = DateTimePickerFormat.Custom;
            dtpEndDay.Location = new Point(1166, 461);
            dtpEndDay.Name = "dtpEndDay";
            dtpEndDay.Size = new Size(218, 43);
            dtpEndDay.TabIndex = 102;
            dtpEndDay.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // dtpStartDay
            // 
            dtpStartDay.CalendarFont = new Font("Segoe UI", 18F);
            dtpStartDay.CustomFormat = "dd/MM/yyyy";
            dtpStartDay.Font = new Font("Segoe UI", 16F);
            dtpStartDay.Format = DateTimePickerFormat.Custom;
            dtpStartDay.Location = new Point(246, 463);
            dtpStartDay.Name = "dtpStartDay";
            dtpStartDay.Size = new Size(218, 43);
            dtpStartDay.TabIndex = 101;
            dtpStartDay.Value = new DateTime(2024, 4, 22, 18, 38, 37, 0);
            // 
            // picEvent
            // 
            picEvent.BackColor = Color.Silver;
            picEvent.Location = new Point(0, 0);
            picEvent.Name = "picEvent";
            picEvent.Size = new Size(1430, 300);
            picEvent.SizeMode = PictureBoxSizeMode.Zoom;
            picEvent.TabIndex = 100;
            picEvent.TabStop = false;
            // 
            // btnDeleteEvent
            // 
            btnDeleteEvent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteEvent.ForeColor = Color.Navy;
            btnDeleteEvent.Location = new Point(798, 885);
            btnDeleteEvent.Name = "btnDeleteEvent";
            btnDeleteEvent.Size = new Size(174, 66);
            btnDeleteEvent.TabIndex = 2;
            btnDeleteEvent.Text = "Xóa";
            btnDeleteEvent.UseVisualStyleBackColor = true;
            btnDeleteEvent.Click += btnDeleteEvent_Click_1;
            // 
            // btnChangeEvent
            // 
            btnChangeEvent.BackColor = Color.RoyalBlue;
            btnChangeEvent.Font = new Font("Segoe UI", 12F);
            btnChangeEvent.ForeColor = Color.White;
            btnChangeEvent.Location = new Point(1008, 885);
            btnChangeEvent.Name = "btnChangeEvent";
            btnChangeEvent.Size = new Size(174, 66);
            btnChangeEvent.TabIndex = 1;
            btnChangeEvent.Text = "Thay Đổi";
            btnChangeEvent.UseVisualStyleBackColor = false;
            btnChangeEvent.Click += btnChangeEvent_Click_1;
            // 
            // lblEndDay
            // 
            lblEndDay.AutoSize = true;
            lblEndDay.Font = new Font("Segoe UI", 18F);
            lblEndDay.Location = new Point(942, 461);
            lblEndDay.Name = "lblEndDay";
            lblEndDay.Size = new Size(218, 41);
            lblEndDay.TabIndex = 95;
            lblEndDay.Text = "Ngày Kết Thúc:";
            // 
            // lblStartDay
            // 
            lblStartDay.AutoSize = true;
            lblStartDay.Font = new Font("Segoe UI", 18F);
            lblStartDay.Location = new Point(26, 463);
            lblStartDay.Name = "lblStartDay";
            lblStartDay.Size = new Size(206, 41);
            lblStartDay.TabIndex = 94;
            lblStartDay.Text = "Ngày Bắt Đầu:";
            // 
            // btnHuy
            // 
            btnHuy.BackColor = SystemColors.HotTrack;
            btnHuy.Font = new Font("Segoe UI", 14F);
            btnHuy.ForeColor = SystemColors.ButtonHighlight;
            btnHuy.Location = new Point(1339, 1184);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(229, 85);
            btnHuy.TabIndex = 92;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnDangBai
            // 
            btnDangBai.BackColor = SystemColors.HotTrack;
            btnDangBai.Font = new Font("Segoe UI", 14F);
            btnDangBai.ForeColor = SystemColors.ButtonHighlight;
            btnDangBai.Location = new Point(1104, 1184);
            btnDangBai.Name = "btnDangBai";
            btnDangBai.Size = new Size(229, 85);
            btnDangBai.TabIndex = 91;
            btnDangBai.Text = "Đăng Bài Viết";
            btnDangBai.UseVisualStyleBackColor = false;
            // 
            // txtDes
            // 
            txtDes.BackColor = Color.Lavender;
            txtDes.Font = new Font("Segoe UI", 14F);
            txtDes.Location = new Point(246, 525);
            txtDes.Multiline = true;
            txtDes.Name = "txtDes";
            txtDes.Size = new Size(1138, 336);
            txtDes.TabIndex = 90;
            // 
            // txtEventName
            // 
            txtEventName.BackColor = Color.Lavender;
            txtEventName.Font = new Font("Segoe UI", 14F);
            txtEventName.Location = new Point(246, 402);
            txtEventName.Name = "txtEventName";
            txtEventName.Size = new Size(1138, 39);
            txtEventName.TabIndex = 89;
            // 
            // lblDes
            // 
            lblDes.AutoSize = true;
            lblDes.Font = new Font("Segoe UI", 18F);
            lblDes.Location = new Point(26, 525);
            lblDes.Name = "lblDes";
            lblDes.Size = new Size(210, 41);
            lblDes.TabIndex = 88;
            lblDes.Text = "Mô tả Sự Kiện:";
            // 
            // lblEventName
            // 
            lblEventName.AutoSize = true;
            lblEventName.Font = new Font("Segoe UI", 18F);
            lblEventName.Location = new Point(26, 397);
            lblEventName.Name = "lblEventName";
            lblEventName.Size = new Size(178, 41);
            lblEventName.TabIndex = 87;
            lblEventName.Text = "Tên Sự Kiện:";
            // 
            // EventDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1422, 977);
            Controls.Add(pnlEventDetail);
            Name = "EventDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EventDetail";
            pnlEventDetail.ResumeLayout(false);
            pnlEventDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEvent).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEventDetail;
        private Button btnLoadImage;
        private DateTimePicker dtpEndDay;
        private DateTimePicker dtpStartDay;
        private PictureBox picEvent;
        private Button btnDeleteEvent;
        private Button btnChangeEvent;
        private Label lblEndDay;
        private Label lblStartDay;
        private Button btnHuy;
        private Button btnDangBai;
        private TextBox txtDes;
        private TextBox txtEventName;
        private Label lblDes;
        private Label lblEventName;
        private Button btnExit;
    }
}
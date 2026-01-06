namespace AppCNPM.GUI.Event
{
    partial class Event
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
            cbbFilter = new ComboBox();
            lblTitle = new Label();
            pnlListEvent = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnNewEvent = new Button();
            SuspendLayout();
            // 
            // cbbFilter
            // 
            cbbFilter.BackColor = Color.RoyalBlue;
            cbbFilter.Font = new Font("Segoe UI", 12F);
            cbbFilter.ForeColor = Color.White;
            cbbFilter.FormattingEnabled = true;
            cbbFilter.Items.AddRange(new object[] { "Mới Nhất", "Cũ Nhất" });
            cbbFilter.Location = new Point(29, 115);
            cbbFilter.Name = "cbbFilter";
            cbbFilter.Size = new Size(220, 36);
            cbbFilter.TabIndex = 107;
            cbbFilter.SelectedIndexChanged += cbbFilter_SelectedIndexChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(24, 46);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(155, 50);
            lblTitle.TabIndex = 106;
            lblTitle.Text = "Sự Kiện";
            // 
            // pnlListEvent
            // 
            pnlListEvent.AutoScroll = true;
            pnlListEvent.BorderStyle = BorderStyle.FixedSingle;
            pnlListEvent.Location = new Point(29, 201);
            pnlListEvent.Name = "pnlListEvent";
            pnlListEvent.Size = new Size(1060, 480);
            pnlListEvent.TabIndex = 105;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.Font = new Font("Segoe UI", 12F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(948, 115);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(141, 47);
            btnSearch.TabIndex = 108;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 16F);
            txtSearch.Location = new Point(661, 118);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(281, 43);
            txtSearch.TabIndex = 109;
            // 
            // btnNewEvent
            // 
            btnNewEvent.BackColor = Color.RoyalBlue;
            btnNewEvent.Font = new Font("Segoe UI", 12F);
            btnNewEvent.ForeColor = Color.White;
            btnNewEvent.Location = new Point(296, 109);
            btnNewEvent.Name = "btnNewEvent";
            btnNewEvent.Size = new Size(157, 47);
            btnNewEvent.TabIndex = 110;
            btnNewEvent.Text = "Thêm Sự Kiện";
            btnNewEvent.UseVisualStyleBackColor = false;
            btnNewEvent.Click += btnNewEvent_Click;
            // 
            // Event
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1112, 727);
            Controls.Add(btnNewEvent);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(cbbFilter);
            Controls.Add(lblTitle);
            Controls.Add(pnlListEvent);
            Name = "Event";
            Text = "Event";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbbFilter;
        private Label lblTitle;
        private Panel pnlListEvent;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnNewEvent;
    }
}
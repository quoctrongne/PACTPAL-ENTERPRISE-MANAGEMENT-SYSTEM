namespace AppCNPM.GUI.Contract
{
    partial class NewCardInContract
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
            panel2 = new Panel();
            cbbCardType = new ComboBox();
            txtQuantity = new TextBox();
            label3 = new Label();
            panel3 = new Panel();
            lbl1 = new Label();
            label1 = new Label();
            txtDiscount = new TextBox();
            label2 = new Label();
            btnCancel = new Button();
            btnAdd = new Button();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(cbbCardType);
            panel2.Controls.Add(txtQuantity);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtDiscount);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnCancel);
            panel2.Controls.Add(btnAdd);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(950, 500);
            panel2.TabIndex = 144;
            // 
            // cbbCardType
            // 
            cbbCardType.BackColor = Color.Lavender;
            cbbCardType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbCardType.Font = new Font("Segoe UI", 15F);
            cbbCardType.ForeColor = Color.Navy;
            cbbCardType.FormattingEnabled = true;
            cbbCardType.Location = new Point(43, 165);
            cbbCardType.Name = "cbbCardType";
            cbbCardType.Size = new Size(866, 43);
            cbbCardType.TabIndex = 148;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.Lavender;
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Segoe UI", 15F);
            txtQuantity.ForeColor = SystemColors.WindowText;
            txtQuantity.Location = new Point(42, 335);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(867, 41);
            txtQuantity.TabIndex = 147;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(42, 300);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 146;
            label3.Text = "Số Lượng";
            // 
            // panel3
            // 
            panel3.BackColor = Color.RoyalBlue;
            panel3.Controls.Add(lbl1);
            panel3.Location = new Point(42, 37);
            panel3.Name = "panel3";
            panel3.Size = new Size(867, 79);
            panel3.TabIndex = 144;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.Transparent;
            lbl1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lbl1.ForeColor = Color.White;
            lbl1.Location = new Point(265, 13);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(341, 46);
            lbl1.TabIndex = 119;
            lbl1.Text = "Thêm Thông tin Thẻ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(39, 130);
            label1.Name = "label1";
            label1.Size = new Size(104, 32);
            label1.TabIndex = 137;
            label1.Text = "Loại Thẻ";
            // 
            // txtDiscount
            // 
            txtDiscount.BackColor = Color.Lavender;
            txtDiscount.BorderStyle = BorderStyle.FixedSingle;
            txtDiscount.Font = new Font("Segoe UI", 15F);
            txtDiscount.ForeColor = SystemColors.WindowText;
            txtDiscount.Location = new Point(43, 250);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(867, 41);
            txtDiscount.TabIndex = 140;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(42, 215);
            label2.Name = "label2";
            label2.Size = new Size(164, 32);
            label2.TabIndex = 139;
            label2.Text = "Mức Giảm Giá";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.Font = new Font("Segoe UI", 14F);
            btnCancel.ForeColor = Color.Navy;
            btnCancel.Location = new Point(766, 404);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(144, 53);
            btnCancel.TabIndex = 141;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.RoyalBlue;
            btnAdd.Font = new Font("Segoe UI", 14F);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(524, 404);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(201, 56);
            btnAdd.TabIndex = 142;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // NewCardInContract
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(942, 497);
            Controls.Add(panel2);
            Name = "NewCardInContract";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NewCardInContract";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private ComboBox cbbCardType;
        private TextBox txtQuantity;
        private Label label3;
        private Panel panel3;
        private Label lbl1;
        private Label label1;
        private TextBox txtDiscount;
        private Label label2;
        private Button btnCancel;
        private Button btnAdd;
    }
}